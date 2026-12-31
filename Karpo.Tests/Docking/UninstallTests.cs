// Karpo's own uninstall (§809): the page it opens (Karpo.Core\UninstallPlan.cs), and what it deletes and what it never does.

using Karpo.Core;
using Karpo.Dock;

namespace Karpo.Tests.Docking;

public sealed class UninstallTests
{
    /// <summary>The site's own addresses (karpo.app, src/pages/[lang]/goodbye.astro): small letters, English at the root.</summary>
    [Theory]
    [InlineData("en", "1.0.7", "https://karpo.app/goodbye/?v=1.0.7")]
    [InlineData("de", "1.0.7", "https://karpo.app/de/goodbye/?v=1.0.7")]
    [InlineData("pt-BR", "1.0.7", "https://karpo.app/pt-br/goodbye/?v=1.0.7")]
    [InlineData("zh-Hant", " ", "https://karpo.app/zh-hant/goodbye/?v=unknown")]
    [InlineData("en", "1&x=2", "https://karpo.app/goodbye/?v=1%26x%3D2")]
    public void The_goodbye_page_is_in_Karpo_s_language_and_told_the_version(string language, string version, string address) =>
        Assert.Equal(address, UninstallPlan.Goodbye(language, version));

    [Fact]
    public void Only_a_full_path_to_a_folder_called_Karpo_is_deleted()
    {
        string[] roots = [@"C:\Users\a\AppData\Roaming\Karpo", @"C:\Users\a\AppData\Local\Karpo"];
        Assert.Equal(roots, UninstallPlan.Folders(roots));
        Assert.Equal(roots[..1], UninstallPlan.Folders(roots[0], roots[0].ToUpperInvariant().Replace("KARPO", "Karpo", StringComparison.Ordinal)));
        Assert.Empty(UninstallPlan.Folders(
            "", "Karpo", @"\Karpo", @"C:Karpo", @"C:\", @"C:\Karpo", @"C:\Users\a\AppData\Roaming", @"C:\Users\a\Karpo\", @"C:\Users\a\x\..\Karpo", @"C:\Users\a\Karpo\local"));
    }

    /// <summary>A file held open stays and keeps none of the others; a link goes and what it leads to stays.</summary>
    [Fact]
    public void What_can_be_deleted_goes_and_a_link_s_target_stays()
    {
        var root = Directory.CreateTempSubdirectory("karpo-uninstall-").FullName;
        try
        {
            var (folder, other) = (Path.Combine(root, "Karpo"), Path.Combine(root, "other"));
            Directory.CreateDirectory(Path.Combine(folder, "a", "b"));
            Directory.CreateDirectory(other);
            File.WriteAllText(Path.Combine(other, "kept.txt"), "");
            File.WriteAllText(Path.Combine(folder, "config.json"), "");
            File.WriteAllText(Path.Combine(folder, "a", "b", "cache"), "");
            var held = Path.Combine(folder, "a", "held");
            Junction(Path.Combine(folder, "link"), other);
            using (new FileStream(held, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                Uninstalling.Delete(folder);
                Assert.Equal([held], Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories));
                Assert.Equal([Path.Combine(folder, "a")], Directory.EnumerateDirectories(folder, "*", SearchOption.AllDirectories));
            }
            Uninstalling.Delete(folder);
            Assert.False(Directory.Exists(folder));
            Assert.True(File.Exists(Path.Combine(other, "kept.txt")));
            Uninstalling.Delete(folder);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>A junction, which needs no right a symbolic link does.</summary>
    private static void Junction(string link, string target)
    {
        using var made = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/c mklink /J \"{link}\" \"{target}\"") { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true })!;
        made.WaitForExit();
        Assert.Equal(0, made.ExitCode);
    }
}
