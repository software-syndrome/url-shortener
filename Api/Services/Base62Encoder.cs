using System.Text;

namespace UrlShortener.Services;

public static class Base62Encoder
{
    private const string Base62Chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const int CharCount = 62;

    public static string Encode(long number)
    {
        if (number < 0)
            throw new ArgumentOutOfRangeException(nameof(number), "Number must be non-negative.");

        if (number == 0)
            return Base62Chars[0].ToString();

        var result = new StringBuilder();

        while (number > 0)
        {
            var remainder = number % CharCount;
            // remainder always fits into int32
            result.Insert(0, Base62Chars[(int)remainder]);
            number /= CharCount;
        }

        return result.ToString();
    }
}