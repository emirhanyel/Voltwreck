using System;

namespace Game.UI.Common
{
    /// <summary>Formats whole numbers for display.</summary>
    public static class NumberFormat
    {
        /// <summary>Buffer size that fits every int: "-2,147,483,648".</summary>
        public const int MaxLength = 14;

        private const int GroupSize = 3;
        private const char Separator = ',';

        /// <summary>
        /// Writes a number with thousands separators (1250 -> "1,250") to the start of a buffer, for
        /// <c>TMP_Text.SetText(char[], int, int)</c>. The same on every device, whatever its language.
        /// </summary>
        /// <param name="value">The number.</param>
        /// <param name="buffer">At least <see cref="MaxLength"/> long.</param>
        /// <returns>How many characters were written.</returns>
        public static int WriteGrouped(int value, char[] buffer)
        {
            if (buffer == null || buffer.Length < MaxLength)
            {
                throw new ArgumentException($"The buffer needs at least {MaxLength} characters.", nameof(buffer));
            }

            long rest = value; // long, because -int.MinValue doesn't fit an int
            bool isNegative = rest < 0;
            if (isNegative)
            {
                rest = -rest;
            }

            // Digits come out last to first, so write backwards and reverse at the end.
            int length = 0;
            int digits = 0;
            do
            {
                if (digits > 0 && digits % GroupSize == 0)
                {
                    buffer[length++] = Separator;
                }

                buffer[length++] = (char)('0' + (int)(rest % 10));
                rest /= 10;
                digits++;
            }
            while (rest > 0);

            if (isNegative)
            {
                buffer[length++] = '-';
            }

            Array.Reverse(buffer, 0, length);
            return length;
        }

        /// <summary>Like <see cref="WriteGrouped"/>, but as a new string. Allocates: not for per-frame use.</summary>
        public static string Grouped(int value)
        {
            var buffer = new char[MaxLength];
            return new string(buffer, 0, WriteGrouped(value, buffer));
        }
    }
}
