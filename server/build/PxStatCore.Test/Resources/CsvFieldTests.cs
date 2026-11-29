using PxStat.Resources;
using Xunit;

namespace PxStatCore.Test
{
    public class CsvFieldTests
    {
        [Theory]
        [InlineData("Jobs labelled \"A,B\"", "\"", "\"Jobs labelled \"\"A,B\"\"\"")]
        [InlineData("Region \"group\"", "\"", "\"Region \"\"group\"\"\"")]
        [InlineData("42", "\"", "\"42\"")]
        [InlineData(null, "\"", "\"\"")]
        [InlineData("Jobs labelled \"A,B\"", "", "Jobs labelled \"A,B\"")]
        public void FormatPreservesFieldContents(string value, string quote, string expected)
        {
            Assert.Equal(expected, CsvField.Format(value, quote));
        }
    }
}
