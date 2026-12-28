using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KargoTakip.Modeller;
using KargoTakip.Servisler;

namespace KargoTakip.Formlar
{
    /// <summary>Takip numarasıyla gönderi bulur; ayrıntısını ve müşterinin diğer kargolarını gösterir.</summary>
    public class GonderiSorgulaForm : Form
    {
        private readonly KargoYonetici yonetici;
        private readonly TextBox txtTakipNo = Tema.Kutu(200);
        private readonly Label lblSonuc = Tema.Etiket("Takip numarasını yazıp Sorgula düğmesine basın.");
        private readonly TableLayoutPanel ayrinti = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Visible = false, Margin = new Padding(0, 8, 0, 8) };
        private readonly FlowLayoutPanel adimlar = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Visible = false, Margin = new Padding(0, 8, 0, 4) };
        private readonly Label lblDiger = Tema.Etiket("");
        private readonly DataGridView tabloDiger = Tema.Tablo("Takip No", "Alıcı", "Varış", "Durum");

        public GonderiSorgulaForm(KargoYonetici yonetici, string takipNo)
        {
            this.yonetici = yonetici;
            Tema.PencereyeUygula(this, "Gönderi Sorgula");

            Button btnSorgula = Tema.Dugme("Sorgula", true), btnKapat = Tema.Dugme("Kapat", false);
            btnSorgula.Margin = new Padding(12, 0, 0, 0);
            btnSorgula.Click += (s, e) => Goster();
            btnKapat.DialogResult = DialogResult.Cancel;
            var arama = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
            arama.Controls.AddRange(new Control[] { Tema.Etiket("Takip numarası"), txtTakipNo, btnSorgula });

            lblDiger.Font = Tema.Kalin;
            lblDiger.Visible = tabloDiger.Visible = false;
            tabloDiger.Size = new Size(620, 160);
            tabloDiger.Margin = new Padding(0);

            var duzen = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, MinimumSize = new Size(664, 0), Padding = new Padding(22, 18, 22, 18) };
            foreach (Control k in new Control[] { arama, lblSonuc, adimlar, ayrinti, lblDiger, tabloDiger, Tema.DugmeSatiri(btnKapat) })
                duzen.Controls.Add(k, 0, duzen.RowCount++);
            Controls.Add(duzen);
            AcceptButton = btnSorgula;
            CancelButton = btnKapat;

            if (!string.IsNullOrEmpty(takipNo))
            {
                txtTakipNo.Text = takipNo;
                Goster();
            }
        }

        private void Goster()
        {
            Gonderi g = yonetici.Bul(txtTakipNo.Text);
            adimlar.Visible = ayrinti.Visible = g != null;
            lblDiger.Visible = tabloDiger.Visible = false;
            lblSonuc.Visible = g == null;
            if (g == null)
            {
                lblSonuc.ForeColor = Tema.Hata;
                lblSonuc.Text = "Bu numarada gönderi yok. Numarayı kontrol edip yeniden deneyin.";
                return;
            }
            AdimlariGoster(g.Durum);
            AyrintiyiGoster(g);
            DigerleriniGoster(g);
        }

        private void AdimlariGoster(KargoDurum simdiki)
        {
            adimlar.Controls.Clear();
            foreach (KargoDurum adim in new[] { KargoDurum.Hazirlaniyor, KargoDurum.Yolda, KargoDurum.TeslimEdildi })
            {
                if (adim != KargoDurum.Hazirlaniyor) adimlar.Controls.Add(new Label { Text = "→", AutoSize = true, Padding = new Padding(2, 7, 2, 7), Margin = new Padding(0) });
                bool gecildi = adim <= simdiki;
                adimlar.Controls.Add(new Label
                {
                    Text = adim.Metin(),
                    AutoSize = true,
                    Font = gecildi ? Tema.Kalin : Tema.Normal,
                    Padding = new Padding(12, 7, 12, 7),
                    Margin = new Padding(0),
                    BackColor = adim == simdiki ? Tema.Ana : gecildi ? Tema.Vurgu : Tema.Acik,
                    ForeColor = adim == simdiki ? Color.White : gecildi ? Tema.Yazi : Tema.Ikincil
                });
            }
        }

        private void AyrintiyiGoster(Gonderi g)
        {
            ayrinti.Controls.Clear();
            ayrinti.RowCount = 0;
            var satirlar = new Dictionary<string, string>
            {
                { "Gönderen", g.Gonderen.Ad + " (müşteri no " + g.Gonderen.Numara + "), " + g.GonderenAdres },
                { "Telefon", g.Gonderen.Telefon == "" ? "Kayıtlı değil" : Telefon.Goster(g.Gonderen.Telefon) },
                { "Alıcı", g.AliciAd + ", " + g.AliciAdres },
                { "Tür ve varış", g.Tur + ", " + g.Varis },
                { "Ağırlık", g.Agirlik.ToString("0.##") + " kg" },
                { "Ücret", g.TeslimatUcreti().ToString("N2") + " TL" },
                { "Gönderim tarihi", g.GonderimTarihi.ToString("dd.MM.yyyy HH:mm") }
            };
            foreach (KeyValuePair<string, string> satir in satirlar)
            {
                Label ad = Tema.Etiket(satir.Key);
                ad.ForeColor = Tema.Ikincil;
                Label deger = Tema.Etiket(satir.Value);
                deger.MaximumSize = new Size(480, 0);
                int no = ayrinti.RowCount++;
                ayrinti.Controls.Add(ad, 0, no);
                ayrinti.Controls.Add(deger, 1, no);
            }
        }

        private void DigerleriniGoster(Gonderi g)
        {
            List<Gonderi> digerleri = yonetici.MusterininGonderileri(g.Gonderen.Numara).Where(x => x != g).ToList();
            if (digerleri.Count == 0) return;
            lblDiger.Text = g.Gonderen.Ad + " adlı müşterinin diğer gönderileri";
            tabloDiger.Rows.Clear();
            foreach (Gonderi d in digerleri) tabloDiger.Rows.Add(d.TakipNumarasi, d.AliciAd, d.Varis, d.Durum.Metin());
            tabloDiger.ClearSelection();
            lblDiger.Visible = tabloDiger.Visible = true;
        }
    }
}
