using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace KtuStajApp.Models.Managers
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Ogrenciler> Ogrenciler { get; set; }
        public DbSet<Adminler> Adminler { get; set; }
        public DbSet<Stajlar> Stajlar { get; set; }

        public DatabaseContext()
        {
            Database.SetInitializer(new VeritabaniOlusturucu());
        }
    }

    public class VeritabaniOlusturucu : CreateDatabaseIfNotExists<DatabaseContext>
    {
        protected override void Seed(DatabaseContext context)
        {
            //Ogrenciler ogrenci = new Ogrenciler();
            //ogrenci.Mail = "280012@ktu.edu.tr";
            //ogrenci.Sifre = "2078";
            //ogrenci.Numara = 280012;
            //ogrenci.Ad = "Doğukan";
            //ogrenci.Soyad = "Altuntaş";
            //ogrenci.Ogretim = "2. Öğretim";
            //ogrenci.isAdmin = false;
            //context.Ogrenciler.Add(ogrenci);

            //Ogrenciler ogrenci1 = new Ogrenciler();
            //ogrenci.Mail = "279568@ktu.edu.tr";
            //ogrenci.Sifre = "6767";
            //ogrenci.Numara = 279568;
            //ogrenci.Ad = "Erdem";
            //ogrenci.Soyad = "İnal";
            //ogrenci.Ogretim = "2. Öğretim";
            //ogrenci.isAdmin = false;
            //context.Ogrenciler.Add(ogrenci1);

            //context.SaveChanges();

        }
    }
}