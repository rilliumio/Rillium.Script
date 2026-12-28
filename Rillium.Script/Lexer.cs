using Rillium.Script.Exceptions;

namespace Rillium.Script
{
    /// <summary>
    ///  The lexer is responsible for breaking down the input script into meaningful tokens,
    ///  which are subsequently used by the <see cref="Parser"/> for further analysis and interpretation.
    /// </summary>
    internal class Lexer
    {
        private readonly string input;
        private readonly FunctionTable functions;
        private int position;
        private int lineNumber;

        /// <summary>
        ///     Initialize.
        /// </summary>
        /// <param name="input">The input script.</param>
        /// <param name="functions">The functions available to the script.</param>
        public Lexer(string input, FunctionTable functions)
        {
            this.input = input;
            this.functions = functions;
        }

        /// <summary>
        ///     Get the next token.
        /// </summary>
        /// <returns>The next token.</returns>
        public Token NextToken()
        {
            this.SkipWhitespaceAndComments();
            if (this.position >= this.input.Length) { return this.CreateToken(TokenId.Eof, string.Empty); }

            var currentChar = this.input[this.position];
            if (char.IsDigit(currentChar)) { return this.CreateToken(TokenId.Number, this.ConsumeNumber()); }
            if (char.IsLetter(currentChar)) { return this.ConsumeWord(); }

            this.position++;
            switch (currentChar)
            {
                case '+': return this.OneOrTwo('+', TokenId.PlusPlus, "++", TokenId.Plus, "+");
                case '-': return this.OneOrTwo('-', TokenId.MinusMinus, "--", TokenId.Minus, "-");
                case '=': return this.OneOrTwo('=', TokenId.EqualEqual, "==", TokenId.Equal, "=");
                case '>': return this.OneOrTwo('=', TokenId.GreaterEqual, ">=", TokenId.Greater, ">");
                case '<': return this.OneOrTwo('=', TokenId.LessEqual, "<=", TokenId.Less, "<");
                case '!': return this.OneOrTwo('=', TokenId.BangEqual, "!=", TokenId.Bang, "!");
                case '*': return this.CreateToken(TokenId.Star, "*");
                case '/': return this.CreateToken(TokenId.Slash, "/");
                case '%': return this.CreateToken(TokenId.Percent, "%");
                case '(': return this.CreateToken(TokenId.LeftParen, "(");
                case ')': return this.CreateToken(TokenId.RightParen, ")");
                case '{': return this.CreateToken(TokenId.LeftBrace, "{");
                case '}': return this.CreateToken(TokenId.RightBrace, "}");
                case '[' when this.IsAt(']'): throw new SyntaxException(this.AtLine("Value expected."));
                case '[': return this.CreateToken(TokenId.LeftSquareBracket, "[");
                case ']': return this.CreateToken(TokenId.RightSquareBracket, "]");
                case ',': return this.CreateToken(TokenId.Comma, ",");
                case ';': return this.CreateToken(TokenId.Semicolon, ";");
                case '?': return this.CreateToken(TokenId.Question, "?");
                case ':': return this.CreateToken(TokenId.Colon, ":");
                case '.': return this.CreateToken(TokenId.Dot, ".");
                case '"':
                case '\'': return this.CreateToken(TokenId.String, this.ConsumeString(currentChar));
                default:
                    throw new SyntaxException(this.AtLine(
                        $"Invalid character '{currentChar}' at position {this.position - 1}"));
            }
        }

        private Token CreateToken(TokenId id, string? value) => new(id, value, this.lineNumber);

        private Token OneOrTwo(char second, TokenId twoId, string two, TokenId oneId, string one) =>
            this.TryConsume(second) ? this.CreateToken(twoId, two) : this.CreateToken(oneId, one);

        private string AtLine(string message) => ExceptionHelpers.AtLine(this.lineNumber, message);

        private bool IsAt(char expected, int offset = 0) =>
            this.position + offset < this.input.Length && this.input[this.position + offset] == expected;

        private bool TryConsume(char expected)
        {
            if (!this.IsAt(expected)) { return false; }

            this.position++;
            return true;
        }

        private void SkipWhitespaceAndComments()
        {
            while (this.position < this.input.Length)
            {
                if (char.IsWhiteSpace(this.input[this.position]))
                {
                    if (this.input[this.position++] == '\n') { this.lineNumber++; }
                }
                else if (this.IsAt('/') && this.IsAt('/', offset: 1))
                {
                    this.ConsumeComment();
                }
                else if (this.IsAt('/') && this.IsAt('*', offset: 1))
                {
                    this.position += 2;
                    this.ConsumeBlockComment();
                }
                else
                {
                    return;
                }
            }
        }

        private Token ConsumeWord()
        {
            var word = this.ConsumeIdentifier();
            return word switch
            {
                "if" => this.CreateToken(TokenId.If, null),
                "else" => this.CreateToken(TokenId.Else, null),
                "for" => this.CreateToken(TokenId.For, null),
                "var" => this.CreateToken(TokenId.Var, null),
                "return" => this.CreateToken(TokenId.Return, null),
                "true" => this.CreateToken(TokenId.True, null),
                "false" => this.CreateToken(TokenId.False, null),
                _ => this.CreateToken(
                    this.functions.Contains(word) ? TokenId.Function : TokenId.Identifier, word),
            };
        }

        private string ConsumeNumber()
        {
            var start = this.position;

            while (this.position < this.input.Length && (char.IsDigit(this.input[this.position]) || this.input[this.position] == '.'))
            {
                this.position++;
            }

            return this.input.Substring(start, this.position - start);
        }

        private string ConsumeIdentifier()
        {
            var start = this.position;
            while (this.position < this.input.Length && (char.IsLetterOrDigit(this.input[this.position]) || this.input[this.position] == '_'))
            {
                this.position++;
            }
            return this.input.Substring(start, this.position - start);
        }

        private string ConsumeString(char quote)
        {
            var start = this.position;
            while (this.position < this.input.Length && this.input[this.position] != quote)
            {
                this.position++;
            }

            return (this.position < this.input.Length && this.input[this.position] == quote)
                ? this.input[start..this.position++]
                : throw new ScriptException(this.AtLine($"{quote} expected."));
        }

        private void ConsumeComment()
        {
            while (this.position < this.input.Length)
            {
                if (this.input[this.position++] == '\n')
                {
                    this.lineNumber++;
                    return;
                }
            }
        }

        private void ConsumeBlockComment()
        {
            while (this.position < this.input.Length)
            {
                var character = this.input[this.position++];
                if (character == '\n') { this.lineNumber++; }
                if (character == '*' && this.TryConsume('/')) { return; }
            }

            throw new ScriptException(Constants.ExceptionMessages.UnterminatedBlockComment);
        }
    }
}
