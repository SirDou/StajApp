using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace KtuStajApp.Models
{
    [Table("Stajlar")]
    public class Stajlar
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [DisplayName("Kurum Adı"),
            Required(ErrorMessage = "{0} alanı gereklidir."),
            StringLength(100, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string KurumAdi { get; set; }

        [DisplayName("Şehir"),
            Required(ErrorMessage = "{0} alanı gereklidir."),
            StringLength(30, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır.")]
        public string Sehir { get; set; }

        [DisplayName("Başlama Tarihi"),
            Required(ErrorMessage = "{0} alanı gereklidir."),
            Column(TypeName = "datetime2")]
        public DateTime? BaslamaTarihi { get; set; }

        [DisplayName("Bitiş Tarihi"),
            Required(ErrorMessage = "{0} alanı gereklidir."),
            Column(TypeName = "datetime2")]
        public DateTime? BitisTarihi { get; set; }

        [DisplayName("Staj Yapılacak Gün"),
            Required(ErrorMessage = "{0} alanı gereklidir."),
            Range(15, 40, ErrorMessage = "Staj günü {1} ile {2} arasında olmalıdır.")]
        public int ToplamGun { get; set; }

        [DisplayName("Sınıf Bilgisi"),
            Required(ErrorMessage = "{0} alanı gereklidir.")]
        public int SinifBilgisi { get; set; }

        [DisplayName("Staj Konusu"),
            StringLength(70, ErrorMessage = "{0} alanı maksimum {1} karakter olmalıdır."),
            Required(ErrorMessage = "{0} alanı gereklidir.")]
        public string StajKonusu { get; set; }



        [DisplayName("Mülakat Tarihi"),
            Column(TypeName = "datetime2")]
        public DateTime? MulakatTarihi { get; set; }
        
        [DisplayName("Mülakat Saati"), 
            DataType(DataType.Time), 
            DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:HH:mm}")]
        public DateTime? MulakatSaati { get; set; }

        [DisplayName("Mülakat Değerlendirmesi")]
        public int KabulEdilenGun { get; set; }

        public virtual Ogrenciler Ogrenci { get; set; }
        public virtual Adminler Admin { get; set; }
    }
}