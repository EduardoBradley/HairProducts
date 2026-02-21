using System.Globalization;

namespace HairProducts.Web.Configuration;

internal static class Constants
{
    public readonly static CultureInfo CultureInfoMX = new CultureInfo("es-MX");
    public const string Audit = nameof(Audit);

    public const string PhoneFormat = "0000000000";
    public const string DateFormat = "yyyy-MM-dd";
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm";
    public const string CurrencyIntFormat = "C0";
    public const string CurrencyDecimalFormat = "C2";
    public const string CurrencyDecimalLongFormat = "C4";
    public const decimal DefaultFeeMoney = 99999m;
    public const string PercentageFormat = "P2";
}
