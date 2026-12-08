using FellowOakDicom;

var file = DicomFile.Open("CT_small.dcm");
var ds = file.Dataset;

Console.WriteLine(ds.GetString(DicomTag.PatientName));
Console.WriteLine(ds.GetString(DicomTag.StudyDate));
Console.WriteLine(ds.GetString(DicomTag.Modality));
Console.WriteLine(ds.GetSingleValue<ushort>(DicomTag.Rows));
Console.WriteLine(ds.GetSingleValue<ushort>(DicomTag.Columns));