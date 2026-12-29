namespace KayipEsya.UI;

/// <summary>ComboBox'ta gösterilen metin ile seçilen değeri birlikte tutar ("Tümü" seçeneği için Deger null olur).</summary>
internal sealed class SecimOgesi<T>
{
    public SecimOgesi(string metin, T? deger)
    {
        Metin = metin;
        Deger = deger;
    }

    public string Metin { get; }
    public T? Deger { get; }

    public override string ToString() => Metin;
}

/// <summary>Eşyalar tablosundaki bir satır.</summary>
public sealed class EsyaSatiri
{
    public int Id { get; init; }
    public string TakipNo { get; init; } = "";
    public string Ad { get; init; } = "";
    public string Kategori { get; init; } = "";
    public string Renk { get; init; } = "";
    public string BulunduguYer { get; init; } = "";
    public DateTime BulunmaTarihi { get; init; }
    public DateTime SaklamaBitis { get; init; }

    /// <summary>Renkli etiket olarak çizilir: Bekliyor, Süresi doldu, Teslim edildi, Elden çıkarıldı.</summary>
    public string Durum { get; init; } = "";
}

/// <summary>İlanlar tablosundaki bir satır.</summary>
public sealed class IlanSatiri
{
    public int Id { get; init; }
    public string IlanNo { get; init; } = "";
    public string EsyaAdi { get; init; } = "";
    public string Kategori { get; init; } = "";
    public string Renk { get; init; } = "";
    public string KaybettigiYer { get; init; } = "";
    public DateTime KayipTarihi { get; init; }
    public string Sahip { get; init; } = "";
    public string Telefon { get; init; } = "";
    public string Bildiren { get; init; } = "";
    public string Durum { get; init; } = "";
    public string EslesenEsya { get; init; } = "";
}

/// <summary>Bir ilan için aday eşya satırı.</summary>
public sealed class AdaySatiri
{
    public int EsyaId { get; init; }
    public int Puan { get; init; }
    public string TakipNo { get; init; } = "";
    public string Ad { get; init; } = "";
    public string Renk { get; init; } = "";
    public string BulunduguYer { get; init; } = "";
    public DateTime BulunmaTarihi { get; init; }
    public string Gerekceler { get; init; } = "";
}

/// <summary>Görevliler tablosundaki bir satır.</summary>
public sealed class GorevliSatiri
{
    public int Id { get; init; }
    public string AdSoyad { get; init; } = "";
    public string KullaniciAdi { get; init; } = "";
    public string Rol { get; init; } = "";
    public string Durum { get; init; } = "";
}

/// <summary>DataGridView sütunlarını tek satırda eklemek için yardımcı.</summary>
internal static class Izgara
{
    public static void Kolon(DataGridView izgara, string ozellik, string baslik, int genislik, string? bicim = null)
    {
        var k = new DataGridViewTextBoxColumn
        {
            DataPropertyName = ozellik, HeaderText = baslik, Name = "col" + ozellik, Width = genislik
        };
        if (bicim is not null) k.DefaultCellStyle.Format = bicim;
        izgara.Columns.Add(k);
    }

    /// <summary>Son sütun kalan genişliği doldursun.</summary>
    public static void SonKolonuDoldur(DataGridView izgara) =>
        izgara.Columns[izgara.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

    /// <summary>Verilen Id'ye sahip satırı seçer. Satırın veri nesnesinden Id'yi okumak için fonksiyon alır.</summary>
    public static void SatiriSec<T>(DataGridView izgara, int? id, Func<T, int> idOku) where T : class
    {
        if (!id.HasValue) return;
        foreach (DataGridViewRow satir in izgara.Rows)
        {
            if (satir.DataBoundItem is T veri && idOku(veri) == id.Value)
            {
                satir.Selected = true;
                izgara.CurrentCell = satir.Cells[0];
                return;
            }
        }
    }
}
