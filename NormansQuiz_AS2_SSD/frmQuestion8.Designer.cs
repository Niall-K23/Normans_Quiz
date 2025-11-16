
namespace NormansQuiz_AS2_SSD
{
    partial class frmQuestion8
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuestion8));
            this.mnu1 = new System.Windows.Forms.MenuStrip();
            this.leaderBoardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblQ8 = new System.Windows.Forms.Label();
            this.txtAns = new System.Windows.Forms.TextBox();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnNextQ = new System.Windows.Forms.Button();
            this.pctHint = new System.Windows.Forms.PictureBox();
            this.pctRight = new System.Windows.Forms.PictureBox();
            this.pctWrong = new System.Windows.Forms.PictureBox();
            this.lblCorrection = new System.Windows.Forms.Label();
            this.tipAns1 = new System.Windows.Forms.ToolTip(this.components);
            this.pctBattle = new System.Windows.Forms.PictureBox();
            this.errProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.mnu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctHint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctWrong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBattle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProv)).BeginInit();
            this.SuspendLayout();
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
            this.mnu1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.mnu1.Size = new System.Drawing.Size(1112, 32);
            this.mnu1.TabIndex = 0;
            this.mnu1.Text = "menuStrip1";
            // 
            // leaderBoardToolStripMenuItem
            // 
            this.leaderBoardToolStripMenuItem.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leaderBoardToolStripMenuItem.Name = "leaderBoardToolStripMenuItem";
            this.leaderBoardToolStripMenuItem.Size = new System.Drawing.Size(142, 28);
            this.leaderBoardToolStripMenuItem.Text = "Leader Board";
            this.leaderBoardToolStripMenuItem.Click += new System.EventHandler(this.leaderBoardToolStripMenuItem_Click);
            // 
            // quitToolStripMenuItem
            // 
            this.quitToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.quitToolStripMenuItem.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quitToolStripMenuItem.Name = "quitToolStripMenuItem";
            this.quitToolStripMenuItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.quitToolStripMenuItem.Size = new System.Drawing.Size(63, 28);
            this.quitToolStripMenuItem.Text = "Quit";
            this.quitToolStripMenuItem.Click += new System.EventHandler(this.quitToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(66, 28);
            this.helpToolStripMenuItem.Text = "Help";
            this.helpToolStripMenuItem.Click += new System.EventHandler(this.helpToolStripMenuItem_Click);
            // 
            // pctLogo
            // 
            this.pctLogo.Image = ((System.Drawing.Image)(resources.GetObject("pctLogo.Image")));
            this.pctLogo.Location = new System.Drawing.Point(17, 38);
            this.pctLogo.Margin = new System.Windows.Forms.Padding(4);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(137, 108);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogo.TabIndex = 1;
            this.pctLogo.TabStop = false;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Bodoni MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.Red;
            this.lblName.Location = new System.Drawing.Point(909, 37);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(70, 28);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Name";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Bodoni MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.ForeColor = System.Drawing.Color.Red;
            this.lblResult.Location = new System.Drawing.Point(973, 78);
            this.lblResult.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(24, 28);
            this.lblResult.TabIndex = 4;
            this.lblResult.Text = "0";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Bodoni MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.Red;
            this.lblScore.Location = new System.Drawing.Point(884, 78);
            this.lblScore.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(72, 28);
            this.lblScore.TabIndex = 5;
            this.lblScore.Text = "Score:";
            // 
            // lblQ8
            // 
            this.lblQ8.AutoSize = true;
            this.lblQ8.Font = new System.Drawing.Font("Bodoni MT", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQ8.ForeColor = System.Drawing.Color.Red;
            this.lblQ8.Location = new System.Drawing.Point(209, 262);
            this.lblQ8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQ8.Name = "lblQ8";
            this.lblQ8.Size = new System.Drawing.Size(636, 48);
            this.lblQ8.TabIndex = 6;
            this.lblQ8.Text = "Q8: Who won the Battle of Hastings?";
            // 
            // txtAns
            // 
            this.txtAns.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAns.Location = new System.Drawing.Point(259, 327);
            this.txtAns.Margin = new System.Windows.Forms.Padding(4);
            this.txtAns.Name = "txtAns";
            this.txtAns.Size = new System.Drawing.Size(596, 43);
            this.txtAns.TabIndex = 7;
            this.txtAns.TabStop = false;
            this.tipAns1.SetToolTip(this.txtAns, "Please type in your answer");
           
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.Color.Red;
            this.lblInstructions.Location = new System.Drawing.Point(341, 384);
            this.lblInstructions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(422, 36);
            this.lblInstructions.TabIndex = 8;
            this.lblInstructions.Text = "*Answer is only their first name*";
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.Red;
            this.btnSubmit.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(455, 597);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(4);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(188, 63);
            this.btnSubmit.TabIndex = 9;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnNextQ
            // 
            this.btnNextQ.BackColor = System.Drawing.Color.Red;
            this.btnNextQ.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextQ.ForeColor = System.Drawing.Color.White;
            this.btnNextQ.Location = new System.Drawing.Point(836, 587);
            this.btnNextQ.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextQ.Name = "btnNextQ";
            this.btnNextQ.Size = new System.Drawing.Size(245, 73);
            this.btnNextQ.TabIndex = 10;
            this.btnNextQ.Text = "Next Question";
            this.btnNextQ.UseVisualStyleBackColor = false;
            this.btnNextQ.Visible = false;
            this.btnNextQ.Click += new System.EventHandler(this.btnNextQ_Click);
            // 
            // pctHint
            // 
            this.pctHint.Image = ((System.Drawing.Image)(resources.GetObject("pctHint.Image")));
            this.pctHint.Location = new System.Drawing.Point(17, 539);
            this.pctHint.Margin = new System.Windows.Forms.Padding(4);
            this.pctHint.Name = "pctHint";
            this.pctHint.Size = new System.Drawing.Size(109, 121);
            this.pctHint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctHint.TabIndex = 11;
            this.pctHint.TabStop = false;
            this.pctHint.Click += new System.EventHandler(this.pctHint_Click);
            // 
            // pctRight
            // 
            this.pctRight.Image = ((System.Drawing.Image)(resources.GetObject("pctRight.Image")));
            this.pctRight.Location = new System.Drawing.Point(518, 446);
            this.pctRight.Margin = new System.Windows.Forms.Padding(4);
            this.pctRight.Name = "pctRight";
            this.pctRight.Size = new System.Drawing.Size(60, 60);
            this.pctRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctRight.TabIndex = 12;
            this.pctRight.TabStop = false;
            this.pctRight.Visible = false;
            // 
            // pctWrong
            // 
            this.pctWrong.Image = ((System.Drawing.Image)(resources.GetObject("pctWrong.Image")));
            this.pctWrong.Location = new System.Drawing.Point(518, 446);
            this.pctWrong.Margin = new System.Windows.Forms.Padding(4);
            this.pctWrong.Name = "pctWrong";
            this.pctWrong.Size = new System.Drawing.Size(60, 60);
            this.pctWrong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctWrong.TabIndex = 13;
            this.pctWrong.TabStop = false;
            this.pctWrong.Visible = false;
            // 
            // lblCorrection
            // 
            this.lblCorrection.AutoSize = true;
            this.lblCorrection.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorrection.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCorrection.Location = new System.Drawing.Point(341, 539);
            this.lblCorrection.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCorrection.Name = "lblCorrection";
            this.lblCorrection.Size = new System.Drawing.Size(434, 36);
            this.lblCorrection.TabIndex = 14;
            this.lblCorrection.Text = "Unlucky, the answer was William";
            this.lblCorrection.Visible = false;
            // 
            // pctBattle
            // 
            this.pctBattle.Image = ((System.Drawing.Image)(resources.GetObject("pctBattle.Image")));
            this.pctBattle.Location = new System.Drawing.Point(312, 38);
            this.pctBattle.Margin = new System.Windows.Forms.Padding(4);
            this.pctBattle.Name = "pctBattle";
            this.pctBattle.Size = new System.Drawing.Size(488, 197);
            this.pctBattle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctBattle.TabIndex = 15;
            this.pctBattle.TabStop = false;
            // 
            // errProv
            // 
            this.errProv.ContainerControl = this;
            // 
            // frmQuestion8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1112, 690);
            this.Controls.Add(this.pctBattle);
            this.Controls.Add(this.lblCorrection);
            this.Controls.Add(this.pctWrong);
            this.Controls.Add(this.pctRight);
            this.Controls.Add(this.pctHint);
            this.Controls.Add(this.btnNextQ);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.txtAns);
            this.Controls.Add(this.lblQ8);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.mnu1);
            this.MainMenuStrip = this.mnu1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmQuestion8";
            this.Text = "frmQuestion8";
            this.Load += new System.EventHandler(this.frmQuestion8_Load);
            this.mnu1.ResumeLayout(false);
            this.mnu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctHint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctWrong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBattle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnu1;
        private System.Windows.Forms.ToolStripMenuItem leaderBoardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quitToolStripMenuItem;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblQ8;
        private System.Windows.Forms.TextBox txtAns;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnNextQ;
        private System.Windows.Forms.PictureBox pctHint;
        private System.Windows.Forms.PictureBox pctRight;
        private System.Windows.Forms.PictureBox pctWrong;
        private System.Windows.Forms.Label lblCorrection;
        private System.Windows.Forms.ToolTip tipAns1;
        private System.Windows.Forms.PictureBox pctBattle;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ErrorProvider errProv;
    }
}