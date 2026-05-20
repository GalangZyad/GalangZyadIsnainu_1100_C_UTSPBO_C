using System;
using System.Collections.Generic;

abstract class TiketBioskop
{
    private string namaPenonton;
    private string idBooking;
    private string judulFilm;

    public string NamaPenonton
    {
        get { return namaPenonton; }
        set { namaPenonton = value; }
    }

    public string IdBooking
    {
        get { return idBooking; }
        set { idBooking = value; }
    }

    public string JudulFilm
    {
        get { return judulFilm; }
        set { judulFilm = value; }
    }
    public TiketBioskop(string namaPenonton, string idBooking, string judulFilm)
    {
        this.namaPenonton = namaPenonton;
        this.idBooking = idBooking;
        this.judulFilm = judulFilm;
    }
    public void TampilInfo()
    {
       Console.WriteLine("##### Informasi Tentang Penonton #####");
        Console.WriteLine($"Nama = {namaPenonton} | ID = {idBooking} | JUDUL = {judulFilm}");
    }
    public abstract double HitungTotalHarga(int jumlahTiket);
}

class TiketReguler : TiketBioskop
{
    public double hargaTiket;

    public TiketReguler(string namaPenonton, string idBooking,
        string judulFilm, double hargaTiket)
        : base(namaPenonton, idBooking, judulFilm)
    {
        this.hargaTiket = hargaTiket;
    }
    public override double HitungTotalHarga(int jumlahTiket)
    {
        return jumlahTiket * hargaTiket;
    }
}

class TiketPremiere : TiketBioskop
{
    public double hargaTiket;
    public double biayaLounge;

    public TiketPremiere(string namaPenonton, string idBooking,
        string judulFilm, double hargaTiket, double biayaLounge)
        : base(namaPenonton, idBooking, judulFilm)
    {
        this.hargaTiket = hargaTiket;
        this.biayaLounge = biayaLounge;
    }

    public override double HitungTotalHarga(int jumlahTiket)
    {
        return (jumlahTiket * hargaTiket) + biayaLounge;
    }
}

class RiwayatNonton
{
    public string jenisStudio;
    public int jumlahTiket;
    public string tanggalNonton;

    public RiwayatNonton(string jenisStudio, int jumlahTiket, string tanggalNonton)
    {
        this.jenisStudio = jenisStudio;
        this.jumlahTiket = jumlahTiket;
        this.tanggalNonton = tanggalNonton;
    }

    public void CetakRiwayat()
    {
        Console.WriteLine($"1. {jenisStudio} | {jumlahTiket} TIKET | {tanggalNonton}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        TiketReguler reguler = new TiketReguler(
            "Galang",
            "GEG001",
            "Anda Ibu Tidak Menikah Dengan Ayah",
            180000
        );

        reguler.TampilInfo();
        Console.WriteLine($"Total Harga = Rp " +
            reguler.HitungTotalHarga(2));

        Console.WriteLine();

        TiketPremiere premiere = new TiketPremiere(
            "ABDIE",
            "POKE001",
            "Kemana Arahnya Ini Ayah",
            100000,
            50000
        );

        premiere.TampilInfo();
        Console.WriteLine("Total Harga = Rp " +
            premiere.HitungTotalHarga(2));

        Console.WriteLine();

        RiwayatNonton riwayat1 =
            new RiwayatNonton("Premiere", 2, "13 Mei 2025");

        Console.WriteLine("### Riwayat Nonton ###");
        riwayat1.CetakRiwayat();
    }
}