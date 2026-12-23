// §NEW-L6: names sorted as the language's own dictionaries order them (NameOrder, Windows'
// CompareStringEx), where .NET's "current culture" comparer was the invariant culture's code points in
// the dock: every letter with a mark after "z".

namespace Karpo.Tests.Localization;

[Collection(InLanguage.Collection)]
public sealed class NameOrderTests
{
    [Theory]
    [InlineData("de", new[] { "Zypern", "Österreich", "ägypten", "Belgien", "Ungarn", "Übersee" }, new[] { "ägypten", "Belgien", "Österreich", "Übersee", "Ungarn", "Zypern" })]
    [InlineData("pl", new[] { "Zakopane", "Łódź", "Lublin", "Ćmielów", "Cieszyn" }, new[] { "Cieszyn", "Ćmielów", "Lublin", "Łódź", "Zakopane" })]
    [InlineData("tr", new[] { "Zambiya", "Çin", "Cezayir", "Şili", "Sırbistan" }, new[] { "Cezayir", "Çin", "Sırbistan", "Şili", "Zambiya" })]
    [InlineData("es", new[] { "Zaragoza", "Ñora", "Nerja", "Ávila", "Alicante" }, new[] { "Alicante", "Ávila", "Nerja", "Ñora", "Zaragoza" })]
    [InlineData("cs", new[] { "Zlín", "Čáslav", "Cheb", "Brno", "Hradec" }, new[] { "Brno", "Čáslav", "Hradec", "Cheb", "Zlín" })]
    public void NamesAreInTheLanguagesOwnOrder(string language, string[] names, string[] ordered) =>
        Assert.Equal(ordered, names.Order(NameOrder.In(language)));

    [Fact]
    public void CaseNeverDecidesAndNothingComesFirst()
    {
        var order = NameOrder.In("en");

        Assert.Equal(0, order.Compare("Calendar", "calendar"));
        Assert.True(order.Compare("apple", "Banana") < 0);
        Assert.True(order.Compare("Banana", "apple") > 0);
        Assert.True(order.Compare(null, "a") < 0);
        Assert.True(order.Compare("a", null) > 0);
        Assert.Equal(0, order.Compare(null, null));
        Assert.Equal(0, order.Compare("", ""));
        Assert.True(order.Compare("", "a") < 0);
    }

    /// <summary>"Here" is the language Karpo speaks now, asked at each comparison: it changes while Karpo runs.</summary>
    [Fact]
    public void HereFollowsTheLanguageKarpoSpeaks()
    {
        // Czech's "ch" is a letter of its own, after "h"; English's is "c" and "h".
        Assert.True(NameOrder.Here.Compare("Cheb", "Hradec") < 0);
        using (InLanguage.Use("cs"))
        {
            Assert.True(NameOrder.Here.Compare("Cheb", "Hradec") > 0);
        }
        Assert.True(NameOrder.Here.Compare("Cheb", "Hradec") < 0);
    }

    /// <summary>A language Windows has no order for is still an order: letters whatever their case.</summary>
    [Fact]
    public void AnUnknownLanguageStillOrders()
    {
        var order = NameOrder.In("no-such-language-anywhere");

        Assert.True(order.Compare("apple", "Banana") < 0);
        Assert.Equal(0, order.Compare("A", "a"));
    }

    /// <summary>The countries a holidays list offers are in the order of the language their names are in.</summary>
    [Fact]
    public void TheCountriesAreListedInTheirNamesLanguagesOrder()
    {
        var german = HolidayPlaces.ByName("de").Select(country => country.Name).ToList();

        Assert.Equal(german.Order(NameOrder.In("de")), german);
        // Where Windows named them: Austria is among the Os, not after the Zs.
        if (german.IndexOf("Österreich") is var austria and >= 0 && german.IndexOf("Polen") is var poland and >= 0)
        {
            Assert.True(austria < poland);
        }
    }
}
