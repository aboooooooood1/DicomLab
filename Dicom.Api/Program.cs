using DicomLab;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Scans")));

var app = builder.Build();

app.MapGet("/", () => "Dicom API");

app.MapGet("/scans", async (AppDbContext db,string ? name,string ? modality) =>
{
    var query = db.Scans.AsNoTracking();

    if(!string.IsNullOrWhiteSpace(name))
    {
        query = query.Where(scan => scan.FileName.Contains(name));
    }
    if(!string.IsNullOrWhiteSpace(modality))
    {
        var requestedModality = modality.Trim().ToUpperInvariant();
        query = query.Where(scan => scan.Modality == requestedModality);
    }

    return await query.Select(scan => new { scan.FileName, scan.PatientName, scan.Modality, scan.StudyDate }).ToListAsync();
});

app.Run();
