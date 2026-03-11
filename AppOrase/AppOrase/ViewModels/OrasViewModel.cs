using System;
using System.Collections.Generic;
using System.Text;

namespace AppOrase.ViewModels
{
    public class OrasViewModel
    {
        public int CodOras { get; set; }
        public string Denumire { get; set; } = string.Empty;
        public int NumarulLocuitori { get; set; }
        public string NumarulLocuitoriFormatted => NumarulLocuitori.ToString("N0");
        public string? DenumireTara { get; set; }
    }
}
