namespace Arkanoid
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Barra = new PictureBox();
            single_p = new Button();
            palla = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Barra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)palla).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // Barra
            // 
            Barra.BackColor = Color.Transparent;
            Barra.Image = Properties.Resources.barra_normale;
            Barra.Location = new Point(431, 455);
            Barra.Name = "Barra";
            Barra.Size = new Size(71, 25);
            Barra.SizeMode = PictureBoxSizeMode.AutoSize;
            Barra.TabIndex = 0;
            Barra.TabStop = false;
            // 
            // single_p
            // 
            single_p.ForeColor = Color.Black;
            single_p.Location = new Point(427, 507);
            single_p.Name = "single_p";
            single_p.Size = new Size(75, 23);
            single_p.TabIndex = 1;
            single_p.Text = "Start";
            single_p.UseVisualStyleBackColor = true;
            single_p.Click += button1_Click;
            single_p.KeyDown += button1_KeyDown;
            single_p.KeyUp += button1_KeyUp;
            // 
            // palla
            // 
            palla.Image = Properties.Resources.pallina;
            palla.Location = new Point(460, 367);
            palla.Name = "palla";
            palla.Size = new Size(14, 14);
            palla.SizeMode = PictureBoxSizeMode.AutoSize;
            palla.TabIndex = 2;
            palla.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.b_blu;
            pictureBox2.Location = new Point(256, 453);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(67, 27);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Orange;
            ClientSize = new Size(964, 581);
            Controls.Add(pictureBox2);
            Controls.Add(palla);
            Controls.Add(single_p);
            Controls.Add(Barra);
            DoubleBuffered = true;
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            TransparencyKey = Color.Transparent;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)Barra).EndInit();
            ((System.ComponentModel.ISupportInitialize)palla).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Barra;
        private Button single_p;
        private PictureBox palla;
        private PictureBox pictureBox2;
    }
}
