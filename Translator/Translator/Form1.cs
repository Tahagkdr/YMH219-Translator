using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi servis = new CeviriServisi();
        private readonly List<string> gecmis = new List<string>();

        private readonly ComboBox cmbKaynak = Liste();
        private readonly ComboBox cmbHedef = Liste();
        private readonly Button btnDegistir = new Button { Text = "⇄", AutoSize = true };
        private readonly Button btnCevir = new Button { Text = "Çevir", AutoSize = true };
        private readonly Button btnTemizle = new Button { Text = "Temizle", AutoSize = true };
        private readonly Button btnKaydet = new Button { Text = "Geçmişi Kaydet", AutoSize = true };
        private readonly TextBox txtKaynak = Kutu(false);
        private readonly TextBox txtHedef = Kutu(true);
        private readonly ListBox lstGecmis = new ListBox
        { Dock = DockStyle.Bottom, Height = 120, HorizontalScrollbar = true };
        private readonly Label lblDurum = new Label
        { Text = "Hazır", Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8) };

        public Form1()
        {
            InitializeComponent();
            Text = "Çok Dilli Çeviri Uygulaması";
            ClientSize = new Size(900, 600);

            cmbKaynak.SelectedIndex = 0;
            cmbHedef.SelectedIndex = 1;
            txtKaynak.MaxLength = CeviriServisi.EnFazlaKarakter;

            var ust = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
            ust.Controls.AddRange(new Control[]
            {
                Etiket("Kaynak dil:"), cmbKaynak, btnDegistir,
                Etiket("Hedef dil:"), cmbHedef,
                btnCevir, btnTemizle, btnKaydet
            });

            var metinler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            metinler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            metinler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            metinler.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            metinler.Controls.Add(txtKaynak, 0, 0);
            metinler.Controls.Add(txtHedef, 1, 0);

            Controls.Add(metinler);
            Controls.Add(lstGecmis);
            Controls.Add(lblDurum);
            Controls.Add(ust);

            btnCevir.Click += btnCevir_Click;
            btnDegistir.Click += btnDegistir_Click;
            btnTemizle.Click += (s, e) =>
            {
                txtKaynak.Clear();
                txtHedef.Clear();
                lblDurum.Text = "Hazır";
            };
            btnKaydet.Click += btnKaydet_Click;
        }

        private static ComboBox Liste()
        {
            var kutu = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
            kutu.Items.AddRange(Dil.Liste().ToArray());
            return kutu;
        }

        private static TextBox Kutu(bool salt) => new TextBox
        {
            Multiline = true,
            Dock = DockStyle.Fill,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = salt,
            Font = new Font("Segoe UI", 12)
        };

        private static Label Etiket(string yazi) =>
            new Label { Text = yazi, AutoSize = true, Margin = new Padding(6, 8, 0, 0) };

        private void Mesgul(bool mesgul)
        {
            btnCevir.Enabled = !mesgul;
            btnDegistir.Enabled = !mesgul;
        }

        private void btnDegistir_Click(object? sender, EventArgs e)
        {
            int kaynak = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = kaynak;

            txtKaynak.Text = txtHedef.Text;
            txtHedef.Clear();
        }

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            var kaynak = (Dil)cmbKaynak.SelectedItem!;
            var hedef = (Dil)cmbHedef.SelectedItem!;
            string metin = txtKaynak.Text.Trim();

            Mesgul(true);
            lblDurum.Text = "● Çevriliyor...";
            try
            {
                string ceviri = await servis.CevirAsync(metin, kaynak.Kod, hedef.Kod);
                txtHedef.Text = ceviri;

                string kayit = $"[{DateTime.Now:HH:mm:ss}] ({kaynak.Kod}→{hedef.Kod}) {metin}  =>  {ceviri}";
                gecmis.Add(kayit);
                lstGecmis.Items.Insert(0, kayit);
                lblDurum.Text = "Çeviri tamamlandı";
            }
            catch (CeviriHatasi ex)
            {
                lblDurum.Text = "Hata: " + ex.Message;
                MessageBox.Show(ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Mesgul(false);
            }
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi yok.");
                return;
            }

            using var pencere = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = "ceviri_gecmisi.txt"
            };

            if (pencere.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                File.WriteAllLines(pencere.FileName, gecmis);
                lblDurum.Text = "Geçmiş kaydedildi";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Kaydedilemedi: " + ex.Message);
            }
        }
    }
}