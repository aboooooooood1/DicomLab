using DicomLab;
using FellowOakDicom;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Runtime.Intrinsics.Arm;

string folderPath = @"C:\Users\Administrator\Desktop\samples";

using var db = new AppDbContext();
db.Database.EnsureCreated();

Console.WriteLine(Path.GetFullPath("scansStage3.db"));

var scans = new List<ScanInfo>();

foreach (string filePath in Directory.EnumerateFiles(folderPath, "*.dcm"))
{
    try
    {
        var dicomFile = DicomFile.Open(filePath);
        var ds = dicomFile.Dataset;

        var sopInstanceUid = ds.GetSingleValueOrDefault<string>(DicomTag.SOPInstanceUID, "");
        Console.WriteLine($"SOP Instance UID: {sopInstanceUid}");

        string patientName = ds.GetString(DicomTag.PatientName);
        string modality = ds.GetString(DicomTag.Modality);
        string studyDate = ds.GetString(DicomTag.StudyDate);
        string fileName = Path.GetFileName(filePath);

        scans.Add(new ScanInfo(fileName, patientName, modality, studyDate, sopInstanceUid));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error reading DICOM file '{Path.GetFileName(filePath)}': {ex.Message}");
    }
}
Console.WriteLine($"Total DICOM files read: {scans.Count}");

var seenUids = db.Scans.Select(row => row.SopInstanceUid).ToHashSet();

foreach(var scan in scans)
{
    if(string.IsNullOrEmpty(scan.SopInstanceUid))
    {
        Console.WriteLine($"Skipping scan with empty SOP Instance UID: {scan.FileName}");
        continue;
    }
    if(!seenUids.Add(scan.SopInstanceUid))
    {
        continue;
    }
    db.Scans.Add(new ScanEntity { FileName = scan.FileName, SopInstanceUid = scan.SopInstanceUid, PatientName = scan.PatientName, Modality = scan.Modality, StudyDate = scan.StudyDate });
}
var add = db.SaveChanges();
Console.WriteLine($"Added {add} new scans to the database.");
Console.WriteLine($"Total rows in DB: {db.Scans.Count()}");

foreach (var scan in scans.OrderBy(s => s.StudyDate))
{
    Console.WriteLine($"{scan.FileName} | {scan.PatientName} | {scan.Modality} | {scan.StudyDate}");
}

//Console.WriteLine();
//Console.WriteLine("MR only:");
//foreach (var s in scans.Where(s => s.Modality == "MR"))
//{
//    Console.WriteLine($"{s.FileName} | {s.PatientName}");
//}

record ScanInfo(string FileName, string PatientName, string Modality, string StudyDate,string SopInstanceUid);

