using System;
using System.Collections.Generic;
using System.Globalization;

namespace SeparatistCrisis.MilitaryCareer
{
    // Original Bannerlord implementation inspired by TLD's faction-specific rank progression.
    internal static class CareerRanks
    {
        internal static readonly int[] Thresholds = { 0, 100, 300, 650, 1200, 1800, 2800, 4200, 6000 };
        private static readonly string[] Titles = { "Recruit", "Trooper", "Corporal", "Sergeant", "Veteran", "Lieutenant", "Captain", "Major", "Commander" };
        private static readonly int[] Wages = { 100, 150, 225, 300, 400, 475, 550, 650, 750 };
        internal static int Tier(int xp) { for (int i = Thresholds.Length - 1; i > 0; --i) if (xp >= Thresholds[i]) return i; return 0; }
        internal static string Title(int xp) => Titles[Tier(xp)];
        internal static int Pay(int xp) => Wages[Tier(xp)];
        internal static int Next(int xp) { int tier = Tier(xp); return tier + 1 < Thresholds.Length ? Thresholds[tier + 1] : 0; }
    }

    internal sealed class FactionCareer
    {
        internal int Xp, Days, Victories, Kills, Knockouts;
        internal FactionCareer(int xp, int days, int victories, int kills, int knockouts)
        {
            Xp = Math.Max(0, Math.Min(100000, xp)); Days = Math.Max(0, days); Victories = Math.Max(0, victories);
            Kills = Math.Max(0, kills); Knockouts = Math.Max(0, knockouts);
        }
        internal string Encode() => string.Join(",", Xp, Days, Victories, Kills, Knockouts);
        internal static bool TryDecode(string raw, out FactionCareer career)
        {
            career = new FactionCareer(0, 0, 0, 0, 0);
            string[] p = raw.Split(',');
            if (p.Length != 5) return false;
            int[] x = new int[5];
            for (int i = 0; i < x.Length; i++) if (!int.TryParse(p[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out x[i]) || x[i] < 0) return false;
            career = new FactionCareer(x[0], x[1], x[2], x[3], x[4]); return true;
        }
    }
}

