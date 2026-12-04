using System.Globalization;
using HashGeneratorV3.Core.Utilities;

namespace HashGeneratorV3.Tests;

public class ByteSizeTests
{
    [Theory]
    [InlineData(0, "0 B")]
    [InlineData(999, "999 B")]
    [InlineData(1024, "1.0 KB")]
    [InlineData(1536, "1.5 KB")]
    [InlineData(1048576, "1.0 MB")]
    [InlineData(5368709120, "5.0 GB")]
    [InlineData(-5, "0 B")]
    public void Format_UsesBinaryUnits(long bytes, string expected) =>
        Assert.Equal(expected, ByteSize.Format(bytes, CultureInfo.InvariantCulture));
}
