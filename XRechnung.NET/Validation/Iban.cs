#nullable enable
namespace XRechnung.NET.Validation
{
    /// <summary>IBAN check (structure and ISO 7064 mod 97-10).</summary>
    public static class Iban
    {
        public static bool IsValid(string? iban)
        {
            if (string.IsNullOrWhiteSpace(iban)) return false;
            var s = iban!.Replace(" ", "").ToUpperInvariant();
            if (s.Length < 15 || s.Length > 34) return false;
            if (!char.IsLetter(s[0]) || !char.IsLetter(s[1]) || !char.IsDigit(s[2]) || !char.IsDigit(s[3])) return false;
            var rearranged = s.Substring(4) + s.Substring(0, 4);
            var remainder = 0;
            foreach (var ch in rearranged)
            {
                int value;
                if (ch >= '0' && ch <= '9') value = ch - '0';
                else if (ch >= 'A' && ch <= 'Z') value = ch - 'A' + 10;
                else return false;
                remainder = value > 9 ? (remainder * 100 + value) % 97 : (remainder * 10 + value) % 97;
            }
            return remainder == 1;
        }
    }
}
