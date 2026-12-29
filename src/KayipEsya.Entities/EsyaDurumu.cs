namespace KayipEsya.Entities;

/// <summary>
/// Bulunan bir eşyanın büroda geçirdiği durumlar.
/// Geçişler yalnızca Bekliyor -> TeslimEdildi veya Bekliyor -> EldenCikarildi yönündedir.
/// Değerler veri tabanındaki esya.durum sütunuyla aynıdır.
/// </summary>
public enum EsyaDurumu
{
    Bekliyor = 1,
    TeslimEdildi = 2,
    EldenCikarildi = 3
}
