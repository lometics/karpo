// The page a browser sign-in ends on (Karpo.Accounts\SignInPage.cs, docs\widgets.md §721): Karpo's mark with a
// tick or a mark of warning, the heading and the line, right to left where the language runs that way, the words
// encoded, and nothing fetched or run.

using Karpo.Accounts;

namespace Karpo.Tests.Accounts;

public sealed class SignInPageTests
{
    [Fact]
    public void ASignedInPageCarriesTheMarkTheTickAndBothLines()
    {
        var page = SignInPage.Html("de", false, "Sie sind angemeldet.", "Sie koennen diesen Tab schliessen.", signedIn: true);

        Assert.StartsWith("<!doctype html>", page, StringComparison.Ordinal);
        Assert.Contains("<html lang=\"de\" dir=\"ltr\">", page, StringComparison.Ordinal);
        Assert.Contains("<main class=\"ok\">", page, StringComparison.Ordinal);
        Assert.Contains("<svg class=\"logo\"", page, StringComparison.Ordinal);
        Assert.Contains("<h1>Sie sind angemeldet.</h1>", page, StringComparison.Ordinal);
        Assert.Contains("<p>Sie koennen diesen Tab schliessen.</p>", page, StringComparison.Ordinal);
    }

    [Fact]
    public void AFailedPageShowsTheWarningAndRunsRightToLeftWhereTheLanguageDoes()
    {
        var page = SignInPage.Html("ar", true, "x", "y", signedIn: false);

        Assert.Contains("dir=\"rtl\"", page, StringComparison.Ordinal);
        Assert.Contains("<main class=\"failed\">", page, StringComparison.Ordinal);
        Assert.Contains("<circle", page, StringComparison.Ordinal);
    }

    [Fact]
    public void TheWordsAreEncodedAndThePageFetchesAndRunsNothing()
    {
        var page = SignInPage.Html("en\"><script>", false, "<script>alert(1)</script>", "a & b", signedIn: true);

        Assert.DoesNotContain("<script", page, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", page, StringComparison.Ordinal);
        Assert.Contains("a &amp; b", page, StringComparison.Ordinal);
        Assert.DoesNotContain(" src=", page, StringComparison.Ordinal);
        Assert.DoesNotContain(" href=", page, StringComparison.Ordinal);
        Assert.DoesNotContain("@import", page, StringComparison.Ordinal);
    }

    [Fact]
    public void ThePageSaysSignedInOnlyWhenTheProviderSentACode()
    {
        Assert.True(Loopback.Query("GET /?code=abc&state=s HTTP/1.1").ContainsKey("code"));
        Assert.False(Loopback.Query("GET /?error=access_denied&state=s HTTP/1.1").ContainsKey("code"));
    }
}
