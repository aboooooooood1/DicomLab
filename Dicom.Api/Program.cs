using DicomLab;
using Microsoft.EntityFrameworkCore;
using FellowOakDicom;
using FellowOakDicom.Imaging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Scans")));

var app = builder.Build();

app.MapGet("/", () => "Api is running.");

var datafolder = AppContext.BaseDirectory;
var files = new Dictionary<string, string>
{
    ["ct"] = Path.Combine(datafolder,"CT_small.dcm")
};


app.MapGet("/api/images/{id}",(string id) =>
{
    if (!files.TryGetValue(id, out var filePath) || !File.Exists(filePath))
    {
        return Results.NotFound();
    }
    var d = DicomFile.Open(filePath);
    return Results.File(RenderPng(d.Dataset,40,400), "image/png");
});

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

static byte[] RenderPng(DicomDataset fds,double wc,double ww)
{
    var pd = DicomPixelData.Create(fds);
    var pixels = fds.GetValues<ushort>(DicomTag.PixelData);

    double lo = wc - ww / 2;
    double hi = wc + ww / 2;

    var gray = new byte[pixels.Length];

    double slope = fds.GetSingleValueOrDefault<double>(DicomTag.RescaleSlope, 1.0);
    double intercept = fds.GetSingleValueOrDefault<double>(DicomTag.RescaleIntercept, 0.0);

    for (int i = 0; i < pixels.Length; i++)
    {
        double hu = pixels[i] * slope + intercept;
        double v = (hu - lo) / (hi - lo);
        v = Math.Clamp(v, 0, 1);
        gray[i] = (byte)(v * 255);
    }

    using var img = Image.LoadPixelData<L8>(gray, pd.Width, pd.Height);
    using var ms = new MemoryStream();
    img.SaveAsPng(ms);
    return ms.ToArray();
}


app.Run();
