
namespace NormansQuiz_AS2_SSD
{
    partial class frmResults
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmResults));
            this.lstLeaderboard = new System.Windows.Forms.ListBox();
            this.lbloldScore = new System.Windows.Forms.Label();
            this.lblnewScore = new System.Windows.Forms.Label();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.lblThanks = new System.Windows.Forms.Label();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblOld = new System.Windows.Forms.Label();
            this.lblNew = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.pctProfile = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctProfile)).BeginInit();
            this.SuspendLayout();
            // 
            // lstLeaderboard
            // 
            this.lstLeaderboard.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstLeaderboard.FormattingEnabled = true;
            this.lstLeaderboard.ItemHeight = 24;
            this.lstLeaderboard.Location = new System.Drawing.Point(257, 125);
            this.lstLeaderboard.Margin = new System.Windows.Forms.Padding(4);
            this.lstLeaderboard.Name = "lstLeaderboard";
            this.lstLeaderboard.Size = new System.Drawing.Size(595, 316);
            this.lstLeaderboard.TabIndex = 0;
            // 
            // lbloldScore
            // 
            this.lbloldScore.AutoSize = true;
            this.lbloldScore.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbloldScore.ForeColor = System.Drawing.Color.Red;
            this.lbloldScore.Location = new System.Drawing.Point(250, 489);
            this.lbloldScore.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbloldScore.Name = "lbloldScore";
            this.lbloldScore.Size = new System.Drawing.Size(237, 40);
            this.lbloldScore.TabIndex = 1;
            this.lbloldScore.Text = "Previous Score:";
            // 
            // lblnewScore
            // 
            this.lblnewScore.AutoSize = true;
            this.lblnewScore.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnewScore.ForeColor = System.Drawing.Color.Red;
            this.lblnewScore.Location = new System.Drawing.Point(633, 489);
            this.lblnewScore.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblnewScore.Name = "lblnewScore";
            this.lblnewScore.Size = new System.Drawing.Size(177, 40);
            this.lblnewScore.TabIndex = 2;
            this.lblnewScore.Text = "New Score:";
            // 
            // btnRetry
            // 
            this.btnRetry.BackColor = System.Drawing.Color.Red;
            this.btnRetry.Font = new System.Drawing.Font("Bodoni MT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetry.ForeColor = System.Drawing.Color.White;
            this.btnRetry.Location = new System.Drawing.Point(257, 564);
            this.btnRetry.Margin = new System.Windows.Forms.Padding(4);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(176, 60);
            this.btnRetry.TabIndex = 3;
            this.btnRetry.Text = "Retry";
            this.btnRetry.UseVisualStyleBackColor = false;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.BackColor = System.Drawing.Color.Red;
            this.btnQuit.Font = new System.Drawing.Font("Bodoni MT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.White;
            this.btnQuit.Location = new System.Drawing.Point(663, 564);
            this.btnQuit.Margin = new System.Windows.Forms.Padding(4);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(189, 60);
            this.btnQuit.TabIndex = 4;
            this.btnQuit.Text = "Quit";
            this.btnQuit.UseVisualStyleBackColor = false;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // lblThanks
            // 
            this.lblThanks.AutoSize = true;
            this.lblThanks.Font = new System.Drawing.Font("Bodoni MT", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThanks.ForeColor = System.Drawing.Color.Red;
            this.lblThanks.Location = new System.Drawing.Point(386, 61);
            this.lblThanks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThanks.Name = "lblThanks";
            this.lblThanks.Size = new System.Drawing.Size(318, 44);
            this.lblThanks.TabIndex = 5;
            this.lblThanks.Text = "Thanks for playing!";
            // 
            // pctLogo
            // 
            this.pctLogo.Image = ((System.Drawing.Image)(resources.GetObject("pctLogo.Image")));
            this.pctLogo.Location = new System.Drawing.Point(17, 32);
            this.pctLogo.Margin = new System.Windows.Forms.Padding(4);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(151, 101);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogo.TabIndex = 6;
            this.pctLogo.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bodoni MT", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(917, 169);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 23);
            this.label1.TabIndex = 9;
            // 
            // lblOld
            // 
            this.lblOld.AutoSize = true;
            this.lblOld.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOld.ForeColor = System.Drawing.Color.Red;
            this.lblOld.Location = new System.Drawing.Point(495, 489);
            this.lblOld.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOld.Name = "lblOld";
            this.lblOld.Size = new System.Drawing.Size(34, 40);
            this.lblOld.TabIndex = 10;
            this.lblOld.Text = "0";
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNew.ForeColor = System.Drawing.Color.Red;
            this.lblNew.Location = new System.Drawing.Point(818, 489);
            this.lblNew.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(34, 40);
            this.lblNew.TabIndex = 11;
            this.lblNew.Text = "0";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Bodoni MT", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.Red;
            this.lblName.Location = new System.Drawing.Point(968, 32);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(70, 28);
            this.lblName.TabIndex = 8;
            this.lblName.Text = "Name";
            // 
            // pctProfile
            // 
            this.pctProfile.Location = new System.Drawing.Point(925, 78);
            this.pctProfile.Margin = new System.Windows.Forms.Padding(4);
            this.pctProfile.Name = "pctProfile";
            this.pctProfile.Size = new System.Drawing.Size(160, 185);
            this.pctProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctProfile.TabIndex = 12;
            this.pctProfile.TabStop = false;
            // 
            // frmResults
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1112, 690);
            this.Controls.Add(this.pctProfile);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.lblOld);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.lblThanks);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnRetry);
            this.Controls.Add(this.lblnewScore);
            this.Controls.Add(this.lbloldScore);
            this.Controls.Add(this.lstLeaderboard);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmResults";
            this.Text = "frmResults";
            this.Load += new System.EventHandler(this.frmResults_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctProfile)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstLeaderboard;
        private System.Windows.Forms.Label lbloldScore;
        private System.Windows.Forms.Label lblnewScore;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Label lblThanks;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblOld;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.PictureBox pctProfile;
    }
}