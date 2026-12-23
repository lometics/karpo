// "Never cache a text" (docs\widgets.md §36): Karpo changes its language while it runs, so a word of
// S is read where it is shown. A static field or a static property's initialiser that reads S reads it
// once, in the language Karpo started in, and shows that for good (§NEW-L3: the layouts line's "Add").
// This reads the C# and fails on any such read; one inside a lambda is read when it is called, and is
// fine.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Karpo.Tests.Localization;

public sealed class CachedWordsTests
{
    /// <summary>The projects whose code shows words to the person.</summary>
    private static readonly string[] Projects = ["Karpo.Core", "Karpo.Dock", "Karpo.Accounts"];

    [Fact]
    public void NoStaticKeepsAWordOfS()
    {
        var repo = StringFiles.Repository;
        var kept = new List<string>();
        foreach (var project in Projects)
        {
            foreach (var file in Directory.EnumerateFiles(Path.Combine(repo, project), "*.cs", SearchOption.AllDirectories))
            {
                var relative = Path.GetRelativePath(repo, file);
                if (relative.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                    || relative.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
                {
                    continue;
                }
                kept.AddRange(Kept(CSharpSyntaxTree.ParseText(File.ReadAllText(file))).Select(hit => $"{relative}({hit.Line}): {hit.Name}"));
            }
        }
        Assert.True(
            kept.Count == 0,
            "These statics read a word of S once and keep it across a language change. Make each a property that reads it "
            + $"when asked (\"=>\"), or a lambda:\n{string.Join("\n", kept)}");
    }

    [Fact]
    public void TheCheckTellsAKeptWordFromOneReadWhenAsked()
    {
        const string code = """
            class Sample
            {
                private static readonly string Kept = S.SettingsCommonAdd;
                private static readonly (string Text, string? Glyph)[] KeptInAList = [(S.SettingsCommonAdd, null)];
                public static string KeptProperty { get; } = S.DockMenuSettings;
                private static readonly string[] KeptCalled = [S.DockAddPlaced(3)];
                private static string Asked => S.SettingsCommonAdd;
                private static readonly Func<string> AskedLater = () => S.SettingsCommonAdd;
                private static readonly Dictionary<int, Func<string>> AskedLaterInAList = new() { [1] = static () => S.SettingsCommonAdd };
                private readonly string mine = S.SettingsCommonAdd;
                public string Name { get; set; } = S.CoreLayoutNewName;
                private const string Key = "S.SettingsCommonAdd";
                private static readonly string Other = Strings.Language;
            }
            """;
        Assert.Equal(["Kept", "KeptInAList", "KeptProperty", "KeptCalled"], Kept(CSharpSyntaxTree.ParseText(code)).Select(hit => hit.Name));
    }

    private static IEnumerable<(string Name, int Line)> Kept(SyntaxTree tree)
    {
        foreach (var node in tree.GetRoot().DescendantNodes())
        {
            switch (node)
            {
                case FieldDeclarationSyntax field when field.Modifiers.Any(SyntaxKind.StaticKeyword):
                    foreach (var variable in field.Declaration.Variables.Where(variable => ReadsS(variable.Initializer)))
                    {
                        yield return (variable.Identifier.ValueText, Line(variable));
                    }
                    break;
                case PropertyDeclarationSyntax property when property.Modifiers.Any(SyntaxKind.StaticKeyword) && ReadsS(property.Initializer):
                    yield return (property.Identifier.ValueText, Line(property));
                    break;
            }
        }
    }

    private static int Line(SyntaxNode node) => node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;

    /// <summary>Whether an initialiser reads S.Something itself, rather than in a lambda that reads it when called.</summary>
    private static bool ReadsS(EqualsValueClauseSyntax? initializer) =>
        initializer is not null
        && initializer.Value.DescendantNodesAndSelf().OfType<MemberAccessExpressionSyntax>().Any(member =>
            member.Expression is IdentifierNameSyntax { Identifier.ValueText: "S" }
            && !member.Ancestors().TakeWhile(around => around != initializer).Any(around => around is AnonymousFunctionExpressionSyntax));
}
