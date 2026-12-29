namespace KayipEsya.Entities;

/// <summary>T.C. kimlik numarasının biçim kontrolü: 11 hane, yalnızca rakam, ilk hane 0 olamaz.</summary>
public static class KimlikNoKontrol
{
    public static bool Gecerli(string? kimlikNo)
    {
        if (string.IsNullOrWhiteSpace(kimlikNo)) return false;
        var no = kimlikNo.Trim();
        return no.Length == 11 && no.All(char.IsAsciiDigit) && no[0] != '0';
    }
}
