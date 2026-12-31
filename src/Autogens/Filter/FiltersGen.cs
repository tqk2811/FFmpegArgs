using FFmpegArgs.Cores.Attributes;
using FFmpegArgs.Cores.Filters;
using FFmpegArgs.Cores.Interfaces;
using FFmpegArgs.Cores.Maps;
using FFmpegArgs.Filters;
using FFmpegArgs.Filters.BaseFilters;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Transactions;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Autogens.Filter
{
    internal class FiltersGen
    {
        static readonly IEnumerable<string> _skip = new string[]
        {
            //"concat"
        };
        /// <summary>
        /// "-filters" prints A->N for these, but N is the audio and an optional video, not a number of audios.
        /// ffmpeg does not print it, see the calls of ff_append_outpad in the source of each filter.
        /// </summary>
        static readonly IReadOnlyDictionary<string, OptionalVideoOutput> _optionalVideoOutputs = new Dictionary<string, OptionalVideoOutput>
        {
            ["aiir"] = new OptionalVideoOutput("response", Default: false, IsVideoFirst: false),
            ["anequalizer"] = new OptionalVideoOutput("curves", Default: false, IsVideoFirst: false),
            ["aphasemeter"] = new OptionalVideoOutput("video", Default: true, IsVideoFirst: false),
            ["ebur128"] = new OptionalVideoOutput("video", Default: false, IsVideoFirst: true),
        };
        /// <summary>
        /// The filters with N inputs. ffmpeg does not print which option adds the inputs, see the calls of ff_append_inpad in the source of each filter.
        /// </summary>
        static readonly IReadOnlyDictionary<string, InputOption> _inputOptions = new Dictionary<string, InputOption>
        {
            ["acrossfade"] = InputOption.YoungCount("inputs", 2),// not in ffmpeg 8.0
            ["afir"] = new InputOption("nbirs", "inputs.Length - 1", "inputs.Length != 2"),// not in ffmpeg 4.2
            ["ainterleave"] = InputOption.Count("nb_inputs"),
            ["amerge"] = InputOption.Count("inputs"),
            ["amix"] = InputOption.Count("inputs"),
            ["bm3d"] = InputOption.Switch("ref"),
            ["decimate"] = InputOption.Switch("ppsrc"),
            ["fieldmatch"] = InputOption.Switch("ppsrc"),
            ["guided"] = InputOption.Switch("guidance", value: "\"on\""),
            ["hstack"] = InputOption.Count("inputs"),
            ["hstack_qsv"] = InputOption.Count("inputs"),
            ["hstack_vaapi"] = InputOption.Count("inputs"),
            ["interleave"] = InputOption.Count("nb_inputs"),
            ["join"] = InputOption.Count("inputs"),
            ["libplacebo"] = InputOption.YoungCount("inputs", 1),// not in ffmpeg 6.0
            ["limitdiff"] = InputOption.Switch("reference", requiredInputs: 2),
            ["mix"] = InputOption.Count("inputs"),
            ["premultiply"] = InputOption.Inplace("inplace"),
            ["program_opencl"] = InputOption.Count("inputs"),
            ["signature"] = InputOption.Count("nb_inputs"),
            ["unpremultiply"] = InputOption.Inplace("inplace"),
            ["vstack"] = InputOption.Count("inputs"),
            ["vstack_qsv"] = InputOption.Count("inputs"),
            ["vstack_vaapi"] = InputOption.Count("inputs"),
            ["xmedian"] = InputOption.Count("inputs"),
            ["xstack"] = InputOption.Count("inputs"),
            ["xstack_qsv"] = InputOption.Count("inputs"),
            ["xstack_vaapi"] = InputOption.Count("inputs"),
        };
        /// <summary>
        /// Filters with N inputs whose number follows from the value of other options, so only the caller knows them:
        /// map and hrir of headphone, the plugin of lv2, mapping or map0s..map3s of mergeplanes.
        /// </summary>
        static readonly IEnumerable<string> _inputsByOtherOptions = new string[] { "headphone", "lv2", "mergeplanes" };
        static Regex regex_filter { get; } = new Regex("^ ([TS.]{2}) +([a-z0-9_]+) +([AVN|]+->[AVN|]+) +(.+)$");
        static readonly Regex regex_parseTypeConvert = new Regex("^(\\||N|V+|A+)->(\\||N|V+|A+|AV)$");

        readonly FFmpegProcess _ffmpeg;
        readonly DurationRangeProbe _durationRangeProbe;

        internal FiltersGen(FFmpegProcess ffmpeg)
        {
            _ffmpeg = ffmpeg;
            _durationRangeProbe = new DurationRangeProbe(ffmpeg);
        }

        internal void Gen()
        {
            var genDir = Path.Combine("FFmpegArgs.Filters.Generated", "Gen");
            Directory.CreateDirectory(genDir);
            Dictionary<string, string> files = new Dictionary<string, string>();

            foreach (var filter in _ffmpeg.ReadLines("-filters"))
            {
                Match match = regex_filter.Match(filter);
                if (match.Success)
                {
                    string support = match.Groups[1].Value;
                    string name = match.Groups[2].Value;
                    string type = match.Groups[3].Value;
                    string description = match.Groups[4].Value;
                    if (_skip.Contains(name))
                    {
                        Console.WriteLine($"{"Filters.Gen skip",-40}: {filter}");
                        continue;
                    }
                    Match match_type = regex_parseTypeConvert.Match(type);
                    if (!match_type.Success) throw new InvalidOperationException($"Unknown inputs/outputs: {filter}");
                    if (
                        type.Contains("N->N", StringComparison.OrdinalIgnoreCase) || //ignore N->N
                        type.Contains("|->N", StringComparison.OrdinalIgnoreCase) || //ignore |->N
                        type.Contains("->|", StringComparison.OrdinalIgnoreCase)//ignore ->|
                        )
                    {
                        Console.WriteLine($"{"Filters.Gen can't get FilterTypeName",-40}: {filter}");
                        continue;
                    }
                    List<FilterData> filterFunctions = FilterHelpParser.Parse(name, _ffmpeg.ReadLines("-h", $"filter={name}"))
                        .Where(x => !x.IsReadOnly)
                        .ToList();
                    _optionalVideoOutputs.TryGetValue(name, out OptionalVideoOutput? optionalVideo);
                    bool isMixed = optionalVideo is not null || type.EndsWith("->AV", StringComparison.Ordinal);
                    if (optionalVideo is not null)
                    {
                        // the constructor sets it, together with the outputs
                        FilterData option = filterFunctions.Single(x => x.Name == optionalVideo.Option);
                        if (option.Type != "boolean" || !option.Description.Contains($"(default {(optionalVideo.Default ? "true" : "false")})", StringComparison.Ordinal))
                            throw new InvalidOperationException($"{name}: the option of the video output changed: {option.Line}");
                        filterFunctions.Remove(option);
                    }

                    List<string> inputStatements = new List<string>();
                    if (type.StartsWith("N->", StringComparison.Ordinal) && !_inputsByOtherOptions.Contains(name))
                    {
                        // a new filter: look up its option, or its extra inputs do not work
                        if (!_inputOptions.TryGetValue(name, out InputOption? inputOption))
                            throw new InvalidOperationException($"{name}: the option of the inputs is unknown, add it to {nameof(_inputOptions)}");
                        // ffmpeg connects an unused stream to a missing input, without an error
                        if (inputOption.Limits is (int min, int max))
                            inputStatements.Add($"if (inputs.Length < {min} || inputs.Length > {max}) throw new InvalidRangeException(\"Range Required: {min} <= inputs <= {max}\");");
                        inputStatements.Add(GetInputStatement(inputOption, filterFunctions.Single(x => x.Name == inputOption.Name)));
                    }

                    string className = $"{name.UpperFirst()}FilterGen";

                    string inSymbols = match_type.Groups[1].Value;
                    string outSymbols = match_type.Groups[2].Value;
                    int InputCount = inSymbols.Count(x => x == 'A' || x == 'V');// 'N' or '|' result count 0
                    int OutputCount = outSymbols.Count(x => x == 'A' || x == 'V');// 'N' result count 0
                    string inSymbol = inSymbols[0] switch
                    {
                        '|' => "|",
                        'A' => "A",
                        'V' => "V",
                        _ => string.Empty,// N is multi input, type same output
                    };
                    string outSymbol = outSymbols[0] switch
                    {
                        'V' => "V",
                        'A' => "A",
                        _ => string.Empty,// N is multi output, type same input
                    };
                    //replace N
                    if (string.IsNullOrWhiteSpace(inSymbol)) inSymbol = outSymbol;
                    if (string.IsNullOrWhiteSpace(outSymbol)) outSymbol = inSymbol;


                    Type inheritClass = $"{inSymbol}->{outSymbol}" switch
                    {
                        "A->A" => typeof(AudioToAudioFilter),
                        "A->V" => typeof(AudioToImageFilter),

                        "V->A" => typeof(ImageToAudioFilter),
                        "V->V" => typeof(ImageToImageFilter),

                        "|->A" => typeof(SourceToAudioFilter),
                        "|->V" => typeof(SourceToImageFilter),

                        //VideoToVideoFilter concat filter

                        _ => throw new InvalidOperationException(),
                    };
                    string baseClassName = !isMixed ? inheritClass.Name
                        : inSymbol == "|" ? $"MixedOutputFilter<{nameof(BaseMap)}>"
                        : $"MixedOutputFilter<{nameof(AudioMap)}>";
                    IEnumerable<Type> inheritInterfaces = GetFilterInterface(support);


                    Type inputType = inSymbol switch
                    {
                        "A" => typeof(AudioMap),//InputCount == 1 ? typeof(AudioMap) : typeof(AudioMap[]),
                        "V" => typeof(ImageMap),//InputCount == 1 ? typeof(ImageMap) : typeof(ImageMap[]),
                        "|" when isMixed => typeof(IFilterGraph),
                        "|" => outSymbol switch
                        {
                            "A" => typeof(IAudioFilterGraph),
                            "V" => typeof(IImageFilterGraph),
                            _ => throw new InvalidOperationException(),
                        },
                        _ => throw new InvalidOperationException(),
                    };


                    List<MemberDeclarationSyntax> namespaceMembers = new();

                    //gen class, enums
                    {
                        // an alias: keep only the long name
                        List<FilterData> removes = filterFunctions
                            .Where(x => filterFunctions.Any(x.IsShortAliasOf))
                            .ToList();

                        var classMembers = new List<MemberDeclarationSyntax>();
                        //ctor method
                        {
                            List<ParameterSyntax> parameters = new List<ParameterSyntax>();
                            string paramName;
                            if (InputCount == 1) //A-> or V->
                            {
                                paramName = "input";
                                ParameterSyntax parameterSyntax = Parameter(Identifier(paramName))
                                    .WithType(IdentifierName(inputType.Name));
                                parameters.Add(parameterSyntax);
                            }
                            else//0 or >=2
                            {
                                if (inputType.IsInterface)// |->
                                {
                                    paramName = "input";
                                    ParameterSyntax parameterSyntax = Parameter(Identifier(paramName))
                                        .WithType(IdentifierName(inputType.Name));
                                    parameters.Add(parameterSyntax);
                                }
                                else//AA-> or AAA-> or VV-> ....
                                {
                                    paramName = "inputs";
                                    ParameterSyntax parameterSyntax = Parameter(Identifier(paramName))
                                        .WithType(ArrayType(IdentifierName(inputType.Name))
                                            .WithRankSpecifiers(SingletonList(ArrayRankSpecifier(SingletonSeparatedList<ExpressionSyntax>(OmittedArraySizeExpression()))))
                                        )
                                        .WithModifiers(TokenList(Token(SyntaxKind.ParamsKeyword)));
                                    parameters.Add(parameterSyntax);
                                }
                            }

                            if (optionalVideo is not null)
                            {
                                parameters.Add(Parameter(Identifier(optionalVideo.Option)).WithType(PredefinedType(Token(SyntaxKind.BoolKeyword))));
                            }
                            else if (OutputCount == 0)
                            {
                                ParameterSyntax parameterSyntax = Parameter(Identifier("outputCount"))
                                    .WithType(IdentifierName("int"));
                                parameters.Add(parameterSyntax);
                            }
                            StatementSyntax ctorBody = OutputCount switch
                            {
                                //N
                                0 => ExpressionStatement(
                                        InvocationExpression(IdentifierName("AddMultiMapOut"))
                                        .WithArgumentList(
                                            ArgumentList(
                                                SingletonSeparatedList(
                                                    Argument(IdentifierName("outputCount"))
                                                )
                                            )
                                        )
                                    ),

                                1 => ExpressionStatement(InvocationExpression(IdentifierName("AddMapOut"))),

                                _ => ExpressionStatement(
                                        InvocationExpression(IdentifierName("AddMultiMapOut"))
                                        .WithArgumentList(
                                            ArgumentList(
                                                SingletonSeparatedList(
                                                    Argument(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(OutputCount)))
                                                )
                                            )
                                        )
                                    ),
                            };

                            List<StatementSyntax> ctorStatements = [ctorBody];
                            ctorStatements.InsertRange(0, inputStatements.Select(x => ParseStatement(x)));
                            if (isMixed)
                            {
                                ctorStatements = [ParseStatement("AddAudioMapOut();")];
                                string addVideo = "AddImageMapOut();";
                                if (optionalVideo is not null)
                                    addVideo = $"if ({optionalVideo.Option}) {addVideo}";
                                ctorStatements.Insert(optionalVideo?.IsVideoFirst == true ? 0 : 1, ParseStatement(addVideo));
                                if (optionalVideo is not null)
                                    ctorStatements.Insert(0, ParseStatement($"this.SetOption(\"{optionalVideo.Option}\", {optionalVideo.Option}.ToFFmpegFlag());"));
                            }
                            // a source has no input: an unnamed map only carries the graph
                            string baseArgument = isMixed && inSymbol == "|" ? $"new {nameof(AudioMap)}({paramName}, string.Empty)" : paramName;

                            var ctorDecl = ConstructorDeclaration(Identifier(className))
                                .WithModifiers(TokenList(Token(SyntaxKind.InternalKeyword)))
                                .WithParameterList(ParameterList(SeparatedList(parameters)))
                                .WithInitializer(
                                    ConstructorInitializer(
                                        SyntaxKind.BaseConstructorInitializer,
                                        ArgumentList(
                                            SeparatedList<ArgumentSyntax>(
                                                new SyntaxNodeOrToken[]{
                                                    Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(name))),
                                                    Token(SyntaxKind.CommaToken),
                                                    Argument(ParseExpression(baseArgument))
                                                }
                                            )
                                        )
                                    )
                                )
                                .WithBody(Block(ctorStatements))
                                ;
                            classMembers.Add(ctorDecl);
                        }


                        var enums = new List<EnumDeclarationSyntax>();
                        foreach (var filterData in filterFunctions.Except(removes))
                        {
                            (List<MethodDeclarationSyntax> methodDeclarations, EnumDeclarationSyntax? enumDeclarationSyntax)
                                = FilterFunctionGen.GenMethodDeclarationSyntax(filterData, className, x => _durationRangeProbe.GetRange(name, x.Name));
                            classMembers.AddRange(methodDeclarations);
                            if (enumDeclarationSyntax is not null)
                                enums.Add(enumDeclarationSyntax);
                        }

                        List<SimpleBaseTypeSyntax> inherits =
                        [
                            SimpleBaseType(ParseTypeName(baseClassName)),
                            .. inheritInterfaces.Select(x => SimpleBaseType(IdentifierName(x.Name))),
                        ];

                        var classDecl = ClassDeclaration(className)
                            .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword)))
                            .WithMembers(List<MemberDeclarationSyntax>(classMembers))
                            .WithBaseList(BaseList(SeparatedList<BaseTypeSyntax>(inherits)))
                            .WithLeadingTrivia(TriviaList(
                                Comment("/// <summary>"),
                                Comment($"/// {match.Value.TrimStart().FixSummaryRule()}"),
                                Comment("/// </summary>")
                            ));

                        namespaceMembers.Add(classDecl);
                        namespaceMembers.AddRange(enums);
                    }

                    //extension
                    {
                        var methods = new List<MethodDeclarationSyntax>();

                        {
                            List<ParameterSyntax> parameters = new List<ParameterSyntax>();
                            List<ArgumentSyntax> arguments = new List<ArgumentSyntax>();
                            ParameterSyntax? multiInputs = null;

                            if (InputCount == 0 && !inputType.IsInterface)// N->
                            {
                                //(this <inputType> input, params <inputType>[] inputs) => new([input, .. inputs])
                                parameters.Add(Parameter(Identifier("input"))
                                    .WithType(IdentifierName(inputType.Name))
                                    .WithModifiers(TokenList(Token(SyntaxKind.ThisKeyword))));
                                multiInputs = Parameter(Identifier("inputs"))
                                    .WithType(ParseTypeName($"{inputType.Name}[]"))
                                    .WithModifiers(TokenList(Token(SyntaxKind.ParamsKeyword)));

                                arguments.Add(Argument(ParseExpression("[input, .. inputs]")));
                            }
                            else if (InputCount == 0)// |->
                            {
                                ParameterSyntax parameterSyntax = Parameter(Identifier("input"))
                                    .WithType(IdentifierName(inputType.Name))
                                    .WithModifiers(TokenList(Token(SyntaxKind.ThisKeyword)));
                                parameters.Add(parameterSyntax);

                                arguments.Add(Argument(IdentifierName("input")));
                            }
                            else
                            {
                                for (int i = 0; i < InputCount; i++)
                                {
                                    ParameterSyntax parameterSyntax = Parameter(Identifier($"input{i}"))
                                        .WithType(IdentifierName(inputType.Name));
                                    if (i == 0)
                                        parameterSyntax = parameterSyntax.WithModifiers(TokenList(Token(SyntaxKind.ThisKeyword)));
                                    parameters.Add(parameterSyntax);

                                    arguments.Add(Argument(IdentifierName($"input{i}")));
                                }
                            }

                            if (optionalVideo is not null)
                            {
                                parameters.Add(Parameter(Identifier(optionalVideo.Option))
                                    .WithType(PredefinedType(Token(SyntaxKind.BoolKeyword)))
                                    .WithDefault(EqualsValueClause(ParseExpression(optionalVideo.Default ? "true" : "false"))));
                                arguments.Add(Argument(IdentifierName(optionalVideo.Option)));
                            }
                            else if (OutputCount == 0)
                            {
                                ParameterSyntax parameterSyntax = Parameter(Identifier("outputCount"))
                                    .WithType(IdentifierName("int"));
                                parameters.Add(parameterSyntax);

                                arguments.Add(Argument(IdentifierName($"outputCount")));
                            }
                            if (multiInputs is not null) parameters.Add(multiInputs);// params must be the last one


                            var methodDecl = MethodDeclaration(IdentifierName(className), Identifier(className))
                                    .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.StaticKeyword)))
                                    .WithLeadingTrivia(TriviaList(
                                        Comment("/// <summary>"),
                                        Comment($"/// {description.FixSummaryRule()}"),
                                        Comment("/// </summary>")
                                    ))
                                    .WithParameterList(ParameterList(SeparatedList(parameters)))
                                    .WithExpressionBody(
                                        ArrowExpressionClause(
                                            ObjectCreationExpression(IdentifierName(className))
                                            .WithArgumentList(ArgumentList(SeparatedList(arguments)))
                                        )
                                    )
                                    .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
                            methods.Add(methodDecl);
                        }


                        var extensionDecl = ClassDeclaration($"FilterGeneratedExtensions")
                            .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.StaticKeyword), Token(SyntaxKind.PartialKeyword)))
                            .WithMembers(List<MemberDeclarationSyntax>(methods))
                                ;
                        namespaceMembers.Add(extensionDecl);
                    }

                    var namespaceDecl = NamespaceDeclaration(ParseName("FFmpegArgs.Filters.Generated"))
                        .WithMembers(List<MemberDeclarationSyntax>(namespaceMembers))
                        .NormalizeWhitespace();

                    var compilationUnit = CompilationUnit()
                        //.WithUsings(List(new[] { UsingDirective(ParseName("System")) }))
                        .WithMembers(SingletonList<MemberDeclarationSyntax>(namespaceDecl))
                        .NormalizeWhitespace();
                    string code = compilationUnit.ToFullString();
                    files.Add($"{className}.g.cs", code);
                }
            }

            // Only now: a failure above keeps the old files.
            foreach (KeyValuePair<string, string> file in files)
                File.WriteAllText(Path.Combine(genDir, file.Key), file.Value, Encoding.UTF8);
            // Not deleted: this build of ffmpeg lacks the library of whisper (whisper.cpp) and of derain, dnn_* and sr (a DNN backend),
            // and pp, which ffmpeg 8.0 removed, is still in older versions: its file has a hand-written [Obsolete].
            foreach (string file in Directory.GetFiles(genDir, "*.g.cs").Select(x => Path.GetFileName(x)).Where(x => !files.ContainsKey(x)))
                Console.WriteLine($"{"Filters.Gen not in this ffmpeg, kept as is",-40}: {file}");
            Console.WriteLine($"Filters.Gen: {files.Count} filters");
        }

        static string GetInputStatement(InputOption inputOption, FilterData option)
        {
            bool isCount = inputOption.Value.StartsWith("inputs.Length", StringComparison.Ordinal);
            if (isCount != (option.Type == "int" && option.Consts.Count == 0))
                throw new InvalidOperationException($"The option of the inputs changed: {option.Line}");
            string statement = isCount
                ? $"this.SetOptionRange(\"{option.Name}\", {inputOption.Value}, {option.GetRange().Min}, {option.GetRange().Max});"
                : $"this.SetOption(\"{option.Name}\", {inputOption.Value});";
            return inputOption.Condition is null ? statement : $"if ({inputOption.Condition}) {statement}";
        }

        static IEnumerable<Type> GetFilterInterface(string support)
        {
            if (support[0] == 'T') yield return typeof(ITimelineSupport);
            if (support[1] == 'S') yield return typeof(ISliceThreading);
            //if (support[2] == 'C') yield return typeof(ICommandSupport);
        }
    }
}
