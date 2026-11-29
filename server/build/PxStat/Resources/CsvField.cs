namespace PxStat.Resources
{
    internal static class CsvField
    {
        internal static string Format(string value, string quote)
        {
            if (string.IsNullOrEmpty(quote))
                return value;

            return quote + value?.Replace(quote, quote + quote) + quote;
        }
    }
}
