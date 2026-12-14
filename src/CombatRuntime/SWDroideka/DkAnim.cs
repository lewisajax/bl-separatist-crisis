// SWDroideka - animation table reader and small maths helpers for the droideka drawn by DroidekaBehavior.cs.
// The table (ModuleData/dka_droideka_anim.txt) holds, per clip and frame, a rotation (quaternion x y z w) and an origin (x y z) for
// each of the rigid parts named on its 'parts' line, in Bannerlord space (x right, y forward, z up, metres). Format: see ASSET_SPEC.md.
// C# 5 (no $"", no ?., no expression-bodied members), .NET Framework 4.7.2, Bannerlord v1.5.7.
using System;
using System.Collections.Generic;
using System.Globalization;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SWDroideka
{
    // ------------------------------------------------------------------ animation table (sw_droideka_anim.txt)
    internal sealed class DkAnim
    {
        public float Fps = 15f;
        public string[] Parts = new string[0];
        public int[] ArmL = new int[0], ArmR = new int[0];
        public readonly List<Vec3> MuzzleL = new List<Vec3>(), MuzzleR = new List<Vec3>();
        public readonly Dictionary<string, float[]> Values = new Dictionary<string, float[]>();
        public readonly Dictionary<string, DkClip> Clips = new Dictionary<string, DkClip>();
        public int HandL = -1, HandR = -1, UpperL = -1, UpperR = -1;

        public float V(string k, float def) { float[] a; return Values.TryGetValue(k, out a) && a.Length > 0 ? a[0] : def; }
        public Vec3 V3(string k, Vec3 def) { float[] a; return Values.TryGetValue(k, out a) && a.Length >= 3 ? new Vec3(a[0], a[1], a[2], -1f) : def; }

        public static DkAnim Load(string path, out string error)
        {
            error = null;
            DkAnim d = new DkAnim();
            DkClip cur = null;
            CultureInfo inv = CultureInfo.InvariantCulture;
            int lineNo = 0;
            foreach (string raw in System.IO.File.ReadAllLines(path))
            {
                lineNo++;
                int h = raw.IndexOf('#');
                string line = (h >= 0 ? raw.Substring(0, h) : raw).Trim();
                if (line.Length == 0) continue;
                string[] t = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                switch (t[0])
                {
                    case "fps": d.Fps = float.Parse(t[1], inv); break;
                    case "parts":
                        d.Parts = new string[int.Parse(t[1], inv)];
                        for (int i = 0; i < d.Parts.Length; i++) d.Parts[i] = t[2 + i];
                        break;
                    case "arm_l": d.ArmL = d.Idx(t); break;
                    case "arm_r": d.ArmR = d.Idx(t); break;
                    case "muzzle":
                        (t[1] == "l" ? d.MuzzleL : d.MuzzleR).Add(new Vec3(float.Parse(t[2], inv), float.Parse(t[3], inv), float.Parse(t[4], inv), -1f));
                        break;
                    case "value":
                        float[] v = new float[t.Length - 2];
                        for (int i = 0; i < v.Length; i++) v[i] = float.Parse(t[2 + i], inv);
                        d.Values[t[1]] = v;
                        break;
                    case "clip":
                        cur = new DkClip();
                        cur.Name = t[1]; cur.Count = int.Parse(t[2], inv); cur.Loop = t[3] == "1";
                        cur.Data = new float[cur.Count * d.Parts.Length * 7];
                        d.Clips[cur.Name] = cur;
                        break;
                    case "f":
                        if (cur == null || cur.Filled >= cur.Count) { error = "line " + lineNo + ": frame outside a clip"; return null; }
                        int n = d.Parts.Length * 7;
                        if (t.Length - 1 != n) { error = "line " + lineNo + ": " + (t.Length - 1) + " numbers, expected " + n; return null; }
                        int o = cur.Filled * n;
                        for (int i = 0; i < n; i++) cur.Data[o + i] = float.Parse(t[1 + i], inv);
                        cur.Filled++;
                        break;
                }
            }
            foreach (DkClip c in d.Clips.Values) if (c.Filled != c.Count) { error = "clip " + c.Name + " has " + c.Filled + " of " + c.Count + " frames"; return null; }
            string[] need = { "idle", "walk", "fold", "roll", "unfold", "brace" };
            foreach (string s in need) if (!d.Clips.ContainsKey(s)) { error = "clip '" + s + "' missing"; return null; }
            d.HandL = Array.IndexOf(d.Parts, "hand_l"); d.HandR = Array.IndexOf(d.Parts, "hand_r");
            d.UpperL = Array.IndexOf(d.Parts, "upperarm_l"); d.UpperR = Array.IndexOf(d.Parts, "upperarm_r");
            if (d.Parts.Length == 0 || d.HandL < 0 || d.HandR < 0 || d.UpperL < 0 || d.UpperR < 0) { error = "parts line missing or no hand/upperarm parts"; return null; }
            return d;
        }

        private int[] Idx(string[] t)
        {
            List<int> r = new List<int>();
            for (int i = 1; i < t.Length; i++) { int k = Array.IndexOf(Parts, t[i]); if (k >= 0) r.Add(k); }
            return r.ToArray();
        }
    }

    internal sealed class DkClip
    {
        public string Name; public int Count; public bool Loop; public float[] Data; public int Filled;
        public float Length(float fps) { return Count <= 1 ? 0f : (Count - 1) / fps; }

        // pose at time t (seconds) into out (parts x 7: qx qy qz qw ox oy oz); loops or clamps
        public void Sample(float t, float fps, int parts, float[] o)
        {
            int n = parts * 7;
            if (Count <= 1) { Array.Copy(Data, 0, o, 0, n); return; }
            float f = t * fps;
            float len = Count - 1;
            if (Loop) { f = f % len; if (f < 0f) f += len; }
            else f = Math.Max(0f, Math.Min(len, f));
            int i0 = (int)Math.Floor(f);
            if (i0 >= Count - 1) { Array.Copy(Data, (Count - 1) * n, o, 0, n); return; }
            float u = f - i0;
            DkMath.Blend(Data, i0 * n, Data, (i0 + 1) * n, u, parts, o);
        }
    }

    internal static class DkMath
    {
        // per part: nlerp of the quaternion (shortest way), lerp of the origin. a/b may be the same array.
        public static void Blend(float[] a, int ao, float[] b, int bo, float u, int parts, float[] o)
        {
            float w = 1f - u;
            for (int p = 0; p < parts; p++)
            {
                int i = p * 7, ia = ao + i, ib = bo + i;
                float dot = a[ia] * b[ib] + a[ia + 1] * b[ib + 1] + a[ia + 2] * b[ib + 2] + a[ia + 3] * b[ib + 3];
                float s = dot < 0f ? -u : u;
                float x = a[ia] * w + b[ib] * s, y = a[ia + 1] * w + b[ib + 1] * s, z = a[ia + 2] * w + b[ib + 2] * s, q = a[ia + 3] * w + b[ib + 3] * s;
                float len = (float)Math.Sqrt(x * x + y * y + z * z + q * q);
                if (len < 1e-6f) { x = 0f; y = 0f; z = 0f; q = 1f; len = 1f; }
                o[i] = x / len; o[i + 1] = y / len; o[i + 2] = z / len; o[i + 3] = q / len;
                o[i + 4] = a[ia + 4] * w + b[ib + 4] * u; o[i + 5] = a[ia + 5] * w + b[ib + 5] * u; o[i + 6] = a[ia + 6] * w + b[ib + 6] * u;
            }
        }

        // quaternion (x,y,z,w) -> Mat3 whose s/f/u are the images of the local x/y/z axes (the convention of Mat3 * Vec3)
        public static Mat3 QM(float x, float y, float z, float w)
        {
            Vec3 s = new Vec3(1f - 2f * (y * y + z * z), 2f * (x * y + z * w), 2f * (x * z - y * w), -1f);
            Vec3 f = new Vec3(2f * (x * y - z * w), 1f - 2f * (x * x + z * z), 2f * (y * z + x * w), -1f);
            Vec3 u = new Vec3(2f * (x * z + y * w), 2f * (y * z - x * w), 1f - 2f * (x * x + y * y), -1f);
            return new Mat3(in s, in f, in u);
        }

        public static void MQ(Mat3 m, out float x, out float y, out float z, out float w)
        {
            // inverse of QM (m.s = column 0 etc.): r_ij = column j row i
            float r00 = m.s.x, r10 = m.s.y, r20 = m.s.z, r01 = m.f.x, r11 = m.f.y, r21 = m.f.z, r02 = m.u.x, r12 = m.u.y, r22 = m.u.z;
            float tr = r00 + r11 + r22;
            if (tr > 0f) { float s = (float)Math.Sqrt(tr + 1f) * 2f; w = 0.25f * s; x = (r21 - r12) / s; y = (r02 - r20) / s; z = (r10 - r01) / s; }
            else if (r00 > r11 && r00 > r22) { float s = (float)Math.Sqrt(1f + r00 - r11 - r22) * 2f; w = (r21 - r12) / s; x = 0.25f * s; y = (r01 + r10) / s; z = (r02 + r20) / s; }
            else if (r11 > r22) { float s = (float)Math.Sqrt(1f + r11 - r00 - r22) * 2f; w = (r02 - r20) / s; x = (r01 + r10) / s; y = 0.25f * s; z = (r12 + r21) / s; }
            else { float s = (float)Math.Sqrt(1f + r22 - r00 - r11) * 2f; w = (r10 - r01) / s; x = (r02 + r20) / s; y = (r12 + r21) / s; z = 0.25f * s; }
        }

        public static Vec3 Mul(Mat3 m, Vec3 v) { return m.s * v.x + m.f * v.y + m.u * v.z; }
        public static Mat3 Mul(Mat3 a, Mat3 b) { Vec3 s = Mul(a, b.s), f = Mul(a, b.f), u = Mul(a, b.u); return new Mat3(in s, in f, in u); }
        public static Mat3 Axis(Vec3 axis, float a)
        {
            axis.Normalize();
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a), t = 1f - c, x = axis.x, y = axis.y, z = axis.z;
            Vec3 cs = new Vec3(t * x * x + c, t * x * y + s * z, t * x * z - s * y, -1f);
            Vec3 cf = new Vec3(t * x * y - s * z, t * y * y + c, t * y * z + s * x, -1f);
            Vec3 cu = new Vec3(t * x * z + s * y, t * y * z - s * x, t * z * z + c, -1f);
            return new Mat3(in cs, in cf, in cu);
        }
        public static MatrixFrame MF(Mat3 m, Vec3 o) { return new MatrixFrame(in m, in o); }
        public static MatrixFrame Compose(MatrixFrame p, MatrixFrame c) { return MF(Mul(p.rotation, c.rotation), p.origin + Mul(p.rotation, c.origin)); }
        public static float Wrap(float a) { while (a > Math.PI) a -= (float)(2 * Math.PI); while (a < -Math.PI) a += (float)(2 * Math.PI); return a; }
    }

}
