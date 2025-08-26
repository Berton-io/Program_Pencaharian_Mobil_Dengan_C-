using System;
using System.Reflection.Metadata.Ecma335;

namespace bab_14
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Selamat datang");
            Console.Write("Masukan Nama mu =");
            string nama = Console.ReadLine();
            Console.WriteLine("Halo, " + nama + "! Selamat datang");

            Console.Write("Silahkan Masukan Umur Anda");
            string umur = Console.ReadLine();

            Console.WriteLine("Untuk umur anda " + umur + nama);
            Console.Write("masukan Nomor Identitas anda = ");
            int nomor = int.Parse(Console.ReadLine());

            dashboard();

        }
        static void dashboard()
        {
            Console.WriteLine(" Selamat datang kedalam Shoorom Motor");
            Console.WriteLine("=====================================================");
            Console.WriteLine("Home | Product | Promo | Pembayaran| About | Services");
            Console.WriteLine("=====================================================");
             Console.Write("Silahakan Pilih Menu: ");
            string pilih = Console.ReadLine();
            if (pilih == "Home")
            {
                Console.WriteLine("Berhasil masuk ke halaman Home");
                
            }
            else if (pilih == "Product")
            {
                Console.WriteLine("Berhasil masuk ke halaman Product");
                product();
            }
            else if (pilih == "Promo")
            {
                Console.WriteLine("Berhasil masuk ke halaman Promo");
            }
            else if (pilih == "About")
            {
                Console.WriteLine("Berhasil masuk ke halaman About");
            }
            else if (pilih == "Services")
            {
                Console.WriteLine("Berhasil masuk ke halaman Services");
            }
            else
            {
                Console.WriteLine("Menu tidak ditemukan, silakan coba lagi.");
            }
        }
       
        static void product()
        {
            Console.WriteLine("Silahkan Mau Membeli apa");
            Console.WriteLine("======================================");
            Console.WriteLine("Honda | Daihatsu | Mitsubishi | Toyota");
            Console.WriteLine("======================================");
            Console.Write("Silahkan Pilih Merek Mobil Terlebih Dahulu: ");
            string merek = Console.ReadLine();
            if (merek == "Honda")
            {
                Console.WriteLine("Anda memilih Honda");
                Honda();
            }
            else if (merek == "Daihatsu")
            {
                Console.WriteLine("Anda memilih Daihatsu");
                daihatsu();
            }
            else if (merek == "Mitsubishi")
            {
                Console.WriteLine("Anda memilih Mitsubishi");
                Mitsubishi();
            }
            else if (merek == "Toyota")
            {
                Console.WriteLine("Anda memilih Toyota");
                Toyota();
            }
            else
            {
                Console.WriteLine("Merek tidak ditemukan, silakan coba lagi.");
            }
        }
        static void Honda()
        {
            Console.WriteLine("Silahkan Pilih Tipe Mobil Honda");
            Console.WriteLine("=================================================");
            Console.WriteLine("Honda Brio | Honda Jazz | Honda HR-V | Honda CR-V");
            Console.WriteLine("=================================================");
            Console.Write("Silahkan Pilih Tipe Mobil Honda Terlebih Dahulu : ");
            string tipe = Console.ReadLine();
            if (tipe == "Honda Brio")
            {
                Console.WriteLine("Anda memilih Honda Brio");
                Console.WriteLine("Tipe ini dikenal dengan desain kompak dan efisien.");
            }
            else if (tipe == "Honda Jazz")
            {
                Console.WriteLine("Anda memilih Honda Jazz");
            }
            else if (tipe == "Honda HR-V")
            {
                Console.WriteLine("Anda memilih Honda HR-V");
            }
            else if (tipe == "Honda CR-V")
            {
                Console.WriteLine("Anda memilih Honda CR-V");
            }
            else
            {
                Console.WriteLine("Tipe tidak ditemukan, silakan coba lagi.");
            }
        }
        static void daihatsu()
        {
            Console.WriteLine("Silahkan Pilih Tipe Mobil Daihatsu");
            Console.WriteLine("=================================================================");
            Console.WriteLine("Daihatsu Ayla | Daihatsu Sigra | Daihatsu Terios | Daihatsu Xenia");
            Console.WriteLine("=================================================================");
            Console.Write("Silahkan Pilih Tipe Mobil Daihatsu Terlebih Dahulu");
            string tipe = Console.ReadLine();
            if (tipe == "Daihatsu Ayla")
            {
                Console.WriteLine("Anda memilih Daihatsu Ayla");
            }
            else if (tipe == "Daihatsu Sigra")
            {
                Console.WriteLine("Anda memilih Daihatsu Sigra");
            }
            else if (tipe == "Daihatsu Terios")
            {
                Console.WriteLine("Anda memilih Daihatsu Terios");
            }
            else if (tipe == "Daihatsu Xenia")
            {
                Console.WriteLine("Anda memilih Daihatsu Xenia");
            }
            else
            {
                Console.WriteLine("Tipe tidak ditemukan, silakan coba lagi.");
            }
        }
        static void Mitsubishi()
        {
            Console.WriteLine("Silahkan Pilih Tipe Mobil Mitsubishi");
            Console.WriteLine("=================================================================================");
            Console.WriteLine("Mitsubishi Xpander | Mitsubishi Pajero | Mitsubishi Outlander | Mitsubishi Triton");
            Console.WriteLine("=================================================================================");
            Console.Write("Silahkan Pilih Tipe Mobil Mitsubishi Terlebih Dahulu: ");
            string tipe = Console.ReadLine();
            if (tipe == "Mitsubishi Xpander")
            {
                Console.WriteLine("Anda memilih Mitsubishi Xpander");
                Xpander();

            }
            else if (tipe == "Mitsubishi Pajero")
            {
                Console.WriteLine("Anda memilih Mitsubishi Pajero");
                pajero();
            }
            else if (tipe == "Mitsubishi Outlander")
            {
                Console.WriteLine("Anda memilih Mitsubishi Destinator");
                destinator();
            }
            else if (tipe == "Mitsubishi Triton")
            {
                Console.WriteLine("Anda memilih Mitsubishi Triton");
                triton();
            }
            else
            {
                Console.WriteLine("Tipe tidak ditemukan, silakan coba lagi.");
            }
        }
        static void Xpander()
        {
            Console.WriteLine("Anda memilih Mobil tipe Matsubishi Xpander");
            Console.WriteLine("Berikut ini merupakan Data - Data untuk mobil Xpander");
            Console.WriteLine("=====================================================================================================");
            Console.WriteLine("1. Tipe Mobil Xpander (Ultimate CVT, Ultimate MT, GLS CVT, GLS MT)");
            Console.WriteLine("2. Berikut Ini Pilihan Warna yang Tersedia: Blade Silver Metallic, Graphite Grey, Red Diamond");
            Console.WriteLine("3. Mesin Mobil: 1.5 L MIVEC DOHC 16-Valve (kode 4A91), menghasilkan tenaga sekitar 104105 PS pada 6.000 rpm");
            Console.WriteLine("4. Kapasitas tangki Bahan Bakar Mobil: Sekitar 45 L (Pertalite,Pertamax)");
            Console.WriteLine("5. Diameter Mobil: Panjang: ± 4.595 mm, Lebar: ± 1.750 mm, Tinggi: ± 1.730 mm");
            Console.WriteLine("6. Eksterior: Desain Dynamic Shield yang lebih modern dengan grille lebar,");
            Console.WriteLine("7. Interior: Dashboard dengan desain horizontal axis dan material soft-touch");
            Console.WriteLine("=====================================================================================================");
            Console.Write("Silahakan Masukan Tipe Mobil yang mana: ");
            string tipe = Console.ReadLine();
            if (tipe == "Ultimate CVT")
            {
                Console.WriteLine("Apakah anda ingin melakukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "Ultimate MT")
            {
                Console.WriteLine("Apakah anda ingin melakukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "GLS CVT")
            {
                Console.WriteLine("apakah anda ingin melaukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "GLS MT")
            {
                Console.WriteLine("Apakah Anda Ingin Melakukan Pembayaran");
                  string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else
            {
                Console.WriteLine("Terima Kasih Telah Memilih Kami");
                product();
            }
        }
        static void pajero()
        {
            Console.WriteLine("Anda Memilih Mobil tipe Matsubishi Pajero");
            Console.WriteLine("Berikut ini merupakan Data - Data untuk mobil Pajero");
            Console.WriteLine("=====================================================================================================");
            Console.WriteLine("1. Tipe Mobil Xpander (Dakar (4x2) At, Exceed(4x2) At, Exceed(4x2) MT, GLS (4x4) MT)");
            Console.WriteLine("2. Berikut Ini Pilihan Warna yang Tersedia: Sterling Silver Metallic, Quartz White Pearl, Graphite Grey");
            Console.WriteLine("3. Mesin Mobil: Mesin 2.4 L MIVEC Turbocharged (kode 4N15) dengan tenaga 181 PS 3.500 rpm");
            Console.WriteLine("4. Kapasitas tangki Bahan Bakar Mobil: Sekitar 68 liter (Pertalite,Pertamax)");
            Console.WriteLine("5. Diameter Mobil: Panjang: sekitar 4.785, 4.840 mm, Lebar: 1.815 mm, Tinggi: 1.805 - 1.835 mm");
            Console.WriteLine("6. Eksterior: Grille hexagonal khas dynamic shield, lampu LED, velg alloy 18-inci");
            Console.WriteLine("7. Interior: Head Unit layar sentuh (sekitar 8-inci) dengan Apple CarPlay & Android Auto");
            Console.WriteLine("=====================================================================================================");
            Console.Write("Silahakan Masukan Tipe Mobil yang mana: ");
            string tipe = Console.ReadLine();
            if (tipe == "Dakar (4x2) At")
            {
                Console.WriteLine("Apakah anda ingin melakukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "Exceed(4x2) At")
            {
                Console.WriteLine("Apakah anda ingin melakukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "Exceed(4x2) MT")
            {
                Console.WriteLine("apakah anda ingin melaukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "GLS (4x4) MT")
            {
                Console.WriteLine("Apakah Anda Ingin Melakukan Pembayaran");
                  string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else
            {
                Console.WriteLine("Terima Kasih Telah Memilih Kami");
                product();
            }
        }
        static void destinator()
        {
            Console.WriteLine("Anda Memilih Mobil tipe Matsubishi Destinator");
            Console.WriteLine("Berikut ini merupakan Data - Data untuk mobil Destinator");
            Console.WriteLine("=====================================================================================================");
            Console.WriteLine("1. Tipe Mobil Destinator (Ultimate, Exceed, GLS)");
            Console.WriteLine("2. Berikut Ini Pilihan Warna yang Tersedia: Blade Silver Metallic, Quartz White Pearl, Jet Black Mica");
            Console.WriteLine("3. Mesin Mobil: 1.5 L turbocharged MIVEC (kode 4B40), DOHC 16-valve dengan siklus pembakaran Atkinson dan intercooler");
            Console.WriteLine("4. Kapasitas tangki Bahan Bakar Mobil: Sekitar 68 liter (Pertalite,Pertamax)");
            Console.WriteLine("5. Diameter Mobil: Panjang x Lebar x Tinggi: 4.680 x 1.840 x 1.780 mm");
            Console.WriteLine("6. Eksterior: Sunroof: Panoramic sunroof elektrik");
            Console.WriteLine("7. Interior: Konfigurasi Kursi: Baris kedua lipat 40/20/40, baris ketiga 50/50");
            Console.WriteLine("=====================================================================================================");
            Console.Write("Silahakan Masukan Tipe Mobil yang mana: ");
            string tipe = Console.ReadLine();
            if (tipe == "Ultimate")
            {
                Console.WriteLine("Apakah anda ingin melakukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "Exceed")
            {
                Console.WriteLine("Apakah anda ingin melakukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "GLS")
            {
                Console.WriteLine("apakah anda ingin melaukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else
            {
                Console.WriteLine("Terima Kasih Telah Memilih Kami");
                product();
            }
        }
        static void triton()
        {
            Console.WriteLine("Anda Memilih Mobil tipe Matsubishi Triton");
            Console.WriteLine("Berikut ini merupakan Data - Data untuk mobil triton");
            Console.WriteLine("=====================================================================================================");
            Console.WriteLine("1. Tipe Mobil Triton (Triton Ultimate At Double Cabin, Triton Ultimate Mt Double Cabin, Triton GLS MT Double Cabin, Triton HDX MT Double Cabin)");
            Console.WriteLine("2. Berikut Ini Pilihan Warna yang Tersedia: WHITE DIAMOND, GRAPHITE GREY METALIC, BLACK MICA");
            Console.WriteLine("3. Mesin Mobil: Diesel 2.4 L, 4-silinder, turbo intercooler");
            Console.WriteLine("4. Kapasitas tangki Bahan Bakar Mobil: Sekitar 75 liter (Solar,Bio Solar)");
            Console.WriteLine("5. Diameter Mobil: Panjang 5.265 mm X Lebar 1.865 mm X Tinggi hingga 1.795 mmm");
            Console.WriteLine("6. Eksterior: Desain “Beast Mode” ala Dynamic Shield, lampu LED tajam");
            Console.WriteLine("7. Interior: keyless entry & start, kursi pengemudi elektrik");
            Console.WriteLine("=====================================================================================================");
            Console.Write("Silahakan Masukan Tipe Mobil yang mana: ");
            string tipe = Console.ReadLine();
            if (tipe == "Triton Ultimate At Double Cabin")
            {
                Console.WriteLine("Apakah anda ingin melakukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "Triton Ultimate Mt Double Cabin")
            {
                Console.WriteLine("Apakah anda ingin melakukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "Triton GLS MT Double Cabin")
            {
                Console.WriteLine("apakah anda ingin melaukan Pembayaran");
                string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else if (tipe == "Triton HDX MT Double Cabin")
            {
                Console.WriteLine("Apakah Anda Ingin Melakukan Pembayaran");
                  string pilihan;
                pilihan = Console.ReadLine();
                if (pilihan == "iya")
                {
                    Console.WriteLine("iya");
                    pembayaran();
                }
                else if (pilihan == "tidak")
                {
                    Console.WriteLine("terima Kasih atas Kunjungan");
                    product();
                }
            }
            else
            {
                Console.WriteLine("Terima Kasih Telah Memilih Kami");
                product();
            }
        }
        static void Toyota()
        {
            Console.WriteLine("Silahkan Pilih Tipe Mobil Toyota");
            Console.WriteLine("==============================================================");
            Console.WriteLine("Toyota Avanza | Toyota Innova | Toyota Fortuner | Toyota Camry");
            Console.WriteLine("==============================================================");
            Console.Write("Silahkan Pilih Tipe Mobil Toyota Terlebih Dahulu");
            string tipe = Console.ReadLine();
            if (tipe == "Toyota Avanza")
            {
                Console.WriteLine("Anda memilih Toyota Avanza");
            }
            else if (tipe == "Toyota Innova")
            {
                Console.WriteLine("Anda memilih Toyota Innova");
            }
            else if (tipe == "Toyota Fortuner")
            {
                Console.WriteLine("Anda memilih Toyota Fortuner");
            }
            else if (tipe == "Toyota Camry")
            {
                Console.WriteLine("Anda memilih Toyota Camry");
            }
            else
            {
                Console.WriteLine("Tipe tidak ditemukan, silakan coba lagi.");
            }
        }
        static void pembayaran()
        {
            Console.Write("silahakan Masukan Pilihan Tipe anda; ");
            string tipe = Console.ReadLine();
            Console.WriteLine("Silahakan Masukan Data Pribadi Anda");
            Console.Write("Masukan Nama Anda: ");
            string nama = Console.ReadLine();
            Console.Write("Masukan Jenis Kelamin Anda: ");
            string kelamin = Console.ReadLine();
            Console.Write("Masukan Email Anda: ");
            String email = Console.ReadLine();
            Console.Write("Masukan Nomor Telepon anda: ");
            int telepon = int.Parse(Console.ReadLine());
            Console.WriteLine("Untuk harganya 12.000.000" + tipe);
            Console.Write("Silahkan melakaukan pembayaran");
            string pembayaran = Console.ReadLine();
        }
    }
}
