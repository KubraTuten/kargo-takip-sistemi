using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using KargoTakip.Modeller;
using KargoTakip.Servisler;

namespace KargoTakip.Formlar
{
    /// <summary>Bütün gönderilerin listelendiği ana pencere.</summary>
    public class AnaForm : Form
    {
        private readonly KargoYonetici yonetici;
        private readonly KargoDeposu depo;
        private readonly TextBox txtAra = Tema.Kutu(320);
        private readonly ComboBox cmbDurum = Tema.Secim(170, "Bütün durumlar",
            KargoDurum.Hazirlaniyor.Metin(), KargoDurum.Yolda.Metin(), KargoDurum.TeslimEdildi.Metin());
        private readonly DataGridView tablo = Tema.Tablo("Takip No", "Tür", "Gönderen", "Alıcı", "Varış", "Durum", "Ağırlık", "Ücret", "Tarih");
        private readonly Label lblOzet = Tema.Etiket("");

        public AnaForm(KargoYonetici yonetici, KargoDeposu depo)
        {
            this.yonetici = yonetici;
            this.depo = depo;
            KontrolleriYerlestir();
            ListeyiYenile();
        }

        private void KontrolleriYerlestir()
        {
            Tema.Uygula(this, "Kargo Takip Sistemi");
            ClientSize = new Size(1120, 620);
            MinimumSize = new Size(900, 480);
            StartPosition = FormStartPosition.CenterScreen;

            Button btnEkle = Tema.Dugme("Gönderi Ekle", true);
            Button btnDurum = Tema.Dugme("Durum Güncelle", false);
            Button btnSorgula = Tema.Dugme("Gönderi Sorgula", false);
            btnEkle.Click += (s, e) => GonderiEkle();
            btnDurum.Click += (s, e) => DurumGuncelle();
            btnSorgula.Click += (s, e) => Sorgula(SeciliTakipNo());
            FlowLayoutPanel dugmeler = Tema.DugmeSatiri(btnEkle, btnDurum, btnSorgula);
            dugmeler.Margin = new Padding(0, 6, 0, 10);

            txtAra.TextChanged += (s, e) => ListeyiYenile();
            cmbDurum.SelectedIndexChanged += (s, e) => ListeyiYenile();
            var suzgec = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 8) };
            Label lblDurum = Tema.Etiket("Durum");
            lblDurum.Margin = new Padding(24, 6, 14, 6);
            suzgec.Controls.AddRange(new Control[] { Tema.Etiket("Ara"), txtAra, lblDurum, cmbDurum });

            tablo.Dock = DockStyle.Fill;
            foreach (string sutun in new[] { "Ağırlık", "Ücret" })
            {
                tablo.Columns[sutun].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                tablo.Columns[sutun].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            tablo.Columns["Takip No"].FillWeight = 75;
            tablo.Columns["Tür"].FillWeight = 70;
            tablo.Columns["Ağırlık"].FillWeight = 70;
            tablo.Columns["Ücret"].FillWeight = 85;
            tablo.Columns["Varış"].FillWeight = 140;
            tablo.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Sorgula(SeciliTakipNo()); };

            lblOzet.ForeColor = Tema.Ikincil;
            var baslik = new Label { Text = "Kargo Takip Sistemi", Font = Tema.Baslik, AutoSize = true, Margin = new Padding(0, 0, 0, 4) };

            var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(24, 20, 24, 14) };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 3; i++) duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            duzen.Controls.Add(baslik, 0, 0);
            duzen.Controls.Add(dugmeler, 0, 1);
            duzen.Controls.Add(suzgec, 0, 2);
            duzen.Controls.Add(tablo, 0, 3);
            duzen.Controls.Add(lblOzet, 0, 4);
            Controls.Add(duzen);
        }

        private string SeciliTakipNo()
        {
            return tablo.CurrentRow == null ? "" : (string)tablo.CurrentRow.Cells["Takip No"].Value;
        }

        private void ListeyiYenile()
        {
            string secili = SeciliTakipNo();
            tablo.Rows.Clear();
            foreach (Gonderi g in yonetici.Gonderiler.Reverse())
            {
                if (cmbDurum.SelectedIndex > 0 && (int)g.Durum != cmbDurum.SelectedIndex - 1) continue;
                string metin = string.Join(" ", g.TakipNumarasi, g.Gonderen.Numara, g.Gonderen.Ad, g.AliciAd, g.Varis);
                if (!TurkceMetin.Icerir(metin, txtAra.Text)) continue;

                int satir = tablo.Rows.Add(g.TakipNumarasi, g.Tur, g.Gonderen.Ad, g.AliciAd, g.Varis, g.Durum.Metin(),
                    g.Agirlik.ToString("0.##") + " kg", g.TeslimatUcreti().ToString("N2") + " TL", g.GonderimTarihi.ToString("dd.MM.yyyy"));
                if (g.TakipNumarasi == secili) tablo.CurrentCell = tablo.Rows[satir].Cells[0];
            }

            Func<KargoDurum, int> say = d => yonetici.Gonderiler.Count(g => g.Durum == d);
            lblOzet.Text = tablo.Rows.Count == 0
                ? (yonetici.Gonderiler.Count == 0 ? "Henüz gönderi yok. \"Gönderi Ekle\" düğmesiyle başlayın." : "Aramanıza uyan gönderi yok.")
                : $"Toplam {yonetici.Gonderiler.Count} gönderi: {say(KargoDurum.Hazirlaniyor)} hazırlanıyor, {say(KargoDurum.Yolda)} yolda, {say(KargoDurum.TeslimEdildi)} teslim edildi. Ayrıntı için satıra çift tıklayın.";
        }

        private void GonderiEkle()
        {
            using (var form = new GonderiEkleForm(yonetici))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                Kaydet();
                txtAra.Clear();
                cmbDurum.SelectedIndex = 0;
                ListeyiYenile();
                tablo.CurrentCell = tablo.Rows[0].Cells[0];
                MessageBox.Show(this, "Gönderi eklendi.\nTakip numarası: " + form.YeniGonderi.TakipNumarasi, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DurumGuncelle()
        {
            using (var form = new DurumGuncelleForm(yonetici, SeciliTakipNo()))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                Kaydet();
                ListeyiYenile();
            }
        }

        private void Sorgula(string takipNo)
        {
            using (var form = new GonderiSorgulaForm(yonetici, takipNo)) form.ShowDialog(this);
        }

        private void Kaydet()
        {
            try
            {
                depo.Kaydet(yonetici);
            }
            catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException)
            {
                Tema.Uyar(this, "Değişiklik dosyaya kaydedilemedi, program kapanınca kaybolur.\n" + hata.Message);
            }
        }
    }
}
