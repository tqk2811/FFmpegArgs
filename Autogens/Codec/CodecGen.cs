using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using FFmpegArgs.Cores.Attributes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Autogens.Codec
{
    internal static class CodecGen
    {
        static readonly Regex regex_parse = new Regex("^ ([.DEVASDTILS]{6}) (.*?) +(.*?)$");
        // Codecs that ffmpeg no longer has, as last printed by "ffmpeg -codecs": kept as [Obsolete] so that existing code still builds.
        static readonly IReadOnlyDictionary<string, string> _removedCodecs = new Dictionary<string, string>
        {
            [" DEVI.S v308                 Uncompressed packed 4:4:4"] = "Removed in ffmpeg 9.0.",
            [" DEVI.S v408                 Uncompressed packed QT 4:4:4:4"] = "Removed in ffmpeg 9.0.",
            [" DEVI.S v410                 Uncompressed 4:4:4 10-bit"] = "Removed in ffmpeg 9.0.",
        };
        internal static void Gen(List<string> lines)
        {
            var enumMembers = new List<EnumMemberDeclarationSyntax>();
            // the legend above the list looks like codecs too
            int separator = lines.FindIndex(x => x.Trim() == "-------");
            if (separator < 0) throw new System.InvalidOperationException("Can't find the list of codecs");
            foreach (string line in lines.Skip(separator + 1).Concat(_removedCodecs.Keys))
            {
                Match match = regex_parse.Match(line);
                if (!match.Success)
                    continue;

                string codecFlag = match.Groups[1].Value;
                string originalName = match.Groups[2].Value;
                string name = originalName.FixNameRule();
                string description = match.Groups[3].Value;

                // Attributes
                var attributes = new List<AttributeListSyntax>
                {
                    AttributeList(SingletonSeparatedList(
                        Attribute(IdentifierName(typeof(CodecFlagAttribute).FullName!))
                            .WithArgumentList(AttributeArgumentList(SingletonSeparatedList(
                                AttributeArgument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(codecFlag)))
                            )))
                    )),
                    AttributeList(SingletonSeparatedList(
                        Attribute(IdentifierName(typeof(NameAttribute).FullName!))
                            .WithArgumentList(AttributeArgumentList(SingletonSeparatedList(
                                AttributeArgument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(originalName)))
                            )))
                    ))
                };
                if (_removedCodecs.TryGetValue(line, out string? obsoleteMessage))
                {
                    attributes.Add(AttributeList(SingletonSeparatedList(
                        Attribute(IdentifierName(typeof(System.ObsoleteAttribute).FullName!))
                            .WithArgumentList(AttributeArgumentList(SingletonSeparatedList(
                                AttributeArgument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(obsoleteMessage)))
                            )))
                    )));
                }
                var trivia = TriviaList(
                    Comment("/// <summary>"),
                    Comment($"/// {description.XmlEscape()}"),
                    Comment("/// </summary>")
                );

                var member = EnumMemberDeclaration(Identifier(name))
                    .WithAttributeLists(List(attributes))
                    .WithLeadingTrivia(trivia);

                enumMembers.Add(member);
            }


            // Enum declaration
            var enumDecl = EnumDeclaration("Codecs")
                .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword)))
                .WithMembers(SeparatedList(enumMembers))
                .WithLeadingTrivia(TriviaList(
                    Comment("/// <summary>"),
                    Comment("/// </summary>")
                ));
            var ns = NamespaceDeclaration(ParseName("FFmpegArgs.Cores.Enums"))
                .WithMembers(SingletonList<MemberDeclarationSyntax>(enumDecl))
                .NormalizeWhitespace();

            // Unit
            var compilationUnit = CompilationUnit()
                //.WithUsings(List(new[] { UsingDirective(ParseName("System")) }))
                .WithMembers(SingletonList<MemberDeclarationSyntax>(ns))
                .NormalizeWhitespace();

            File.WriteAllText(Path.Combine("FFmpegArgs.Cores", "Enums", "Codecs.g.cs"), compilationUnit.ToFullString(),Encoding.UTF8);
        }
    }
}
