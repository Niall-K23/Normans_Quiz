
namespace NormansQuiz_AS2_SSD
{
    partial class frmQuestion7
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuestion7));
            this.mnu1 = new System.Windows.Forms.MenuStrip();
            this.leaderBoardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblQuestion7 = new System.Windows.Forms.Label();
            this.cmbAnswer = new System.Windows.Forms.ComboBox();
            this.pctHint = new System.Windows.Forms.PictureBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnNextQ = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.pctTick = new System.Windows.Forms.PictureBox();
            this.pctX = new System.Windows.Forms.PictureBox();
            this.lblCorrection = new System.Windows.Forms.Label();
            this.tipAns = new System.Windows.Forms.ToolTip(this.components);
            this.pctShieldWall = new System.Windows.Forms.PictureBox();
            this.errProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.mnu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctHint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctTick)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctShieldWall)).BeginInit();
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
            this.pctLogo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(133, 96);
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
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Bodoni MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.Red;
            this.lblScore.Location = new System.Drawing.Point(884, 78);
            this.lblScore.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(72, 28);
            this.lblScore.TabIndex = 4;
            this.lblScore.Text = "Score:";
            // 
            // lblQuestion7
            // 
            this.lblQuestion7.AutoSize = true;
            this.lblQuestion7.Font = new System.Drawing.Font("Bodoni MT", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestion7.ForeColor = System.Drawing.Color.Red;
            this.lblQuestion7.Location = new System.Drawing.Point(52, 251);
            this.lblQuestion7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuestion7.Name = "lblQuestion7";
            this.lblQuestion7.Size = new System.Drawing.Size(968, 45);
            this.lblQuestion7.TabIndex = 5;
            this.lblQuestion7.Text = "Q7: How did the Normans get passed the English shield wall?";
            // 
            // cmbAnswer
            // 
            this.cmbAnswer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAnswer.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAnswer.FormattingEnabled = true;
            this.cmbAnswer.Items.AddRange(new object[] {
            "Faked a Retreat",
            "Charged the Shield Wall",
            "Fired arrows over the Shield Wall"});
            this.cmbAnswer.Location = new System.Drawing.Point(203, 345);
            this.cmbAnswer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbAnswer.Name = "cmbAnswer";
            this.cmbAnswer.Size = new System.Drawing.Size(704, 44);
            this.cmbAnswer.TabIndex = 6;
            this.cmbAnswer.TabStop = false;
            this.tipAns.SetToolTip(this.cmbAnswer, "Please select your answer from the list");
            // 
            // pctHint
            // 
            this.pctHint.Image = ((System.Drawing.Image)(resources.GetObject("pctHint.Image")));
            this.pctHint.Location = new System.Drawing.Point(17, 556);
            this.pctHint.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pctHint.Name = "pctHint";
            this.pctHint.Size = new System.Drawing.Size(109, 121);
            this.pctHint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctHint.TabIndex = 7;
            this.pctHint.TabStop = false;
            this.pctHint.Click += new System.EventHandler(this.pctHint_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.Red;
            this.btnSubmit.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(413, 596);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(203, 71);
            this.btnSubmit.TabIndex = 8;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnNextQ
            // 
            this.btnNextQ.BackColor = System.Drawing.Color.Red;
            this.btnNextQ.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextQ.ForeColor = System.Drawing.Color.White;
            this.btnNextQ.Location = new System.Drawing.Point(840, 590);
            this.btnNextQ.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNextQ.Name = "btnNextQ";
            this.btnNextQ.Size = new System.Drawing.Size(247, 78);
            this.btnNextQ.TabIndex = 9;
            this.btnNextQ.Text = "Next Question";
            this.btnNextQ.UseVisualStyleBackColor = false;
            this.btnNextQ.Visible = false;
            this.btnNextQ.Click += new System.EventHandler(this.btnNextQ_Click);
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
            this.lblResult.TabIndex = 10;
            this.lblResult.Text = "0";
            // 
            // pctTick
            // 
            this.pctTick.Image = ((System.Drawing.Image)(resources.GetObject("pctTick.Image")));
            this.pctTick.Location = new System.Drawing.Point(440, 412);
            this.pctTick.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pctTick.Name = "pctTick";
            this.pctTick.Size = new System.Drawing.Size(60, 60);
            this.pctTick.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctTick.TabIndex = 11;
            this.pctTick.TabStop = false;
            this.pctTick.Visible = false;
            // 
            // pctX
            // 
            this.pctX.Image = ((System.Drawing.Image)(resources.GetObject("pctX.Image")));
            this.pctX.Location = new System.Drawing.Point(611, 412);
            this.pctX.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pctX.Name = "pctX";
            this.pctX.Size = new System.Drawing.Size(60, 60);
            this.pctX.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctX.TabIndex = 12;
            this.pctX.TabStop = false;
            this.pctX.Visible = false;
            // 
            // lblCorrection
            // 
            this.lblCorrection.AutoSize = true;
            this.lblCorrection.Font = new System.Drawing.Font("Bodoni MT", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorrection.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCorrection.Location = new System.Drawing.Point(245, 511);
            this.lblCorrection.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCorrection.Name = "lblCorrection";
            this.lblCorrection.Size = new System.Drawing.Size(592, 39);
            this.lblCorrection.TabIndex = 13;
            this.lblCorrection.Text = "Unlucky, the answer was Faked a Retreat";
            this.lblCorrection.Visible = false;
            // 
            // pctShieldWall
            // 
            this.pctShieldWall.Image = ((System.Drawing.Image)(resources.GetObject("pctShieldWall.Image")));
            this.pctShieldWall.Location = new System.Drawing.Point(299, 52);
            this.pctShieldWall.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pctShieldWall.Name = "pctShieldWall";
            this.pctShieldWall.Size = new System.Drawing.Size(505, 175);
            this.pctShieldWall.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctShieldWall.TabIndex = 14;
            this.pctShieldWall.TabStop = false;
            // 
            // errProv
            // 
            this.errProv.ContainerControl = this;
            // 
            // frmQuestion7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1112, 690);
            this.Controls.Add(this.pctShieldWall);
            this.Controls.Add(this.lblCorrection);
            this.Controls.Add(this.pctX);
            this.Controls.Add(this.pctTick);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnNextQ);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.pctHint);
            this.Controls.Add(this.cmbAnswer);
            this.Controls.Add(this.lblQuestion7);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.mnu1);
            this.MainMenuStrip = this.mnu1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmQuestion7";
            this.Text = "Question 7";
            this.Load += new System.EventHandler(this.frmQuestion7_Load);
            this.mnu1.ResumeLayout(false);
            this.mnu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctHint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctTick)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctShieldWall)).EndInit();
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
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblQuestion7;
        private System.Windows.Forms.ComboBox cmbAnswer;
        private System.Windows.Forms.PictureBox pctHint;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnNextQ;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.PictureBox pctTick;
        private System.Windows.Forms.PictureBox pctX;
        private System.Windows.Forms.Label lblCorrection;
        private System.Windows.Forms.ToolTip tipAns;
        private System.Windows.Forms.PictureBox pctShieldWall;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ErrorProvider errProv;
    }
}