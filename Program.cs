// --- 1. ANA CALISTIRMA BOLUMU (Her zaman en ustte olamlidir) ---
Console.WriteLine("=== COKLU ODEME VE BILDIRIM SISTEMI ===");
Console.WriteLine("Odenecek tutari giriniz: ");
decimal tutar = Convert.ToDecimal(Console.ReadLine());

Console.Write("Odeme Yontemi Seciniz (1: Kredi Karti, 2: Havale): ");
string secim = Console.ReadLine() ?? "1";

IOdemeStratejisi secilenStrateji = secim == "1" ? new KrediKartiOdeme() : new HavaleOdeme();


OdemeYoneticisi yonetici = new OdemeYoneticisi(secilenStrateji);
yonetici.AboneEkle(new EpostaBildirimi());
yonetici.AboneEkle(new SmsBildirimi());

yonetici.IslemiBaslat(tutar);



// 2. STRATEGY DESENI: Odeme Sozlesmesi ve Stratejiler
public interface IOdemeStratejisi
{
    void OdemeYap(decimal tutar);
}

public class KrediKartiOdeme : IOdemeStratejisi
{
    public void OdemeYap(decimal tutar)
    {
        Console.WriteLine($"[Kredi Karti] {tutar:C2} tutarinda odeme 3D Secure iel tahsil edildi.");
    }
}

public class HavaleOdeme : IOdemeStratejisi
{
    public void OdemeYap(decimal tutar)
    {
        Console.WriteLine($"[Havale/EFT] {tutar:C2} tutarinda odeme banka hesabina aktarildi.");
    }

}

// 3. OBSERVER DESENI: Bildirim Sozlesmesi ve Aboneler
public interface IBildirimAbonesi
{
    void BildirimGonder(string mesaj);
}

public class EpostaBildirimi : IBildirimAbonesi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($" -> E-Posta Gonderildi: {mesaj}");
    }
}

public class SmsBildirimi : IBildirimAbonesi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($" -> SMS Gonderildi: {mesaj}");
    }
}


// --- 4. YONETICI SINIFI ---
public class OdemeYoneticisi
{
    private readonly IOdemeStratejisi _odemeStratejisi;
    private readonly List<IBildirimAbonesi> _aboneler = [];


    public OdemeYoneticisi(IOdemeStratejisi odemeStratejisi)
    {
        _odemeStratejisi = odemeStratejisi;
    }

    public void AboneEkle(IBildirimAbonesi abone)
    {
        _aboneler.Add(abone);
    }

    public void IslemiBaslat(decimal tutar)
    {
        _odemeStratejisi.OdemeYap(tutar);

        foreach (var abone in _aboneler)
        {
            abone.BildirimGonder($"{tutar:C2} tutarindaki odemeniz onaylandi.");
        }
    }
}
