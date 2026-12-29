using System.Drawing.Drawing2D;

namespace KayipEsya.UI;

/// <summary>
/// Uygulamanın ortak görünümü: renkler, düğme stilleri, tablo görünümü ve renkli durum etiketleri.
/// Formlar ve sayfalar kurucularında <see cref="Uygula"/> çağırır. Düğmenin stili tasarımcıdaki Tag
/// özelliğinden okunur: "birincil", "basari", "tehlike", "menu"; boş bırakılırsa ikincil (beyaz) düğme olur.
/// Etiketler için Tag: "baslik", "soluk", "bilgi", "menuBaslik", "menuSoluk". Paneller için: "kart", "menu".
/// </summary>
internal static class Tema
{
    public static readonly Color Arkaplan = Color.FromArgb(244, 246, 250);
    public static readonly Color Kart = Color.White;
    public static readonly Color Kenar = Color.FromArgb(226, 232, 240);
    public static readonly Color Yazi = Color.FromArgb(30, 41, 59);
    public static readonly Color Soluk = Color.FromArgb(100, 116, 139);
    public static readonly Color Menu = Color.FromArgb(30, 41, 59);
    public static readonly Color MenuUzeri = Color.FromArgb(51, 65, 85);
    public static readonly Color MenuYazi = Color.FromArgb(226, 232, 240);
    public static readonly Color MenuSoluk = Color.FromArgb(148, 163, 184);
    public static readonly Color Birincil = Color.FromArgb(37, 99, 235);
    public static readonly Color BirincilKoyu = Color.FromArgb(29, 78, 216);
    public static readonly Color Basari = Color.FromArgb(22, 163, 74);
    public static readonly Color BasariKoyu = Color.FromArgb(21, 128, 61);
    public static readonly Color Tehlike = Color.FromArgb(220, 38, 38);
    public static readonly Color Secili = Color.FromArgb(219, 234, 254);
    public static readonly Color PasifArka = Color.FromArgb(226, 232, 240);
    public static readonly Color PasifYazi = Color.FromArgb(148, 163, 184);

    public static readonly Font BaslikFont = new("Segoe UI", 16F, FontStyle.Bold);
    public static readonly Font KartDegerFont = new("Segoe UI", 18F, FontStyle.Bold);
    public static readonly Font KalinFont = new("Segoe UI", 10F, FontStyle.Bold);
    public static readonly Font MenuFont = new("Segoe UI", 10F);
    private static readonly Font RozetFont = new("Segoe UI", 8.5F, FontStyle.Bold);
    private static readonly Font BaslikSatiriFont = new("Segoe UI", 9F, FontStyle.Bold);

    /// <summary>Kontrolü ve içindeki bütün kontrolleri temaya göre boyar.</summary>
    public static void Uygula(Control kok)
    {
        if (kok is Form or UserControl)
        {
            kok.BackColor = Arkaplan;
            kok.ForeColor = Yazi;
        }
        foreach (Control c in kok.Controls)
        {
            Boya(c);
            if (c is not UserControl) Uygula(c); // sayfalar kendi temasını kendileri uygular
        }
    }

    private static void Boya(Control c)
    {
        var etiket = c.Tag as string;
        switch (c)
        {
            case Button b:
                DugmeBoya(b, etiket);
                break;
            case Label l:
                EtiketBoya(l, etiket);
                break;
            case TextBox t:
                t.BorderStyle = BorderStyle.FixedSingle;
                break;
            case ComboBox cb:
                cb.FlatStyle = FlatStyle.Flat;
                break;
            case CheckBox ch:
                ch.ForeColor = Yazi;
                break;
            case DataGridView d:
                IzgaraBoya(d);
                break;
            case Panel p when etiket == "kart":
                p.BackColor = Kart;
                p.Paint += KenarCiz;
                break;
            case Panel p when etiket == "menu":
                p.BackColor = Menu;
                break;
        }
    }

    private static void KenarCiz(object? sender, PaintEventArgs e)
    {
        if (sender is not Control c) return;
        using var kalem = new Pen(Kenar);
        e.Graphics.DrawRectangle(kalem, 0, 0, c.Width - 1, c.Height - 1);
    }

    private static void EtiketBoya(Label l, string? etiket)
    {
        switch (etiket)
        {
            case "baslik":
                l.Font = BaslikFont;
                l.ForeColor = Yazi;
                break;
            case "soluk":
                l.ForeColor = Soluk;
                break;
            case "bilgi":
                l.BackColor = Secili;
                l.ForeColor = Color.FromArgb(30, 64, 175);
                l.Padding = new Padding(8);
                break;
            case "menuBaslik":
                l.ForeColor = Color.White;
                l.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                break;
            case "menuSoluk":
                l.ForeColor = MenuSoluk;
                break;
        }
    }

    private static void DugmeBoya(Button b, string? stil)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.Cursor = Cursors.Hand;
        b.FlatAppearance.BorderSize = 0;
        Color arka, yazi, uzeri;
        switch (stil)
        {
            case "birincil":
                (arka, yazi, uzeri) = (Birincil, Color.White, BirincilKoyu);
                break;
            case "basari":
                (arka, yazi, uzeri) = (Basari, Color.White, BasariKoyu);
                break;
            case "tehlike":
                (arka, yazi, uzeri) = (Kart, Tehlike, Color.FromArgb(254, 242, 242));
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
                break;
            case "menu":
                (arka, yazi, uzeri) = (Menu, MenuYazi, MenuUzeri);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(10, 0, 0, 0);
                b.Font = MenuFont;
                break;
            default:
                (arka, yazi, uzeri) = (Kart, Yazi, Color.FromArgb(241, 245, 249));
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Kenar;
                break;
        }
        b.BackColor = arka;
        b.ForeColor = yazi;
        b.FlatAppearance.MouseOverBackColor = uzeri;
        b.FlatAppearance.MouseDownBackColor = uzeri;

        // Düz düğmeler kapatıldığında rengini kendiliğinden soldurmaz; bunu biz yaparız.
        void Guncelle()
        {
            b.BackColor = b.Enabled ? arka : PasifArka;
            b.ForeColor = b.Enabled ? yazi : PasifYazi;
        }
        b.EnabledChanged += (_, _) => Guncelle();
        Guncelle();
    }

    /// <summary>Menü düğmesini seçili (mavi) veya normal gösterir.</summary>
    public static void MenuSec(Button secilen, params Button[] digerleri)
    {
        foreach (var d in digerleri)
        {
            d.BackColor = Menu;
            d.FlatAppearance.MouseOverBackColor = MenuUzeri;
        }
        secilen.BackColor = Birincil;
        secilen.FlatAppearance.MouseOverBackColor = Birincil;
    }

    private static void IzgaraBoya(DataGridView d)
    {
        d.BorderStyle = BorderStyle.None;
        d.BackgroundColor = Kart;
        d.GridColor = Kenar;
        d.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        d.EnableHeadersVisualStyles = false;
        d.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        d.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        d.ColumnHeadersHeight = 38;
        d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        d.ColumnHeadersDefaultCellStyle.ForeColor = Soluk;
        d.ColumnHeadersDefaultCellStyle.Font = BaslikSatiriFont;
        d.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
        d.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        d.DefaultCellStyle.BackColor = Kart;
        d.DefaultCellStyle.ForeColor = Yazi;
        d.DefaultCellStyle.SelectionBackColor = Secili;
        d.DefaultCellStyle.SelectionForeColor = Yazi;
        d.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        d.RowTemplate.Height = 36;
        d.RowHeadersVisible = false;
        d.CellPainting += RozetCiz;
    }

    /// <summary>"colDurum" adlı sütundaki metni renkli, yuvarlak köşeli bir etiket olarak çizer.</summary>
    private static void RozetCiz(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (sender is not DataGridView d || e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (d.Columns[e.ColumnIndex].Name != "colDurum" || e.Value is not string metin || metin.Length == 0) return;

        e.PaintBackground(e.CellBounds, true);
        var (arka, yazi) = RozetRenkleri(metin);
        var olcu = TextRenderer.MeasureText(metin, RozetFont);
        var alan = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2, olcu.Width + 14, 22);

        var g = e.Graphics!;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var yol = YuvarlakDikdortgen(alan, 11))
        using (var firca = new SolidBrush(arka))
            g.FillPath(firca, yol);
        TextRenderer.DrawText(g, metin, RozetFont, alan, yazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        e.Handled = true;
    }

    public static (Color Arka, Color Yazi) RozetRenkleri(string durum) => durum switch
    {
        "Bekliyor" => (Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
        "Süresi doldu" => (Color.FromArgb(254, 226, 226), Color.FromArgb(153, 27, 27)),
        "Teslim edildi" or "Eşleşti" or "Aktif" => (Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52)),
        "Açık" => (Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 175)),
        _ => (Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105))
    };

    private static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
    {
        int cap = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    /// <summary>Özet kartı (başlık + büyük sayı) oluşturup tablonun verilen sütununa ekler; sayı etiketini döndürür.</summary>
    public static Label OzetKartiEkle(TableLayoutPanel tablo, int sutun, string baslik)
    {
        var kart = new Panel { Dock = DockStyle.Fill, Tag = "kart", Margin = new Padding(0, 0, sutun < tablo.ColumnCount - 1 ? 10 : 0, 0) };
        var lblBaslik = new Label { Text = baslik, AutoSize = true, Location = new Point(16, 12), Tag = "soluk" };
        var lblDeger = new Label { Text = "-", AutoSize = true, Location = new Point(14, 32), Font = KartDegerFont, ForeColor = Yazi };
        kart.Controls.Add(lblBaslik);
        kart.Controls.Add(lblDeger);
        tablo.Controls.Add(kart, sutun, 0);
        Boya(kart);
        Boya(lblBaslik);
        return lblDeger;
    }
}

/// <summary>Formların ve sayfaların ortak yardımcıları.</summary>
internal static class Arayuz
{
    public static void SonucuGoster(IWin32Window sahip, BLL.IslemSonucu sonuc) =>
        MessageBox.Show(sahip, sonuc.Mesaj, sonuc.Basarili ? "İşlem tamamlandı" : "İşlem yapılamadı",
            MessageBoxButtons.OK, sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

    /// <summary>Veri tabanı bağlantısı gibi beklenmeyen hataları kullanıcıya gösterir, uygulamayı kapatmaz.</summary>
    public static void Guvenli(Action islem)
    {
        try
        {
            islem();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Beklenmeyen bir hata oluştu. Veri tabanı bağlantısını kontrol edin.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Sayfa (UserControl) içinden açılan pencerelerin sahibi: sayfayı taşıyan ana form.</summary>
    public static IWin32Window Sahip(Control c) => (IWin32Window?)c.FindForm() ?? c;
}
