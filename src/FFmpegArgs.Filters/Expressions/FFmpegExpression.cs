namespace FFmpegArgs.Filters.Expressions
{
    /// <summary>
    /// https://ffmpeg.org/ffmpeg-utils.html#Expression-Evaluation <br></br>
    /// https://en.wikipedia.org/wiki/Shunting-yard_algorithm <br></br>
    /// https://stackoverflow.com/questions/tagged/shunting-yard <br></br>
    /// 
    /// </summary>
    public class FFmpegExpression
    {
        static FFmpegExpression()
        {
            _binaryOperators = new List<string>()
            {
                "+", "-", "*", "/", "^"
            };
            _unaryOperators = new List<string>()
            {
                "+", "-"
            };
            _prefixes = new List<string>()
            {
            };
            _functionName = new List<string>()
            {
                "abs",
                "acos",
                "asin",
                "atan",
                "atan2",
                "between",
                "bitand",
                "bitor",
                "ceil",
                "clip",
                "cos",
                "cosh",
                "eq",
                "exp",
                "floor",
                "gauss",
                "gcd",
                "gt",
                "gte",
                "hypot",
                "if",
                "ifnot",
                "isinf",
                "isnan",
                "ld",
                "lerp",
                "log",
                "lt",
                "lte",
                "max",
                "min",
                "mod",
                "not",
                "pow",
                "print",
                "random",
                "randomi",
                "root",
                "round",
                "sgn",
                "sin",
                "sinh",
                "sqrt",
                "squish",
                "st",
                "tan",
                "tanh",
                "taylor",
                "time",
                "trunc",
                "while",
            };
            _functionSY = new List<string>()
            {
                "abs_1",
                "acos_1",
                "asin_1",
                "atan_1",
                "atan2_2",
                "between_3",
                "bitand_2",
                "bitor_2",
                "ceil_1",
                "clip_3",
                "cos_1",
                "cosh_1",
                "eq_2",
                "exp_1",
                "floor_1",
                "gauss_1",
                "gcd_2",
                "gt_2",
                "gte_2",
                "hypot_2",
                "if_2",
                "if_3",
                "ifnot_2",
                "ifnot_3",
                "isinf_1",
                "isnan_1",
                "ld_1",
                "lerp_3",
                "log_1",
                "lt_2",
                "lte_2",
                "max_2",
                "min_2",
                "mod_2",
                "not_1",
                "pow_2",
                "print_1",
                "print_2",
                "random_1",
                "randomi_3",
                "root_2",
                "round_1",
                "sgn_1",
                "sin_1",
                "sinh_1",
                "sqrt_1",
                "squish_1",
                "st_2",
                "tan_1",
                "tanh_1",
                "taylor_2",
                "taylor_3",
                "time_1",
                "trunc_1",
                "while_2",
            };
            _consts = new List<string>()
            {
                "PI",
                "E",
                "PHI",
                "QP2LAMBDA"
            };

            DefaultInstance = new FFmpegExpression();
        }
        /// <summary>
        /// 
        /// </summary>
        public static FFmpegExpression DefaultInstance { get; }
        static readonly IEnumerable<string> _binaryOperators;
        static readonly IEnumerable<string> _unaryOperators;
        static readonly IEnumerable<string> _prefixes;
        static readonly IEnumerable<string> _functionName;
        static readonly IEnumerable<string> _functionSY;
        static readonly IEnumerable<string> _consts;


        readonly IEnumerable<string> _adv_variables;
        readonly IEnumerable<string> _adv_functionName;
        readonly IEnumerable<string> _adv_functionSY;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variables"></param>
        /// <param name="advFunctions"></param>
        public FFmpegExpression(IEnumerable<string>? variables = null, IEnumerable<ShuntingYardFunction>? advFunctions = null)
        {
            this._adv_variables = variables ?? Enumerable.Empty<string>();
            this._adv_functionName = advFunctions?.Select(x => x.Name).Concat(_functionName) ?? _functionName ?? throw new InvalidOperationException(nameof(_functionName));
            this._adv_functionSY = advFunctions?.Select(x => x.SY).Concat(_functionSY) ?? _functionSY ?? throw new InvalidOperationException(nameof(_functionSY));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <returns></returns>
        public IEnumerable<string> Checks(params ExpressionValue[] expressions)
        {
            if (expressions is null) throw new ArgumentNullException(nameof(expressions));
            return Checks(expressions.AsEnumerable());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <returns></returns>
        public IEnumerable<string> Checks(IEnumerable<ExpressionValue> expressions)
        {
            if (expressions is null) throw new ArgumentNullException(nameof(expressions));
            bool isEmpty = true;
            foreach (var item in expressions)
            {
                isEmpty = false;
                yield return Check(item);
            }
            if (isEmpty) throw new InvalidInputExpressionException($"input is empty");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <exception cref="InvalidTokenExpressionException"></exception>
        /// <exception cref="InvalidInputExpressionException"></exception>
        /// <returns></returns>
        public string Check(ExpressionValue expression)
        {
            return Check(expression?.ToString());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="shuntingYard"></param>
        /// <exception cref="InvalidTokenExpressionException"></exception>
        /// <exception cref="InvalidInputExpressionException"></exception>
        /// <returns></returns>
        public string Check(ExpressionValue expression, out string shuntingYard)
        {
            return Check(expression?.ToString(), out shuntingYard);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <exception cref="InvalidTokenExpressionException"></exception>
        /// <exception cref="InvalidInputExpressionException"></exception>
        /// <returns></returns>
        public string Check(string expression)
        {
            return Check(expression, out string tmp);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="shuntingYard"></param>
        /// <exception cref="InvalidTokenExpressionException"></exception>
        /// <exception cref="InvalidInputExpressionException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public string Check(string expression, out string shuntingYard)
        {
            if (string.IsNullOrWhiteSpace(expression)) throw new ArgumentNullException(nameof(expression));

            //https://en.wikipedia.org/wiki/Shunting-yard_algorithm
            //check....
            List<string> tokens = Tokenize(expression);
            Stack<string> stacks = new Stack<string>();
            Queue<string> outputs = new Queue<string>();
            HashSet<string> numbers = new HashSet<string>(StringComparer.Ordinal);
            List<string> unknown_tokens = new List<string>();
            for (int i = 0; i < tokens.Count; i++)
            {
                string token = tokens[i];
                bool isBeforeBracket = i + 1 < tokens.Count && string.Equals("(", tokens[i + 1], StringComparison.Ordinal);
                if (isBeforeBracket && _adv_functionName.Contains(token, StringComparer.Ordinal))
                {
                    stacks.Push(token);// if is function -> push to stack
                }
                else if (string.Equals("(", token, StringComparison.Ordinal))
                {
                    stacks.Push(token);      //if is ( -> push to stack
                }
                else if (_binaryOperators.Contains(token, StringComparer.Ordinal))
                {
                    //Pop stack to output
                    //Push token to stack
                    if (stacks.Count > 0 && !IsBracketOrComma(stacks.Peek())) outputs.Enqueue(stacks.Pop());
                    stacks.Push(token);
                }
                else if (_adv_variables.Contains(token, StringComparer.Ordinal) || _consts.Contains(token, StringComparer.Ordinal))
                {
                    outputs.Enqueue(token);//-> push to queue
                }
                else if (_numberRegex.IsMatch(token))
                {
                    numbers.Add(token);
                    outputs.Enqueue(token);//-> push to queue
                }
                else if (string.Equals(";", token, StringComparison.Ordinal))//end of one expression, the next one follows
                {
                    while (stacks.Count > 0 && !IsBracketOrComma(stacks.Peek())) outputs.Enqueue(stacks.Pop());
                }
                else if (string.Equals(",", token, StringComparison.Ordinal))//comma, that mean is inside function
                {
                    while (stacks.Count > 0 && !IsBracketOrComma(stacks.Peek()))//not , and (
                    {
                        outputs.Enqueue(stacks.Pop());
                    }
                    if (stacks.Count == 0) throw Misplaced("Invalid comma (,) not inside function");//that mean not inside function, wrong input
                    stacks.Push(token);
                }
                else if (string.Equals(")", token, StringComparison.Ordinal))//pop stack to output & pop stack
                {
                    //pop stack to output
                    //Repeated until "(" is at the top of the stack
                    int comma_count = 0;
                    while (true)
                    {
                        if (stacks.Count == 0)
                            throw Misplaced("Surplus )");
                        string pop = stacks.Pop();
                        if (string.Equals(pop, "(", StringComparison.Ordinal))
                        {
                            if (stacks.Count > 0 && _adv_functionName.Contains(stacks.Peek(), StringComparer.Ordinal))
                            {
                                outputs.Enqueue(FormattableString.Invariant($"{stacks.Pop()}_{comma_count + 1}"));
                            }
                            else if (comma_count > 0) throw Misplaced("Invalid comma (,) not inside function");
                            break;
                        }
                        else if (string.Equals(pop, ",", StringComparison.Ordinal))
                        {
                            comma_count++;
                        }
                        else outputs.Enqueue(pop);
                    }
                }
                else unknown_tokens.Add(token);//unknown name or character
            }
            while (stacks.Count > 0) outputs.Enqueue(stacks.Pop());//end Pop entire stack to output
            //check invalid
            if (unknown_tokens.Count > 0) throw Unknown(unknown_tokens);
            List<string> invalid_tokens = outputs
              .Except(_adv_functionSY)
              .Except(_consts)
              .Except(_binaryOperators)
              .Except(_adv_variables)
              .Except(numbers)
              .ToList();
            if (invalid_tokens.Count > 0) throw Unknown(invalid_tokens);
            shuntingYard = string.Join(" ", outputs);
            return expression;

            ExpressionException Unknown(IEnumerable<string> names)
                => new InvalidTokenExpressionException($"Unknown or misplaced {string.Join(" ", names)} in '{expression}'");
            // An unknown function name is the likely reason of a misplaced comma, so it is reported first.
            ExpressionException Misplaced(string message)
                => unknown_tokens.Count > 0 ? Unknown(unknown_tokens) : new InvalidInputExpressionException($"{message} in '{expression}'");
        }

        // A number as av_strtod reads it: decimal or hex, then an SI prefix (k, M, Ki...), "B" or "dB".
        const string NumberPattern = @"(?:0[xX][0-9A-Fa-f]+|(?:[0-9]+\.?[0-9]*|\.[0-9]+)(?:[eE][+-]?[0-9]+)?)(?:dB|[yzafpnumcdhkKMGTPEZY]i?B?|B)?";
        static readonly Regex _numberRegex = new Regex($"^(?:{NumberPattern}|[nN][aA][nN]|[iI][nN][fF](?:[iI][nN][iI][tT][yY])?)$", RegexOptions.CultureInvariant);
        static readonly Regex _tokenRegex = new Regex($@"{NumberPattern}(?![A-Za-z0-9_.])|[A-Za-z0-9_.]+|\S", RegexOptions.CultureInvariant);

        static List<string> Tokenize(string expression)
            => _tokenRegex.Matches(expression).Cast<Match>().Select(x => x.Value).ToList();

        static bool IsBracketOrComma(string token)
            => string.Equals("(", token, StringComparison.Ordinal) || string.Equals(",", token, StringComparison.Ordinal);

#if DEBUG
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NullReferenceException"></exception>
        public override string ToString()
        {
            throw new InvalidOperationException();
        }
#endif
    }
}
