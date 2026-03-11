using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AppOrase.Models
{
    public class Tara
    {
        [Key]
        public int CodTara { get; set; } 
        [Required]
        public string Denumire { get; set; } = string.Empty;
        [Required]
        public string Continent { get; set; } = string.Empty;
    }
}
