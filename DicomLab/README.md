# DicomLab

A DICOM anonymization tool built with .NET and fo-dicom, as a learn-by-building project.

## Why

A medical image is not just a picture. Every DICOM file carries a header full of metadata:
the patient's name and ID, birth date, the institution, the scanner, and the exact time of the exam.
That is what makes medical images hard to share: to hand a study to a researcher, you first have to
remove everything that identifies the patient, and you cannot remove what you cannot find.

DicomLab is my attempt to build that tool, one small stage at a time:

- import a folder of DICOM files
- index their tags in a database
- review the studies
- strip the identifying fields and export clean copies

## Status

- [x] **Stage 1** - read a single `.dcm` file with fo-dicom and print five tags
- [ ] Stage 2 - scan a whole folder, filter and sort with LINQ
- [ ] Stage 3 - import into SQLite with EF Core, no duplicate studies
- [ ] Stage 4 - a Web API to search studies
- [ ] Stage 5 - read pixel data, render PNG thumbnails, apply windowing
- [ ] Stage 6 - a small HTML page to browse the images
- [ ] Stage 7 - anonymization and clean export
- [ ] Stage 8 - deploy to a free host

## Stage 1

`Program.cs` opens one DICOM file and prints:

| Tag | Meaning |
| --- | --- |
| `PatientName` | the patient's name |
| `StudyDate` | the date of the exam |
| `Modality` | the type of scanner (CT, MR, ...) |
| `Rows`, `Columns` | image size in pixels |

Run it with:

```bash
dotnet run
```

The file has to sit next to the executable, so its properties in Visual Studio must be
**Copy to Output Directory: Copy if newer**.

## Sample data

`CT_small.dcm` is a public CT sample with every identifying field replaced
(name, ID, birth date, institution, dates, UIDs) and the private tags removed.
No real patient data is used in this repository.

## Tech

.NET 10 · C# · fo-dicom
