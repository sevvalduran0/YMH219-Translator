namespace YMH219_Translator;

/// <summary>ComboBox'ta gösterilecek dil bilgisi.</summary>
public class Dil
{
    public string Ad { get; }
    public string Kod { get; }

    public Dil(string ad, string kod)
    {
        Ad = ad;
        Kod = kod;
    }

    // ComboBox bu metni gösterir
    public override string ToString() => Ad;
}
