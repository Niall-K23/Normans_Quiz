
namespace NormansQuiz_AS2_SSD
{
    partial class frmSplash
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSplash));
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pctlogo = new System.Windows.Forms.PictureBox();
            this.tmrSplash = new System.Windows.Forms.Timer(this.components);
            this.pctSplashImage = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pctlogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctSplashImage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Bodoni MT", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Red;
            this.lblSubtitle.Location = new System.Drawing.Point(375, 526);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(365, 71);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "The Normans";
            // 
            // pctlogo
            // 
            this.pctlogo.Image = ((System.Drawing.Image)(resources.GetObject("pctlogo.Image")));
            this.pctlogo.Location = new System.Drawing.Point(24, 14);
            this.pctlogo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pctlogo.Name = "pctlogo";
            this.pctlogo.Size = new System.Drawing.Size(140, 154);
            this.pctlogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctlogo.TabIndex = 2;
            this.pctlogo.TabStop = false;
            // 
            // tmrSplash
            // 
            this.tmrSplash.Interval = 2500;
            this.tmrSplash.Tick += new System.EventHandler(this.tmrSplash_Tick);
            // 
            // pctSplashImage
            // 
            this.pctSplashImage.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pctSplashImage.BackgroundImage")));
            this.pctSplashImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pctSplashImage.Location = new System.Drawing.Point(317, 23);
            this.pctSplashImage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pctSplashImage.Name = "pctSplashImage";
            this.pctSplashImage.Size = new System.Drawing.Size(464, 453);
            this.pctSplashImage.TabIndex = 3;
            this.pctSplashImage.TabStop = false;
            // 
            // frmSplash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1112, 690);
            this.Controls.Add(this.pctSplashImage);
            this.Controls.Add(this.pctlogo);
            this.Controls.Add(this.lblSubtitle);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmSplash";
            this.Text = "Splash Screen";
            this.Load += new System.EventHandler(this.frmSplashScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pctlogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctSplashImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.PictureBox pctlogo;
        private System.Windows.Forms.Timer tmrSplash;
        private System.Windows.Forms.PictureBox pctSplashImage;
    }
}

