using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;

namespace DeepSpaceAE.Tests;

public sealed class TargetBuildTests
{
    [Fact]
    public void BothManifestsAndAdapterMatchTargetBuild()
    {
        string Read(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "targets", name));
        using var target = JsonDocument.Parse(Read("target-build.json"));
        var version = target.RootElement.GetProperty("gameApplicationVersion").GetString();
        foreach (var name in new[] { "manifest.xml", "runtime.xml" })
        {
            var versions = XElement.Parse(Read(name)).Element("GameVersions")!.Elements("Version");
            Assert.Equal(version, Assert.Single(versions).Value);
        }
        var adapter = XElement.Parse(Read("DeepSpaceAE.GameAdapter.csproj"));
        var gate = adapter.Descendants("Error").Single(e => (string?)e.Attribute("Code") == "EAE004");
        var hash = target.RootElement.GetProperty("assemblyCSharpSha256").GetString()!;
        Assert.Equal($"'%(CheckedGameAssembly.FileHash)' != '{hash.ToUpperInvariant()}'", (string?)gate.Attribute("Condition"));
    }
}
