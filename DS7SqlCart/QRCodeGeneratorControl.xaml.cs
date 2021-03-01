using QRCoder;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DS7TrqCartSql
{
    /// <summary>
    /// Interaction logic for QRCodeGeneratorControl.xaml
    /// </summary>
    public partial class QRCodeGeneratorControl : Window
    {
        private string qrCodeFilename = null;
        private Bitmap qrCodeImageBitmap = null;
        public QRCodeGeneratorControl()
        {
            InitializeComponent();
        }

        // Print the file.
        private void printButton_Click(object sender, EventArgs e)
        {
            //PrintBitmapSource(BitmapToImageSource(BitmapSourceToBitmap2((BitmapSource)qrCodeImage.Source)));
            PrintDialog dlg = new PrintDialog();
            if (dlg.ShowDialog() != true) return;
            dlg.PrintVisual(qrCodeImage, "My QR Code");
            if (qrCodeFilename != null)
            {
                SaveImageToPNG(qrCodeImage, Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, qrCodeFilename + ".png"));
                this.Close();
            }
        }

        private void SaveImageToPNG(System.Windows.Controls.Image ImageToSave, string Location)
        {
            RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)Convert.ToInt32((qrCodeImageBitmap.Width * 0.25) + (qrCodeImage.Margin.Left * 2)),
                                                                           (int)Convert.ToInt32((qrCodeImageBitmap.Height * 0.25) + (qrCodeImage.Margin.Top * 2)),
                                                                           ((BitmapSource)qrCodeImage.Source).DpiX, ((BitmapSource)qrCodeImage.Source).DpiY, PixelFormats.Default);
            renderTargetBitmap.Render(ImageToSave);
            PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
            pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
            using (FileStream fileStream = new FileStream(Location, FileMode.Create))
            {
                pngBitmapEncoder.Save(fileStream);
                fileStream.Flush();
                fileStream.Close();
            }
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            //Print image
            Bitmap bm = BitmapSourceToBitmap2((BitmapSource)qrCodeImage.Source);
            e.Graphics.DrawImage(bm, 0, 0);
            bm.Dispose();
        }

        public static System.Drawing.Bitmap BitmapSourceToBitmap2(BitmapSource srs)
        {
            int width = srs.PixelWidth;
            int height = srs.PixelHeight;
            int stride = width * ((srs.Format.BitsPerPixel + 7) / 8);
            IntPtr ptr = IntPtr.Zero;
            try
            {
                ptr = Marshal.AllocHGlobal(height * stride);
                srs.CopyPixels(new Int32Rect(0, 0, width, height), ptr, height * stride, stride);
                using (var btm = new System.Drawing.Bitmap(width, height, stride, System.Drawing.Imaging.PixelFormat.Format1bppIndexed, ptr))
                {
                    // Clone the bitmap so that we can dispose it and
                    // release the unmanaged memory at ptr
                    return new System.Drawing.Bitmap(btm);
                }
            }
            finally
            {
                if (ptr != IntPtr.Zero)
                    Marshal.FreeHGlobal(ptr);
            }
        }

        BitmapImage BitmapToImageSource(Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
                memory.Position = 0;
                BitmapImage bitmapimage = new BitmapImage();
                bitmapimage.BeginInit();
                bitmapimage.StreamSource = memory;
                bitmapimage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapimage.EndInit();

                return bitmapimage;
            }
        }

        public void ShowQRCode(String qrCodeText, String qrCodeFilename)
        {
            qrCodeFilename = qrCodeFilename.Replace(@"""", " in");
            qrCodeFilename = qrCodeFilename.Replace(@"'", " ft");
            qrCodeFilename = qrCodeFilename.Replace(":", "");
            qrCodeFilename = qrCodeFilename.Replace("<", "");
            qrCodeFilename = qrCodeFilename.Replace(">", "");
            qrCodeFilename = qrCodeFilename.Replace("/", "");
            qrCodeFilename = qrCodeFilename.Replace(@"\", "");
            qrCodeFilename = qrCodeFilename.Replace("|", "");
            qrCodeFilename = qrCodeFilename.Replace("?", "");
            qrCodeFilename = qrCodeFilename.Replace("*", "");
            qrCodeFilename = qrCodeFilename.Replace(".", "");
            this.qrCodeFilename = qrCodeFilename;
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            qrCodeImageBitmap = qrCode.GetGraphic(20);

            qrCodeImage.Source = BitmapToImageSource(qrCodeImageBitmap);

            qrCodeImage.Width = Convert.ToInt32(qrCodeImageBitmap.Width * 0.25);
            qrCodeImage.Height = Convert.ToInt32(qrCodeImageBitmap.Height * 0.25);

            qrCodeTextBox.Text = qrCodeText;
            System.Windows.Size textFieldSize = MeasureString(qrCodeText);
            qrCodeTextBox.Width = textFieldSize.Width + Convert.ToInt32(qrCodeTextBox.Margin.Left);

            Width = Convert.ToInt32(qrCodeImage.Width * 0.25) + (qrCodeImage.Margin.Left * 2);
            Height = Convert.ToInt32(qrCodeImage.Margin.Top * 2 + qrCodeImage.Height +
                qrCodeTextBox.Margin.Top + qrCodeTextBox.Height + qrCodePrintButton.Margin.Top + qrCodePrintButton.Height);

            if (qrCodeTextBox.Width + (qrCodeTextBox.Margin.Left * 2) > Width)
            {
                Width = Convert.ToInt32(qrCodeTextBox.Width + qrCodeTextBox.Margin.Left * 2);
            }

            // Stretches the image to fit the pictureBox.
            qrCodeTextBox.Text = qrCodeText;
        }

        public void ShowQRCode(String qrCodeText, QRCodeGenerator.ECCLevel level, String qrCodeFilename)
        {
            qrCodeFilename = qrCodeFilename.Replace(@"""", " in");
            qrCodeFilename = qrCodeFilename.Replace(@"'", " ft");
            qrCodeFilename = qrCodeFilename.Replace(":", "");
            qrCodeFilename = qrCodeFilename.Replace("<", "");
            qrCodeFilename = qrCodeFilename.Replace(">", "");
            qrCodeFilename = qrCodeFilename.Replace("/", "");
            qrCodeFilename = qrCodeFilename.Replace(@"\", "");
            qrCodeFilename = qrCodeFilename.Replace("|", "");
            qrCodeFilename = qrCodeFilename.Replace("?", "");
            qrCodeFilename = qrCodeFilename.Replace("*", "");
            qrCodeFilename = qrCodeFilename.Replace(".", "");
            this.qrCodeFilename = qrCodeFilename;
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, level);
            QRCode qrCode = new QRCode(qrCodeData);
            qrCodeImageBitmap = qrCode.GetGraphic(20);

            qrCodeImage.Source = BitmapToImageSource(qrCodeImageBitmap);

            qrCodeImage.Width = Convert.ToInt32(qrCodeImageBitmap.Width * 0.25);
            qrCodeImage.Height = Convert.ToInt32(qrCodeImageBitmap.Height * 0.25);

            qrCodeTextBox.Text = qrCodeText;
            System.Windows.Size textFieldSize = MeasureString(qrCodeText);
            qrCodeTextBox.Width = textFieldSize.Width + Convert.ToInt32(qrCodeTextBox.Margin.Left * 0.75);

            Width = Convert.ToInt32(qrCodeImage.Width * 0.25) + (qrCodeImage.Margin.Left * 2);
            Height = Convert.ToInt32(qrCodeImage.Margin.Top * 3 + qrCodeImage.Height +
                qrCodeTextBox.Margin.Top + qrCodeTextBox.Height + qrCodePrintButton.Margin.Top * 2 + qrCodePrintButton.Height);

            if (qrCodeTextBox.Width + (qrCodeTextBox.Margin.Left * 2) > Width)
            {
                Width = Convert.ToInt32(qrCodeTextBox.Width + qrCodeTextBox.Margin.Left * 2.5);
            }

            // Stretches the image to fit the pictureBox.
            qrCodeTextBox.Text = qrCodeText;
        }

        private System.Windows.Size MeasureString(string candidate)
        {
            var formattedText = new FormattedText(
                candidate,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(qrCodeTextBox.FontFamily, qrCodeTextBox.FontStyle, qrCodeTextBox.FontWeight, qrCodeTextBox.FontStretch),
                qrCodeTextBox.FontSize,
                System.Windows.Media.Brushes.Black,
                new NumberSubstitution(),
                (TextFormattingMode)1);

            return new System.Windows.Size(formattedText.Width, formattedText.Height);
        }
    }
}
