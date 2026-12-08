using System.Collections.Generic;
using NUnit.Framework;

public class NpcRegistryTests
{
    [SetUp]
    public void SetUp() => NpcRegistry.Clear();

    [TearDown]
    public void TearDown() => NpcRegistry.Clear();

    [Test]
    public void CountOf_CountsOnlyThatRole()
    {
        NpcRegistry.Register("Mom", "Mom", NpcRole.Family, "Home");
        NpcRegistry.Register("Tanaka", "Mr. Tanaka", NpcRole.Townsperson, "");
        NpcRegistry.Register("Ken", "Ken", NpcRole.Townsperson, "");

        Assert.AreEqual(1, NpcRegistry.CountOf(NpcRole.Family));
        Assert.AreEqual(2, NpcRegistry.CountOf(NpcRole.Townsperson));
    }

    [Test]
    public void Register_SameIdTwice_Overwrites()
    {
        NpcRegistry.Register("Ken", "Ken", NpcRole.Townsperson, "");
        NpcRegistry.Register("Ken", "Kenta", NpcRole.Townsperson, "");

        Assert.AreEqual(1, NpcRegistry.Count);
        Assert.AreEqual("Kenta", NpcRegistry.NameOf("Ken"));
    }

    [Test]
    public void Register_EmptyId_Ignored()
    {
        NpcRegistry.Register("", "Nobody", NpcRole.Townsperson, "");
        NpcRegistry.Register(null, "Nobody", NpcRole.Townsperson, "");

        Assert.AreEqual(0, NpcRegistry.Count);
    }

    [Test]
    public void NameOf_UnknownId_ReturnsId()
    {
        Assert.AreEqual("Ghost", NpcRegistry.NameOf("Ghost"));
    }

    [Test]
    public void FreeGiversShuffled_ReturnsOnlyThatRole()
    {
        // No QuestManager in EditMode, so nobody counts as busy
        NpcRegistry.Register("Mom", "Mom", NpcRole.Family, "Home");
        NpcRegistry.Register("Tanaka", "Mr. Tanaka", NpcRole.Townsperson, "");
        NpcRegistry.Register("Ken", "Ken", NpcRole.Townsperson, "");

        List<string> free = NpcRegistry.FreeGiversShuffled(NpcRole.Townsperson);

        CollectionAssert.AreEquivalent(new[] { "Tanaka", "Ken" }, free);
    }

    [Test]
    public void Clear_ForgetsEveryone()
    {
        NpcRegistry.Register("Ken", "Ken", NpcRole.Townsperson, "");

        NpcRegistry.Clear();

        Assert.AreEqual(0, NpcRegistry.Count);
    }
}
