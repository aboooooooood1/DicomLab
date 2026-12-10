using FellowOakDicom;

string folderPath = @"C:\Users\Administrator\Desktop\samples";

foreach(string filePath in Directory.EnumerateFiles(folderPath, "*.dcm"))
{
    Console.WriteLine(Path.GetFileName(filePath));
}


var scans = new List<ScanInfo>();

foreach (string filePath in Directory.EnumerateFiles(folderPath, "*.dcm"))
{
    try
    {
        var dicomFile = DicomFile.Open(filePath);
        var ds = dicomFile.Dataset;

        string patientName = ds.GetString(DicomTag.PatientName);
        string modality = ds.GetString(DicomTag.Modality);
        string studyDate = ds.GetString(DicomTag.StudyDate);
        string fileName = Path.GetFileName(filePath);

        scans.Add(new ScanInfo(fileName, patientName, modality, studyDate));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error reading DICOM file '{Path.GetFileName(filePath)}': {ex.Message}");

    }
}
Console.WriteLine($"Total DICOM files read: {scans.Count}");

foreach (var scan in scans.OrderBy(s => s.StudyDate))
{
    Console.WriteLine($"{scan.FileName} | {scan.PatientName} | {scan.Modality} | {scan.StudyDate}");
}

Console.WriteLine();
Console.WriteLine("MR only:");
foreach (var s in scans.Where(s => s.Modality == "MR"))
{
    Console.WriteLine($"{s.FileName} | {s.PatientName}");
}

record ScanInfo(string FileName, string PatientName, string Modality, string StudyDate);