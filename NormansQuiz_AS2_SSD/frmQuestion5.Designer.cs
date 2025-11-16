
namespace NormansQuiz_AS2_SSD
{
    partial class frmQuestion5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuestion5));
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.mnu1 = new System.Windows.Forms.MenuStrip();
            this.leaderBoardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblName = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.rdoAns1 = new System.Windows.Forms.RadioButton();
            this.rdoAns2 = new System.Windows.Forms.RadioButton();
            this.rdoAns3 = new System.Windows.Forms.RadioButton();
            this.pctHint = new System.Windows.Forms.PictureBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnNextQ = new System.Windows.Forms.Button();
            this.pctIncorrect = new System.Windows.Forms.PictureBox();
            this.pctWrong = new System.Windows.Forms.PictureBox();
            this.pctCorrect = new System.Windows.Forms.PictureBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.pctCalender = new System.Windows.Forms.PictureBox();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            this.mnu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctHint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctIncorrect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctWrong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCorrect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCalender)).BeginInit();
            this.SuspendLayout();
            // 
            // pctLogo
            // 
            this.pctLogo.Image = ((System.Drawing.Image)(resources.GetObject("pctLogo.Image")));
            this.pctLogo.Location = new System.Drawing.Point(12, 30);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(105, 81);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogo.TabIndex = 0;
            this.pctLogo.TabStop = false;
            // 
            // mnu1
            // 
            this.mnu1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.leaderBoardToolStripMenuItem,
            this.quitToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.mnu1.Location = new System.Drawing.Point(0, 0);
            this.mnu1.Name = "mnu1";
            this.mnu1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.mnu1.Size = new System.Drawing.Size(834, 27);
            this.mnu1.TabIndex = 2;
            this.mnu1.Text = "menuStrip1";
            // 
            // leaderBoardToolStripMenuItem
            // 
            this.leaderBoardToolStripMenuItem.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leaderBoardToolStripMenuItem.Name = "leaderBoardToolStripMenuItem";
            this.leaderBoardToolStripMenuItem.Size = new System.Drawing.Size(114, 23);
            this.leaderBoardToolStripMenuItem.Text = "Leader Board";
            this.leaderBoardToolStripMenuItem.Click += new System.EventHandler(this.leaderBoardToolStripMenuItem_Click);
            // 
            // quitToolStripMenuItem
            // 
            this.quitToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.quitToolStripMenuItem.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quitToolStripMenuItem.Name = "quitToolStripMenuItem";
            this.quitToolStripMenuItem.Size = new System.Drawing.Size(53, 23);
            this.quitToolStripMenuItem.Text = "Quit";
            this.quitToolStripMenuItem.Click += new System.EventHandler(this.quitToolStripMenuItem_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Bodoni MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.Red;
            this.lblName.Location = new System.Drawing.Point(682, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(54, 22);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Name";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Bodoni MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.Red;
            this.lblScore.Location = new System.Drawing.Point(663, 63);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(56, 22);
            this.lblScore.TabIndex = 4;
            this.lblScore.Text = "Score:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Bodoni MT", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Red;
            this.lblTitle.Location = new System.Drawing.Point(182, 119);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(537, 38);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "Q5:When did William invade England?";
            // 
            // rdoAns1
            // 
            this.rdoAns1.AutoSize = true;
            this.rdoAns1.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoAns1.ForeColor = System.Drawing.Color.Red;
            this.rdoAns1.Location = new System.Drawing.Point(345, 180);
            this.rdoAns1.Name = "rdoAns1";
            this.rdoAns1.Size = new System.Drawing.Size(170, 33);
            this.rdoAns1.TabIndex = 6;
            this.rdoAns1.Text = "January 1066";
            this.rdoAns1.UseVisualStyleBackColor = true;
            // 
            // rdoAns2
            // 
            this.rdoAns2.AutoSize = true;
            this.rdoAns2.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoAns2.ForeColor = System.Drawing.Color.Red;
            this.rdoAns2.Location = new System.Drawing.Point(345, 258);
            this.rdoAns2.Name = "rdoAns2";
            this.rdoAns2.Size = new System.Drawing.Size(158, 33);
            this.rdoAns2.TabIndex = 7;
            this.rdoAns2.Text = "August 1066";
            this.rdoAns2.UseVisualStyleBackColor = true;
            // 
            // rdoAns3
            // 
            this.rdoAns3.AutoSize = true;
            this.rdoAns3.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoAns3.ForeColor = System.Drawing.Color.Red;
            this.rdoAns3.Location = new System.Drawing.Point(345, 337);
            this.rdoAns3.Name = "rdoAns3";
            this.rdoAns3.Size = new System.Drawing.Size(192, 33);
            this.rdoAns3.TabIndex = 8;
            this.rdoAns3.Text = "September 1066";
            this.rdoAns3.UseVisualStyleBackColor = true;
            // 
            // pctHint
            // 
            this.pctHint.Image = ((System.Drawing.Image)(resources.GetObject("pctHint.Image")));
            this.pctHint.Location = new System.Drawing.Point(12, 451);
            this.pctHint.Name = "pctHint";
            this.pctHint.Size = new System.Drawing.Size(82, 98);
            this.pctHint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctHint.TabIndex = 9;
            this.pctHint.TabStop = false;
            this.pctHint.Click += new System.EventHandler(this.pctHint_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.Red;
            this.btnSubmit.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(345, 483);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(136, 55);
            this.btnSubmit.TabIndex = 10;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnNextQ
            // 
            this.btnNextQ.BackColor = System.Drawing.Color.Red;
            this.btnNextQ.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextQ.ForeColor = System.Drawing.Color.White;
            this.btnNextQ.Location = new System.Drawing.Point(609, 474);
            this.btnNextQ.Name = "btnNextQ";
            this.btnNextQ.Size = new System.Drawing.Size(185, 64);
            this.btnNextQ.TabIndex = 11;
            this.btnNextQ.Text = "Next Question";
            this.btnNextQ.UseVisualStyleBackColor = false;
            this.btnNextQ.Visible = false;
            this.btnNextQ.Click += new System.EventHandler(this.btnNextQ_Click);
            // 
            // pctIncorrect
            // 
            this.pctIncorrect.Image = ((System.Drawing.Image)(resources.GetObject("pctIncorrect.Image")));
            this.pctIncorrect.Location = new System.Drawing.Point(533, 169);
            this.pctIncorrect.Name = "pctIncorrect";
            this.pctIncorrect.Size = new System.Drawing.Size(60, 60);
            this.pctIncorrect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctIncorrect.TabIndex = 12;
            this.pctIncorrect.TabStop = false;
            this.pctIncorrect.Visible = false;
            // 
            // pctWrong
            // 
            this.pctWrong.Image = ((System.Drawing.Image)(resources.GetObject("pctWrong.Image")));
            this.pctWrong.Location = new System.Drawing.Point(533, 247);
            this.pctWrong.Name = "pctWrong";
            this.pctWrong.Size = new System.Drawing.Size(60, 60);
            this.pctWrong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctWrong.TabIndex = 13;
            this.pctWrong.TabStop = false;
            this.pctWrong.Visible = false;
            // 
            // pctCorrect
            // 
            this.pctCorrect.Image = ((System.Drawing.Image)(resources.GetObject("pctCorrect.Image")));
            this.pctCorrect.Location = new System.Drawing.Point(533, 322);
            this.pctCorrect.Name = "pctCorrect";
            this.pctCorrect.Size = new System.Drawing.Size(60, 60);
            this.pctCorrect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctCorrect.TabIndex = 14;
            this.pctCorrect.TabStop = false;
            this.pctCorrect.Visible = false;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Bodoni MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.ForeColor = System.Drawing.Color.Red;
            this.lblResult.Location = new System.Drawing.Point(730, 63);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(19, 22);
            this.lblResult.TabIndex = 15;
            this.lblResult.Text = "0";
            // 
            // pctCalender
            // 
            this.pctCalender.Image = ((System.Drawing.Image)(resources.GetObject("pctCalender.Image")));
            this.pctCalender.Location = new System.Drawing.Point(47, 180);
            this.pctCalender.Name = "pctCalender";
            this.pctCalender.Size = new System.Drawing.Size(260, 225);
            this.pctCalender.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctCalender.TabIndex = 16;
            this.pctCalender.TabStop = false;
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(55, 23);
            this.helpToolStripMenuItem.Text = "Help";
            this.helpToolStripMenuItem.Click += new System.EventHandler(this.helpToolStripMenuItem_Click);
            // 
            // frmQuestion5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(834, 561);
            this.Controls.Add(this.pctCalender);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.pctCorrect);
            this.Controls.Add(this.pctWrong);
            this.Controls.Add(this.pctIncorrect);
            this.Controls.Add(this.btnNextQ);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.pctHint);
            this.Controls.Add(this.rdoAns3);
            this.Controls.Add(this.rdoAns2);
            this.Controls.Add(this.rdoAns1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.mnu1);
            this.MainMenuStrip = this.mnu1;
            this.Name = "frmQuestion5";
            this.Text = "Question 5";
            this.Load += new System.EventHandler(this.frmQuestion5_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            this.mnu1.ResumeLayout(false);
            this.mnu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctHint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctIncorrect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctWrong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCorrect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCalender)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.MenuStrip mnu1;
        private System.Windows.Forms.ToolStripMenuItem leaderBoardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quitToolStripMenuItem;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.RadioButton rdoAns1;
        private System.Windows.Forms.RadioButton rdoAns2;
        private System.Windows.Forms.RadioButton rdoAns3;
        private System.Windows.Forms.PictureBox pctHint;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnNextQ;
        private System.Windows.Forms.PictureBox pctIncorrect;
        private System.Windows.Forms.PictureBox pctWrong;
        private System.Windows.Forms.PictureBox pctCorrect;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.PictureBox pctCalender;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
    }
}