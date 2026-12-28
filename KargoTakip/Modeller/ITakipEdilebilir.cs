namespace KargoTakip.Modeller
{
    /// <summary>Takip numarasıyla izlenebilen her şeyin uyması gereken sözleşme.</summary>
    public interface ITakipEdilebilir
    {
        string TakipNumarasi { get; }
        KargoDurum Durum { get; }
        void DurumGuncelle(KargoDurum yeniDurum);
        string TakipBilgisi();
    }
}
