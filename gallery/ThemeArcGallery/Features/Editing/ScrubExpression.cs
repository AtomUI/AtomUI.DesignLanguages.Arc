using System.Globalization;

namespace ThemeArcGallery.Features.Editing;

internal static class ScrubExpression
{
    internal static bool TryEvaluate(string? text, out decimal value, out string? unit)
    {
        value = 0;
        unit = null;
        if (string.IsNullOrWhiteSpace(text) || text.Length > 256)
        {
            return false;
        }

        var parser = new Parser(text.Replace(',', '.').Replace('×', '*').Replace('÷', '/').Replace('−', '-'));
        try
        {
            value = parser.Sum();
            unit = parser.Unit;
            return parser.End;
        }
        catch (Exception exception) when (exception is ArithmeticException or FormatException)
        {
            return false;
        }
    }

    private ref struct Parser(ReadOnlySpan<char> input)
    {
        private readonly ReadOnlySpan<char> _input = input;
        private int _position;

        internal string? Unit { get; private set; }

        internal bool End
        {
            get
            {
                SkipSpaces();
                return _position == _input.Length;
            }
        }

        internal decimal Sum()
        {
            var value = Product();
            while (Peek() is '+' or '-')
            {
                var op = _input[_position++];
                var right = Product();
                value = op == '+' ? value + right : value - right;
            }
            return value;
        }

        private decimal Product()
        {
            var value = Primary();
            while (Peek() is '*' or '/')
            {
                var op = _input[_position++];
                var right = Primary();
                value = op == '*' ? value * right : value / right;
            }
            return value;
        }

        private decimal Primary()
        {
            var character = Peek();
            if (character is '-' or '+')
            {
                _position++;
                var value = Primary();
                return character == '-' ? -value : value;
            }
            if (character == '(')
            {
                _position++;
                var value = Sum();
                if (Peek() != ')')
                {
                    throw new FormatException();
                }
                _position++;
                return value;
            }

            var start = _position;
            while (_position < _input.Length && (_input[_position] == '.' || char.IsAsciiDigit(_input[_position])))
            {
                _position++;
            }
            if (!decimal.TryParse(_input[start.._position], NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out var result))
            {
                throw new FormatException();
            }
            SkipSpaces();
            var suffix = _position;
            while (_position < _input.Length && (char.IsAsciiLetter(_input[_position]) || _input[_position] is '%' or '°'))
            {
                _position++;
            }
            if (_position != suffix)
            {
                var parsedUnit = _input[suffix.._position].ToString().ToLowerInvariant();
                Unit = parsedUnit switch
                {
                    "px" or "%" or "deg" => parsedUnit,
                    "°" => "deg",
                    _ => throw new FormatException()
                };
            }
            return result;
        }

        private char Peek()
        {
            SkipSpaces();
            return _position < _input.Length ? _input[_position] : '\0';
        }

        private void SkipSpaces()
        {
            while (_position < _input.Length && char.IsWhiteSpace(_input[_position]))
            {
                _position++;
            }
        }
    }
}
