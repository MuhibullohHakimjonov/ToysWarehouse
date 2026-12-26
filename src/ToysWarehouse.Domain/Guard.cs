namespace ToysWarehouse.Domain;

/// <summary>Validation rules shared by the entity builders.</summary>
internal static class Guard
{
    public static string NotBlank(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{field} must not be empty.");
        }

        return value.Trim();
    }

    public static T Positive<T>(T value, string field) where T : struct, IComparable<T>
    {
        if (value.CompareTo(default) <= 0)
        {
            throw new ArgumentException($"{field} must be greater than zero, but was {value}.");
        }

        return value;
    }

    public static T NotNegative<T>(T value, string field) where T : struct, IComparable<T>
    {
        if (value.CompareTo(default) < 0)
        {
            throw new ArgumentException($"{field} must not be negative, but was {value}.");
        }

        return value;
    }
}
