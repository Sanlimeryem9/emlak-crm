using EmlakCrm.Domain.Entities;
using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Services;

/// <summary>Result of comparing one property with one customer request.</summary>
public record MatchResult(bool IsMatch, IReadOnlyList<string> Notes)
{
    public static readonly MatchResult NoMatch = new(false, Array.Empty<string>());
}

/// <summary>
/// Decides whether a property fits what a customer is looking for.
/// Pure logic with no database access, so it is easy to unit test.
/// </summary>
public static class RequestMatcher
{
    /// <summary>Listings up to this much over budget are still shown, since prices are negotiable.</summary>
    public const decimal NegotiationMargin = 0.10m;

    public static MatchResult Evaluate(CustomerRequest request, Property property)
    {
        if (!request.IsOpen || property.Status != PropertyStatus.Active) return MatchResult.NoMatch;
        if (property.ListingType != request.ListingType) return MatchResult.NoMatch;
        if (request.PropertyType is { } type && property.Type != type) return MatchResult.NoMatch;
        if (request.DistrictId is { } districtId && property.Neighborhood?.DistrictId != districtId) return MatchResult.NoMatch;

        var notes = new List<string>();

        // Price: a little over budget is still a candidate (pazarlık payı).
        if (request.MinPrice is { } min && property.ListPrice < min) return MatchResult.NoMatch;
        if (request.MaxPrice is { } max && property.ListPrice > max)
        {
            if (property.ListPrice > max * (1 + NegotiationMargin)) return MatchResult.NoMatch;
            var over = (property.ListPrice - max) / max * 100;
            notes.Add($"Bütçenin %{over:0} üstünde (pazarlık payı)");
        }

        if (request.MinAreaM2 is { } area && property.AreaM2 < area) return MatchResult.NoMatch;

        if (request.MinRoomCount is { } rooms)
        {
            if (property.ApartmentDetail is null || property.ApartmentDetail.RoomCount < rooms) return MatchResult.NoMatch;
        }

        // Earthquake filters. Unknown damage never counts as safe.
        var building = property.Building;
        if (request.OnlyUndamaged && building is not null &&
            building.DamageStatus is not (DamageStatus.None or DamageStatus.Light))
            return MatchResult.NoMatch;

        if (request.OnlyDocumentedDamage && building is not null && building.DamageInfoSource != InfoSource.Document)
            return MatchResult.NoMatch;

        if (request.OnlyBuiltAfter2018)
        {
            if (building is null) return MatchResult.NoMatch;
            var newCode = building.BuiltUnder2018Code || building.ConstructionYear >= 2019;
            if (!newCode) return MatchResult.NoMatch;
        }

        if (building is not null && building.DamageStatus != DamageStatus.Unknown && building.DamageInfoSource != InfoSource.Document)
            notes.Add("Hasar bilgisi belgeli değil");

        return new MatchResult(true, notes);
    }
}
