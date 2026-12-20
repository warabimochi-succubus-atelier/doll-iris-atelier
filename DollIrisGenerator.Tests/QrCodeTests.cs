using System.IO;
using System.Security.Cryptography;
using System.Text;
using DollIrisGenerator.Services;

namespace DollIrisGenerator.Tests
{
    /// <summary>
    /// QR code (the browser app's address in the desktop app): error correction, format and version bits against
    /// the standard's examples, the fixed patterns, and the same patterns as Doll Outing Atelier's qr.js.
    /// </summary>
    public class QrCodeTests
    {
        [Fact]
        public void TestEccMatchesStandardExample()
        {
            // 1-M "HELLO WORLD"
            int[] data = { 32, 91, 11, 120, 209, 114, 220, 77, 67, 64, 236, 17, 236, 17, 236, 17 };
            Assert.Equal(new[] { 196, 35, 39, 119, 235, 215, 231, 226, 93, 23 }, QrCode.Ecc(data, 10));
        }

        [Fact]
        public void TestFormatAndVersionBitsMatchStandardTables()
        {
            string[] m = { "101010000010010", "101000100100101", "101111001111100", "101101101001011", "100010111111001", "100000011001110", "100111110010111", "100101010100000" };
            for (int mask = 0; mask < 8; mask++)
                Assert.Equal(m[mask], Convert.ToString(QrCode.FormatBits(mask), 2).PadLeft(15, '0'));
            Assert.Equal(0x07c94, QrCode.VersionBits(7));
            Assert.Equal(0x0a4d3, QrCode.VersionBits(10));
        }

        [Fact]
        public void TestCodewordsByteModeHeaderAndPadding()
        {
            var words = QrCode.Codewords(Encoding.ASCII.GetBytes("AB"), 1)!;
            Assert.Equal(16, words.Length);
            Assert.Equal(new[] { 0x40, 0x24, 0x14, 0x20 }, words[..4]); // 0100 00000010 01000001 01000010 0000
            Assert.Equal(new[] { 0xec, 0x11 }, words[4..6]);
            Assert.Equal(16, QrCode.Codewords(Enumerable.Repeat((byte)0x41, 14).ToArray(), 1)!.Length);
            Assert.Null(QrCode.Codewords(Enumerable.Repeat((byte)0x41, 15).ToArray(), 1)); // 1-M holds 14 bytes
        }

        [Theory]
        [InlineData("https://192.168.0.200:8770/", 0, 3)]
        [InlineData(AppInfo.BrowserAppUrl, 0, 5)]
        [InlineData("https://192.168.100.200:8770/", 90, 7)]
        public void TestFixedPatterns(string text, int extraX, int version)
        {
            var m = QrCode.Encode(text + new string('x', extraX));
            int size = version * 4 + 17;
            Assert.Equal(size, m.GetLength(0));
            Assert.Equal(size, m.GetLength(1));
            foreach (var (cx, cy) in new[] { (3, 3), (size - 4, 3), (3, size - 4) })
            {
                for (int d = -3; d <= 3; d++)
                {
                    Assert.True(m[cy - 3, cx + d]);
                    Assert.Equal(Math.Abs(d) != 2, m[cy, cx + d]);
                }
            }
            for (int i = 8; i < size - 8; i++)
            {
                Assert.Equal(i % 2 == 0, m[6, i]);
                Assert.Equal(i % 2 == 0, m[i, 6]);
            }
            Assert.True(m[size - 8, 8]);
        }

        [Fact]
        public void TestTooLongTextThrows()
        {
            Assert.Throws<ArgumentException>(() => QrCode.Encode(new string('x', 300)));
        }

        /// <summary>
        /// The same patterns as Doll Outing Atelier's electron/qr.js (read on a real iPhone). The hashes are of the
        /// rows joined as "0"/"1", made with:
        /// node -e "const m=require('./electron/qr').encode(T); console.log(require('crypto').createHash('sha256').update(m.map(r=>r.map(b=>b?1:0).join('')).join('')).digest('hex'))"
        /// </summary>
        [Theory]
        [InlineData(AppInfo.BrowserAppUrl, 37, "eb38c5be3075ab7f0fa98e25e2c31f161a0a9fe4c4158838b41601d795c0258d")]
        [InlineData("https://192.168.10.20:8770/?k=0123456789abcdef", 33, "c4fac935f46e77f217ec34322b595b43dc9c9f8ac32c6f18ed45d897422fd077")]
        [InlineData("ドール", 21, "9eea0fb11cf4e0033f26f882107e4643cc70222d2738cd7e72b2f3d93816cb7b")]
        [InlineData("x", 21, "d3e8553a03c06af63390102fdfa1c53cb6a689ea48125dab99a9d011222fc414")]
        public void TestSamePatternAsDollOutingAtelier(string text, int size, string sha256)
        {
            var m = QrCode.Encode(text);
            Assert.Equal(size, m.GetLength(0));
            Assert.Equal(sha256, Hash(m));
        }

        [Fact]
        public void TestSamePatternAsDollOutingAtelierAtVersion10()
        {
            var m = QrCode.Encode(new string('x', 200));
            Assert.Equal(57, m.GetLength(0));
            Assert.Equal("c8294f9a437b1546845ed5dde9c2fef56432bd243e9267501998ce08c0151b59", Hash(m));
        }

        [Fact]
        public void TestBrowserAppUrlMatchesReadme()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "SPECIFICATION.md")))
                dir = dir.Parent;
            Assert.NotNull(dir);
            Assert.Contains(AppInfo.BrowserAppUrl, File.ReadAllText(Path.Combine(dir!.FullName, "README.md")));
        }

        private static string Hash(bool[,] m)
        {
            var sb = new StringBuilder();
            for (int y = 0; y < m.GetLength(0); y++)
                for (int x = 0; x < m.GetLength(1); x++)
                    sb.Append(m[y, x] ? '1' : '0');
            return Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(sb.ToString()))).ToLowerInvariant();
        }
    }
}
