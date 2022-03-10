using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DS7TrqCartSql
{
    /// <summary>
    /// Interaction logic for QRCodeGeneratorControl.xaml
    /// </summary>
    public partial class QRCodeGeneratorControl : Window
    {
        internal bool isClosing = false;
        private string qrCodeFilename = null;
        private Bitmap qrCodeImageBitmap = null;
        private List<string> barcodesInSequenceList = null;
        private List<string> allBarcodes = DS7TrqCartWpf.App.RunSeqCtrl.ExtractBarcodesFromSequences(DS7TrqCartWpf.App.RunSeqCtrl.cmbProgram.Text, true);
        private int printIndex = 0;
        public QRCodeGeneratorControl()
        {
            InitializeComponent();
            DS7TrqCartWpf.App.MainWindow.qRCodeWindowTracker.IsTriggered = true;
            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SetupQRCodeScan();
            if (!DS7TrqCartWpf.App.MainWindow.isScanning)
            {
                qrCodeTextBox.Text = DS7TrqCartWpf.App.RunSeqCtrl.CurrSeqCat3;
            }
        }

        public void SetupQRCodeScan()
        {
            Keyboard.ClearFocus();
            //DS7TrqCartWpf.App.RunSeqCtrl.stepTable.Focusable = false;
            Activate();
            Focus();
            qrCodeTextBox.Clear();
            qrCodeTextBox.Focus();
        }

        private void FocusQRCodeTextBox()
        {
            Keyboard.ClearFocus();
            //DS7TrqCartWpf.App.RunSeqCtrl.stepTable.Focusable = false;
            Activate();
            Focus();
            qrCodeTextBox.Focus();
        }

        private void OnKeyDownHandlerQRCodeWindow(object sender, KeyEventArgs e)
        {
            FocusQRCodeTextBox();
            //If A or S is pressed
            /*if (e.Key == Key.LeftShift || e.Key == Key.RightShift)
            {
                shiftPressed = true;
            }
            if (shiftPressed && e.Key == Key.D5)
            {
                shiftPressed = false;
                SetupQRCodeScan();
                e.Handled = true;
            }*/
            if (Keyboard.FocusedElement != qrCodeTextBox)
            {
                Keyboard.ClearFocus();
                Activate();
                Focus();
                qrCodeTextBox.Focus();
            } /*else if (Keyboard.FocusedElement == qrCodeTextBox && e.Key == Key.Enter)
            {
                var vin = qrCodeTextBox.Text;
                ShowQRCode(vin, QRCoder.QRCodeGenerator.ECCLevel.Q, vin);
                DS7TrqCartWpf.App.RunSeqCtrl.resetQRCodeText();
                qrCodeTextBox.Text = "";
                SetupQRCodeScan();
                DS7TrqCartWpf.App.MainWindow.scanningQRCode = false;
            }*/
        }

        // Print the file.
        private void batchPrintButton_Click(object sender, EventArgs e)
        {
            printIndex = 0;
            barcodesInSequenceList = DS7TrqCartWpf.App.RunSeqCtrl.ExtractBarcodesFromSequences(DS7TrqCartWpf.App.RunSeqCtrl.cmbProgram.Text);
            if (qrCodeFilename != null)
            {
                PrintDocument pd = new PrintDocument();
                pd.DocumentName = "My QR Code";
                pd.PrintPage += Batch_Doc_PrintPage;
                pd.Print();
                DS7TrqCartWpf.App.MainWindow.qRCodeWindowTracker.IsTriggered = false;
            }
        }

        // Print the file.
        async private void printButton_Click(object sender, EventArgs e)
        {
            if (qrCodeFilename != null)
            {
                string qrCodeToLoad = string.Copy(DS7TrqCartWpf.App.RunSeqCtrl.CurrSeqCat3);
                ShowQRCode(qrCodeToLoad, QRCodeGenerator.ECCLevel.Q, qrCodeToLoad);
                qrCodeFilename = qrCodeToLoad;
                await System.Threading.Tasks.Task.Run(() =>
                {
                    System.Threading.Thread.Sleep(1000);
                    SaveImageToPNG(qrCodeImage, Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, qrCodeFilename + ".png"));
                    var qrCodePNGImage = System.Drawing.Image.FromFile(Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, qrCodeFilename + ".png"));
                    PrintDocument pd = new PrintDocument();
                    pd.DocumentName = "My QR Code";
                    pd.PrintPage += Doc_PrintPage;
                    pd.Print();
                });
                DS7TrqCartWpf.App.MainWindow.qRCodeWindowTracker.IsTriggered = false;
            }
        }

        private void SaveImageToPNG(System.Windows.Controls.Image ImageToSave, string Location)
        {
            RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(250, 230, 96, 96, PixelFormats.Default);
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

        private void SaveQRCodeToPNG(string qrCodeText, string Location, Rectangle PageBounds, double minWidthOrHeight)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            qrCodeImageBitmap = qrCode.GetGraphic(20);
            double widthResolutionFactor = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width / SystemParameters.PrimaryScreenWidth;
            double heightResolutionFactor = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height / SystemParameters.PrimaryScreenHeight;
            var dpiX = ((BitmapSource)qrCodeImage.Source).DpiX;
            var dpiY = ((BitmapSource)qrCodeImage.Source).DpiY;
            var qrCodeSize = new System.Drawing.Size((int)Math.Round((dpiX * 1.75) * widthResolutionFactor), (int)Math.Round((dpiY * 1.75) * heightResolutionFactor));
            var resizedQRCodeImageBitmap = new Bitmap(qrCodeImageBitmap, qrCodeSize);
            System.Drawing.Image bitmapImage = resizedQRCodeImageBitmap;

            bitmapImage.Save(Location, System.Drawing.Imaging.ImageFormat.Png);
            /*
            RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(250,230,96,96, PixelFormats.Default);
            renderTargetBitmap.Render(bitmapImage);
            PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
            pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
            using (FileStream fileStream = new FileStream(Location, FileMode.Create))
            {
                pngBitmapEncoder.Save(fileStream);
                fileStream.Flush();
                fileStream.Close();
            }*/
        }

        private void Doc_PrintDocument(object sender)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Doc_PrintPage;
        }

        private void Batch_Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            var tempQRCodeFilename = qrCodeFilename;
            Rectangle pageBounds = e.PageBounds;
            double minPageWidthOrHeight = Math.Min((double)(pageBounds.Width / 100), (double)(pageBounds.Height / 100));
            double widthResolutionFactor = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width / SystemParameters.PrimaryScreenWidth;
            double heightResolutionFactor = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height / SystemParameters.PrimaryScreenHeight;
            var dpiX = ((BitmapSource)qrCodeImage.Source).DpiX;
            var dpiY = ((BitmapSource)qrCodeImage.Source).DpiY;
            while (barcodesInSequenceList != null && printIndex < barcodesInSequenceList.Count)
            {
                tempQRCodeFilename = barcodesInSequenceList[printIndex];
                ShowQRCode(barcodesInSequenceList[printIndex], QRCodeGenerator.ECCLevel.Q, tempQRCodeFilename);
                SaveQRCodeToPNG(barcodesInSequenceList[printIndex], Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, tempQRCodeFilename + ".png"), pageBounds, minPageWidthOrHeight);
                System.Drawing.Image img = System.Drawing.Image.FromFile(Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, tempQRCodeFilename + ".png"));
                System.Drawing.Point loc = new System.Drawing.Point((int)Math.Round(dpiX * 0.15), 0);
                e.Graphics.DrawImage(img, loc);
                string barcodeLabel = $"{barcodesInSequenceList[printIndex]}";
                RectangleF buildingLabelBoundary = new RectangleF(0, 175, 200, 30);
                StringFormat centerStringAlignment = new StringFormat();
                centerStringAlignment.LineAlignment = StringAlignment.Center;
                centerStringAlignment.Alignment = StringAlignment.Center;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                e.Graphics.DrawString(barcodeLabel, new Font("Times New Roman", 10), System.Drawing.Brushes.Black, buildingLabelBoundary, centerStringAlignment);
                e.Graphics.Flush();
                /*var pageBounds = e.PageBounds;
                var minPageWidthOrHeight = Math.Min((pageBounds.Width / 100), (pageBounds.Height / 100));
                SaveQRCodeToPNG(barcodesInSequenceList[printIndex], Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, qrCodeFilename + ".png"), pageBounds, minPageWidthOrHeight);
                //Print image
                System.Drawing.Image img = System.Drawing.Image.FromFile(Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, qrCodeFilename + ".png"));
                System.Drawing.Point loc = new System.Drawing.Point(0, 0);
                e.Graphics.DrawImage(img, loc);
                var bitmapX = minPageWidthOrHeight * 0;
                var bitmapY = minPageWidthOrHeight * 90;
                var bitmapWidth = minPageWidthOrHeight * 100;
                var bitmapHeight = minPageWidthOrHeight * 15;
                var bitmapFont = minPageWidthOrHeight * 5;
                string barcodeLabel = $"{barcodesInSequenceList[printIndex]}";
                RectangleF buildingLabelBoundary = new RectangleF(bitmapX, bitmapY, bitmapWidth, bitmapHeight);
                StringFormat centerStringAlignment = new StringFormat();
                centerStringAlignment.LineAlignment = StringAlignment.Center;
                centerStringAlignment.Alignment = StringAlignment.Center;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                e.Graphics.DrawString(barcodeLabel, new Font("Times New Roman", bitmapFont), System.Drawing.Brushes.Black, buildingLabelBoundary, centerStringAlignment);

                e.Graphics.Flush();*/

                printIndex += 1;
                if (printIndex < barcodesInSequenceList.Count)
                {
                    e.HasMorePages = true;
                    return;
                }
                else
                {
                    printIndex = 0;
                    e.HasMorePages = false;
                    barcodesInSequenceList = null;
                    //ShowQRCode(DS7TrqCartWpf.App.RunSeqCtrl.CurrSeqCat3, QRCodeGenerator.ECCLevel.Q, qrCodeFilename);
                    return;
                }
            }
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            System.Drawing.Image img = System.Drawing.Image.FromFile(Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, qrCodeFilename + ".png"));
            System.Drawing.Point loc = new System.Drawing.Point(-27, -20);
            e.Graphics.DrawImage(img, loc);
            string barcodeLabel = $"{DS7TrqCartWpf.App.RunSeqCtrl.CurrSeqCat3}";
            RectangleF buildingLabelBoundary = new RectangleF(0, 175, 200, 30);
            StringFormat centerStringAlignment = new StringFormat();
            centerStringAlignment.LineAlignment = StringAlignment.Center;
            centerStringAlignment.Alignment = StringAlignment.Center;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.DrawString(barcodeLabel, new Font("Times New Roman", 10), System.Drawing.Brushes.Black, buildingLabelBoundary, centerStringAlignment);
            e.Graphics.Flush();
            /*var pageBounds = e.PageBounds;
            var minPageWidthOrHeight = Math.Min((pageBounds.Width / 100), (pageBounds.Height / 100));
            SaveQRCodeToPNG(qrCodeTextBox.Text, Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, qrCodeFilename + ".png"), pageBounds, minPageWidthOrHeight);
            //Print image
            System.Drawing.Image img = System.Drawing.Image.FromFile(Path.Combine(DS7Cart.CartConfig.GenCfg.BarcodeDataPath, qrCodeFilename + ".png"));
            System.Drawing.Point loc = new System.Drawing.Point(0, 0);
            e.Graphics.DrawImage(img, loc);
            var bitmapX = minPageWidthOrHeight * 0;
            var bitmapY = minPageWidthOrHeight * 90;
            var bitmapWidth = minPageWidthOrHeight * 100;
            var bitmapHeight = minPageWidthOrHeight * 15;
            var bitmapFont = minPageWidthOrHeight * 5;
            string barcodeLabel = $"{DS7TrqCartWpf.App.RunSeqCtrl.CurrSeqCat3}";
            RectangleF buildingLabelBoundary = new RectangleF(bitmapX, bitmapY, bitmapWidth, bitmapHeight);
            StringFormat centerStringAlignment = new StringFormat();
            centerStringAlignment.LineAlignment = StringAlignment.Center;
            centerStringAlignment.Alignment = StringAlignment.Center;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.DrawString(barcodeLabel, new Font("Times New Roman", bitmapFont), System.Drawing.Brushes.Black, buildingLabelBoundary, centerStringAlignment);

            e.Graphics.Flush();*/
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

        private void qrCodeTextBox_TextChanged(object sender, EventArgs e)
        {
            var vin = qrCodeTextBox.Text;
            if (qrCodeTextBox.Text.Length > 0)
            {
                var filteredBarcodes = new List<string>();
                var selectedBarcode = vin;
                foreach (string barcode in allBarcodes)
                {
                    if (qrCodeTextBox.Text.ToLower().Contains(barcode.ToLower()))
                    {
                        filteredBarcodes.Add(barcode);
                    }
                }
                if (filteredBarcodes.Count > 0)
                {
                    selectedBarcode = filteredBarcodes[0];
                }
                DS7TrqCartWpf.App.RunSeqCtrl.myComm.onGet_SeqIdFromCategory3Label(selectedBarcode);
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

            Width = Convert.ToInt32(qrCodeImage.Width) + (qrCodeImage.Margin.Left * 2.5);
            qrCodeTextBox.Clear();
            DS7TrqCartWpf.App.RunSeqCtrl.resetQRCodeText();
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

            Width = Convert.ToInt32(qrCodeImage.Width) + (qrCodeImage.Margin.Left * 2.5);
            qrCodeTextBox.Clear();
            DS7TrqCartWpf.App.RunSeqCtrl.resetQRCodeText();
        }

        void QRCodeGeneratorControl_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            isClosing = true;
            DS7TrqCartWpf.App.MainWindow.qRCodeWindowTracker.IsTriggered = false;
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