using KayipEsya.DAL;

namespace KayipEsya.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Uygulama doğrudan şifresiz ana ekranla, örnek veriyle açılır. Herkes bekleyen eşyaları görür,
        // kayıp ilanı bırakır, ilanını sorgular. Bölüm MySQL sunucusuna ana ekrandaki
        // "Veritabanına bağlan" düğmesiyle geçilir; görevli ve yönetici "Görevli girişi" ile girer.
        Application.Run(new VitrinForm(DepoSeti.Bellek(ornekVeriYukle: true), ornekVeri: true));
    }
}
