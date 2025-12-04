using KtuStajApp.Filters;
using KtuStajApp.Models;
using KtuStajApp.Models.Managers;
using KtuStajApp.ViewModels;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KtuStajApp.Controllers
{
    public class HomeController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        // GET: Home
        
        public ActionResult Index()
        {
            // Veritabanı oluşturmak için
            //List<Ogrenciler> ogrenciler =  db.Ogrenciler.ToList();


            return View();
        }

        public ActionResult OgrenciLogin()
        {
            Session.Clear();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult OgrenciLogin(Ogrenciler ogrenci)
        {
            var ogr = db.Ogrenciler.FirstOrDefault(x => x.Mail == ogrenci.Mail && x.Sifre == ogrenci.Sifre);
            Session["user"] = ogr;
            if (ogr != null)
            {
                return RedirectToAction("GirisSayfasi");
            }
            else
            {
                ViewBag.OgrenciLoginError = "Geçersiz Kullanıcı Adı veya Şifre";
                return View(ogrenci);
            }
            
        }


        public ActionResult AdminLogin()
        {
            Session.Clear();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult AdminLogin(Adminler admin)
        {
            Adminler adm = db.Adminler.FirstOrDefault(x => x.Mail == admin.Mail && x.Sifre == admin.Sifre);
            Session["user"] = adm;
            if (adm != null)
            {
                return RedirectToAction("GirisSayfasi");
            }
            else
            {
                ViewBag.AdminLoginError = "Geçersiz Kullanıcı Adı veya Şifre";
                return View(admin);
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index");
        }

        [AuthFilter]
        public ActionResult GirisSayfasi()
        {
            return View();
        }

        [AuthFilter]
        public ActionResult OgrenciProfil()
        {
            Ogrenciler ogr = Session["user"] as Ogrenciler;
            if(ogr != null)
            {
                return View(ogr);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult OgrenciStajlarim()
        {
            Ogrenciler ogr = Session["user"] as Ogrenciler;
            if (ogr != null)
            {
                var model = db.Stajlar.Where(x => x.Ogrenci.ID == ogr.ID).ToList();
                return View(model);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult OgrenciStajEkle()
        {
            Ogrenciler ogr = Session["user"] as Ogrenciler;
            if(ogr != null)
            {
                return View();
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [HttpPost, AuthFilter, ValidateAntiForgeryToken]
        public ActionResult OgrenciStajEkle(Stajlar staj)
        {
            var user = Session["user"] as Ogrenciler;
            if(user != null) {
                //An entity object cannot be referenced by multiple instances of IEntityChangeTracker hatası için alt satır gibi yap
                Ogrenciler ogr = db.Ogrenciler.FirstOrDefault(x => x.ID == user.ID);
                Stajlar yeniStaj = staj;
                yeniStaj.KabulEdilenGun = 0;
                yeniStaj.Ogrenci = ogr;
                db.Stajlar.Add(yeniStaj);
                db.SaveChanges();
                return View("GirisSayfasi");
            }
            else
            {
                return View("NotFound");
            }
            
            
        }

        [AuthFilter]
        public ActionResult ButunStajlar()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                var model = db.Stajlar.ToList();
                return View(model);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult MulakatEkle(int id)
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                var mulakat = db.Stajlar.Find(id);
                if(mulakat != null)
                {
                    MulakatEkleViewModel model = new MulakatEkleViewModel();
                    model.Stajlar = mulakat;
                    var adminler = db.Adminler.ToList();
                    model.Adminler = adminler;

                    return View(model);
                }
                else
                {
                    return View("NotFound");
                }
                
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [HttpPost, AuthFilter, ValidateAntiForgeryToken]
        public ActionResult MulakatEkle(MulakatEkleViewModel mulakat)
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                Ogrenciler ogrenci = new Ogrenciler();
                Stajlar guncellenecek = db.Stajlar.Where(x => x.ID == mulakat.Stajlar.ID).FirstOrDefault();
                Adminler guncelAdmin = db.Adminler.FirstOrDefault(x => x.ID == mulakat.Stajlar.Admin.ID);
                ogrenci = guncellenecek.Ogrenci;
                ogrenci.KabulEdilmisGun = ogrenci.KabulEdilmisGun + mulakat.Stajlar.KabulEdilenGun;
                guncellenecek.MulakatTarihi = mulakat.Stajlar.MulakatTarihi;
                guncellenecek.MulakatSaati = mulakat.Stajlar.MulakatSaati;
                guncellenecek.KabulEdilenGun = mulakat.Stajlar.KabulEdilenGun;
                guncellenecek.Admin = guncelAdmin;
                db.SaveChanges();

                return View("GirisSayfasi");
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult BenimMulakatlarim()
        {
            Adminler admin = Session["user"] as Adminler;
            if(admin != null)
            {
                var model = db.Stajlar.Where(x => x.Admin.ID == admin.ID).ToList();
                return View(model);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult BelirlenmisMulakatlar()
        {
            List<Stajlar> model = new List<Stajlar>();
            List<Stajlar> mulakatlar = db.Stajlar.ToList();
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                foreach (var belirli in mulakatlar)
                {
                    if (belirli.MulakatTarihi != null && belirli.MulakatSaati != null && belirli.KabulEdilenGun == 0 && belirli.Admin != null)
                    {
                        model.Add(belirli);
                    }
                }
                return View(model);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult SonuclanmisMulakatlar()
        {
            Adminler adm = Session["user"] as Adminler;
            if (adm != null)
            {
                List<Stajlar> model = new List<Stajlar>();
                List<Stajlar> mulakatlar = db.Stajlar.ToList();
                foreach(var sonuclanmis in mulakatlar)
                {
                    if(sonuclanmis.MulakatTarihi != null && sonuclanmis.MulakatSaati != null && sonuclanmis.KabulEdilenGun != 0 && sonuclanmis.Admin != null)
                    {
                        model.Add(sonuclanmis);
                    }
                }
                return View(model);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult BelirlenmemisMulakatlar()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                List<Stajlar> model = new List<Stajlar>();
                List<Stajlar> mulakatlar = db.Stajlar.ToList();
                foreach(var belirlenmemis in mulakatlar)
                {
                    if((belirlenmemis.MulakatTarihi == null || belirlenmemis.MulakatSaati == null) && belirlenmemis.KabulEdilenGun == 0)
                    {
                        model.Add(belirlenmemis);
                    }
                }
                return View(model);
            }
            else
            {
                return View("NotFound");
            }
        }

        [AuthFilter]
        public ActionResult AdminEkle()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                return View();
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [HttpPost, AuthFilter, ValidateAntiForgeryToken]
        public ActionResult AdminEkle(Adminler admin)
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                Adminler yeniAdmin = admin;
                yeniAdmin.isAdmin = true;
                db.Adminler.Add(yeniAdmin);
                db.SaveChanges();
                return View("GirisSayfasi");
            }
            else
            {
                return View("NotFound");
            }
        }

        [AuthFilter]
        public ActionResult OgrenciListesi()
        {
            Adminler adm = Session["user"] as Adminler;
            if (adm != null)
            {
                List<Ogrenciler> ogrenciler = db.Ogrenciler.ToList();
                return View(ogrenciler);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult OgrenciListeStaji(int? id)
        {
            Adminler adm = Session["user"] as Adminler;
            if (adm != null)
            {
                var model = db.Stajlar.Where(x => x.Ogrenci.ID == id).ToList();
                return PartialView("_PartialOgrencininStajlari", model);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult ModalMulakatlar(int? id)
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                var model = db.Stajlar.Where(x => x.Admin.ID == id).ToList();
                return PartialView("_PartialModalMulakatlar", model);
            }
            else
            {
                return View("NotFound");
            }
        }

        [AuthFilter]
        public ActionResult AdminListesi()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                var model = db.Adminler.ToList();
                return View(model);
            }
            else
            {
                return View("NotFound");
            }
        }

        public ActionResult NotFound()
        {
            return View();
        }

        [AuthFilter]
        public void ButunStajlarExcel()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                List<Stajlar> stajlar = db.Stajlar.ToList();

                ExcelPackage pck = new ExcelPackage();
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");

                ws.Cells["A1"].Value = "ADMIN";
                ws.Cells["B1"].Value = (adm.Ad + " " + adm.Soyad);
                ws.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A2"].Value = "RAPOR";
                ws.Cells["B2"].Value = "Bütün Stajlar";
                ws.Cells["A2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A3"].Value = "TARIH";
                ws.Cells["B3"].Value = string.Format("{0:dd/MM/yyyy} - {0:HH:mm}", DateTimeOffset.Now);
                ws.Cells["A3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A6"].Value = "#";
                ws.Cells["B6"].Value = "Numara";
                ws.Cells["C6"].Value = "Ad";
                ws.Cells["D6"].Value = "Soyad";
                ws.Cells["E6"].Value = "Öğretim";
                ws.Cells["F6"].Value = "Kurum Adı";
                ws.Cells["G6"].Value = "Şehir";
                ws.Cells["H6"].Value = "Staj Günü";
                ws.Cells["I6"].Value = "Mülakat Tarihi";
                ws.Cells["J6"].Value = "Mülakat Saati";
                ws.Cells["K6"].Value = "Kabul Edilen Gün";
                ws.Cells["L6"].Value = "Mülakat Görevlisi";

                int rowStart = 8;
                int sira = 1;
                foreach (var item in stajlar)
                {
                    ws.Cells[string.Format("A{0}", rowStart)].Value = sira;
                    ws.Cells[string.Format("B{0}", rowStart)].Value = item.Ogrenci.Numara;
                    ws.Cells[string.Format("C{0}", rowStart)].Value = item.Ogrenci.Ad;
                    ws.Cells[string.Format("D{0}", rowStart)].Value = item.Ogrenci.Soyad;
                    ws.Cells[string.Format("E{0}", rowStart)].Value = item.Ogrenci.Ogretim;
                    ws.Cells[string.Format("F{0}", rowStart)].Value = item.KurumAdi;
                    ws.Cells[string.Format("G{0}", rowStart)].Value = item.Sehir;
                    ws.Cells[string.Format("H{0}", rowStart)].Value = item.ToplamGun;
                    if(item.MulakatTarihi != null)
                    {
                        ws.Cells[string.Format("I{0}", rowStart)].Value = item.MulakatTarihi?.ToString("dd-MM-yyyy");
                    }
                    else
                    {
                        ws.Cells[string.Format("I{0}", rowStart)].Value = "Belirlenmedi";
                    }
                    if(item.MulakatSaati != null)
                    {
                        ws.Cells[string.Format("J{0}", rowStart)].Value = item.MulakatSaati?.ToString("HH:mm");
                    }
                    else
                    {
                        ws.Cells[string.Format("J{0}", rowStart)].Value = "Belirlenmedi";
                    }
                    if(item.KabulEdilenGun != 0)
                    {
                        ws.Cells[string.Format("K{0}", rowStart)].Value = item.KabulEdilenGun;
                    }
                    else
                    {
                        ws.Cells[string.Format("K{0}", rowStart)].Value = "Sonuçlanmadı";
                    }
                    if(item.Admin != null)
                    {
                        ws.Cells[string.Format("L{0}", rowStart)].Value = (item.Admin.Ad + " " + item.Admin.Soyad);
                    }
                    else
                    {
                        ws.Cells[string.Format("L{0}", rowStart)].Value = "Atanmadı";
                    }
                    

                    sira++;
                    rowStart++;
                }

                ws.Cells["A:AZ"].AutoFitColumns();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment: filename=" + "ExcelReport.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();
            }

            
        }

        [AuthFilter]
        public void BenimMulakatlarimExcel()
        {

            Adminler admin = Session["user"] as Adminler;
            if(admin != null)
            {
                List<Stajlar> stajlar = db.Stajlar.Where(x => x.Admin.ID == admin.ID).ToList();

                ExcelPackage pck = new ExcelPackage();
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");



                ws.Cells["A1"].Value = "ADMIN";
                ws.Cells["B1"].Value = (admin.Ad + " " + admin.Soyad);
                ws.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A2"].Value = "RAPOR";
                ws.Cells["B2"].Value = "Benim Mülakatlarım";
                ws.Cells["A2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A3"].Value = "TARIH";
                ws.Cells["B3"].Value = string.Format("{0:dd/MM/yyyy} - {0:HH:mm}", DateTimeOffset.Now);
                ws.Cells["A3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A6"].Value = "#";
                ws.Cells["B6"].Value = "Numara";
                ws.Cells["C6"].Value = "Ad";
                ws.Cells["D6"].Value = "Soyad";
                ws.Cells["E6"].Value = "Öğretim";
                ws.Cells["F6"].Value = "Kurum Adı";
                ws.Cells["G6"].Value = "Şehir";
                ws.Cells["H6"].Value = "Staj Günü";
                ws.Cells["I6"].Value = "Mülakat Tarihi";
                ws.Cells["J6"].Value = "Mülakat Saati";
                ws.Cells["K6"].Value = "Kabul Edilen Gün";
                ws.Cells["L6"].Value = "Mülakat Görevlisi";

                int rowStart = 8;
                int sira = 1;

                foreach (var item in stajlar)
                {
                    ws.Cells[string.Format("A{0}", rowStart)].Value = sira;
                    ws.Cells[string.Format("B{0}", rowStart)].Value = item.Ogrenci.Numara;
                    ws.Cells[string.Format("C{0}", rowStart)].Value = item.Ogrenci.Ad;
                    ws.Cells[string.Format("D{0}", rowStart)].Value = item.Ogrenci.Soyad;
                    ws.Cells[string.Format("E{0}", rowStart)].Value = item.Ogrenci.Ogretim;
                    ws.Cells[string.Format("F{0}", rowStart)].Value = item.KurumAdi;
                    ws.Cells[string.Format("G{0}", rowStart)].Value = item.Sehir;
                    ws.Cells[string.Format("H{0}", rowStart)].Value = item.ToplamGun;
                    if(item.MulakatTarihi == null)
                    {
                        ws.Cells[string.Format("I{0}", rowStart)].Value = "Belirlenmedi";
                    }
                    else
                    {
                        ws.Cells[string.Format("I{0}", rowStart)].Value = item.MulakatTarihi?.ToString("dd-MM-yyyy");
                    }
                    if(item.MulakatSaati == null)
                    {
                        ws.Cells[string.Format("J{0}", rowStart)].Value = "Belirlenmedi";
                    }
                    else
                    {
                        ws.Cells[string.Format("J{0}", rowStart)].Value = item.MulakatSaati?.ToString("HH:mm");
                    }
                    if(item.KabulEdilenGun != 0)
                    {
                        ws.Cells[string.Format("K{0}", rowStart)].Value = item.KabulEdilenGun;
                    }
                    else
                    {
                        ws.Cells[string.Format("K{0}", rowStart)].Value = "Sonuçlanmadı";
                    }
                    ws.Cells[string.Format("L{0}", rowStart)].Value = (item.Admin.Ad + " " + item.Admin.Soyad);

                    sira++;
                    rowStart++;
                }

                ws.Cells["A:AZ"].AutoFitColumns();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment: filename=" + "ExcelReport.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();
            }
            
        }

        [AuthFilter]
        public void BelirlenmisMulakatlarExcel()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                List<Stajlar> stajlar = new List<Stajlar>();
                List<Stajlar> mulakatlar = db.Stajlar.ToList();
                foreach (var belirli in mulakatlar)
                {
                    if (belirli.MulakatTarihi != null && belirli.MulakatSaati != null && belirli.KabulEdilenGun == 0 && belirli.Admin != null)
                    {
                        stajlar.Add(belirli);
                    }
                }

                ExcelPackage pck = new ExcelPackage();
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");

                ws.Cells["A1"].Value = "ADMIN";
                ws.Cells["B1"].Value = (adm.Ad + " " + adm.Soyad);
                ws.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A2"].Value = "RAPOR";
                ws.Cells["B2"].Value = "Belirlenmiş Mülakatlar";
                ws.Cells["A2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A3"].Value = "TARIH";
                ws.Cells["B3"].Value = string.Format("{0:dd/MM/yyyy} - {0:HH:mm}", DateTimeOffset.Now);
                ws.Cells["A3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A6"].Value = "#";
                ws.Cells["B6"].Value = "Numara";
                ws.Cells["C6"].Value = "Ad";
                ws.Cells["D6"].Value = "Soyad";
                ws.Cells["E6"].Value = "Öğretim";
                ws.Cells["F6"].Value = "Kurum Adı";
                ws.Cells["G6"].Value = "Şehir";
                ws.Cells["H6"].Value = "Staj Günü";
                ws.Cells["I6"].Value = "Mülakat Tarihi";
                ws.Cells["J6"].Value = "Mülakat Saati";
                ws.Cells["K6"].Value = "Kabul Edilen Gün";
                ws.Cells["L6"].Value = "Mülakat Görevlisi";

                int rowStart = 8;
                int sira = 1;

                foreach (var item in stajlar)
                {
                    ws.Cells[string.Format("A{0}", rowStart)].Value = sira;
                    ws.Cells[string.Format("B{0}", rowStart)].Value = item.Ogrenci.Numara;
                    ws.Cells[string.Format("C{0}", rowStart)].Value = item.Ogrenci.Ad;
                    ws.Cells[string.Format("D{0}", rowStart)].Value = item.Ogrenci.Soyad;
                    ws.Cells[string.Format("E{0}", rowStart)].Value = item.Ogrenci.Ogretim;
                    ws.Cells[string.Format("F{0}", rowStart)].Value = item.KurumAdi;
                    ws.Cells[string.Format("G{0}", rowStart)].Value = item.Sehir;
                    ws.Cells[string.Format("H{0}", rowStart)].Value = item.ToplamGun;
                    ws.Cells[string.Format("I{0}", rowStart)].Value = item.MulakatTarihi?.ToString("dd-MM-yyyy");
                    ws.Cells[string.Format("J{0}", rowStart)].Value = item.MulakatSaati?.ToString("HH:mm");
                    if(item.KabulEdilenGun != 0)
                    {
                        ws.Cells[string.Format("K{0}", rowStart)].Value = item.KabulEdilenGun;
                    }
                    else
                    {
                        ws.Cells[string.Format("K{0}", rowStart)].Value = "Sonuçlanmadı";
                    }
                    ws.Cells[string.Format("L{0}", rowStart)].Value = (item.Admin.Ad + " " + item.Admin.Soyad);

                    sira++;
                    rowStart++;
                }

                ws.Cells["A:AZ"].AutoFitColumns();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment: filename=" + "ExcelReport.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();
            }
            
        }

        [AuthFilter]
        public void OgrenciListesiExcel()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                List<Ogrenciler> ogrenciler = db.Ogrenciler.ToList();

                ExcelPackage pck = new ExcelPackage();
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");

                ws.Cells["A1"].Value = "ADMIN";
                ws.Cells["B1"].Value = (adm.Ad + " " + adm.Soyad);
                ws.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A2"].Value = "RAPOR";
                ws.Cells["B2"].Value = "Öğrenci Listesi";
                ws.Cells["A2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A3"].Value = "TARIH";
                ws.Cells["B3"].Value = string.Format("{0:dd/MM/yyyy} - {0:HH:mm}", DateTimeOffset.Now);
                ws.Cells["A3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A6"].Value = "#";
                ws.Cells["B6"].Value = "Numara";
                ws.Cells["C6"].Value = "Ad";
                ws.Cells["D6"].Value = "Soyad";
                ws.Cells["E6"].Value = "Öğretim";
                ws.Cells["F6"].Value = "E-Posta";
                ws.Cells["G6"].Value = "Kabul Edilen Staj";

                int rowStart = 8;
                int sira = 1;

                foreach (var item in ogrenciler)
                {
                    if(item.KabulEdilmisGun >= 57)
                    {
                        ws.Cells[string.Format("A{0}", rowStart)].Value = sira;
                        ws.Cells[string.Format("A{0}",rowStart)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[string.Format("A{0}", rowStart)].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);

                        ws.Cells[string.Format("B{0}", rowStart)].Value = item.Numara;
                        ws.Cells[string.Format("B{0}", rowStart)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[string.Format("B{0}", rowStart)].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);

                        ws.Cells[string.Format("C{0}", rowStart)].Value = item.Ad;
                        ws.Cells[string.Format("C{0}", rowStart)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[string.Format("C{0}", rowStart)].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);

                        ws.Cells[string.Format("D{0}", rowStart)].Value = item.Soyad;
                        ws.Cells[string.Format("D{0}", rowStart)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[string.Format("D{0}", rowStart)].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);

                        ws.Cells[string.Format("E{0}", rowStart)].Value = item.Ogretim;
                        ws.Cells[string.Format("E{0}", rowStart)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[string.Format("E{0}", rowStart)].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);

                        ws.Cells[string.Format("F{0}", rowStart)].Value = item.Mail;
                        ws.Cells[string.Format("F{0}", rowStart)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[string.Format("F{0}", rowStart)].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);

                        ws.Cells[string.Format("G{0}", rowStart)].Value = (item.KabulEdilmisGun + " (Staj Tamamlanmış)");
                        ws.Cells[string.Format("G{0}", rowStart)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[string.Format("G{0}", rowStart)].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);
                    }
                    else
                    {
                        ws.Cells[string.Format("A{0}", rowStart)].Value = sira;
                        ws.Cells[string.Format("B{0}", rowStart)].Value = item.Numara;
                        ws.Cells[string.Format("C{0}", rowStart)].Value = item.Ad;
                        ws.Cells[string.Format("D{0}", rowStart)].Value = item.Soyad;
                        ws.Cells[string.Format("E{0}", rowStart)].Value = item.Ogretim;
                        ws.Cells[string.Format("F{0}", rowStart)].Value = item.Mail;
                        ws.Cells[string.Format("G{0}", rowStart)].Value = item.KabulEdilmisGun;
                    }
                    

                    sira++;
                    rowStart++;
                }

                ws.Cells["A:AZ"].AutoFitColumns();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment: filename=" + "ExcelReport.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();
            }
            
        }

        [AuthFilter]
        public void SonuclanmisMulakatlarExcel()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                List<Stajlar> model = new List<Stajlar>();
                List<Stajlar> mulakatlar = db.Stajlar.ToList();
                foreach (var sonuclanmis in mulakatlar)
                {
                    if (sonuclanmis.MulakatTarihi != null && sonuclanmis.MulakatSaati != null && sonuclanmis.KabulEdilenGun != 0 && sonuclanmis.Admin != null)
                    {
                        model.Add(sonuclanmis);
                    }
                }

                    ExcelPackage pck = new ExcelPackage();
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");

                    ws.Cells["A1"].Value = "ADMIN";
                    ws.Cells["B1"].Value = (adm.Ad + " " + adm.Soyad);
                    ws.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells["B1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells["B1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                    ws.Cells["A2"].Value = "RAPOR";
                    ws.Cells["B2"].Value = "Sonuçlanmış Mülakatlar";
                    ws.Cells["A2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells["A2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells["B2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells["B2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                    ws.Cells["A3"].Value = "TARIH";
                    ws.Cells["B3"].Value = string.Format("{0:dd/MM/yyyy} - {0:HH:mm}", DateTimeOffset.Now);
                    ws.Cells["A3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells["A3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells["B3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells["B3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                    ws.Cells["A6"].Value = "#";
                    ws.Cells["B6"].Value = "Numara";
                    ws.Cells["C6"].Value = "Ad";
                    ws.Cells["D6"].Value = "Soyad";
                    ws.Cells["E6"].Value = "Öğretim";
                    ws.Cells["F6"].Value = "Kurum Adı";
                    ws.Cells["G6"].Value = "Şehir";
                    ws.Cells["H6"].Value = "Staj Günü";
                    ws.Cells["I6"].Value = "Mülakat Tarihi";
                    ws.Cells["J6"].Value = "Mülakat Saati";
                    ws.Cells["K6"].Value = "Kabul Edilen Gün";
                    ws.Cells["L6"].Value = "Mülakat Görevlisi";

                    int rowStart = 8;
                    int sira = 1;

                    foreach (var item in model)
                    {
                        ws.Cells[string.Format("A{0}", rowStart)].Value = sira;
                        ws.Cells[string.Format("B{0}", rowStart)].Value = item.Ogrenci.Numara;
                        ws.Cells[string.Format("C{0}", rowStart)].Value = item.Ogrenci.Ad;
                        ws.Cells[string.Format("D{0}", rowStart)].Value = item.Ogrenci.Soyad;
                        ws.Cells[string.Format("E{0}", rowStart)].Value = item.Ogrenci.Ogretim;
                        ws.Cells[string.Format("F{0}", rowStart)].Value = item.KurumAdi;
                        ws.Cells[string.Format("G{0}", rowStart)].Value = item.Sehir;
                        ws.Cells[string.Format("H{0}", rowStart)].Value = item.ToplamGun;
                        ws.Cells[string.Format("I{0}", rowStart)].Value = item.MulakatTarihi?.ToString("dd-MM-yyyy");
                        ws.Cells[string.Format("J{0}", rowStart)].Value = item.MulakatSaati?.ToString("HH:mm");
                        ws.Cells[string.Format("K{0}", rowStart)].Value = item.KabulEdilenGun;
                        ws.Cells[string.Format("L{0}", rowStart)].Value = (item.Admin.Ad + " " + item.Admin.Soyad);

                        sira++;
                        rowStart++;
                    }

                    ws.Cells["A:AZ"].AutoFitColumns();
                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment: filename=" + "ExcelReport.xlsx");
                    Response.BinaryWrite(pck.GetAsByteArray());
                    Response.End();
                


            }
        }

        [AuthFilter]
        public void BelirlenmemisMulakatlarExcel()
        {
            Adminler adm = Session["user"] as Adminler;
            if(adm != null)
            {
                List<Stajlar> model = new List<Stajlar>();
                List<Stajlar> mulakatlar = db.Stajlar.ToList();
                foreach (var belirlenmemis in mulakatlar)
                {
                    if ((belirlenmemis.MulakatTarihi == null || belirlenmemis.MulakatSaati == null) && belirlenmemis.KabulEdilenGun == 0)
                    {
                        model.Add(belirlenmemis);
                    }
                }

                ExcelPackage pck = new ExcelPackage();
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");



                ws.Cells["A1"].Value = "ADMIN";
                ws.Cells["B1"].Value = (adm.Ad + " " + adm.Soyad);
                ws.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B1"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A2"].Value = "RAPOR";
                ws.Cells["B2"].Value = "Belirlenmemiş Mülakatlar";
                ws.Cells["A2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B2"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A3"].Value = "TARIH";
                ws.Cells["B3"].Value = string.Format("{0:dd/MM/yyyy} - {0:HH:mm}", DateTimeOffset.Now);
                ws.Cells["A3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells["B3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["B3"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                ws.Cells["A6"].Value = "#";
                ws.Cells["B6"].Value = "Numara";
                ws.Cells["C6"].Value = "Ad";
                ws.Cells["D6"].Value = "Soyad";
                ws.Cells["E6"].Value = "Öğretim";
                ws.Cells["F6"].Value = "Kurum Adı";
                ws.Cells["G6"].Value = "Şehir";
                ws.Cells["H6"].Value = "Staj Günü";
                ws.Cells["I6"].Value = "Mülakat Tarihi";
                ws.Cells["J6"].Value = "Mülakat Saati";
                ws.Cells["K6"].Value = "Kabul Edilen Gün";
                ws.Cells["L6"].Value = "Mülakat Görevlisi";

                int rowStart = 8;
                int sira = 1;

                foreach (var item in model)
                {
                    ws.Cells[string.Format("A{0}", rowStart)].Value = sira;
                    ws.Cells[string.Format("B{0}", rowStart)].Value = item.Ogrenci.Numara;
                    ws.Cells[string.Format("C{0}", rowStart)].Value = item.Ogrenci.Ad;
                    ws.Cells[string.Format("D{0}", rowStart)].Value = item.Ogrenci.Soyad;
                    ws.Cells[string.Format("E{0}", rowStart)].Value = item.Ogrenci.Ogretim;
                    ws.Cells[string.Format("F{0}", rowStart)].Value = item.KurumAdi;
                    ws.Cells[string.Format("G{0}", rowStart)].Value = item.Sehir;
                    ws.Cells[string.Format("H{0}", rowStart)].Value = item.ToplamGun;
                    if (item.MulakatTarihi == null)
                    {
                        ws.Cells[string.Format("I{0}", rowStart)].Value = "Belirlenmedi";
                    }
                    else
                    {
                        ws.Cells[string.Format("I{0}", rowStart)].Value = item.MulakatTarihi?.ToString("dd-MM-yyyy");
                    }
                    if (item.MulakatSaati == null)
                    {
                        ws.Cells[string.Format("J{0}", rowStart)].Value = "Belirlenmedi";
                    }
                    else
                    {
                        ws.Cells[string.Format("J{0}", rowStart)].Value = item.MulakatSaati?.ToString("HH:mm");
                    }
                    if (item.KabulEdilenGun != 0)
                    {
                        ws.Cells[string.Format("K{0}", rowStart)].Value = item.KabulEdilenGun;
                    }
                    else
                    {
                        ws.Cells[string.Format("K{0}", rowStart)].Value = "Sonuçlanmadı";
                    }
                    if(item.Admin == null)
                    {
                        ws.Cells[string.Format("L{0}", rowStart)].Value = "Atanmadı";
                    }
                    else
                    {
                        ws.Cells[string.Format("L{0}", rowStart)].Value = (item.Admin.Ad + " " + item.Admin.Soyad);
                    }

                    sira++;
                    rowStart++;
                }

                ws.Cells["A:AZ"].AutoFitColumns();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment: filename=" + "ExcelReport.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();
            }
        }
    }
}