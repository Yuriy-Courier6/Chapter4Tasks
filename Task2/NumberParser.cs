using System;
using System.Collections.Generic;
using System.Linq;

namespace Task2
{
    public class NumberParser : INumberParser
    {
        private const char NegativeSign = '-';
        private const char PositiveSign = '+';

        private readonly char[] _digits = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        private readonly HashSet<char> _allowedSymbols =
            ['-', '+', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];

        public int Parse(string stringValue)
        {
            if (stringValue == null)
            {
                throw new ArgumentNullException(nameof(stringValue), "Input string cannot be null.");
            }

            stringValue = stringValue.Trim();

            if (string.IsNullOrWhiteSpace(stringValue))
            {
                throw new FormatException("Input string cannot be whitespace or empty.");
            }

            var restrictedSymbols = stringValue
                .Select((c, i) => (Char: c, Index: i))
                .Where(x => !_allowedSymbols.Contains(x.Char))
                .ToList();
            
            if (restrictedSymbols.Count > 0)
            {
                throw new FormatException($"Input string contains invalid characters: {string.Join(", ", restrictedSymbols.Select(x => $"'{x.Char}' at index {x.Index}"))}");
            }

            if (!stringValue.Any(s => _digits.Contains(s)))
            {
                throw new FormatException("Input string must contain at least one digit.");
            }

            for (int i = 1; i < stringValue.Length; ++i)
            {
                if (stringValue[i] == NegativeSign ||
                    stringValue[i] == PositiveSign)
                {
                    throw new FormatException($"Sign character '{stringValue[i]}' is only allowed at the beginning of the string.");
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

            foreach (var t in stringValue)
            {
                result = result * 10 + (t - '0') * sign;
                if ((sign == 1 && result < 0) || (sign == -1 && result > 0))
                {
                    throw new OverflowException("Input string number is outside the range of int.");
                }
            }

            return result;
        }
    }
}