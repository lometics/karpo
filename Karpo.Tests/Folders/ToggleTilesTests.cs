// §68: the toggles row is icons only ("Icon-only row … No details/arrow: pure on/off"), so what tells a toggle that is on
// from one that is off is its fill alone — Windows' own tile: the accent behind the glyph while it is on, a control's fill
// and hairline while it is off — and what names it is its tooltip (§471). To a screen reader each is a switch called by
// its name, on or off, its tooltip its help (§785).
// Held here for every palette, dark and light, Windows' own look and high contrast: the two fills told apart at 3:1 (WCAG
// 1.4.11, what is not text), the glyph on each at 3:1; every toggle's tooltip its name and where it stands.
// The pictures need Direct2D (KARPO_UI_TESTS=1): toggle-looks-<dark|light>-<100|150>.png to KARPO_PNG_DIR, and
// toggle-contrast.txt, what each look reads at.

using System.Globalization;
using System.Numerics;
using System.Text;
using Karpo.Core;
using Karpo.Dock;
using Karpo.Dock.Graphs;
using Karpo.Dock.QuickSettings.Controls;
using Karpo.Dock.QuickSettings.Services;
using Karpo.Tests.Edit;
using Karpo.Tests.Islands;
using Karpo.Tests.Markets;
using TerraFX.Interop.DirectX;
using TerraFX.Interop.Windows;
using static Karpo.Tests.Folders.ListFormPictures;
using static Karpo.Tests.Islands.Offscreen;

namespace Karpo.Tests.Folders;

public sealed unsafe class ToggleTilesTests
{
    private static readonly Toggle[] Lit = [Toggle.Wifi, Toggle.Bluetooth, Toggle.NightLight];

    /// <summary>Made-up switches: Wi-Fi, Bluetooth and night light on, energy saver missing on this "PC", the rest off.</summary>
    private static IQuickSwitch Sample(Toggle toggle) =>
        new SampleSwitch(Toggles.Find(toggle)!.Name, on: Lit.Contains(toggle), available: toggle != Toggle.EnergySaver, switches: true);

    /// <summary>A folder's line as the folder draws it in <paramref name="look"/>: its look's Widgets in folders.</summary>
    private static TileStyle LineStyle(Look look, float scale) => FolderFlyout.StyleFor(scale, look.Flyout(), FlyoutTheme.Folder(look.Flyout()));

    /// <summary>
    /// A toggle that is on is told from one that is off by its fill, 3:1 at least between the two on what the line stands
    /// on, and the glyph reads on each at 3:1 at least — in every palette, dark and light, Windows' own look and high
    /// contrast.
    /// </summary>
    [Fact]
    public void AToggleThatIsOnIsToldFromOneThatIsOffInEveryLook()
    {
        List<string> wrong = [];
        var table = new StringBuilder();
        foreach (var (name, look) in MarketContrastTests.Looks())
        {
            var style = LineStyle(look, 1);
            var theme = QuickTheme.For(style.Theme);
            foreach (var ground in GraphBackdrop.Grounds(style))
            {
                var on = GraphBackdrop.Seen(theme.Accent, 1, ground);
                var off = GraphBackdrop.Seen(theme.ControlFill, 1, ground);
                (string What, double Reads)[] held =
                [
                    ("on from off", ToneRules.Contrast(on, off)),
                    ("the glyph on the accent", ToneRules.Contrast(GraphBackdrop.Seen(theme.TextOnAccent, 1, on), on)),
                    ("the glyph on a toggle that is off", ToneRules.Contrast(GraphBackdrop.Seen(theme.Text, 1, off), off)),
                ];
                table.AppendLine(CultureInfo.InvariantCulture, $"{name,-22} on #{on.R:X2}{on.G:X2}{on.B:X2} off #{off.R:X2}{off.G:X2}{off.B:X2}  {string.Join("  ", held.Select(each => $"{each.Reads,5:0.00}"))}");
                wrong.AddRange(held.Where(each => each.Reads < ToneRules.AccentContrast).Select(each => $"{name}: {each.What} {each.Reads:0.00}"));
            }
        }
        if (Environment.GetEnvironmentVariable("KARPO_PNG_DIR") is { Length: > 0 })
        {
            File.WriteAllText(Path.Combine(Pictures, "toggle-contrast.txt"), table.ToString());
        }
        Assert.True(wrong.Count == 0, $"{wrong.Count} wrong:\n{string.Join("\n", wrong)}");
    }

    /// <summary>
    /// §68, §471: icons only, so every toggle's tooltip is its name and where it stands ("Wi-Fi: on", "Airplane mode: off",
    /// one this PC has not as much). §785: a screen reader is told a switch by its name, on or off, one this PC has not
    /// greyed, and that tooltip as its help.
    /// </summary>
    [UiFact]
    public void EveryToggleSaysItsNameAndWhereItStands()
    {
        WindowShots.OnHiddenDesktop("toggle-names", (gfx, instance) =>
        {
            ToggleSwitches.Source = Sample;
            using var flyout = new FolderFlyout(gfx, instance, 0);
            var all = Enum.GetValues<Toggle>();
            var folder = Folder(gfx, Line(ListKind.Toggles, line => line.Toggles!.Shown = [.. all]));
            try
            {
                var look = LookFor(dark: true);
                var row = (TogglesTile)folder.Tiles[0].Island;
                Assert.Equal(all, row.Shown);
                var said = all.Select(toggle => SwitchIsland.Say(Toggles.Find(toggle)!.Name, toggle != Toggle.EnergySaver, Lit.Contains(toggle), note: null)).ToList();
                Assert.Equal(said.Count, said.Distinct(StringComparer.Ordinal).Count());
                Assert.All(all.Zip(said), each => Assert.Contains(Toggles.Find(each.First)!.Name, each.Second, StringComparison.Ordinal));
                Assert.Equal(S.WidgetSwitchOnTip(Toggles.Find(Toggle.Wifi)!.Name), said[Array.IndexOf(all, Toggle.Wifi)]);
                Assert.Equal(S.WidgetSwitchOffTip(Toggles.Find(Toggle.AirplaneMode)!.Name), said[Array.IndexOf(all, Toggle.AirplaneMode)]);

                // The pointer: each button's tooltip.
                var (_, plan) = Plan(folder, look, 1);
                var card = plan.Cards[0];
                var box = PopupPaint.Rect(0, 0, card.right - card.left, card.bottom - card.top);
                var style = FolderFlyout.StyleFor(1, look, FlyoutTheme.For(look));
                var buttons = row.LinePieces(box, style);
                Assert.Equal(said, buttons.Select(button => row.CardTip(ListFormCases.Centre(button.Box), box, style, WidgetSurface.List)?.Text));

                // The screen reader (§785): each button is a switch by its name, on or off, its tooltip its help.
                flyout.Show(gfx, look, 1f, new POINT { x = 1700, y = 1500 }, new RECT { right = 2400, bottom = 1500 }, Edge.Bottom, folder, FlyoutAlign.End);
                var line = flyout.UiaTreeNow().Root.Children[0];
                Assert.Equal(all.Select(toggle => Toggles.Find(toggle)!.Name), line.Children.Select(stop => stop.Name));
                Assert.Equal(said, line.Children.Select(stop => stop.Help));
                Assert.All(line.Children, stop => Assert.Equal(UiaRole.Button, stop.Role));
                Assert.All(line.Children, stop => Assert.Equal(UiaPattern.Toggle, stop.Pattern));
                Assert.Equal(all.Select(toggle => (bool?)Lit.Contains(toggle)), line.Children.Select(stop => stop.On));
                Assert.Equal(all.Select(toggle => toggle != Toggle.EnergySaver), line.Children.Select(stop => stop.Enabled));
            }
            finally
            {
                flyout.Hide();
                folder.Closed();
                folder.Dispose();
                ToggleSwitches.Source = null;
            }
        });
    }

    /// <summary>
    /// The row in every look, on what a folder's line stands on there: two on, one off, one this PC has not, one on, one
    /// off. toggle-looks-&lt;dark|light&gt;-&lt;100|150&gt;.png.
    /// </summary>
    [UiFact]
    public void TheTogglesInEveryLook() =>
        OnStaThread(gfx =>
        {
            ToggleSwitches.Source = Sample;
            var folder = Folder(gfx, Line(ListKind.Toggles, line => line.Toggles!.Shown = [Toggle.Wifi, Toggle.Bluetooth, Toggle.AirplaneMode, Toggle.EnergySaver, Toggle.NightLight, Toggle.DoNotDisturb]));
            try
            {
                _ = Plan(folder, LookFor(dark: true), 1);
                var row = (TogglesTile)folder.Tiles[0].Island;
                foreach (var scale in new[] { 1f, 1.5f })
                {
                    foreach (var dark in new[] { true, false })
                    {
                        var looks = MarketContrastTests.Looks().Where(each => each.Name.EndsWith(dark ? "-dark" : "-light", StringComparison.Ordinal)).ToList();
                        const int across = 4;
                        var (wide, pad, caption) = (MathF.Round(360 * scale), MathF.Round(16 * scale), MathF.Round(13 * scale));
                        var tall = row.ListHeight(wide, LineStyle(looks[0].Look, scale));
                        var cell = new Vector2(wide + pad, tall + (caption * 2) + pad);
                        Bitmap(pad + (across * cell.X), pad + (MathF.Ceiling(looks.Count / (float)across) * cell.Y), dc =>
                        {
                            var backdrop = dark ? new DXGI_RGBA(0.10f, 0.11f, 0.13f, 1) : new DXGI_RGBA(0.80f, 0.83f, 0.88f, 1);
                            dc->Clear(&backdrop);
                            var context = dc;
                            for (var at = 0; at < looks.Count; at++)
                            {
                                var style = LineStyle(looks[at].Look, scale);
                                var (x, y) = (pad + (at % across * cell.X), pad + (at / across * cell.Y));
                                PopupPaint.Text(context, gfx, looks[at].Name, caption, Weight.Regular, dark ? new DXGI_RGBA(1, 1, 1, 0.9f) : new DXGI_RGBA(0, 0, 0, 0.9f), x, y, wide);
                                var box = PopupPaint.Rect(x, y + (caption * 2), wide, tall);
                                var ground = GraphBackdrop.Grounds(style)[0];
                                PopupPaint.Fill(context, box, MathF.Round(8 * scale), new DXGI_RGBA(ground.R / 255f, ground.G / 255f, ground.B / 255f, 1));
                                row.PaintCard(context, box, style, WidgetSurface.List);
                            }
                        }, bitmap => Save(bitmap, Path.Combine(Pictures, $"toggle-looks-{(dark ? "dark" : "light")}-{scale * 100:0}.png")));
                    }
                }
            }
            finally
            {
                folder.Closed();
                folder.Dispose();
                ToggleSwitches.Source = null;
            }
        });
}
