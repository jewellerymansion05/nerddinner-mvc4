using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NerdDinner.Models;

namespace NerdDinner.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly NerdDinnerContext db;
    public SearchController(NerdDinnerContext context) => db = context;

    [HttpGet]
    public async Task<IEnumerable<JsonDinner>> SearchByLocation(double latitude, double longitude)
    {
        var latMin = latitude - 0.02;
        var latMax = latitude + 0.02;
        var lonMin = longitude - 0.02;
        var lonMax = longitude + 0.02;
        var dinners = await db.Dinners.Include(d => d.RSVPs)
            .Where(d => d.Latitude >= latMin && d.Latitude <= latMax && d.Longitude >= lonMin && d.Longitude <= lonMax)
            .ToListAsync();
        return dinners
            .Where(d => DistanceKm(latitude, longitude, d.Latitude, d.Longitude) < 2)
            .OrderBy(d => DistanceKm(latitude, longitude, d.Latitude, d.Longitude))
            .Select(JsonDinnerFromDinner);
    }

    [HttpGet("place")]
    [HttpGet]
    public async Task<IEnumerable<JsonDinner>> SearchByPlaceNameOrZip(string location)
    {
        if (string.IsNullOrWhiteSpace(location)) return Array.Empty<JsonDinner>();
        var dinners = await db.Dinners.Include(d => d.RSVPs)
            .Where(d => d.Address.Contains(location) || d.Country.Contains(location) || d.Title.Contains(location))
            .OrderByDescending(d => d.EventDate)
            .ToListAsync();
        return dinners.Select(JsonDinnerFromDinner);
    }

    [HttpPost]
    public async Task<IEnumerable<JsonDinner>> GetMostPopularDinners([FromQuery] int limit = 10)
    {
        limit = Math.Clamp(limit, 1, 100);
        var dinners = await db.Dinners.Include(d => d.RSVPs)
            .Where(d => d.EventDate >= DateTime.Now)
            .OrderByDescending(d => d.RSVPs.Count)
            .Take(limit)
            .ToListAsync();
        return dinners.Select(JsonDinnerFromDinner);
    }

    private static JsonDinner JsonDinnerFromDinner(Dinner d) => new()
    {
        DinnerID = d.DinnerID,
        EventDate = d.EventDate,
        Latitude = d.Latitude,
        Longitude = d.Longitude,
        Title = d.Title,
        Description = d.Description,
        RSVPCount = d.RSVPs.Count,
        Url = d.DinnerID.ToString()
    };

    private static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double r = 6371;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2))
            * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return 2 * r * Math.Asin(Math.Sqrt(a));
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180;
}

public class JsonDinner
{
    public int DinnerID { get; set; }
    public DateTime EventDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Description { get; set; } = string.Empty;
    public int RSVPCount { get; set; }
    public string Url { get; set; } = string.Empty;
}
