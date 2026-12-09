using System;

namespace Task2
{
    public class NumberParser : INumberParser
    {
        private const char NegativeSign = '-';
        private const char PositiveSign = '+';

        public int Parse(string stringValue)
        {
            if (stringValue == null)
            {
                throw new ArgumentNullException(nameof(stringValue), "Input string cannot be null.");
            }

            stringValue = stringValue.Trim();

            if (stringValue == string.Empty)
            {
                throw new FormatException("Input string cannot be empty.");
            }

            if (stringValue[0] != NegativeSign && stringValue[0] != PositiveSign && !char.IsDigit(stringValue[0]))
            {
                throw new FormatException(
                    $"Input string contains invalid character: '{stringValue[0]}' at index 0");
            }

            for (int i = 1; i < stringValue.Length; ++i)
            {
                if (stringValue[i] == NegativeSign ||
                    stringValue[i] == PositiveSign)
                {
                    throw new FormatException(
                        $"Sign character '{stringValue[i]}' is only allowed at the beginning of the string.");
                }

                if (!char.IsDigit(stringValue[i]))
                {
                    throw new FormatException(
                        $"Input string contains invalid character: '{stringValue[i]}' at index {i}");
                }
            }

            int sign = 1;

            if (stringValue[0] == NegativeSign)
            {
                sign = -1;
                stringValue = stringValue.Substring(1);
            }
            else if (stringValue[0] == PositiveSign)
            {
                stringValue = stringValue.Substring(1);
            }

            if (stringValue == "0")
            {
                return 0;
            }

            int result = 0;

            for (int i = 0; i < stringValue.Length; ++i)
            {
                result = result * 10 + (stringValue[i] - '0') * sign;
                if ((sign == 1 && result < 0) || (sign == -1 && result > 0))
                {
                    throw new OverflowException("Input string number is outside the range of int.");
                }
            }

            return result;
        }
    }
}