using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Web.Models;

// Turkish labels for enums shown on screen.
public static class DisplayNames
{
    /// <summary>Turkish culture for numbers on screen: 2.850.000 and 1,5.</summary>
    public static readonly System.Globalization.CultureInfo Tr = new("tr-TR");

    public static string Of(PropertyType t) => t switch
    {
        PropertyType.Apartment => "Daire",
        PropertyType.House => "Müstakil Ev",
        PropertyType.Land => "Arsa",
        PropertyType.Field => "Tarla",
        PropertyType.Shop => "Dükkan",
        _ => t.ToString()
    };

    public static string Of(ListingType t) => t == ListingType.Sale ? "Satılık" : "Kiralık";

    public static string Of(PropertyStatus s) => s switch
    {
        PropertyStatus.Active => "Aktif",
        PropertyStatus.Optioned => "Opsiyonlu",
        PropertyStatus.Sold => "Satıldı",
        PropertyStatus.Rented => "Kiralandı",
        _ => s.ToString()
    };

    public static string Of(DamageStatus d) => d switch
    {
        DamageStatus.None => "Hasarsız",
        DamageStatus.Light => "Az hasarlı",
        DamageStatus.Moderate => "Orta hasarlı",
        DamageStatus.Heavy => "Ağır hasarlı",
        _ => "Bilinmiyor"
    };

    public static string Of(InfoSource s) => s switch
    {
        InfoSource.Document => "Belgeli",
        InfoSource.OwnerStatement => "Sahibinin beyanı",
        _ => "Kaynak yok"
    };

    public static string Of(HeatingType h) => h switch
    {
        HeatingType.None => "Yok",
        HeatingType.Stove => "Soba",
        HeatingType.NaturalGasCombi => "Doğalgaz kombi",
        HeatingType.Central => "Merkezi",
        HeatingType.FloorHeating => "Yerden ısıtma",
        HeatingType.AirConditioner => "Klima",
        _ => "Belirtilmedi"
    };

    // CSS class for the damage badge
    public static string BadgeClass(DamageStatus d) => d switch
    {
        DamageStatus.None => "badge-dmg-none",
        DamageStatus.Light => "badge-dmg-light",
        DamageStatus.Moderate => "badge-dmg-moderate",
        DamageStatus.Heavy => "badge-dmg-heavy",
        _ => "badge-dmg-unknown"
    };

    public static string StatusClass(PropertyStatus s) => s switch
    {
        PropertyStatus.Active => "badge-active",
        PropertyStatus.Optioned => "badge-rent",
        _ => "badge-dmg-unknown"
    };

    public static string Of(AppointmentStatus s) => s switch
    {
        AppointmentStatus.Planned => "Planlandı",
        AppointmentStatus.Done => "Yapıldı",
        AppointmentStatus.Cancelled => "İptal",
        _ => s.ToString()
    };

    public static string Of(AppointmentFeedback f) => f switch
    {
        AppointmentFeedback.Interested => "İlgileniyor",
        AppointmentFeedback.NotInterested => "İlgilenmiyor",
        AppointmentFeedback.MadeOffer => "Teklif verdi",
        _ => "Görüş yok"
    };

    public static string FeedbackClass(AppointmentFeedback f) => f switch
    {
        AppointmentFeedback.Interested => "badge-dmg-none",
        AppointmentFeedback.MadeOffer => "badge-rent",
        AppointmentFeedback.NotInterested => "badge-dmg-heavy",
        _ => "badge-dmg-unknown"
    };

    public static string AppointmentClass(AppointmentStatus s) => s switch
    {
        AppointmentStatus.Planned => "badge-sale",
        AppointmentStatus.Done => "badge-active",
        _ => "badge-dmg-unknown"
    };

    public static string Money(decimal? v) => v is decimal d ? d.ToString("N0", Tr) + " TL" : "—";

    /// <summary>"2.000.000 – 3.000.000 TL", "en fazla 3.000.000 TL" …</summary>
    public static string Range(decimal? min, decimal? max, string unit) => (min, max) switch
    {
        (null, null) => "Fark etmez",
        (decimal a, null) => $"en az {a.ToString("N0", Tr)} {unit}",
        (null, decimal b) => $"en fazla {b.ToString("N0", Tr)} {unit}",
        (decimal a, decimal b) => $"{a.ToString("N0", Tr)} – {b.ToString("N0", Tr)} {unit}"
    };
}
