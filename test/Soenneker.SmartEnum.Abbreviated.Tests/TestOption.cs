namespace Soenneker.SmartEnum.Abbreviated.Tests;

internal sealed class TestOption(string name, int value, bool ignoreCase)
    : AbbreviatedSmartEnum<TestOption>(name, value, name, ignoreCase: ignoreCase);
