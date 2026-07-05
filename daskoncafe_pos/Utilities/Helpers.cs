namespace daskoncafe_pos.Utilities;

public class CurrencyFormatter
{
    // Allow runtime updates to the default currency (seeded to LKR)
    public static string DefaultCurrency { get; set; } = "LKR";
    public static string Format(decimal amount) => $"{DefaultCurrency} {amount:F2}";
    public static string FormatCurrency(decimal amount, string currency = "LKR") =>
        currency switch
        {
            "USD" => $"${amount:F2}",
            "EUR" => $"€{amount:F2}",
            "GBP" => $"£{amount:F2}",
            _ => $"{currency} {amount:F2}"
        };
}

public class DateTimeHelper
{
    public static string FormatTime(DateTime dateTime) => dateTime.ToString("HH:mm:ss");
    public static string FormatDate(DateTime dateTime) => dateTime.ToString("yyyy-MM-dd");
    public static string FormatDateTime(DateTime dateTime) => dateTime.ToString("yyyy-MM-dd HH:mm:ss");
}

public class ValidationHelper
{
    public static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public static bool IsValidPhoneNumber(string phoneNumber) =>
        !string.IsNullOrWhiteSpace(phoneNumber) && phoneNumber.All(char.IsDigit);

    public static bool IsPositiveDecimal(decimal value) => value > 0;
}
