using System.Globalization;
using Rillium.Script.Exceptions;
using Rillium.Script.Expressions;
using Rillium.Script.Statements;

namespace Rillium.Script
{
    internal class Parser
    {
        private readonly Lexer lexer;

        private Token currentToken;

        public Parser(Lexer lexer)
        {
            this.lexer = lexer;
            this.currentToken = lexer.NextToken();
        }

        public List<Statement> BuildStatements()
        {
            var statements = new List<Statement>();

            this.EatSemiColons();
            while (this.currentToken.Id != TokenId.Eof)
            {
                statements.Add(this.ParseStatement());
                this.EatSemiColons();
            }

            return statements;
        }

        private SyntaxException UnexpectedToken(string expected) =>
            new($"Line {this.currentToken.Line + 1}. Invalid token '{this.currentToken.Id}' " +
                $"found when expecting {expected}.");

        private void EatSemiColons()
        {
            while (this.currentToken.Id == TokenId.Semicolon)
            {
                this.Eat(TokenId.Semicolon);
            }
        }

        private Expression ParseExpression()
        {
            var condition = this.ParseBinaryExpression(minimumPrecedence: 1);
            if (this.currentToken.Id != TokenId.Question) { return condition; }

            var questionToken = this.Eat(TokenId.Question);
            var whenTrue = this.ParseExpression();
            this.Eat(TokenId.Colon);
            var whenFalse = this.ParseExpression();

            return new TernaryExpression(questionToken, condition, whenTrue, whenFalse);
        }

        /// <summary>
        ///     Parses left associative binary operators having at least the given precedence.
        /// </summary>
        private Expression ParseBinaryExpression(int minimumPrecedence)
        {
            var left = this.ParseUnaryExpression();

            while (GetPrecedence(this.currentToken.Id) >= minimumPrecedence)
            {
                var operatorToken = this.Eat(this.currentToken.Id);
                var right = this.ParseBinaryExpression(GetPrecedence(operatorToken.Id) + 1);
                left = new BinaryExpression(left, operatorToken, right);
            }

            return left;
        }

        /// <summary>
        ///     Gets the binary operator precedence, or zero if the token is not a binary operator.
        /// </summary>
        private static int GetPrecedence(TokenId tokenId) => tokenId switch
        {
            TokenId.EqualEqual or TokenId.BangEqual => 1,
            TokenId.Less or TokenId.LessEqual or TokenId.Greater or TokenId.GreaterEqual => 2,
            TokenId.Plus or TokenId.Minus => 3,
            TokenId.Star or TokenId.Slash or TokenId.Percent => 4,
            _ => 0,
        };

        private Expression ParseUnaryExpression()
        {
            if (this.currentToken.Id != TokenId.Minus) { return this.ParsePrimaryExpression(); }

            var minusToken = this.Eat(TokenId.Minus);
            return Negate(minusToken, this.ParseUnaryExpression());
        }

        private static Expression Negate(Token minusToken, Expression operand) => operand switch
        {
            NumberExpression number => new NumberExpression(number.Token, -number.Value),
            LiteralExpression => throw new SyntaxException(
                $"Line {minusToken.Line + 1}. Operator '-' cannot be applied to '{operand.Token.Id}'."),
            _ => new BinaryExpression(
                new NumberExpression(minusToken, -1),
                new Token(TokenId.Star, "*", minusToken.Line),
                operand),
        };

        private DeclarationStatement ParseDeclarationStatement()
        {
            this.Eat(TokenId.Var);
            var identifier = this.Eat(TokenId.Identifier);

            if (this.IsEndOfStatement())
            {
                return new DeclarationStatement(
                    identifier, identifier.BuildLiteralExpression(LiteralTypeId.UnAssigned, null));
            }

            this.Eat(TokenId.Equal);
            return new DeclarationStatement(identifier, this.ParseExpression());
        }

        private ReturnStatement ParseReturnStatement()
        {
            this.Eat(TokenId.Return);
            return new ReturnStatement(this.ParseExpression());
        }

        // Parse an if statement
        private IfStatement ParseIfStatement()
        {
            this.Eat(TokenId.If);
            this.Eat(TokenId.LeftParen);
            var condition = this.ParseExpression();
            this.Eat(TokenId.RightParen);

            var thenStatement = this.ParseBlockStatement();
            Statement? elseStatement = null;
            if (this.currentToken.Id == TokenId.Else)
            {
                this.Eat(TokenId.Else);
                elseStatement = this.ParseBlockStatement();
            }
            return new IfStatement(condition, thenStatement, elseStatement);
        }

        // Parse a for loop statement
        private ForLoopStatement ParseForLoopStatement()
        {
            this.Eat(TokenId.For);
            this.Eat(TokenId.LeftParen);
            Statement init = this.currentToken.Id == TokenId.Var
                ? this.ParseDeclarationStatement()
                : this.ParseExpressionStatement();
            this.Eat(TokenId.Semicolon);
            var condition = this.ParseExpression();
            this.Eat(TokenId.Semicolon);
            var increment = this.ParseExpressionStatement();
            this.Eat(TokenId.RightParen);
            var body = this.ParseBlockStatement();

            return new ForLoopStatement(init, condition, increment, body);
        }

        private Expression ParsePrimaryExpression()
        {
            var token = this.currentToken;
            switch (token.Id)
            {
                case TokenId.PlusPlus:
                case TokenId.MinusMinus:
                case TokenId.Identifier:
                    return this.ParseIdentifierExpression();
                case TokenId.String:
                case TokenId.True:
                case TokenId.False:
                    return this.Eat(token.Id).BuildLiteralExpression();
                case TokenId.Number:
                    return this.ParseNumberExpression();
                case TokenId.LeftParen:
                    return this.ParseGroupingExpression();
                case TokenId.LeftSquareBracket:
                    return this.ParseArrayExpression();
                case TokenId.Function:
                    return this.ParseFunctionExpression();
                default:
                    throw this.UnexpectedToken("an expression");
            }
        }

        private NumberExpression ParseNumberExpression()
        {
            var token = this.Eat(TokenId.Number);

            return double.TryParse(token.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                ? new NumberExpression(token, value)
                : throw new SyntaxException($"Line {token.Line + 1}. Syntax error. Invalid number.");
        }

        private Expression ParseGroupingExpression()
        {
            this.Eat(TokenId.LeftParen);
            var expr = this.ParseExpression();
            this.Eat(TokenId.RightParen);
            return expr;
        }

        private Expression ParseArrayExpression()
        {
            var arrayToken = this.Eat(TokenId.LeftSquareBracket);
            var expressionList = new List<Expression>();
            while (true)
            {
                expressionList.Add(this.ParseArrayElement());
                if (this.currentToken.Id != TokenId.Comma) { break; }
                this.Eat(TokenId.Comma);
            }

            this.Eat(TokenId.RightSquareBracket);
            return new ArrayExpression(arrayToken, expressionList);
        }

        // Elements are stored unevaluated, so only literals and groups are allowed.
        private Expression ParseArrayElement()
        {
            var minusToken = this.currentToken;
            var isNegative = minusToken.Id == TokenId.Minus;
            if (isNegative) { this.Eat(TokenId.Minus); }

            if (this.currentToken.Id is not (TokenId.String or TokenId.True or TokenId.False
                or TokenId.Number or TokenId.LeftParen))
            {
                throw this.UnexpectedToken("a literal array element");
            }

            var element = this.ParsePrimaryExpression();
            return isNegative ? Negate(minusToken, element) : element;
        }

        private BlockStatement ParseBlockStatement()
        {
            var statements = new List<Statement>();

            this.Eat(TokenId.LeftBrace);
            this.EatSemiColons();
            while (this.currentToken.Id is not (TokenId.RightBrace or TokenId.Eof))
            {
                statements.Add(this.ParseStatement());
                this.EatSemiColons();
            }

            this.Eat(TokenId.RightBrace);

            return new BlockStatement(statements);
        }

        private Statement ParseStatement()
        {
            switch (this.currentToken.Id)
            {
                case TokenId.If:
                    return this.ParseIfStatement();
                case TokenId.For:
                    return this.ParseForLoopStatement();
                case TokenId.LeftBrace:
                    return this.ParseBlockStatement();
            }

            Statement statement = this.currentToken.Id switch
            {
                TokenId.Var => this.ParseDeclarationStatement(),
                TokenId.Return => this.ParseReturnStatement(),
                _ => this.ParseExpressionStatement(),
            };

            return this.IsEndOfStatement()
                ? statement
                : throw this.UnexpectedToken("';'");
        }

        // The semicolon is optional after the last statement of a script or block.
        private bool IsEndOfStatement() =>
            this.currentToken.Id is TokenId.Semicolon or TokenId.RightBrace or TokenId.Eof;

        private ExpressionStatement ParseExpressionStatement()
        {
            var expression = this.ParseExpression();

            // Assignment is only valid as a statement whose target is a plain variable name.
            if (expression is IdentifierExpression { NextTokenId: TokenId.Equal, Token.PreToken: null })
            {
                this.Eat(TokenId.Equal);
                expression = new AssignmentExpression(
                    expression.Token,
                    new VariableExpression(expression.Token),
                    this.ParseExpression());
            }

            return new ExpressionStatement(expression);
        }

        private Expression ParseFunctionExpression()
        {
            var functionToken = this.Eat(TokenId.Function);
            this.Eat(TokenId.LeftParen);

            var arguments = new List<Expression>();
            while (this.currentToken.Id != TokenId.RightParen)
            {
                if (arguments.Count > 0) { this.Eat(TokenId.Comma); }
                arguments.Add(this.ParseExpression());
            }

            this.Eat(TokenId.RightParen);

            return new FunctionExpression(functionToken, functionToken.Value!, arguments);
        }

        private Expression ParseIdentifierExpression()
        {
            TokenId? preToken = null;
            if (this.currentToken.Id is TokenId.PlusPlus or TokenId.MinusMinus)
            {
                preToken = this.Eat(this.currentToken.Id).Id;
            }

            var token = this.Eat(TokenId.Identifier);
            token.PreToken = preToken;

            if (this.IsEndOfStatement()) { return new VariableExpression(token); }

            switch (this.currentToken.Id)
            {
                case TokenId.LeftSquareBracket:
                    this.Eat(TokenId.LeftSquareBracket);
                    var index = this.ParseExpression();
                    this.Eat(TokenId.RightSquareBracket);
                    return new IndexExpression(token, new VariableExpression(token), index);

                case TokenId.Dot:
                    return this.ParseArraySummaryExpression(token);

                case TokenId.LeftParen:
                    // The lexer only produces an identifier here when no such function is registered.
                    token.ThrowScriptException<BadNameException>(
                        string.Format(Constants.ExceptionMessages.NameDoesNotExist, token.Value));
                    break;
            }

            var nextTokenId = this.currentToken.Id;
            if (nextTokenId is TokenId.PlusPlus or TokenId.MinusMinus) { this.Eat(nextTokenId); }

            return new IdentifierExpression(token, nextTokenId);
        }

        private ArraySummaryExpression ParseArraySummaryExpression(Token arrayToken)
        {
            this.Eat(TokenId.Dot);

            // Members such as Max share their name with a function.
            var memberToken = this.Eat(
                this.currentToken.Id == TokenId.Function ? TokenId.Function : TokenId.Identifier);

            if (!Enum.TryParse(memberToken.Value, out ArraySummaryId arraySummaryId))
            {
                throw new SyntaxException(
                    $"Line {memberToken.Line + 1}. Unknown array member '{memberToken.Value}'.");
            }

            if (arraySummaryId != ArraySummaryId.Length)
            {
                this.Eat(TokenId.LeftParen);
                this.Eat(TokenId.RightParen);
            }

            return new ArraySummaryExpression(arrayToken, new VariableExpression(arrayToken), arraySummaryId);
        }

        /// <summary>
        ///     Consumes the current token, which must be of the expected type, and returns it.
        /// </summary>
        private Token Eat(TokenId expectedType)
        {
            var token = this.currentToken;
            if (token.Id != expectedType) { throw this.UnexpectedToken($"'{expectedType}'"); }

            this.currentToken = this.lexer.NextToken();
            return token;
        }
    }
}
