using NetBarcode;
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
    public partial class BarcodeGenerator : Form
    {
        private Font printFont;
        private StreamReader streamToPrint;
        public BarcodeGenerator()
        {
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
            Bitmap bm = new Bitmap(barcodePictureBox.Width, barcodePictureBox.Height);
            barcodePictureBox.DrawToBitmap(bm, new Rectangle(0, 0, barcodePictureBox.Width, barcodePictureBox.Height));
            e.Graphics.DrawImage(bm, 0, 0);
            bm.Dispose();
        }

        public void ShowBarcode(String barcodeText)
        {
            Barcode barcode = new Barcode(barcodeText);
            Image barcodeImage = barcode.GetImage();
            // Sets up an image object to be displayed.
            if (barcodePictureBox.Image != null)
            {
                barcodePictureBox.Image.Dispose();
            }

            // Stretches the image to fit the pictureBox.
            barcodePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            barcodePictureBox.Image = barcodeImage;

            barcodeTextField.Text = barcodeText;
        }

        public void ShowBarcode(String barcodeText, NetBarcode.Type barcodeType)
        {
            Barcode barcode = new Barcode(barcodeText, barcodeType);
            Image barcodeImage = barcode.GetImage();
            // Sets up an image object to be displayed.
            if (barcodePictureBox.Image != null)
            {
                barcodePictureBox.Image.Dispose();
            }

            // Stretches the image to fit the pictureBox.
            barcodePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            barcodePictureBox.Image = barcodeImage;

            barcodeTextField.Text = barcodeText;
        }

        public void ShowBarcode(String barcodeText, NetBarcode.Type barcodeType, bool showLabel)
        {
            Barcode barcode = new Barcode(barcodeText, barcodeType, showLabel);
            Image barcodeImage = barcode.GetImage();
            // Sets up an image object to be displayed.
            if (barcodePictureBox.Image != null)
            {
                barcodePictureBox.Image.Dispose();
            }

            // Stretches the image to fit the pictureBox.
            barcodePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            barcodePictureBox.Image = barcodeImage;

            barcodeTextField.Text = barcodeText;
        }
    }
}
