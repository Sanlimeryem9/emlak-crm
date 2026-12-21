using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Web.Models;

// Turkish labels for enums shown on screen.
public static class DisplayNames
{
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
}
