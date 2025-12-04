using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace KtuStajApp.Models
{
    [Table("Ogrenciler")]
    public class Ogrenciler
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [DisplayName("E-Posta"), // ekranda gözükecek isim
            Required(ErrorMessage = "{0} alanı gereklidir."), // boş geçilemez
            StringLength(70, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")] // karakter sınırı
        public string Mail { get; set; }

        [DisplayName("Şifre"), 
            Required(ErrorMessage = "{0} alanı gereklidir."), 
            StringLength(15, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string Sifre { get; set; }

        [DisplayName("Ad"),
            StringLength(25, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string Ad { get; set; }

        [DisplayName("Soyad"),
            StringLength(25, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string Soyad { get; set; }

        [DisplayName("Numara")]
        public int Numara { get; set; }

        [DisplayName("Öğretim")]
        public string Ogretim { get; set; }

        [DisplayName("Kabul Edilen Toplam Gün")]
        public int KabulEdilmisGun { get; set; }

        [DisplayName("Is Admin")]
        public bool isAdmin { get; set; }

        public virtual List<Stajlar> Stajlar { get; set; }
    }
}