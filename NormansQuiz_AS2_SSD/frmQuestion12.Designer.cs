
namespace NormansQuiz_AS2_SSD
{
    partial class frmQuestion12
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuestion12));
            this.pctHint = new System.Windows.Forms.PictureBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnBonus = new System.Windows.Forms.Button();
            this.mnu1 = new System.Windows.Forms.MenuStrip();
            this.leaderBoardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quktToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblQ11 = new System.Windows.Forms.Label();
            this.txtAns = new System.Windows.Forms.TextBox();
            this.pctRight = new System.Windows.Forms.PictureBox();
            this.pctWrong = new System.Windows.Forms.PictureBox();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.lblCorrection = new System.Windows.Forms.Label();
            this.tipAns1 = new System.Windows.Forms.ToolTip(this.components);
            this.pctCrown = new System.Windows.Forms.PictureBox();
            this.errProv = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pctHint)).BeginInit();
            this.mnu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctWrong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCrown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProv)).BeginInit();
            this.SuspendLayout();
            // 
            // pctHint
            // 
            this.pctHint.Image = ((System.Drawing.Image)(resources.GetObject("pctHint.Image")));
            this.pctHint.Location = new System.Drawing.Point(39, 537);
            this.pctHint.Margin = new System.Windows.Forms.Padding(4);
            this.pctHint.Name = "pctHint";
            this.pctHint.Size = new System.Drawing.Size(109, 121);
            this.pctHint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctHint.TabIndex = 19;
            this.pctHint.TabStop = false;
            this.pctHint.Click += new System.EventHandler(this.pctHint_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.Red;
            this.btnSubmit.Font = new System.Drawing.Font("Bodoni MT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(460, 594);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(4);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(188, 63);
            this.btnSubmit.TabIndex = 20;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnBonus
            // 
            this.btnBonus.BackColor = System.Drawing.Color.Red;
            this.btnBonus.Font = new System.Drawing.Font("Bodoni MT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBonus.ForeColor = System.Drawing.Color.White;
            this.btnBonus.Location = new System.Drawing.Point(851, 596);
            this.btnBonus.Margin = new System.Windows.Forms.Padding(4);
            this.btnBonus.Name = "btnBonus";
            this.btnBonus.Size = new System.Drawing.Size(219, 62);
            this.btnBonus.TabIndex = 21;
            this.btnBonus.Text = "Bonus Round!";
            this.btnBonus.UseVisualStyleBackColor = false;
            this.btnBonus.Visible = false;
            this.btnBonus.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // mnu1
            // 
            this.mnu1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.leaderBoardToolStripMenuItem,
            this.quktToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.mnu1.Location = new System.Drawing.Point(0, 0);
            this.mnu1.Name = "mnu1";
            this.mnu1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.mnu1.Size = new System.Drawing.Size(1112, 32);
            this.mnu1.TabIndex = 22;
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
            // quktToolStripMenuItem
            // 
            this.quktToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.quktToolStripMenuItem.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quktToolStripMenuItem.Name = "quktToolStripMenuItem";
            this.quktToolStripMenuItem.Size = new System.Drawing.Size(63, 28);
            this.quktToolStripMenuItem.Text = "Quit";
            this.quktToolStripMenuItem.Click += new System.EventHandler(this.quktToolStripMenuItem_Click);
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
            this.pctLogo.Location = new System.Drawing.Point(16, 37);
            this.pctLogo.Margin = new System.Windows.Forms.Padding(4);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(132, 92);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogo.TabIndex = 23;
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
            this.lblName.TabIndex = 25;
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
            this.lblResult.TabIndex = 26;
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
            this.lblScore.TabIndex = 27;
            this.lblScore.Text = "Score:";
            // 
            // lblQ11
            // 
            this.lblQ11.AutoSize = true;
            this.lblQ11.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQ11.ForeColor = System.Drawing.Color.Red;
            this.lblQ11.Location = new System.Drawing.Point(214, 248);
            this.lblQ11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQ11.Name = "lblQ11";
            this.lblQ11.Size = new System.Drawing.Size(712, 40);
            this.lblQ11.TabIndex = 28;
            this.lblQ11.Text = "Q12: How many Kings did England have in 1066?";
            // 
            // txtAns
            // 
            this.txtAns.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAns.Location = new System.Drawing.Point(266, 312);
            this.txtAns.Margin = new System.Windows.Forms.Padding(4);
            this.txtAns.Name = "txtAns";
            this.txtAns.Size = new System.Drawing.Size(633, 43);
            this.txtAns.TabIndex = 29;
            this.txtAns.TabStop = false;
            this.tipAns1.SetToolTip(this.txtAns, "Please type in your answer");
           
            // 
            // pctRight
            // 
            this.pctRight.Image = ((System.Drawing.Image)(resources.GetObject("pctRight.Image")));
            this.pctRight.Location = new System.Drawing.Point(522, 378);
            this.pctRight.Margin = new System.Windows.Forms.Padding(4);
            this.pctRight.Name = "pctRight";
            this.pctRight.Size = new System.Drawing.Size(80, 74);
            this.pctRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctRight.TabIndex = 30;
            this.pctRight.TabStop = false;
            this.pctRight.Visible = false;
            // 
            // pctWrong
            // 
            this.pctWrong.Image = ((System.Drawing.Image)(resources.GetObject("pctWrong.Image")));
            this.pctWrong.Location = new System.Drawing.Point(522, 378);
            this.pctWrong.Margin = new System.Windows.Forms.Padding(4);
            this.pctWrong.Name = "pctWrong";
            this.pctWrong.Size = new System.Drawing.Size(80, 74);
            this.pctWrong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctWrong.TabIndex = 31;
            this.pctWrong.TabStop = false;
            this.pctWrong.Visible = false;
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.Color.Red;
            this.lblInstructions.Location = new System.Drawing.Point(229, 456);
            this.lblInstructions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(706, 36);
            this.lblInstructions.TabIndex = 32;
            this.lblInstructions.Text = "*Answer is a number. Do not type the answer in words!*";
            // 
            // lblCorrection
            // 
            this.lblCorrection.AutoSize = true;
            this.lblCorrection.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorrection.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCorrection.Location = new System.Drawing.Point(166, 516);
            this.lblCorrection.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCorrection.Name = "lblCorrection";
            this.lblCorrection.Size = new System.Drawing.Size(831, 40);
            this.lblCorrection.TabIndex = 33;
            this.lblCorrection.Text = "Unlucky, the answer was 3. Edward, Harold and William";
            this.lblCorrection.Visible = false;
            // 
            // pctCrown
            // 
            this.pctCrown.Image = ((System.Drawing.Image)(resources.GetObject("pctCrown.Image")));
            this.pctCrown.Location = new System.Drawing.Point(404, 51);
            this.pctCrown.Margin = new System.Windows.Forms.Padding(4);
            this.pctCrown.Name = "pctCrown";
            this.pctCrown.Size = new System.Drawing.Size(309, 167);
            this.pctCrown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctCrown.TabIndex = 34;
            this.pctCrown.TabStop = false;
            // 
            // errProv
            // 
            this.errProv.ContainerControl = this;
            // 
            // frmQuestion12
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1112, 690);
            this.Controls.Add(this.pctCrown);
            this.Controls.Add(this.lblCorrection);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.pctWrong);
            this.Controls.Add(this.pctRight);
            this.Controls.Add(this.txtAns);
            this.Controls.Add(this.lblQ11);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.mnu1);
            this.Controls.Add(this.btnBonus);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.pctHint);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmQuestion12";
            this.Text = "frmQuestion12";
            this.Load += new System.EventHandler(this.frmQuestion12_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pctHint)).EndInit();
            this.mnu1.ResumeLayout(false);
            this.mnu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctWrong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCrown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pctHint;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnBonus;
        private System.Windows.Forms.MenuStrip mnu1;
        private System.Windows.Forms.ToolStripMenuItem leaderBoardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quktToolStripMenuItem;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblQ11;
        private System.Windows.Forms.TextBox txtAns;
        private System.Windows.Forms.PictureBox pctRight;
        private System.Windows.Forms.PictureBox pctWrong;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Label lblCorrection;
        private System.Windows.Forms.ToolTip tipAns1;
        private System.Windows.Forms.PictureBox pctCrown;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ErrorProvider errProv;
    }
}