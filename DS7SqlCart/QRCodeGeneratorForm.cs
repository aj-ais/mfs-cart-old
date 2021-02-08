using NetBarcode;
using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DS7TrqCartSql
{
    public partial class QRCodeGeneratorForm : Form
    {
        private Font printFont;
        private StreamReader streamToPrint;
        public QRCodeGeneratorForm()
        {
            FormCollection fc = Application.OpenForms;

            for (int i = 0; i < fc.Count; i++)
            {
                //iterate through
                if (fc[i].Name == "QRCodeGeneratorForm")
                {
                    fc[i].Close();
                }
            }
            InitializeComponent();
        }

        // The PrintPage event is raised for each page to be printed.
        private void pd_PrintPage(object sender, PrintPageEventArgs ev)
        {
            float linesPerPage = 0;
            float yPos = 0;
            int count = 0;
            float leftMargin = ev.MarginBounds.Left;
            float topMargin = ev.MarginBounds.Top;
            String line = null;

            // Calculate the number of lines per page.
            linesPerPage = ev.MarginBounds.Height /
               printFont.GetHeight(ev.Graphics);

            // Iterate over the file, printing each line.
            while (count < linesPerPage &&
               ((line = streamToPrint.ReadLine()) != null))
            {
                yPos = topMargin + (count * printFont.GetHeight(ev.Graphics));
                ev.Graphics.DrawString(line, printFont, Brushes.Black,
                   leftMargin, yPos, new StringFormat());
                count++;
            }

            // If more lines exist, print another page.
            if (line != null)
                ev.HasMorePages = true;
            else
                ev.HasMorePages = false;
        }

        // Print the file.
        private void printButton_Click(object sender, EventArgs e)
        {
            //Show print dialog
            PrintDialog pd = new PrintDialog();
            PrintDocument doc = new PrintDocument();
            doc.PrintPage += Doc_PrintPage;
            pd.Document = doc;
            if (pd.ShowDialog() == DialogResult.OK)
                doc.Print();
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            //Print image
            Bitmap bm = new Bitmap(imagePictureBox.Width, imagePictureBox.Height);
            imagePictureBox.DrawToBitmap(bm, new Rectangle(0, 0, imagePictureBox.Width, imagePictureBox.Height));
            e.Graphics.DrawImage(bm, 0, 0);
            bm.Dispose();
        }

        public void ShowQRCode(String qrCodeText)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            if (imagePictureBox.Image != null)
            {
                imagePictureBox.Image.Dispose();
            }

            // Stretches the image to fit the pictureBox.
            imagePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            imagePictureBox.Image = qrCodeImage;

            imageTextField.Text = qrCodeText;
        }

        public void ShowQRCode(String qrCodeText, QRCodeGenerator.ECCLevel level)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, level);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            if (imagePictureBox.Image != null)
            {
                imagePictureBox.Image.Dispose();
            }

            int originalPictureBoxYPosition = imagePictureBox.Location.Y;
            int originalPictureBoxHeight = imagePictureBox.Height;

            int originalTextFieldYPosition = imageTextField.Location.Y;

            int originalPrintButtonYPosition = printButton.Location.Y;

            imagePictureBox.Width = Convert.ToInt32(qrCodeImage.Width * 0.25);
            imagePictureBox.Height = Convert.ToInt32(qrCodeImage.Height * 0.25);

            // Stretches the image to fit the pictureBox.
            imagePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            imagePictureBox.Image = qrCodeImage;

            imageTextField.SetBounds(imageTextField.Location.X,
                imagePictureBox.Height + imageTextField.Location.Y - originalPictureBoxHeight,
                imageTextField.Width,
                imageTextField.Height);

            printButton.SetBounds(printButton.Location.X,
                imagePictureBox.Height + printButton.Location.Y - originalPictureBoxHeight, 
                printButton.Width, 
                printButton.Height);

            int pictureBoxToTextFieldHeight = originalTextFieldYPosition - originalPictureBoxHeight;
            int textFieldToPrintButtonHeight = printButton.Location.Y - (imageTextField.Location.Y + pictureBoxToTextFieldHeight);

            this.Width = Convert.ToInt32(qrCodeImage.Width * 0.25) + (imagePictureBox.Location.X * 4);
            this.Height = (imagePictureBox.Location.Y * 4) + imagePictureBox.Height + pictureBoxToTextFieldHeight + 
                imageTextField.Height + textFieldToPrintButtonHeight + printButton.Height;

            imageTextField.Text = qrCodeText;
            Size textFieldSize = TextRenderer.MeasureText(imageTextField.Text, imageTextField.Font);
            imageTextField.Width = textFieldSize.Width + Convert.ToInt32(imageTextField.Location.X / 2);

            if (imageTextField.Width + (imageTextField.Location.X * 2) > this.Width)
            {
                this.Width = imageTextField.Width + (imageTextField.Location.X * 3);
            }
        }

        public void ShowBarcode(String barcodeText)
        {
            Barcode barcode = new Barcode(barcodeText);
            Image barcodeImage = barcode.GetImage();
            // Sets up an image object to be displayed.
            if (imagePictureBox.Image != null)
            {
                imagePictureBox.Image.Dispose();
            }

            // Stretches the image to fit the pictureBox.
            imagePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            imagePictureBox.Image = barcodeImage;

            imageTextField.Text = barcodeText;
        }

        public void ShowBarcode(String barcodeText, NetBarcode.Type barcodeType)
        {
            Barcode barcode = new Barcode(barcodeText, barcodeType);
            Image barcodeImage = barcode.GetImage();
            // Sets up an image object to be displayed.
            if (imagePictureBox.Image != null)
            {
                imagePictureBox.Image.Dispose();
            }

            // Stretches the image to fit the pictureBox.
            imagePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            imagePictureBox.Image = barcodeImage;

            imageTextField.Text = barcodeText;
        }

        public void ShowBarcode(String barcodeText, NetBarcode.Type barcodeType, bool showLabel)
        {
            Barcode barcode = new Barcode(barcodeText, barcodeType, showLabel);
            Image barcodeImage = barcode.GetImage();
            // Sets up an image object to be displayed.
            if (imagePictureBox.Image != null)
            {
                imagePictureBox.Image.Dispose();
            }

            // Stretches the image to fit the pictureBox.
            this.Width = Convert.ToInt32(barcodeImage.Width * 0.8) + 40;
            imagePictureBox.Width = Convert.ToInt32(barcodeImage.Width * 0.8);
            imagePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            imagePictureBox.Image = barcodeImage;

            imageTextField.Text = barcodeText;
        }
    }
}
