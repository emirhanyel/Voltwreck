// One-color silhouette for the hit flash: every pixel gets _FlashColor, alpha comes from the sprite
// (times the SpriteRenderer color's alpha). Unlit, so 2D lights don't tint the flash.
// Used through shared materials (M_SpriteFlash, M_PlayerHitFlash) that HitFlash swaps in for a moment.
// With _UseVertexColor = 1 the color comes from the SpriteRenderer instead, so enemies with different
// warning colors share one material (M_TelegraphOverlay).
Shader "Voltwreck/SpriteFlash"
{
    Properties
    {
        [MainTexture] [NoScaleOffset] _MainTex ("Sprite Texture", 2D) = "white" {}
        _FlashColor ("Flash Color", Color) = (1, 1, 1, 1)
        [Toggle] _UseVertexColor ("Color From Renderer", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        // No LightMode tag = "SRPDefaultUnlit", which both the 2D Renderer and the Universal
        // Renderer draw. A single pass, so the sprite is never drawn twice.
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _FlashColor;
                half _UseVertexColor;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.color = input.color * unity_SpriteColor; // Unity passes the renderer's color in either one
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half alpha = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a * input.color.a;
                half3 rgb = lerp(_FlashColor.rgb, input.color.rgb, _UseVertexColor);
                return half4(rgb, alpha * _FlashColor.a);
            }
            ENDHLSL
        }
    }
}
