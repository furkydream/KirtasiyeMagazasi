using System.ComponentModel.Design;
using KirtasiyeMagazasi.Concretes;
using KirtasiyeMagazasi.Context;
using KirtasiyeMagazasi.Contracts;
using KirtasiyeMagazasi.Models;

namespace KirtasiyeMagazasi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext context = new AppDbContext();
            ICategoryRepo categoryRepo = new CategoryRepo(context);
            IproductRepo productRepo = new ProductRepo(context);
            Console.WriteLine("*** Stok Takibi Uygulamasına Hoşgeldiniz ***");
            while (true)
            {
                Console.WriteLine("\n\n Devam etmek için enter basınız.");
                Console.ReadLine();
                Console.Clear();
                
                Console.WriteLine("0. Çıkış");
                Console.WriteLine("1. Kategori Listele");
                Console.WriteLine("2. Kategori Ekle");
                Console.WriteLine("3. Kategori Sil");
                Console.WriteLine("4. Kategori Güncelle");
                Console.WriteLine("5. Kategori Çöp Kutusu");
                Console.WriteLine("6. Ürünleri Listele");
                Console.WriteLine("7. Ürün Ekle");
                Console.WriteLine("8. Ürün Sil");
                Console.WriteLine("9. Ürün Güncelle");
                Console.WriteLine("10. Ürün Çöp Kutusu");

                Console.Write("Seçiniz:");

                string input = Console.ReadLine();
                switch (input)
                {
                    case "0": return;
                    case "1": GetAllCategory(categoryRepo); break;
                    case "2": AddCategory(categoryRepo); break;
                    case "3": DeleteCategory(categoryRepo); break;
                    case "4": UpdateCategory(categoryRepo); break;
                    case "5": UndoCategory(categoryRepo); break;
                    case "6": GetAllProduct(productRepo); break;
                    case "7": AddProduct(categoryRepo, productRepo); break;
                    case "8": DeleteProduct(productRepo); break;
                    case "9": UpdateProduct(productRepo); break;
                    case "10": UndoProduct(categoryRepo, productRepo); break;
                }



            }
        }

        private static void UndoCategory(ICategoryRepo categoryRepo)
        {
            Console.WriteLine("=== KATEGORİ ÇÖP KUTUSU ===");
            var passiveCategories = categoryRepo.GetAll(false); // false = passive olanlar

            if (passiveCategories.Any())
            {
                foreach (var item in passiveCategories)
                    Console.WriteLine($"[{item.Id}] {item.Name} (Silinmiş)");

                Console.Write("Geri getirmek istediğiniz kategori ID: ");
                int restoreId = int.Parse(Console.ReadLine());
                categoryRepo.UndoDelete(restoreId);
                Console.WriteLine(categoryRepo.Save() ? "Başarıyla geri getirildi!" : "Hata!");
            }
            else
                Console.WriteLine("Çöp kutusunda kategori yok.");
            return;
        }

        private static void UndoProduct(ICategoryRepo categoryRepo, IproductRepo productRepo)
        {
            Console.WriteLine("=== ÜRÜN ÇÖP KUTUSU ===");
            var passiveProducts = productRepo.GetAll(false);
            if (passiveProducts.Any())
            {
                foreach (var item in passiveProducts)
                {
                    Console.WriteLine($"[{item.Id}] {item.Name} (Silinmiş)");
                }
                Console.Write("Geri getirmek istediğiniz Ürün ID: ");
                int restoreId = int.Parse(Console.ReadLine());
                productRepo.UndoDelete(restoreId);
                Console.WriteLine(productRepo.Save() ? "Başarıyla geri getirildi!" : "Hata!");
            }
            else
                Console.WriteLine("Çöp kutusunda Ürün yok."); return;
        }

        private static void UpdateProduct(IproductRepo productRepo)
        {
            GetAllProduct(productRepo);
            Console.WriteLine("Güncellemek istediğiniz ürünün Id giriniz.");
            int guncellenecekUrun = int.Parse(Console.ReadLine());
            var urun = productRepo.GetById(guncellenecekUrun);
            if (urun != null)
            {
                Console.WriteLine($"Mevcut: {urun.Name} - {urun.Price}₺ - Stok:{urun.Stock}");
                Console.WriteLine("Yeni ad: ");
                string yeniAd = Console.ReadLine();
                Console.Write("Yeni Fiyat: ");
                decimal yeniFiyat = Decimal.Parse(Console.ReadLine());
                Console.Write("YeniStok: ");
                int yeniStok = int.Parse(Console.ReadLine());

                urun.Name = yeniAd;
                urun.Price = yeniFiyat;
                urun.Stock = yeniStok;
                productRepo.Update(urun);
                Console.WriteLine(productRepo.Save() ? "Başarılı" : "Başarısız");

            }
            else { Console.WriteLine("Ürün Bulunamadı"); }






        }

        private static void DeleteProduct(IproductRepo productRepo)
        {
            while (true)
            {
                GetAllProduct(productRepo);
                Console.WriteLine("Lütfen Silmek istediğiniz ürünün ID seçiniz.");
                int silIdUrun = int.Parse(Console.ReadLine());
                var silinecekUrun = productRepo.GetById(silIdUrun);
                if (silinecekUrun != null)
                {
                    Console.WriteLine($"Silinmek istenen ürün ==> {silinecekUrun.Name} - {silinecekUrun.Price}₺");
                    productRepo.Delete(silIdUrun);
                    Console.WriteLine(productRepo.Save() ? "Başarılı" : "Başarısız");
                }
                else
                    Console.WriteLine("Ürün bulunamadı!");
                // ✅ Devam etmek isteyip istemediğini sor
                Console.Write("\nBaşka Ürün silmek ister misiniz? (e/h): ");
                string devam = Console.ReadLine().ToLower();

                if (devam != "e" && devam != "evet")
                    break; // Döngüden çık

            }
        }

        private static void AddProduct(ICategoryRepo categoryRepo, IproductRepo productRepo)
        {
            while (true)
            {
                Console.WriteLine("Lütfen eklemek istediğiniz Ürünün kategorisini seçiniz");
                GetAllCategory(categoryRepo);
                Console.Write("Kategori ID: ");
                int kategoriId = int.Parse(Console.ReadLine());
                Console.Write("Ürün adı: ");
                string urunAdi = Console.ReadLine();
                Console.Write("Fiyat: ");
                decimal urunFiyat = decimal.Parse(Console.ReadLine());
                Console.Write("Stok: ");
                int urunStok = int.Parse(Console.ReadLine());

                Product yeniUrun = new Product()
                {
                    Name = urunAdi,
                    Price = urunFiyat,
                    Stock = urunStok,
                    CategoryId = kategoriId

                };
                productRepo.Add(yeniUrun);
                Console.WriteLine(productRepo.Save() ? "Başarılı" : "Başarısız");              
                // ✅ Devam etmek isteyip istemediğini sor
                Console.Write("\nBaşka ürün eklemek ister misiniz? (e/h): ");
                string devam = Console.ReadLine().ToLower();

                if (devam != "e" && devam != "evet")
                    break; // Döngüden çık
            }
        }

        private static void GetAllProduct(IproductRepo productRepo)
        {
            foreach (var item in productRepo.GetAll())
            {
                Console.WriteLine($"id:{item.Id} name:{item.Name} price:{item.Price} stok:{item.Stock} ");
            }
            return;
        }

        private static void UpdateCategory(ICategoryRepo categoryRepo)
        {
            GetAllCategory(categoryRepo);
            Console.WriteLine("Güncellemek istediğiniz Kategori Id Seçiniz.");
            int secilenKategoriId = int.Parse(Console.ReadLine());
            var kategori = categoryRepo.GetById(secilenKategoriId);
            if (kategori != null)
            {
                Console.WriteLine($"Mevcut isim: {kategori.Name}");
                Console.WriteLine("Yeni kategori adını giriniz:");
                string yeniAd = Console.ReadLine();
                kategori.Name = yeniAd;
                categoryRepo.Update(kategori);
                Console.WriteLine(categoryRepo.Save() ? "Başarılı" : "Başarısız!");
            }
            else
            {
                Console.WriteLine("Kategori Bulunamadı");

            }

            return;
        }

        private static void DeleteCategory(ICategoryRepo categoryRepo)
        {
            GetAllCategory(categoryRepo);
            Console.Write("Silinecek Kategori Id: ");
            int deleteId = int.Parse(Console.ReadLine());
            
            if (categoryRepo.GetById(deleteId) != null)
            {
                Console.Write("a -- Çöp kutusuna gönder ==> \nb -- Sil ==> ");
                string result = Console.ReadLine();
                if (result == "a")
                {
                    categoryRepo.Delete(deleteId);
                    Console.WriteLine(categoryRepo.Save() ? "Başarılı" : "Başarısız!");
                }
                else if (result == "b")
                {
                    categoryRepo.SoftDelete(deleteId);
                    Console.WriteLine(categoryRepo.Save() ? "Başarılı" : "Başarısız!");

                }
                else
                {
                    Console.WriteLine("Yanlış bir seçim yaptınız.");
                }
                return;
            }
            else
            {
                Console.WriteLine("Bu id ait bir kategori yoktur!!!");
            }
        }

        private static void AddCategory(ICategoryRepo categoryRepo)
        {
            while (true)
            {
                Console.WriteLine("Lütfen Eklemek istediğiniz kategoriyi giriniz.");
                string kategori = Console.ReadLine();

                // Aynı isimde kategori var mı kontrol et
                var mevcutKategoriler = categoryRepo.GetByName(kategori.ToLower());

                if (mevcutKategoriler.Any())
                {
                    Console.WriteLine("Bu isimde bir kategori zaten mevcut!");
                }
                else
                {
                    // Yeni kategori oluştur ve ekle
                    Category yeniKategori = new Category()
                    {
                        Name = kategori
                    };

                    categoryRepo.Add(yeniKategori);
                    Console.WriteLine(categoryRepo.Save() ? "Başarılı" : "Başarısız");
                }
                // ✅ Devam etmek isteyip istemediğini sor
                Console.Write("\nBaşka kategori eklemek ister misiniz? (e/h): ");
                string devam = Console.ReadLine().ToLower();

                if (devam != "e" && devam != "evet")
                    break; // Döngüden çık
            }
        }
        private static void GetAllCategory(ICategoryRepo categoryRepo)
        {
            foreach (var item in categoryRepo.GetAll())
            {
                Console.WriteLine($"[{item.Id}] {item.Name}");
            }
        }
    }
}
