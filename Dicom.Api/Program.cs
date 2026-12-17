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

// app.MapGet("/", () => "Api is running.");

var dataFolder = "C:\\Users\\Administrator\\Desktop\\samples";

var files = Directory.EnumerateFiles(dataFolder, "*.dcm").ToDictionary(p => Path.GetFileName(p), p => p);

app.MapGet("/api/images/{id}",(string id) =>
{
    if (!files.TryGetValue(id, out var filePath) || !File.Exists(filePath))
    {
        return Results.NotFound();
    }
    var d = DicomFile.Open(filePath);
    return Results.File(RenderPng(d.Dataset,40,400), "image/png");
});

app.MapGet("/api/anonymize/{id}", (string id) =>
{
    if (!files.TryGetValue(id, out var filePath) || !File.Exists(filePath))
    {
        return Results.NotFound();
    }

    var d = DicomFile.Open(filePath);
    var ds = d.Dataset;

    ds.AddOrUpdate(DicomTag.PatientName, "ANONYMIZED");
    ds.AddOrUpdate(DicomTag.PatientID, "ANONYMIZED");
    ds.AddOrUpdate(DicomTag.PatientBirthDate, "19000101");
    ds.AddOrUpdate(DicomTag.InstitutionName, "ANONYMIZED");
    ds.AddOrUpdate(DicomTag.InstitutionAddress, "ANONYMIZED");
    ds.AddOrUpdate(DicomTag.StudyDate, "19000101");
    ds.AddOrUpdate(DicomTag.SeriesDate, "19000101");
    ds.AddOrUpdate(DicomTag.StudyTime, "000000");
    ds.AddOrUpdate(DicomTag.SeriesTime, "000000");

    var ms = new MemoryStream();
    d.Save(ms);
    ms.Position = 0;

    var name = "anon-" + Path.GetFileNameWithoutExtension(id) + ".dcm";
    return Results.File(ms, "application/dicom", name);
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


static byte[] RenderPng(DicomDataset fds, double wc, double ww)
{
    var pd = DicomPixelData.Create(fds);
    int n = pd.Width * pd.Height;

    double slope = fds.GetSingleValueOrDefault<double>(DicomTag.RescaleSlope, 1.0);
    double intercept = fds.GetSingleValueOrDefault<double>(DicomTag.RescaleIntercept, 0.0);

    double lo = wc - ww / 2;
    double hi = wc + ww / 2;

    var gray = new byte[n];

    if (pd.BitsAllocated == 8)
    {
        var px = fds.GetValues<byte>(DicomTag.PixelData);
        lo = 0;
        hi = 255;

        for (int i = 0; i < n; i++)
        {
            double hu = px[i] * slope + intercept;
            gray[i] = (byte)(Math.Clamp((hu - lo) / (hi - lo), 0, 1) * 255);
        }
    }
    else
    {
        var px = fds.GetValues<ushort>(DicomTag.PixelData);

        for (int i = 0; i < n; i++)
        {
            double hu = px[i] * slope + intercept;
            gray[i] = (byte)(Math.Clamp((hu - lo) / (hi - lo), 0, 1) * 255);
        }
    }

    using var img = Image.LoadPixelData<L8>(gray, pd.Width, pd.Height);
    using var ms = new MemoryStream();
    img.SaveAsPng(ms);
    return ms.ToArray();
}


app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
