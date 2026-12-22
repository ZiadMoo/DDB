namespace DDB.Utilities;

/// <summary>
/// Helper class for DateTime handling with CockroachDB/PostgreSQL compatibility.
/// CockroachDB only accepts UTC (offset 0) for timestamp with time zone columns.
/// </summary>
public static class DateTimeHelper
{
    /// <summary>
    /// Converts a DateTimeOffset to UTC, ensuring CockroachDB compatibility.
    /// </summary>
    /// <param name="dateTime">The DateTimeOffset to convert</param>
    /// <returns>A DateTimeOffset in UTC</returns>
    public static DateTimeOffset ToUtcForDatabase(this DateTimeOffset dateTime)
    {
        return dateTime.ToUniversalTime();
    }

    /// <summary>
    /// Gets the current UTC time as DateTimeOffset, suitable for database storage.
    /// </summary>
    public static DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
