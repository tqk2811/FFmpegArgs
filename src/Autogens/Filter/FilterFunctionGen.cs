using FFmpegArgs;
using FFmpegArgs.Cores;
using FFmpegArgs.Cores.Attributes;
using FFmpegArgs.Cores.Enums;
using FFmpegArgs.Cores.Utils;
using FFmpegArgs.Filters;
using FFmpegArgs.Filters.Expressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Autogens.Filter
{
    internal static class FilterFunctionGen
    {
        /// <summary>
        /// ffmpeg cannot read a number for an option with that many constants ("const_values array too small"), only their names.
        /// Seen with the transition of xfade.
        /// </summary>
        const int TooManyConsts = 50;

        //public <returnTypeName> <functionName>(<paramType> <paramName>) => this.SetOptionRange("<filterData.Name>",<paramName>, filterData.Min, filterData.Max);
        static MethodDeclarationSyntax GenMethodSetOptionRange(this MethodDeclarationSyntax method, string paramName, string paramType, FilterData filterData)
        {
            return method.WithParameterList(ParameterList(SingletonSeparatedList(Parameter(Identifier(paramName)).WithType(IdentifierName(paramType)))))
                .WithExpressionBody(
                    ArrowExpressionClause(
                        InvocationExpression(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(nameof(BaseOptionExtension.SetOptionRange))))
                        .WithArgumentList(ArgumentList(SeparatedList(new[]
                            {
                                        Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(filterData.Name))),
                                        Argument(IdentifierName(paramName)),
                                        Argument(ParseExpression(ToBound(filterData.GetRange().Min, paramType))),
                                        Argument(ParseExpression(ToBound(filterData.GetRange().Max, paramType)))
                            }))
                        )
                    )
                )
               .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        /// <summary>
        /// The bound as a literal of <paramref name="type"/>: ffmpeg prints 1000000 as 1e+06, and a double literal
        /// would pick the double overload, which rejects 0.1f for a maximum of 0.1.
        /// </summary>
        static string ToBound(string bound, string type)
        {
            bool isNumber = decimal.TryParse(bound, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal number);
            if (!isNumber) return bound;// constant of BaseOption
            return type switch
            {
                "int" or "uint" or "long" => decimal.Truncate(number).ToString(CultureInfo.InvariantCulture),
                "float" when number != decimal.Truncate(number) || bound.Contains('e', StringComparison.Ordinal) => $"{bound}f",
                _ => bound,
            };
        }

        //public <returnTypeName> <functionName>(<paramType> <paramName>) => <expression>;
        static MethodDeclarationSyntax GenMethodExpression(this MethodDeclarationSyntax method, string paramName, string paramType, string expression, bool isParams = false)
        {
            ParameterSyntax parameter = Parameter(Identifier(paramName)).WithType(ParseTypeName(paramType));
            if (isParams) parameter = parameter.WithModifiers(TokenList(Token(SyntaxKind.ParamsKeyword)));
            return method.WithParameterList(ParameterList(SingletonSeparatedList(parameter)))
                .WithExpressionBody(ArrowExpressionClause(ParseExpression(expression)))
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        //public <returnTypeName> <functionName>(bool <paramName>) => this.SetOption("<filterData.Name>", <paramName>.ToFFmpegFlag());
        static MethodDeclarationSyntax GenMethodSetOption_Boolean(this MethodDeclarationSyntax method, string paramName, FilterData filterData)
        {
            return method.WithParameterList(ParameterList(SingletonSeparatedList(Parameter(Identifier(paramName)).WithType(PredefinedType(Token(SyntaxKind.BoolKeyword))))))
                .WithExpressionBody(
                    ArrowExpressionClause(
                        InvocationExpression(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(nameof(BaseOptionExtension.SetOption))))
                        .WithArgumentList(ArgumentList(SeparatedList(new[]
                            {
                                Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(filterData.Name))),
                                Argument(InvocationExpression(MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        IdentifierName(paramName),
                                        IdentifierName(nameof(UtilsExtension.ToFFmpegFlag))
                                )))
                            }))
                        )
                    )
                )
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        //public <returnTypeName> <functionName>(Size <paramName>) => this.SetOption("<filterData.Name>", $"{<paramName>}.Widthx{<paramName>}.Height");
        static MethodDeclarationSyntax GenMethodSetOption_Size(this MethodDeclarationSyntax method, string paramName, FilterData filterData)
        {
            return method.WithParameterList(ParameterList(SingletonSeparatedList(Parameter(Identifier(paramName)).WithType(IdentifierName(nameof(System.Drawing.Size))))))
                .WithExpressionBody(
                    ArrowExpressionClause(
                        InvocationExpression(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(nameof(BaseOptionExtension.SetOption))))
                        .WithArgumentList(ArgumentList(SeparatedList(new[]
                        {
                            Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(filterData.Name))),
                            Argument(InterpolatedStringExpression(Token(SyntaxKind.InterpolatedStringStartToken))
                                .WithContents(List(new InterpolatedStringContentSyntax[]
                                {
                                    // {<functionName>.Width}
                                    Interpolation(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, IdentifierName(paramName), IdentifierName(nameof(System.Drawing.Size.Width)))),
                                    // x
                                    InterpolatedStringText().WithTextToken(Token(TriviaList(),SyntaxKind.InterpolatedStringTextToken, "x", "x", TriviaList())),
                                    // {<functionName>.Height}
                                    Interpolation(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression,IdentifierName(paramName),IdentifierName(nameof(System.Drawing.Size.Height))))
                                }))
                            )
                        })))
                    )
                )
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        //public <returnTypeName> <functionName>(TimeSpan <paramName>) => this.SetOptionRange("<filterData.Name>", <paramName>, <min>, <max>);
        static MethodDeclarationSyntax GenMethodSetOption_Timespan(this MethodDeclarationSyntax method, string paramName, FilterData filterData, (double Min, double Max)? range)
        {
            string key = Literal(filterData.Name).ToString();
            return method.GenMethodExpression(paramName, nameof(TimeSpan), range is null
                ? $"this.SetOption({key}, {paramName})"
                : $"this.SetOptionRange({key}, {paramName}, {ToTimeSpan(range.Value.Min)}, {ToTimeSpan(range.Value.Max)})");
        }

        static string ToTimeSpan(double seconds)
        {
            if (seconds == 0) return "TimeSpan.Zero";
            if (seconds >= TimeSpan.MaxValue.TotalSeconds) return "TimeSpan.MaxValue";
            if (seconds <= TimeSpan.MinValue.TotalSeconds) return "TimeSpan.MinValue";
            long ticks = (long)Math.Round(seconds * TimeSpan.TicksPerSecond);
            return ticks % TimeSpan.TicksPerSecond == 0
                ? FormattableString.Invariant($"TimeSpan.FromSeconds({ticks / TimeSpan.TicksPerSecond})")
                : FormattableString.Invariant($"TimeSpan.FromTicks({ticks})");
        }

        //public <returnTypeName> <functionName>(params <type>[] <paramName>) => this.SetOption("<filterData.Name>", <paramName>.ToArrayValue(x => <text of x>));
        static MethodDeclarationSyntax GenMethodSetOption_Array(this MethodDeclarationSyntax method, string paramName, FilterData filterData)
        {
            // libavutil separates the items with ',' unless the option says otherwise, and "-h" only tells it in the description
            if (!filterData.Description.Contains("'|'-separated", StringComparison.Ordinal))
                throw new NotSupportedException($"Unknown separator: {filterData.Line}");
            (string type, string getValue) = filterData.Type switch
            {
                "int" => ("int", "x.ToString(System.Globalization.CultureInfo.InvariantCulture)"),
                "sample_fmt" => (nameof(AVSampleFormat), "x.GetEnumAttribute<NameAttribute>().Name"),
                "channel_layout" => (nameof(ChannelLayout), "x.GetEnumAttribute<NameAttribute>().Name"),
                _ => throw new NotSupportedException($"Unknown type of array: {filterData.Line}"),
            };
            return method.GenMethodExpression(paramName, $"{type}[]",
                $"this.SetOption({Literal(filterData.Name)}, {paramName}.ToArrayValue(x => {getValue}))", isParams: true);
        }

        //public <returnTypeName> <functionName>(Color <paramName>) => this.SetOption("<filterData.Name>", <paramName>.ToHexStringRGBA());
        static MethodDeclarationSyntax GenMethodSetOption_Color(this MethodDeclarationSyntax method, string paramName, FilterData filterData)
        {
            return method.WithParameterList(ParameterList(SingletonSeparatedList(Parameter(Identifier(paramName)).WithType(IdentifierName(nameof(System.Drawing.Color))))))
                .WithExpressionBody(
                    ArrowExpressionClause(
                        InvocationExpression(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(nameof(BaseOptionExtension.SetOption))))
                        .WithArgumentList(ArgumentList(SeparatedList(new[]
                            {
                                Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(filterData.Name))),
                                Argument(InvocationExpression(MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        IdentifierName(paramName),
                                        IdentifierName(nameof(UtilsExtension.ToHexStringRGBA))
                                )))
                            }))
                        )
                    )
                )
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        //public <returnTypeName> <functionName>(T <paramName>) => this.SetOption("<filterData.Name>", <paramName>.ToString());
        static MethodDeclarationSyntax GenMethodSetOption_ToString<T>(this MethodDeclarationSyntax method, string paramName, FilterData filterData)
        {
            return method.WithParameterList(ParameterList(SingletonSeparatedList(Parameter(Identifier(paramName)).WithType(IdentifierName(typeof(T).Name)))))
                .WithExpressionBody(
                    ArrowExpressionClause(
                        InvocationExpression(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(nameof(BaseOptionExtension.SetOption))))
                        .WithArgumentList(ArgumentList(SeparatedList(new[]
                            {
                                Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(filterData.Name))),
                                Argument(InvocationExpression(MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        IdentifierName(paramName),
                                        IdentifierName(nameof(Object.ToString))
                                )))
                            }))
                        )
                    )
                )
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        //public <returnTypeName> <functionName>(Rational <paramName>) => this.SetOption("<filterData.Name>", <paramName>.Check(min,max));
        static MethodDeclarationSyntax GenMethodSetOption_RationalCheck(this MethodDeclarationSyntax method, string paramName, FilterData filterData)
        {
            return method.WithParameterList(ParameterList(SingletonSeparatedList(Parameter(Identifier(paramName)).WithType(IdentifierName(nameof(Rational))))))
                .WithExpressionBody(
                    ArrowExpressionClause(
                        InvocationExpression(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(nameof(BaseOptionExtension.SetOption))))
                        .WithArgumentList(ArgumentList(SeparatedList(new[]
                            {
                                Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(filterData.Name))),
                                Argument(
                                    InvocationExpression(MemberAccessExpression(
                                            SyntaxKind.SimpleMemberAccessExpression,
                                            IdentifierName(paramName),
                                            IdentifierName(nameof(Rational.Check))
                                        )
                                    )
                                    .WithArgumentList(ArgumentList(SeparatedList(new[]
                                    {
                                        Argument(ParseExpression(filterData.GetRange().Min)),
                                        Argument(ParseExpression(filterData.GetRange().Max))
                                    })))
                                )
                            }))
                        )
                    )
                )
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        //public <returnTypeName> <functionName>(T <paramName>) => this.SetOption("<filterData.Name>", <paramName>.GetEnumAttribute<NameAttribute>().Name);
        static MethodDeclarationSyntax GenMethodSetOption_EnumNameAttribute<T>(this MethodDeclarationSyntax method, string paramName, FilterData filterData) where T : Enum
            => GenMethodSetOption_EnumNameAttribute(method, typeof(T).Name, paramName, filterData);
        static MethodDeclarationSyntax GenMethodSetOption_EnumNameAttribute(this MethodDeclarationSyntax method, string typeName, string paramName, FilterData filterData)
        {
            return method.WithParameterList(ParameterList(SingletonSeparatedList(Parameter(Identifier(paramName)).WithType(IdentifierName(typeName)))))
                .WithExpressionBody(
                    ArrowExpressionClause(
                        InvocationExpression(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(nameof(BaseOptionExtension.SetOption))))
                        .WithArgumentList(ArgumentList(SeparatedList(new[]
                            {
                                Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(filterData.Name))),
                                // <paramName>.GetEnumAttribute<NameAttribute>().Name
                                Argument(
                                    MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        InvocationExpression(
                                            MemberAccessExpression(
                                                SyntaxKind.SimpleMemberAccessExpression,
                                                IdentifierName(paramName),
                                                GenericName(Identifier(nameof(AttributeExtensions.GetEnumAttribute)))
                                                    .WithTypeArgumentList(
                                                        TypeArgumentList(SingletonSeparatedList<TypeSyntax>(IdentifierName(nameof(NameAttribute))))
                                                    )
                                            )
                                        ),
                                        IdentifierName(nameof(NameAttribute.Name))
                                    )
                                )
                            }))
                        )
                    )
                )
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        //public <returnTypeName> <functionName>(ExpressionValue <paramName>) => this.SetOption("<filterData.Name>", (string)<paramName>);
        static MethodDeclarationSyntax GenMethodSetOption_ExpressionValue(this MethodDeclarationSyntax method, string paramName, FilterData filterData)
        {
            return method.WithParameterList(ParameterList(SingletonSeparatedList(Parameter(Identifier(paramName)).WithType(IdentifierName(nameof(ExpressionValue))))))
                .WithExpressionBody(
                    ArrowExpressionClause(
                        InvocationExpression(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, ThisExpression(), IdentifierName(nameof(BaseOptionExtension.SetOption))))
                        .WithArgumentList(ArgumentList(SeparatedList(new[]
                            {
                                Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(filterData.Name))),
                                Argument(CastExpression(PredefinedType(Token(SyntaxKind.StringKeyword)),IdentifierName(paramName)))
                            }))
                        )
                    )
                )
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        }

        internal static (List<MethodDeclarationSyntax>, EnumDeclarationSyntax?) GenMethodDeclarationSyntax(
            FilterData filterData,
            string returnTypeName,
            Func<FilterData, (double Min, double Max)?> getDurationRange)
        {
            EnumDeclarationSyntax? enumDeclarationSyntax = null;

            string functionName = filterData.Name.FixNameRule();
            string paramName = functionName;
            MethodDeclarationSyntax method = MethodDeclaration(IdentifierName(returnTypeName), Identifier(functionName))
                .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword)))
                .WithLeadingTrivia(TriviaList(
                    Comment("/// <summary>"),
                    Comment($"/// {filterData.Description.FixSummaryRule()}"),
                    Comment("/// </summary>")
                ));
            if (filterData.IsArray) return ([method.GenMethodSetOption_Array(paramName, filterData)], null);

            List<MethodDeclarationSyntax> overloads = new List<MethodDeclarationSyntax>();
            switch (filterData.Type)
            {
                case "double":
                    method = method.GenMethodSetOptionRange(paramName, "double", filterData);
                    break;
                case "int":
                    {
                        // The constants name some of the values, any other value of the range is valid too.
                        (string? enumTypeName, enumDeclarationSyntax) = GenEnum(filterData, returnTypeName);
                        if (enumTypeName is not null && filterData.Consts.Count >= TooManyConsts)
                        {
                            method = method.GenMethodSetOption_EnumNameAttribute(enumTypeName, paramName, filterData);
                            break;
                        }
                        if (enumTypeName is not null)
                            overloads.Add(method.GenMethodSetOption_EnumNameAttribute(enumTypeName, paramName, filterData));
                        method = method.GenMethodSetOptionRange(paramName, "int", filterData);
                    }
                    break;
                case "unsigned":
                    method = method.GenMethodSetOptionRange(paramName, "uint", filterData);
                    break;
                case "uint64":
                    if (filterData.GetRange() is not ("0", "1.84467e+19"))
                        throw new NotSupportedException($"SetOptionRange has no ulong overload: {filterData.Line}");
                    method = method.GenMethodExpression(paramName, "ulong", $"this.SetOption({Literal(filterData.Name)}, {paramName})");
                    break;
                case "flags":
                    {
                        (string? enumTypeName, enumDeclarationSyntax) = GenEnum(filterData, returnTypeName);
                        method = enumTypeName is null
                            ? method.GenMethodSetOption_ToString<string>(paramName, filterData)
                            : method.GenMethodExpression(paramName, enumTypeName, $"this.SetOption({Literal(filterData.Name)}, {paramName}.ToFlagNames())");
                    }
                    break;
                case "int64":
                    method = method.GenMethodSetOptionRange(paramName, "long", filterData);
                    break;
                case "float":
                    method = method.GenMethodSetOptionRange(paramName, "float", filterData);
                    break;
                case "boolean":
                    method = method.GenMethodSetOption_Boolean(paramName, filterData);
                    break;
                case "image_size":
                    method = method.GenMethodSetOption_Size(paramName, filterData);
                    break;
                case "duration":
                    method = method.GenMethodSetOption_Timespan(paramName, filterData, getDurationRange(filterData));
                    break;
                case "color":
                    method = method.GenMethodSetOption_Color(paramName, filterData);
                    break;
                case "pix_fmt":
                    method = method.GenMethodExpression(paramName, nameof(PixFmt), $"this.SetOption({Literal(filterData.Name)}, {paramName}.{nameof(PixFmtExtensions.ToFFmpegName)}())");
                    break;
                case "video_rate":
                    method = method.GenMethodSetOption_ToString<Rational>(paramName, filterData);
                    break;
                case "rational":
                    method = method.GenMethodSetOption_RationalCheck(paramName, filterData);
                    break;
                case "channel_layout":
                    method = method.GenMethodSetOption_EnumNameAttribute<ChannelLayout>(paramName, filterData);
                    break;
                case "sample_fmt":
                    method = method.GenMethodSetOption_EnumNameAttribute<AVSampleFormat>(paramName, filterData);
                    break;
                case "string":
                    // Nhan dien tham so kieu expression de dung ExpressionValue thay vi string.
                    // ExpressionValue co implicit-convert tu string (ExpressionValue.cs) nen mo rong
                    // heuristic la NON-BREAKING: caller cu truyen string van bien dich + render giong het.
                    //  - Description chua "expr"  -> bao gom "expression"/"expr" (sieu tap cua check cu)
                    //  - Description chua "in radians" -> goc xoay la bieu thuc (vd rotate.angle)
                    //  - paramName chua "expr"    -> sieu tap cua EndsWith("expr") cu
                    if (filterData.Description.Contains("expr", StringComparison.OrdinalIgnoreCase) ||
                       filterData.Description.Contains("in radians", StringComparison.OrdinalIgnoreCase) ||
                       paramName.Contains("expr", StringComparison.OrdinalIgnoreCase)
                       )
                    {
                        method = method.GenMethodSetOption_ExpressionValue(paramName, filterData);
                    }
                    else
                    {
                        method = method.GenMethodSetOption_ToString<string>(paramName, filterData);
                    }
                    break;
                case "dictionary":// key=value:key=value
                case "binary":// hex digits
                    method = method.GenMethodSetOption_ToString<string>(paramName, filterData);
                    break;
                default:
                    throw new NotSupportedException($"Unknown type of option: {filterData.Line}");
            }
            overloads.Add(method);

            return (overloads, enumDeclarationSyntax);
        }


        static (string?, EnumDeclarationSyntax?) GenEnum(FilterData filterData, string returnTypeName)
        {
            bool isFlags = filterData.Type == "flags";
            Dictionary<string, FilterConst> pairs = new Dictionary<string, FilterConst>();
            // ffmpeg declares some constants twice (rect of win_func), it takes the first one
            foreach (var item in filterData.Consts.GroupBy(x => x.Name).Select(x => x.First()))
            {
                string name = item.Name.FixNameRule();
                string memberName = name;
                for (int i = 2; pairs.TryGetValue(memberName, out FilterConst? used); i++)
                {
                    memberName = $"{name}_{i}";
                    Console.WriteLine($"{returnTypeName}: '{item.Name}' and '{used.Name}' of {filterData.Name} have the same name in C#, use {memberName}");
                }
                pairs[memberName] = item;
            }

            int bit = 0;
            var enumMembers = new List<EnumMemberDeclarationSyntax>();
            foreach (var item in pairs)
            {
                // Attributes
                var attributes = new List<AttributeListSyntax>
                {
                    AttributeList(SingletonSeparatedList(
                        Attribute(IdentifierName(typeof(NameAttribute).FullName!))
                            .WithArgumentList(AttributeArgumentList(SingletonSeparatedList(
                                AttributeArgument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(item.Value.Name)))
                            )))
                    ))
                };
                if (IsOutOfRange(filterData, item.Value))
                {
                    string message = $"ffmpeg lists this value but rejects it, it is out of the range {filterData.Min} to {filterData.Max} of {filterData.Name}. "
                        + "Some older versions accept it. To use the default value, do not set the option.";
                    attributes.Add(AttributeList(SingletonSeparatedList(
                        Attribute(IdentifierName("Obsolete"))
                            .WithArgumentList(AttributeArgumentList(SingletonSeparatedList(
                                AttributeArgument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(message)))
                            )))
                    )));
                }
                var member = EnumMemberDeclaration(Identifier(item.Key))
                    .WithAttributeLists(List(attributes))
                    .WithLeadingTrivia(TriviaList(
                        Comment("/// <summary>"),
                        Comment($"/// {item.Value.Line.FixSummaryRule()}"),
                        Comment("/// </summary>")
                    ));
                // ffmpeg does not print the values of flags, but "none" is always 0. An option is sent by names, so the bits are free.
                int? value = !isFlags ? item.Value.Value
                    : item.Value.Name == "none" ? 0
                    : checked(1 << bit++);
                if (value is null || bit > 31)
                    throw new InvalidOperationException($"No value for {item.Value.Line} of {filterData.Line}");
                member = member.WithEqualsValue(EqualsValueClause(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value.Value))));
                enumMembers.Add(member);
            }
            if (!enumMembers.Any())
                return (null, null);

            string enumName = $"{returnTypeName}{filterData.Name.UpperFirst().FixNameRule()}";
            EnumDeclarationSyntax enumDeclarationSyntax = EnumDeclaration(enumName)
                .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword)))
                .WithMembers(SeparatedList(enumMembers))
                .WithLeadingTrivia(TriviaList(
                    Comment("/// <summary>"),
                    Comment($"/// {filterData.Description.FixSummaryRule()}"),
                    Comment("/// </summary>")
                ));
            if (isFlags)
            {
                enumDeclarationSyntax = enumDeclarationSyntax
                    .WithoutLeadingTrivia()
                    .WithAttributeLists(SingletonList(AttributeList(SingletonSeparatedList(Attribute(IdentifierName("Flags"))))))
                    .WithLeadingTrivia(enumDeclarationSyntax.GetLeadingTrivia());
            }

            return (enumName, enumDeclarationSyntax);
        }

        /// <summary>
        /// ffmpeg checks the range of an option for its constants too: "auto" (-1) of out_color_matrix (0 to 17) is always an error.
        /// </summary>
        static bool IsOutOfRange(FilterData filterData, FilterConst filterConst)
            => (int.TryParse(filterData.Min, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int min) && filterConst.Value < min)
                || (int.TryParse(filterData.Max, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int max) && filterConst.Value > max);
    }
}
