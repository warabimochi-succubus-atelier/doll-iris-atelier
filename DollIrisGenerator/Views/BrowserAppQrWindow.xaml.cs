using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using DollIrisGenerator.Services;

namespace DollIrisGenerator.Views
{
    /// <summary>
    /// 「📱 スマホで使う」: the browser app's address as a QR code, with how to add it to the home screen.
    /// The app does not connect anywhere: the QR code is made here from <see cref="AppInfo.BrowserAppUrl"/>.
    /// </summary>
    public partial class BrowserAppQrWindow : Window
    {
        /// <summary>Size of one module on screen (device-independent pixels).</summary>
        private const int ModuleSize = 6;

        public BrowserAppQrWindow()
        {
            InitializeComponent();
            var bitmap = CreateQrBitmap(AppInfo.BrowserAppUrl);
            QrImage.Source = bitmap;
            QrImage.Width = bitmap.PixelWidth * ModuleSize;
            QrImage.Height = bitmap.PixelHeight * ModuleSize;
        }

        /// <summary>The QR code for <paramref name="text"/>, one pixel per module, with the white quiet zone.</summary>
        internal static BitmapSource CreateQrBitmap(string text)
        {
            var m = QrCode.Encode(text);
            int n = m.GetLength(0), q = QrCode.QuietZone, size = n + q * 2;
            var pixels = new byte[size * size];
            Array.Fill(pixels, (byte)0xff);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                    if (m[y, x]) pixels[(y + q) * size + x + q] = 0;
            var bitmap = BitmapSource.Create(size, size, 96, 96, PixelFormats.Gray8, null, pixels, size);
            bitmap.Freeze();
            return bitmap;
        }

        private void OnRequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            e.Handled = true;
            if (!AppInfo.OpenInBrowser(e.Uri.AbsoluteUri))
            {
                MessageBox.Show(this, $"ブラウザを開けませんでした。\n\n{e.Uri.AbsoluteUri}", Title,
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnCopyUrl(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(AppInfo.BrowserAppUrl);
            }
            catch (COMException)
            {
                // Another app is holding the clipboard
                MessageBox.Show(this, "クリップボードにコピーできませんでした。少し待ってからもう一度試してください。", Title,
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnClose(object sender, RoutedEventArgs e) => Close();
    }
}
