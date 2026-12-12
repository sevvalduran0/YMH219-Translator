namespace YMH219_Translator;

public class Form1 : Form
{
    private readonly CeviriServisi _servis = new();
    private readonly List<string> _gecmis = new();

    private readonly ComboBox cmbKaynak = new();
    private readonly ComboBox cmbHedef = new();
    private readonly Button btnDegistir = new();
    private readonly TextBox txtGiris = new();
    private readonly TextBox txtSonuc = new();
    private readonly Button btnCevir = new();
    private readonly Label lblDurum = new();
    private readonly ListBox lstGecmis = new();
    private readonly Button btnKaydet = new();

    public Form1()
    {
        Text = "Çok Dilli Sözlük ve Çeviri";
        Size = new Size(720, 600);
        MinimumSize = new Size(720, 600);
        StartPosition = FormStartPosition.CenterScreen;

        ArayuzuOlustur();
    }

    private void ArayuzuOlustur()
    {
        var diller = new[]
        {
            new Dil("Türkçe", "tr"), new Dil("İngilizce", "en"), new Dil("Almanca", "de"),
            new Dil("Fransızca", "fr"), new Dil("İspanyolca", "es"), new Dil("İtalyanca", "it"),
            new Dil("Rusça", "ru"), new Dil("Arapça", "ar")
        };

        var lblK = new Label { Text = "Kaynak dil:", Left = 20, Top = 20, AutoSize = true };
        cmbKaynak.SetBounds(20, 42, 200, 28);
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Items.AddRange(diller);
        cmbKaynak.SelectedIndex = 0;

        btnDegistir.Text = "⇄";
        btnDegistir.SetBounds(232, 40, 50, 30);
        btnDegistir.Click += (s, e) =>
        {
            int k = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = k;
        };

        var lblH = new Label { Text = "Hedef dil:", Left = 294, Top = 20, AutoSize = true };
        cmbHedef.SetBounds(294, 42, 200, 28);
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Items.AddRange(diller);
        cmbHedef.SelectedIndex = 1;

        var lblG = new Label { Text = "Çevrilecek metin:", Left = 20, Top = 85, AutoSize = true };
        txtGiris.SetBounds(20, 107, 660, 90);
        txtGiris.Multiline = true;
        txtGiris.ScrollBars = ScrollBars.Vertical;
        txtGiris.MaxLength = 500;

        btnCevir.Text = "Çevir";
        btnCevir.SetBounds(20, 207, 120, 34);
        btnCevir.Click += BtnCevir_Click;
        AcceptButton = btnCevir;

        lblDurum.SetBounds(155, 214, 520, 24);
        lblDurum.ForeColor = Color.DimGray;

        var lblS = new Label { Text = "Çeviri:", Left = 20, Top = 252, AutoSize = true };
        txtSonuc.SetBounds(20, 274, 660, 90);
        txtSonuc.Multiline = true;
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;

        var lblGe = new Label { Text = "Çeviri geçmişi:", Left = 20, Top = 378, AutoSize = true };
        lstGecmis.SetBounds(20, 400, 660, 110);

        btnKaydet.Text = "Geçmişi Dosyaya Kaydet";
        btnKaydet.SetBounds(20, 518, 200, 30);
        btnKaydet.Click += BtnKaydet_Click;

        Controls.AddRange(new Control[]
        {
            lblK, cmbKaynak, btnDegistir, lblH, cmbHedef, lblG, txtGiris,
            btnCevir, lblDurum, lblS, txtSonuc, lblGe, lstGecmis, btnKaydet
        });
    }

    private async void BtnCevir_Click(object? sender, EventArgs e)
    {
        var kaynak = (Dil)cmbKaynak.SelectedItem!;
        var hedef = (Dil)cmbHedef.SelectedItem!;

        // İstek sürerken arayüzü kullanıcıya "meşgul" göster
        btnCevir.Enabled = false;
        lblDurum.ForeColor = Color.DimGray;
        lblDurum.Text = "Çevriliyor...";
        txtSonuc.Clear();

        try
        {
            string ceviri = await _servis.CevirAsync(txtGiris.Text.Trim(), kaynak.Kod, hedef.Kod);

            txtSonuc.Text = ceviri;
            lblDurum.ForeColor = Color.SeaGreen;
            lblDurum.Text = "Çeviri tamamlandı.";

            string kayit = $"[{kaynak.Kod}→{hedef.Kod}] {txtGiris.Text.Trim()}  =>  {ceviri}";
            _gecmis.Add(kayit);
            lstGecmis.Items.Insert(0, kayit);
        }
        catch (ArgumentException ex)
        {
            lblDurum.ForeColor = Color.DarkOrange;
            lblDurum.Text = ex.Message;
        }
        catch (Exception ex)
        {
            lblDurum.ForeColor = Color.Firebrick;
            lblDurum.Text = "Hata: " + ex.Message;
            MessageBox.Show(ex.Message, "Çeviri hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            btnCevir.Enabled = true;
        }
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Count == 0)
        {
            MessageBox.Show("Kaydedilecek çeviri yok.", "Bilgi");
            return;
        }

        using var dlg = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "ceviri_gecmisi.txt" };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            File.WriteAllLines(dlg.FileName, _gecmis);
            MessageBox.Show("Geçmiş kaydedildi.", "Bilgi");
        }
    }
}
