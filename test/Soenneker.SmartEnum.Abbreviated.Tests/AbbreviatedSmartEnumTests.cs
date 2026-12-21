using Soenneker.Tests.HostedUnit;

namespace Soenneker.SmartEnum.Abbreviated.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class AbbreviatedSmartEnumTests : HostedUnitTest
{
    public AbbreviatedSmartEnumTests(Host host) : base(host)
    {
    }

    [Test]
    public async System.Threading.Tasks.Task RegisteredOptionsRespectNameOrder()
    {
        var alpha = new TestOption("Alpha", 1, true);
        var zulu = new TestOption("Zulu", 2, false);
        TestOption.RegisterAbbreviationOptions([zulu, alpha]);
        await Assert.That(TestOption.FromAbbreviation("alpha").Value).IsEqualTo(1);
    }
}
