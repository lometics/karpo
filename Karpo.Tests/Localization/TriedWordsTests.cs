// §NEW-L1: what a sign-in that found no server says it tried (DavDiscovery, MailDiscovery) is in the
// person's language. The steps were English constants put straight into a translated sentence:
// "Versucht: the usual server names (imap.example.com): …".

using Karpo.Accounts.Dav;
using Karpo.Accounts.Mail;

namespace Karpo.Tests.Localization;

[Collection(InLanguage.Collection)]
public sealed class TriedWordsTests
{
    [Fact]
    public void TheStepsOfAFailedSignInAreSaidInThePersonsLanguage()
    {
        using var german = InLanguage.Use("de");

        Assert.Equal("die .well-known-Adresse der Domäne", DavDiscovery.Said(DavDiscovery.WellKnown));
        Assert.All(
            new[] { DavDiscovery.WellKnown, DavDiscovery.Announced, DavDiscovery.Typed },
            step => Assert.NotEqual(step, DavDiscovery.Said(step)));
        Assert.All(
            new[] { MailDiscovery.Usual, MailDiscovery.Typed },
            step => Assert.NotEqual(step, MailDiscovery.Said(step)));
        Assert.Equal("imap.example.com: hat das Kennwort abgelehnt", S.CoreAccountsTriedRefusedPassword("imap.example.com"));
        Assert.Equal(
            "der von Ihnen eingegebene Server (cloud.example.com): dort keine Kalender oder Adressbücher",
            S.CoreAccountsTriedNothingThere(step: DavDiscovery.Said(DavDiscovery.Typed), host: "cloud.example.com"));
    }

    /// <summary>A protocol's name is a name in every language, and a step nobody named reads as it is.</summary>
    [Fact]
    public void AProtocolsNameStaysAsItIs()
    {
        using var german = InLanguage.Use("de");

        Assert.Equal("SRV", MailDiscovery.Said(MailDiscovery.Srv));
        Assert.Equal("autoconfig", MailDiscovery.Said(MailDiscovery.Autoconfig));
        Assert.Equal("elsewhere", DavDiscovery.Said("elsewhere"));
    }
}
