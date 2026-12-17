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
}
