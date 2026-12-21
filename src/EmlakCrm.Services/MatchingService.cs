using EmlakCrm.Data;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Services;

public record PropertyMatch(Property Property, MatchResult Result, AppointmentFeedback? LastFeedback);
public record RequestMatch(CustomerRequest Request, MatchResult Result);

/// <summary>Runs <see cref="RequestMatcher"/> against the database in both directions.</summary>
public class MatchingService
{
    private readonly AppDbContext _db;

    public MatchingService(AppDbContext db) => _db = db;

    /// <summary>Properties that fit a request. Ones the client already said "not interested" to go last.</summary>
    public async Task<List<PropertyMatch>> FindPropertiesAsync(CustomerRequest request)
    {
        // Cheap filters run in SQL, the rest in RequestMatcher.
        var candidates = await _db.Properties
            .Include(p => p.Neighborhood).ThenInclude(n => n.District)
            .Include(p => p.Building)
            .Include(p => p.ApartmentDetail)
            .Where(p => p.OfficeId == request.OfficeId
                     && p.Status == PropertyStatus.Active
                     && p.ListingType == request.ListingType)
            .ToListAsync();

        var feedback = await _db.Appointments
            .Where(a => a.PersonId == request.PersonId && a.Feedback != AppointmentFeedback.None)
            .OrderByDescending(a => a.StartsAt)
            .Select(a => new { a.PropertyId, a.Feedback })
            .ToListAsync();
        var lastFeedback = feedback
            .GroupBy(f => f.PropertyId)
            .ToDictionary(g => g.Key, g => g.First().Feedback);

        return candidates
            .Select(p => new PropertyMatch(p, RequestMatcher.Evaluate(request, p),
                lastFeedback.TryGetValue(p.Id, out var fb) ? fb : null))
            .Where(m => m.Result.IsMatch)
            .OrderBy(m => m.LastFeedback == AppointmentFeedback.NotInterested)
            .ThenBy(m => m.Result.Notes.Count)
            .ThenBy(m => m.Property.ListPrice)
            .ToList();
    }

    /// <summary>Open requests that a property fits — "who should I call about this listing?"</summary>
    public async Task<List<RequestMatch>> FindRequestsAsync(Property property)
    {
        var requests = await _db.CustomerRequests
            .Include(r => r.Person)
            .Include(r => r.District)
            .Where(r => r.OfficeId == property.OfficeId && r.IsOpen && r.ListingType == property.ListingType)
            .ToListAsync();

        return requests
            .Select(r => new RequestMatch(r, RequestMatcher.Evaluate(r, property)))
            .Where(m => m.Result.IsMatch)
            .OrderBy(m => m.Result.Notes.Count)
            .ToList();
    }
}
