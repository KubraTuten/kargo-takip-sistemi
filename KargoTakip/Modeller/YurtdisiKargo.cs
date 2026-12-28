namespace KargoTakip.Modeller
{
    public class YurtdisiKargo : Gonderi
    {
        public string Ulke { get; }
        public string GumrukKodu { get; }

        public YurtdisiKargo(GonderiBilgisi bilgi, string ulke, string gumrukKodu) : base(bilgi)
        {
            Ulke = Zorunlu(ulke, "Ülke");
            GumrukKodu = Zorunlu(gumrukKodu, "Gümrük kodu");
        }

        public override string Tur => "Yurtdışı";
        public override string Varis => Ulke + " (" + GumrukKodu + ")";
        protected override decimal KiloUcreti => 50m;
    }
}
