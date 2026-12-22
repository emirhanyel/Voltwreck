using System;
using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>
    /// The boss's decisions as plain C#: which phase it is in, which attack comes next and when.
    /// <see cref="BossController"/> carries them out.
    /// </summary>
    /// <remarks>
    /// Approach -> WindUp -> (the attack happens, or Dash -> Recover) -> Approach. Dropping below the HP limit
    /// interrupts whatever it is doing, once per life: PhaseChange -> Approach.
    /// Of the attacks that are ready and possible, it picks the one unused for longest. There is no
    /// randomness, so the player can learn the pattern.
    /// At most one state change happens per tick. Allocates nothing after construction.
    /// </remarks>
    public sealed class BossBrain
    {
        // Shorter than this, a vector to the target has no usable direction.
        private const float MinDirectionSqr = 1e-6f;

        private static readonly BossAttack[] PhaseOneAttacks = { BossAttack.Spread, BossAttack.SummonChasers };
        private static readonly BossAttack[] PhaseTwoAttacks = { BossAttack.Dash, BossAttack.Ring, BossAttack.SummonGunner };

        private readonly BossBrainSettings _settings;
        private readonly BossAttackTiming[] _timings;
        private readonly Countdown[] _cooldowns;
        private readonly int[] _lastUses; // 0 = never, otherwise the attack's number in this life
        private readonly Countdown _timer = new Countdown();
        private int _useCount;

        public BossBrain(BossBrainSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            _timings = new BossAttackTiming[(int)BossAttack.SummonGunner + 1];
            _timings[(int)BossAttack.Spread] = settings.Spread;
            _timings[(int)BossAttack.SummonChasers] = settings.SummonChasers;
            _timings[(int)BossAttack.Dash] = settings.Dash;
            _timings[(int)BossAttack.Ring] = settings.Ring;
            _timings[(int)BossAttack.SummonGunner] = settings.SummonGunner;

            _lastUses = new int[_timings.Length];
            _cooldowns = new Countdown[_timings.Length];
            for (int i = 0; i < _cooldowns.Length; i++)
            {
                _cooldowns[i] = new Countdown();
            }

            Reset();
        }

        /// <summary>The current phase. Never goes back to one within a life.</summary>
        public BossPhase Phase { get; private set; }

        /// <summary>What the boss is doing.</summary>
        public BossState State { get; private set; }

        /// <summary>The attack being telegraphed or, for a dash, carried out. None otherwise.</summary>
        public BossAttack CurrentAttack { get; private set; }

        /// <summary>Unit direction of the coming or current dash, locked when its wind-up starts.</summary>
        public Vector2 DashDirection { get; private set; }

        /// <summary>Strength of the warning visual: rises to 1 during a wind-up, stays 1 during a dash, otherwise 0.</summary>
        public float TelegraphProgress
        {
            get
            {
                if (State == BossState.Dash)
                {
                    return 1f;
                }

                float windUp = _timings[(int)CurrentAttack].WindUpSeconds;
                return State == BossState.WindUp && windUp > 0f ? 1f - _timer.Remaining / windUp : 0f;
            }
        }

        /// <summary>Back to the just-spawned state. Call on every spawn and despawn.</summary>
        public void Reset()
        {
            Phase = BossPhase.One;
            CurrentAttack = BossAttack.None;
            DashDirection = Vector2.right;
            _useCount = 0;
            for (int i = 0; i < _cooldowns.Length; i++)
            {
                _cooldowns[i].Start(0f);
                _lastUses[i] = 0;
            }

            Enter(BossState.Approach, _settings.SpawnGraceSeconds);
        }

        /// <summary>Advances the timers and decides.</summary>
        /// <returns>The attack to carry out now (<see cref="BossAttack.Dash"/>: the dash starts), usually None.</returns>
        public BossAttack Tick(float deltaTime, in BossSenses senses)
        {
            for (int i = 0; i < _cooldowns.Length; i++)
            {
                _cooldowns[i].Tick(deltaTime);
            }

            if (Phase == BossPhase.One && senses.HealthRatio < _settings.PhaseTwoHealthRatio)
            {
                Phase = BossPhase.Two;
                CurrentAttack = BossAttack.None;
                Enter(BossState.PhaseChange, _settings.PhaseChangeSeconds);
                return BossAttack.None;
            }

            switch (State)
            {
                case BossState.Approach:
                    if (_timer.Tick(deltaTime))
                    {
                        StartWindUp(ChooseAttack(senses), senses.ToTarget);
                    }

                    break;

                case BossState.WindUp:
                    if (_timer.Tick(deltaTime))
                    {
                        return FinishWindUp();
                    }

                    break;

                case BossState.Dash:
                    if (senses.DashInterrupted || _timer.Tick(deltaTime))
                    {
                        CurrentAttack = BossAttack.None;
                        Enter(BossState.Recover, _settings.DashRecoverSeconds);
                    }

                    break;

                case BossState.Recover:
                    if (_timer.Tick(deltaTime))
                    {
                        Enter(BossState.Approach, _settings.AttackGapSeconds);
                    }

                    break;

                case BossState.PhaseChange:
                    if (_timer.Tick(deltaTime))
                    {
                        Enter(BossState.Approach, 0f); // the pause was the gap
                    }

                    break;
            }

            return BossAttack.None;
        }

        private BossAttack ChooseAttack(in BossSenses senses)
        {
            BossAttack[] attacks = Phase == BossPhase.One ? PhaseOneAttacks : PhaseTwoAttacks;
            BossAttack best = BossAttack.None;
            for (int i = 0; i < attacks.Length; i++)
            {
                BossAttack attack = attacks[i];
                if (_cooldowns[(int)attack].IsDone && IsPossible(attack, senses)
                    && (best == BossAttack.None || _lastUses[(int)attack] < _lastUses[(int)best]))
                {
                    best = attack;
                }
            }

            return best;
        }

        private bool IsPossible(BossAttack attack, in BossSenses senses)
        {
            switch (attack)
            {
                case BossAttack.Spread:
                case BossAttack.Ring:
                    return senses.HasLineOfFire;

                case BossAttack.Dash:
                    return senses.HasClearPath && senses.ToTarget.sqrMagnitude <= _settings.DashRange * _settings.DashRange;

                default:
                    return senses.CanSummon;
            }
        }

        private void StartWindUp(BossAttack attack, Vector2 toTarget)
        {
            if (attack == BossAttack.None)
            {
                return;
            }

            CurrentAttack = attack;
            _lastUses[(int)attack] = ++_useCount;
            _cooldowns[(int)attack].Start(_timings[(int)attack].Interval);
            float sqr = toTarget.sqrMagnitude;
            if (attack == BossAttack.Dash && sqr > MinDirectionSqr)
            {
                DashDirection = toTarget / Mathf.Sqrt(sqr);
            }

            Enter(BossState.WindUp, _timings[(int)attack].WindUpSeconds);
        }

        private BossAttack FinishWindUp()
        {
            BossAttack attack = CurrentAttack;
            if (attack == BossAttack.Dash)
            {
                Enter(BossState.Dash, _settings.DashSeconds);
                return attack;
            }

            CurrentAttack = BossAttack.None;
            Enter(BossState.Approach, _settings.AttackGapSeconds);
            return attack;
        }

        private void Enter(BossState state, float seconds)
        {
            State = state;
            _timer.Start(seconds);
        }
    }
}
