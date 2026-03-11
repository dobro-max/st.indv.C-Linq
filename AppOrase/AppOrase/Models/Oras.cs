using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AppOrase.Models
{
    public class Oras
    {
        [Key]
        public int CodOras { get; set; }
        [Required]
        public string Denumire { get; set; } = string.Empty;
        public int NumarulLocuitori { get; set; }
        public int CodTara { get; set; }  
        public Tara? Tara { get; set; }  
    }
}
