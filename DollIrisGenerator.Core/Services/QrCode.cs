using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DollIrisGenerator.Services
{
    /// <summary>
    /// Makes a QR code (the desktop app shows the browser app's address, so a phone can open it with its camera).
    /// No external library. Byte mode (UTF-8), error correction M, versions 1–10 (up to 213 bytes), as in
    /// JIS X 0510 (ISO/IEC 18004).
    ///
    /// Ported from the same author's Doll Outing Atelier (<c>js/qr.js</c> / <c>electron/qr.js</c>), which is
    /// checked on a real iPhone. QrCodeTests checks that this makes the same patterns.
    /// </summary>
    public static class QrCode
    {
        // Per version: error-correction codewords per block, and the blocks [(count, data codewords), ...] (level M)
        private static readonly (int Ecc, (int Count, int Data)[] Groups)?[] Blocks =
        {
            null,
            (10, new[] { (1, 16) }), (16, new[] { (1, 28) }), (26, new[] { (1, 44) }), (18, new[] { (2, 32) }), (24, new[] { (2, 43) }),
            (16, new[] { (4, 27) }), (18, new[] { (4, 31) }), (22, new[] { (2, 38), (2, 39) }), (22, new[] { (3, 36), (2, 37) }), (26, new[] { (4, 43), (1, 44) }),
        };

        // Centres of the alignment patterns
        private static readonly int[][] Align =
        {
            Array.Empty<int>(), Array.Empty<int>(), new[] { 6, 18 }, new[] { 6, 22 }, new[] { 6, 26 }, new[] { 6, 30 },
            new[] { 6, 34 }, new[] { 6, 22, 38 }, new[] { 6, 24, 42 }, new[] { 6, 26, 46 }, new[] { 6, 28, 50 },
        };

        public const int MaxVersion = 10;

        /// <summary>White modules around the code (the quiet zone).</summary>
        public const int QuietZone = 4;

        // ---- Reed-Solomon (GF(256), x^8 + x^4 + x^3 + x^2 + 1) ----

        private static int Mul(int x, int y)
        {
            int z = 0;
            for (int i = 7; i >= 0; i--)
            {
                z = (z << 1) ^ ((z >> 7) * 0x11d);
                z ^= ((y >> i) & 1) * x;
            }
            return z;
        }

        private static int[] Divisor(int n)
        {
            var result = new int[n];
            result[n - 1] = 1;
            int root = 1;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    result[j] = Mul(result[j], root);
                    if (j + 1 < n) result[j] ^= result[j + 1];
                }
                root = Mul(root, 0x02);
            }
            return result;
        }

        /// <summary>The error-correction codewords for <paramref name="data"/>.</summary>
        internal static int[] Ecc(IReadOnlyList<int> data, int n)
        {
            var div = Divisor(n);
            var result = new int[n];
            foreach (int b in data)
            {
                int factor = b ^ result[0];
                Array.Copy(result, 1, result, 0, n - 1);
                result[n - 1] = 0;
                for (int i = 0; i < n; i++) result[i] ^= Mul(div[i], factor);
            }
            return result;
        }

        // ---- Codewords ----

        private static int DataCount(int v) => Blocks[v]!.Value.Groups.Sum(g => g.Count * g.Data);

        /// <summary>The data codewords (byte mode) for version <paramref name="v"/>, or null when it does not fit.</summary>
        internal static int[]? Codewords(IReadOnlyList<byte> bytes, int v)
        {
            int capacity = DataCount(v) * 8;
            int countBits = v <= 9 ? 8 : 16;
            var bits = new List<bool>();
            void Put(int value, int len) { for (int i = len - 1; i >= 0; i--) bits.Add(((value >> i) & 1) != 0); }
            Put(0b0100, 4);
            Put(bytes.Count, countBits);
            foreach (byte b in bytes) Put(b, 8);
            if (bits.Count > capacity) return null;
            Put(0, Math.Min(4, capacity - bits.Count)); // terminator
            while (bits.Count % 8 != 0) bits.Add(false);
            var output = new List<int>();
            for (int i = 0; i < bits.Count; i += 8)
            {
                int w = 0;
                for (int k = 0; k < 8; k++) w = (w << 1) | (bits[i + k] ? 1 : 0);
                output.Add(w);
            }
            for (int pad = 0xec; output.Count < capacity / 8; pad ^= 0xec ^ 0x11) output.Add(pad);
            return output.ToArray();
        }

        // Splits into blocks, adds error correction and interleaves
        private static int[] Interleave(int[] data, int v)
        {
            var (n, groups) = Blocks[v]!.Value;
            var blocks = new List<int[]>();
            int at = 0;
            foreach (var (count, k) in groups)
            {
                for (int i = 0; i < count; i++) { blocks.Add(data[at..(at + k)]); at += k; }
            }
            var eccs = blocks.Select(b => Ecc(b, n)).ToList();
            var output = new List<int>();
            int longest = blocks.Max(b => b.Length);
            for (int i = 0; i < longest; i++) foreach (var b in blocks) if (i < b.Length) output.Add(b[i]);
            for (int i = 0; i < n; i++) foreach (var e in eccs) output.Add(e[i]);
            return output.ToArray();
        }

        // ---- Pattern ----

        private static readonly Func<int, int, bool>[] Masks =
        {
            (x, y) => (x + y) % 2 == 0,
            (x, y) => y % 2 == 0,
            (x, y) => x % 3 == 0,
            (x, y) => (x + y) % 3 == 0,
            (x, y) => (x / 3 + y / 2) % 2 == 0,
            (x, y) => (x * y) % 2 + (x * y) % 3 == 0,
            (x, y) => ((x * y) % 2 + (x * y) % 3) % 2 == 0,
            (x, y) => ((x + y) % 2 + (x * y) % 3) % 2 == 0,
        };

        /// <summary>The 15 format bits (level M = 00, and the mask number).</summary>
        internal static int FormatBits(int mask)
        {
            int data = (0b00 << 3) | mask;
            int rem = data;
            for (int i = 0; i < 10; i++) rem = (rem << 1) ^ ((rem >> 9) * 0x537);
            return ((data << 10) | rem) ^ 0x5412;
        }

        /// <summary>The 18 version bits (version 7 and up).</summary>
        internal static int VersionBits(int v)
        {
            int rem = v;
            for (int i = 0; i < 12; i++) rem = (rem << 1) ^ ((rem >> 11) * 0x1f25);
            return (v << 12) | rem;
        }

        private static bool[,] Build(int v, int[] words, int mask)
        {
            int size = v * 4 + 17;
            var m = new bool[size, size]; // [y, x]
            var isFixed = new bool[size, size];
            void Set(int x, int y, bool dark) { m[y, x] = dark; isFixed[y, x] = true; }
            static bool Bit(int value, int i) => ((value >> i) & 1) != 0;

            // Timing
            for (int i = 0; i < size; i++) { Set(6, i, i % 2 == 0); Set(i, 6, i % 2 == 0); }
            // Finders (with their white separators)
            foreach (var (cx, cy) in new[] { (3, 3), (size - 4, 3), (3, size - 4) })
            {
                for (int dy = -4; dy <= 4; dy++)
                {
                    for (int dx = -4; dx <= 4; dx++)
                    {
                        int x = cx + dx, y = cy + dy;
                        if (x < 0 || y < 0 || x >= size || y >= size) continue;
                        int d = Math.Max(Math.Abs(dx), Math.Abs(dy));
                        Set(x, y, d != 2 && d != 4);
                    }
                }
            }
            // Alignment
            var pos = Align[v];
            int last = pos.Length - 1;
            for (int i = 0; i <= last; i++)
            {
                for (int j = 0; j <= last; j++)
                {
                    if ((i == 0 && j == 0) || (i == 0 && j == last) || (i == last && j == 0)) continue;
                    for (int dy = -2; dy <= 2; dy++)
                        for (int dx = -2; dx <= 2; dx++)
                            Set(pos[i] + dx, pos[j] + dy, Math.Max(Math.Abs(dx), Math.Abs(dy)) != 1);
                }
            }
            // Format information
            int f = FormatBits(mask);
            for (int i = 0; i <= 5; i++) Set(8, i, Bit(f, i));
            Set(8, 7, Bit(f, 6));
            Set(8, 8, Bit(f, 7));
            Set(7, 8, Bit(f, 8));
            for (int i = 9; i < 15; i++) Set(14 - i, 8, Bit(f, i));
            for (int i = 0; i < 8; i++) Set(size - 1 - i, 8, Bit(f, i));
            for (int i = 8; i < 15; i++) Set(8, size - 15 + i, Bit(f, i));
            Set(8, size - 8, true); // the one module that is always dark
            // Version information
            if (v >= 7)
            {
                int vb = VersionBits(v);
                for (int i = 0; i < 18; i++)
                {
                    int a = size - 11 + i % 3, b = i / 3;
                    Set(a, b, Bit(vb, i));
                    Set(b, a, Bit(vb, i));
                }
            }
            // Codewords: two columns at a time from the bottom right, zigzagging up and down
            int n = 0;
            for (int right = size - 1; right >= 1; right -= 2)
            {
                if (right == 6) right = 5;
                for (int vert = 0; vert < size; vert++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        int x = right - j;
                        bool upward = ((right + 1) & 2) == 0;
                        int y = upward ? size - 1 - vert : vert;
                        if (!isFixed[y, x] && n < words.Length * 8)
                        {
                            m[y, x] = Bit(words[n >> 3], 7 - (n & 7));
                            n++;
                        }
                    }
                }
            }
            // Mask (not over the fixed patterns)
            var fn = Masks[mask];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    if (!isFixed[y, x] && fn(x, y)) m[y, x] = !m[y, x];
            return m;
        }

        // How hard it is to read (lower is better)
        private static int Penalty(bool[,] m)
        {
            int size = m.GetLength(0);
            int score = 0;
            var lines = new List<bool[]>();
            for (int y = 0; y < size; y++) lines.Add(Enumerable.Range(0, size).Select(x => m[y, x]).ToArray());
            for (int x = 0; x < size; x++) lines.Add(Enumerable.Range(0, size).Select(y => m[y, x]).ToArray());
            bool[] finder = { true, false, true, true, true, false, true };
            foreach (var line in lines)
            {
                // Five or more of the same colour in a row
                int run = 1;
                for (int i = 1; i <= size; i++)
                {
                    if (i < size && line[i] == line[i - 1]) run++;
                    else { if (run >= 5) score += run - 2; run = 1; }
                }
                // Finder-like runs (four light modules before or after)
                for (int i = 0; i + 7 <= size; i++)
                {
                    bool match = true;
                    for (int k = 0; k < 7 && match; k++) match = line[i + k] == finder[k];
                    if (!match) continue;
                    bool lightBefore = Enumerable.Range(1, 4).All(k => i - k < 0 || !line[i - k]);
                    bool lightAfter = Enumerable.Range(0, 4).All(k => i + 7 + k >= size || !line[i + 7 + k]);
                    if (lightBefore || lightAfter) score += 40;
                }
            }
            // 2×2 blocks of one colour
            for (int y = 0; y + 1 < size; y++)
            {
                for (int x = 0; x + 1 < size; x++)
                {
                    bool c = m[y, x];
                    if (c == m[y, x + 1] && c == m[y + 1, x] && c == m[y + 1, x + 1]) score += 3;
                }
            }
            // Share of dark modules away from 50%
            int dark = 0, total = size * size;
            foreach (bool b in m) if (b) dark++;
            score += ((Math.Abs(dark * 20 - total * 10) + total - 1) / total - 1) * 10;
            return score;
        }

        /// <summary>
        /// The QR code for <paramref name="text"/>: a square of modules, <c>[y, x]</c>, true for dark
        /// (without the quiet zone).
        /// </summary>
        /// <exception cref="ArgumentException">The text is too long (over 213 UTF-8 bytes).</exception>
        public static bool[,] Encode(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            for (int v = 1; v <= MaxVersion; v++)
            {
                var data = Codewords(bytes, v);
                if (data == null) continue;
                var words = Interleave(data, v);
                bool[,]? best = null;
                int bestScore = int.MaxValue;
                for (int mask = 0; mask < 8; mask++)
                {
                    var m = Build(v, words, mask);
                    int s = Penalty(m);
                    if (s < bestScore) { best = m; bestScore = s; }
                }
                return best!;
            }
            throw new ArgumentException("QR コードに入りきりません", nameof(text));
        }
    }
}
