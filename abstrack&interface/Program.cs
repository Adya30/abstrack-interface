// abstract

//class program
//{
//    static void Main(string[] args)
//    {
//        kuntinlanak kuntilanak1 = new kuntinlanak {nama = "kuntilanak jinak"};
//        kuntilanak1.Menakuti();
//        kuntilanak1.info();

//    }
//}

abstract class Hantu
{
    public string nama { get; set; }

    public abstract void Menakuti();

    public abstract void Menghilang();
    public void info()
    {
        Console.WriteLine($"Nama hantu {nama}");
    }
}

class kuntinlanak : Hantu
{
    public override void Menakuti()
    {
        Console.WriteLine($"nama {nama} sedang menakuti sesorang");
    }

    public override void Menghilang()
    {
        Console.WriteLine($"{nama} sedang menghilang");
    }
}

abstract class produk
{
    public abstract void TambahProduk();

    public abstract void HapusProduk();
}

class marketplace : produk
{
    public override void TambahProduk()
    {
        Console.WriteLine("Produk di tambahan di database");
    }

    public override void HapusProduk()
    {
        Console.WriteLine("Produk di hapus dari database");
    }
}

public interface IHubungan
{
    void Setia();
    void MenerimaApaAdanya();
    void AkuGakMauKaloGakSamaKamu();
}

public interface ISifat
{
    void ActOfService();
    void SoftSpoken();
}

class Adya : IHubungan, ISifat
{
    public void Setia()
    {
        Console.WriteLine("Aku beneran setia sama kamu");
    }

    public void ActOfService()
    {
        Console.WriteLine("Adya selalu perhatian");
    }

    public void SoftSpoken()
    {
        Console.WriteLine("Adya selalu soft spoken");
    }

    public void MenerimaApaAdanya()
    {
        Console.WriteLine("Aku menerima kamu apa adanya");
    }

    public void AkuGakMauKaloGakSamaKamu()
    {
        Console.WriteLine("Aku ga bisa hidup tanpa kamu");
    }
}

class Danu : IHubungan
{
    public void Setia()
    {
        Console.WriteLine("Aku lebih memilih dia daripada kamu");
    }

    public void MenerimaApaAdanya()
    {
        Console.WriteLine("Aku menerima kamu kalo apa adanya");
    }

    public void AkuGakMauKaloGakSamaKamu()
    {
        Console.WriteLine("Dia lebih menarik daripada kamu");
    }
}

class program
{
    static void Main(string[] args)
    {
        //method interface
        IHubungan adya = new Adya();
        adya.Setia();

        ISifat adyaSifat = new Adya();
        adyaSifat.SoftSpoken();

        IHubungan danu = new Danu();
        danu.Setia();

        //method sendiri bukan interface
        Adya adya1 = new Adya();
        adya1.Setia();

        //kuntinlanak kuntilanak1 = new kuntinlanak { nama = "kuntilanak jinak" };
        //kuntilanak1.Menakuti();
        //kuntilanak1.info();

    }
}





