using System;
using System.Collections.Generic;
using System.Text;

namespace DicomLab
{
    public class ScanEntity
    {
        public int id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string Modality { get; set; } = string.Empty;
        public string StudyDate { get; set; } = string.Empty;
       
        public string SopInstanceUid { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
    }
}
