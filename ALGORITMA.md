# Proje 3: Çoklu Ödeme ve Bildirim Simulasyonu (C# & Tasarım Desenleri)

## 1. Girdi - İşlem - Çıktı (IPO) Tablosu

| Girdiler (Input) | İşlemler (Process) | Çıktılar (Output) |
| :--- | :--- | :--- |
| Ödeme Tutarı ('decimal')<br>Ödeme Yöntemi ('1': Kart. '2': Havale) | 1. Strategy deseni ('IOdemeStatejisi') ile ilgili ödeme sınıfını seç ve ödemeyi gerçekleştir.<br>2. Ödeme bşarılıysa Observer deseni ('IBildirimAbonesi') ile kayıtlı tüm kanallara (E-Posta, SMS) bildirim gönder. | Ödeme onay mesajı ve<br>E-Posta + SMS bildirim çıktıları |

## 2. Türkçe Sözde Kod (Pseudocode)
1. BAŞLA
2. 'IOdemeStratejisi' arayüzünü tanımla ('OdemeYap(tutar)').
3. 'KrediKartiOdeme' ve 'HavaleOdeme' sınıflarını bu arayüzden türet.
4. 'IBildirimAbonesi' arayüzünü tanımla ('BildirimGonder(mesaj)').
5. 'EpostaBildirimi' ve 'SmsBildirimi' sınıflarını bu arayüzden türet.
6. 'OdemeYoneticisi' sınıfında stratejiyi çalıştır; başarılı olursa abone listesindeki tüm bildirim servislerini döngüyle tetikle.
7. Kullanıcıdan tutar ve yöntem alıp işlemi başlat.
8. BİTİR

## 3. Mermaid Akış Diyagramı
'''mermaid
flowchart ID
    A([Başla]) --> B[/Tutar ve Ödeme Yöntemi Seç/]
    B --> C{Yöntem nedir?}
    C --> 1: Kredi Kartı --> D[KrediKartiOdeme Stratejisi]
    C --> 2: Havale --> E[HavaleOdeme Stratejisi]
    D --> F[OdemeYoneticisi: Ödemeyi İşle]
    E --> F
    F --> G[Observer: Aboneleri Tetikle]
    G --> H[E-Posta Gönderildi]
    G --> I[SMS Gönderildi]
    H --> Z([BİTİR])
    ı --> Z
'''