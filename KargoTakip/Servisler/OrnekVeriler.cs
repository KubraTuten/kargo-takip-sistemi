using KargoTakip.Modeller;

namespace KargoTakip.Servisler
{
    /// <summary>Program ilk kez açıldığında listenin boş görünmemesi için eklenen kurgusal kayıtlar.</summary>
    public static class OrnekVeriler
    {
        public static KargoYonetici Olustur()
        {
            var y = new KargoYonetici();
            Gonderi g1 = y.YurticiEkle("Ahmet Yılmaz", "0500 000 00 01", "Ankara", "Mehmet Demir", "Moda Caddesi 12", 2.5m, "İstanbul", "Kadıköy");
            y.YurticiEkle("Ayşe Kaya", "0500 000 00 02", "İzmir", "Fatma Öz", "Çiçek Sokak 4", 1.8m, "Bursa", "Osmangazi");
            Gonderi g3 = y.YurtdisiEkle("Ali Veli", "0500 000 00 03", "İstanbul", "John Smith", "New York", 3.2m, "ABD", "US001");
            y.YurtdisiEkle("Ahmet Yılmaz", "0500 000 00 01", "Ankara", "Marie Dupont", "Paris", 1.5m, "Fransa", "FR002");
            g1.DurumGuncelle(KargoDurum.Yolda);
            g3.DurumGuncelle(KargoDurum.Yolda);
            g3.DurumGuncelle(KargoDurum.TeslimEdildi);
            return y;
        }
    }
}
