using NUnit.Framework;

public class PhoneCallTests
{
    [Test]
    public void Initial_SkipsHonorificO() => Assert.AreEqual("母", PhoneCall.Initial("お母さん"));

    [Test]
    public void Initial_LatinNameIsUpperCase() => Assert.AreEqual("M", PhoneCall.Initial("mom"));

    [Test]
    public void Initial_SingleO_KeepsIt() => Assert.AreEqual("お", PhoneCall.Initial("お"));

    [Test]
    public void Initial_Empty() => Assert.AreEqual("", PhoneCall.Initial(""));
}
