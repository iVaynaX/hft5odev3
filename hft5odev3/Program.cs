using hft5odev3;

class Program
{
    static void Main()
    {
        // 1) Repo ve Matcher
        var repo = new InMemoryUstaRepository();
        var matcher = new SimpleMatcher(repo);

        // 2) Pricing engine (plugin klasörü örn: "./plugins")
        var engine = new PricingEngine();
        // engine.LoadRulesFromFolder("./plugins"); // gerçek plugin kullanımı
        // demo için manuel ekle:
        engine.AddRule(new BaseFareRule(100m));
        engine.AddRule(new WeekendSurchargeRule());
        engine.AddRule(new EmergencyFeeRule());

        // 3) Vatandaş talebi
        var talep = new Talep { Aciklama = "Tesisat", Adres = "Atatürk Cd. No:1", Acil = true };

        // 4) Match usta
        var usta = matcher.Match(talep);
        if (usta == null) { Console.WriteLine("Usta bulunamadı"); return; }

        // 5) WorkOrder oluştur
        var wo = new WorkOrder(talep) { AtananUsta = usta };

        // 6) Fiyat hesapla
        wo.Fiyat = engine.CalculatePrice(wo);

        // 7) Schedule ekle
        var schedule = new Schedule();
        var today = DateOnly.FromDateTime(DateTime.Today);
        schedule.Add(today, wo);

        // çıktı
        Console.WriteLine("=== Usta Platform Bilgi ===");
        Console.WriteLine($"Usta: {usta.Ad}");
        Console.WriteLine($"Yapacağı İş: {talep.Aciklama}");
        Console.WriteLine($"Toplam Fiyat: {wo.Fiyat} TL");

        // Rota örneği
        wo.Rota = new Route { { 0, 0 }, { 2, 3 }, { 4, 5 } };
        Console.WriteLine("Rota Durakları:");
        Console.WriteLine(wo.Rota.ToString());

        // Yüklü kurallar (elle belirtilmiş)
        Console.WriteLine("Uygulanan Kurallar:");
        Console.WriteLine("- BaseFareRule (Temel ücret 100 TL)");
        Console.WriteLine("- WeekendSurchargeRule (Hafta sonu %20 ek ücret)");
        Console.WriteLine("- EmergencyFeeRule (Acil +50 TL)");
    }
}
