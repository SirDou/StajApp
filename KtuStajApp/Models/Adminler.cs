using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace KtuStajApp.Models
{
    [Table("Adminler")]
    public class Adminler
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [DisplayName("E-Posta"),
            Required(ErrorMessage = "{0} alanı gereklidir."),
            StringLength(70, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string Mail { get; set; }

        [DisplayName("Şifre"),
            Required(ErrorMessage = "{0} alanı gereklidir."),
            StringLength(25, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string Sifre { get; set; }

        [DisplayName("Ad"),
            StringLength(25, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string Ad { get; set; }

        [DisplayName("Soyad"),
            StringLength(25, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string Soyad { get; set; }

        [DisplayName("Is Admin")]
        public bool isAdmin { get; set; }

        public virtual List<Stajlar> Stajlar { get; set; }
    }
}