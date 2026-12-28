namespace KargoTakip.Modeller
{
    public class YurticiKargo : Gonderi
    {
        public string Il { get; }
        public string Ilce { get; }

        public YurticiKargo(GonderiBilgisi bilgi, string il, string ilce) : base(bilgi)
        {
            Il = Zorunlu(il, "İl");
            Ilce = Zorunlu(ilce, "İlçe");
        }

        public override string Tur => "Yurtiçi";
        public override string Varis => Il + " / " + Ilce;
        protected override decimal KiloUcreti => 20m;
    }
}
