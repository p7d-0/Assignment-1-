using System.Text.RegularExpressions;
public static class Check
{
    public static bool Length(string v, int min, int max) { return v.Length >= min && v.Length <= max; }
    public static bool Email(string v) { return v.Length <= 150 && Regex.IsMatch(v, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"); }
    public static bool Phone(string v) { return v == "" || Regex.IsMatch(v, @"^05[0-9]{8}$"); }
    public static bool Role(string v) { return v == "donor" || v == "receiver"; }
    public static bool City(string v) { return v == "Jeddah" || v == "Makkah" || v == "Riyadh"; }
}
