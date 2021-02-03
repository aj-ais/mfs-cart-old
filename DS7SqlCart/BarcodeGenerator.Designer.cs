
namespace DS7TrqCartSql
{
    partial class BarcodeGenerator
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.barcodePictureBox = new System.Windows.Forms.PictureBox();
            this.barcodeTextField = new System.Windows.Forms.TextBox();
            this.printButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.barcodePictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // barcodePictureBox
            // 
            this.barcodePictureBox.Location = new System.Drawing.Point(12, 12);
            this.barcodePictureBox.Name = "barcodePictureBox";
            this.barcodePictureBox.Size = new System.Drawing.Size(401, 150);
            this.barcodePictureBox.TabIndex = 0;
            this.barcodePictureBox.TabStop = false;
            // 
            // barcodeText
            // 
            this.barcodeTextField.Location = new System.Drawing.Point(12, 168);
            this.barcodeTextField.Name = "barcodeText";
            this.barcodeTextField.Size = new System.Drawing.Size(401, 20);
            this.barcodeTextField.TabIndex = 1;
            // 
            // printButton
            // 
            this.printButton.Location = new System.Drawing.Point(12, 195);
            this.printButton.Name = "printButton";
            this.printButton.Size = new System.Drawing.Size(75, 23);
            this.printButton.TabIndex = 2;
            this.printButton.Text = "Print";
            this.printButton.UseVisualStyleBackColor = true;
            this.printButton.Click += new System.EventHandler(this.printButton_Click);
            // 
            // BarcodeGenerator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 230);
            this.Controls.Add(this.printButton);
            this.Controls.Add(this.barcodeTextField);
            this.Controls.Add(this.barcodePictureBox);
            this.Name = "BarcodeGenerator";
            this.Text = "BarcodeGenerator";
            ((System.ComponentModel.ISupportInitialize)(this.barcodePictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox barcodePictureBox;
        private System.Windows.Forms.TextBox barcodeTextField;
        private System.Windows.Forms.Button printButton;
    }
}