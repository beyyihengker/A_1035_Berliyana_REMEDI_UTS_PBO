using System;
using System.Collections.Generic;

public interface ITransaksi
{
    void BarangMasuk(int jumlah);
    void BarangKeluar(int jumlah);
}

public class Barang : ITransaksi
{
    private string _kodeBarang;
    private string _namaBarang;
    private int _stok;

    public Barang(string kode, string nama, int stokAwal)
    {
        _kodeBarang = kode;
        _namaBarang = nama;
        _stok = stokAwal;
    }

    public string KodeBarang { get { return _kodeBarang; } }
    public string NamaBarang
    {
        get { return _namaBarang; }
        set { _namaBarang = value; }
    }

    public int Stok { get { return _stok; } }

    public virtual void TampilkanInfo()
    {
        Console.WriteLine($"Kode: {KodeBarang} | Nama: {NamaBarang} | Stok: {Stok}");
    }

    public virtual void BarangMasuk(int jumlah)
    {
        if (jumlah > 0)
        {
            _stok += jumlah;
            Console.WriteLine($"{jumlah} barang masuk. Stok sekarang: {_stok}");
        }
        else
        {
            Console.WriteLine("Jumlah harus lebih dari 0!");
        }
    }

    public virtual void BarangKeluar(int jumlah)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Jumlah harus lebih dari 0!");
        }
        else if (jumlah > _stok)
        {
            Console.WriteLine("Stok tidak mencukupi!");
        }
        else
        {
            _stok -= jumlah;
            Console.WriteLine($"{jumlah} barang keluar. Stok sekarang: {_stok}");
        }
    }
}

public class BarangMudahPecah : Barang
{
    public BarangMudahPecah(string kode, string nama, int stokAwal)
        : base(kode, nama, stokAwal) { }

    public override void BarangKeluar(int jumlah)
    {
        if (jumlah > 10)
        {
            Console.WriteLine("Barang mudah pecah maksimal keluar 10 unit per transaksi!");
        }
        else
        {
            base.BarangKeluar(jumlah);
        }
    }

    public override void TampilkanInfo()
    {
        Console.WriteLine($"Kode: {KodeBarang} | Nama: {NamaBarang} | Stok: {Stok}");
    }
}

public class Transaksi
{
    public string KodeBarang { get; set; }
    public string JenisTransaksi { get; set; } // IN / OUT
    public int Jumlah { get; set; }
    public DateTime Tanggal { get; set; }

    public void CetakTransaksi()
    {
        Console.WriteLine($"{Tanggal:dd/MM/yyyy HH:mm:ss} | {JenisTransaksi} | Kode: {KodeBarang} | Jumlah: {Jumlah}");
    }
}

class Program
{
    static List<Barang> daftarBarang = new List<Barang>();
    static List<Transaksi> riwayatTransaksi = new List<Transaksi>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== MENU WAREHOUSE BEYSMART ===");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Ubah Nama Barang");
            Console.WriteLine("3. Lihat Semua Barang");
            Console.WriteLine("4. Transaksi Barang Masuk");
            Console.WriteLine("5. Transaksi Barang Keluar");
            Console.WriteLine("6. Lihat Riwayat Transaksi");
            Console.WriteLine("7. Keluar");
            Console.Write("Pilih menu: ");
            int pilih = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (pilih)
            {
                case 1: TambahBarang(); break;
                case 2: UbahBarang(); break;
                case 3: LihatBarang(); break;
                case 4: TransaksiMasuk(); break;
                case 5: TransaksiKeluar(); break;
                case 6: LihatTransaksi(); break;
                case 7: return;
                default: Console.WriteLine("Pilihan tidak valid!"); break;
            }
        }
    }

    static void TambahBarang()
    {
        Console.Write("Masukkan kode barang: ");
        string kode = Console.ReadLine();
        Console.Write("Masukkan nama barang: ");
        string nama = Console.ReadLine();
        Console.Write("Masukkan stok awal: ");
        int stok = int.Parse(Console.ReadLine());
        Console.Write("Jenis barang (1. Umum / 2. Mudah Pecah): ");
        int jenis = int.Parse(Console.ReadLine());

        Barang barang;
        if (jenis == 2)
            barang = new BarangMudahPecah(kode, nama, stok);
        else
            barang = new Barang(kode, nama, stok);

        daftarBarang.Add(barang);
        Console.WriteLine("Barang berhasil ditambahkan!");
    }

    static void UbahBarang()
    {
        Console.Write("Masukkan kode barang yang ingin diubah: ");
        string kode = Console.ReadLine();
        Barang barang = daftarBarang.Find(b => b.KodeBarang == kode);

        if (barang != null)
        {
            Console.Write("Masukkan nama baru: ");
            barang.NamaBarang = Console.ReadLine();
            Console.WriteLine("Data barang berhasil diperbarui!");
        }
        else
        {
            Console.WriteLine("Barang tidak ditemukan!");
        }
    }

    static void LihatBarang()
    {
        Console.WriteLine("=== DAFTAR BARANG ===");
        foreach (var b in daftarBarang)
        {
            b.TampilkanInfo();
        }
    }

    static void TransaksiMasuk()
    {
        Console.Write("Masukkan kode barang: ");
        string kode = Console.ReadLine();
        Barang barang = daftarBarang.Find(b => b.KodeBarang == kode);

        if (barang != null)
        {
            Console.Write("Masukkan jumlah barang masuk: ");
            int jumlah = int.Parse(Console.ReadLine());
            barang.BarangMasuk(jumlah);

            riwayatTransaksi.Add(new Transaksi
            {
                KodeBarang = kode,
                JenisTransaksi = "IN",
                Jumlah = jumlah,
                Tanggal = DateTime.Now
            });
        }
        else
        {
            Console.WriteLine("Barang tidak ditemukan!");
        }
    }

    static void TransaksiKeluar()
    {
        Console.Write("Masukkan kode barang: ");
        string kode = Console.ReadLine();
        Barang barang = daftarBarang.Find(b => b.KodeBarang == kode);

        if (barang != null)
        {
            Console.Write("Masukkan jumlah barang keluar: ");
            int jumlah = int.Parse(Console.ReadLine());
            barang.BarangKeluar(jumlah);

            riwayatTransaksi.Add(new Transaksi
            {
                KodeBarang = kode,
                JenisTransaksi = "OUT",
                Jumlah = jumlah,
                Tanggal = DateTime.Now
            });
        }
        else
        {
            Console.WriteLine("Barang tidak ditemukan!");
        }
    }

    static void LihatTransaksi()
    {
        Console.WriteLine("=== RIWAYAT TRANSAKSI ===");
        foreach (var t in riwayatTransaksi)
        {
            t.CetakTransaksi();
        }
    }
}
