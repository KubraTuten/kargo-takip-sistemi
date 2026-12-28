using System.Drawing;
using System.Windows.Forms;
using KargoTakip.Modeller;

namespace KargoTakip.Formlar
{
    /// <summary>Bütün pencerelerin ortak renkleri, yazı tipleri ve kontrol oluşturma metotları.</summary>
    internal static class Tema
    {
        public static readonly Color Zemin = Color.FromArgb(252, 251, 253);
        public static readonly Color Ana = Color.FromArgb(102, 86, 144);
        public static readonly Color Acik = Color.FromArgb(240, 238, 244);
        public static readonly Color Vurgu = Color.FromArgb(225, 220, 234);
        public static readonly Color Yazi = Color.FromArgb(42, 45, 51);
        public static readonly Color Ikincil = Color.FromArgb(91, 96, 105);
        public static readonly Color Hata = Color.FromArgb(164, 38, 44);

        public static readonly Font Normal = new Font("Segoe UI", 10F);
        public static readonly Font Kalin = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Baslik = new Font("Segoe UI", 18F, FontStyle.Bold);

        public static void Uygula(Form form, string baslik)
        {
            form.Text = baslik;
            form.Font = Normal;
            form.BackColor = Zemin;
            form.ForeColor = Yazi;
        }

        /// <summary>Küçük yardımcı pencerelerin ortak ayarları.</summary>
        public static void PencereyeUygula(Form form, string baslik)
        {
            Uygula(form, baslik);
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.ShowInTaskbar = false;
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        }

        public static Button Dugme(string metin, bool asil)
        {
            var dugme = new Button
            {
                Text = metin,
                AutoSize = true,
                MinimumSize = new Size(110, 38),
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(0, 0, 10, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = asil ? Ana : Color.White,
                ForeColor = asil ? Color.White : Yazi,
                Font = Kalin,
                UseVisualStyleBackColor = false
            };
            dugme.FlatAppearance.BorderColor = Ana;
            return dugme;
        }

        public static Label Etiket(string metin)
        {
            return new Label { Text = metin, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 14, 6) };
        }

        public static TextBox Kutu(int genislik)
        {
            return new TextBox { Width = genislik, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 4, 0, 4) };
        }

        public static ComboBox Secim(int genislik, params string[] secenekler)
        {
            var secim = new ComboBox { Width = genislik, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 0, 4) };
            secim.Items.AddRange(secenekler);
            secim.SelectedIndex = 0;
            return secim;
        }

        public static FlowLayoutPanel DugmeSatiri(params Control[] dugmeler)
        {
            var satir = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 14, 0, 0) };
            satir.Controls.AddRange(dugmeler);
            return satir;
        }

        /// <summary>Gönderileri sütunlu tablo olarak gösteren, yalnızca okunur liste.</summary>
        public static DataGridView Tablo(params string[] sutunlar)
        {
            var tablo = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                ScrollBars = ScrollBars.Vertical,
                GridColor = Vurgu
            };
            tablo.RowTemplate.Height = 38;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Acik;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Acik;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Yazi;
            tablo.ColumnHeadersDefaultCellStyle.Font = Kalin;
            tablo.DefaultCellStyle.BackColor = Color.White;
            tablo.DefaultCellStyle.Font = Normal;
            tablo.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            tablo.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            tablo.DefaultCellStyle.ForeColor = Yazi;
            tablo.DefaultCellStyle.SelectionBackColor = Vurgu;
            tablo.DefaultCellStyle.SelectionForeColor = Yazi;
            foreach (string sutun in sutunlar) tablo.Columns.Add(sutun, sutun);
            return tablo;
        }

        public static void Uyar(IWin32Window sahip, string mesaj)
        {
            MessageBox.Show(sahip, mesaj, "Kargo Takip Sistemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
