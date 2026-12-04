namespace QuizApplication
{
    partial class WelcomeScreen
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
            this.lblAdminPortal = new System.Windows.Forms.Label();
            this.btnAdminContinue = new System.Windows.Forms.Button();
            this.btnStudentContinue = new System.Windows.Forms.Button();
            this.lblAdminSubtitle = new System.Windows.Forms.Label();
            this.lblStudentSubtitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblStudentPortal = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.WellcomScreenPanel = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.WellcomScreenPanel.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAdminPortal
            // 
            this.lblAdminPortal.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminPortal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.lblAdminPortal.Location = new System.Drawing.Point(57, 262);
            this.lblAdminPortal.Name = "lblAdminPortal";
            this.lblAdminPortal.Size = new System.Drawing.Size(221, 59);
            this.lblAdminPortal.TabIndex = 3;
            this.lblAdminPortal.Text = "Admin Portal";
            this.lblAdminPortal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAdminContinue
            // 
            this.btnAdminContinue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(163)))), ((int)(((byte)(177)))));
            this.btnAdminContinue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminContinue.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminContinue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.btnAdminContinue.Location = new System.Drawing.Point(17, 419);
            this.btnAdminContinue.Name = "btnAdminContinue";
            this.btnAdminContinue.Size = new System.Drawing.Size(303, 53);
            this.btnAdminContinue.TabIndex = 5;
            this.btnAdminContinue.Text = "Continue";
            this.btnAdminContinue.UseVisualStyleBackColor = false;
            this.btnAdminContinue.Click += new System.EventHandler(this.btnAdminContinue_Click);
            // 
            // btnStudentContinue
            // 
            this.btnStudentContinue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(163)))), ((int)(((byte)(177)))));
            this.btnStudentContinue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudentContinue.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentContinue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.btnStudentContinue.Location = new System.Drawing.Point(463, 419);
            this.btnStudentContinue.Name = "btnStudentContinue";
            this.btnStudentContinue.Size = new System.Drawing.Size(303, 53);
            this.btnStudentContinue.TabIndex = 6;
            this.btnStudentContinue.Text = "Continue";
            this.btnStudentContinue.UseVisualStyleBackColor = false;
            this.btnStudentContinue.Click += new System.EventHandler(this.btnStudentContinue_Click);
            // 
            // lblAdminSubtitle
            // 
            this.lblAdminSubtitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.lblAdminSubtitle.Location = new System.Drawing.Point(-32, 371);
            this.lblAdminSubtitle.Name = "lblAdminSubtitle";
            this.lblAdminSubtitle.Size = new System.Drawing.Size(374, 31);
            this.lblAdminSubtitle.TabIndex = 7;
            this.lblAdminSubtitle.Text = "Manage tests and questions";
            this.lblAdminSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStudentSubtitle
            // 
            this.lblStudentSubtitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.lblStudentSubtitle.Location = new System.Drawing.Point(422, 368);
            this.lblStudentSubtitle.Name = "lblStudentSubtitle";
            this.lblStudentSubtitle.Size = new System.Drawing.Size(372, 37);
            this.lblStudentSubtitle.TabIndex = 8;
            this.lblStudentSubtitle.Text = "Take tests and view your results";
            this.lblStudentSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.lblSubtitle.Location = new System.Drawing.Point(179, 83);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(422, 53);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Test Your Knowledge, Challenge Yourself";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.lblWelcome.Location = new System.Drawing.Point(279, 178);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(216, 44);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Welcome!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStudentPortal
            // 
            this.lblStudentPortal.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentPortal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.lblStudentPortal.Location = new System.Drawing.Point(481, 254);
            this.lblStudentPortal.Name = "lblStudentPortal";
            this.lblStudentPortal.Size = new System.Drawing.Size(253, 74);
            this.lblStudentPortal.TabIndex = 4;
            this.lblStudentPortal.Text = "Student Portal";
            this.lblStudentPortal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.lblTitle.Location = new System.Drawing.Point(152, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(472, 59);
            this.lblTitle.TabIndex = 10;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // WellcomScreenPanel
            // 
            this.WellcomScreenPanel.BackColor = System.Drawing.Color.Transparent;
            this.WellcomScreenPanel.Controls.Add(this.lblAdminPortal);
            this.WellcomScreenPanel.Controls.Add(this.lblTitle);
            this.WellcomScreenPanel.Controls.Add(this.lblAdminSubtitle);
            this.WellcomScreenPanel.Controls.Add(this.lblSubtitle);
            this.WellcomScreenPanel.Controls.Add(this.lblWelcome);
            this.WellcomScreenPanel.Controls.Add(this.btnStudentContinue);
            this.WellcomScreenPanel.Controls.Add(this.lblStudentSubtitle);
            this.WellcomScreenPanel.Controls.Add(this.btnAdminContinue);
            this.WellcomScreenPanel.Controls.Add(this.lblStudentPortal);
            this.WellcomScreenPanel.Location = new System.Drawing.Point(28, 31);
            this.WellcomScreenPanel.Name = "WellcomScreenPanel";
            this.WellcomScreenPanel.Size = new System.Drawing.Size(794, 692);
            this.WellcomScreenPanel.TabIndex = 11;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.pnlHeader.Controls.Add(this.lblInfo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(859, 100);
            this.pnlHeader.TabIndex = 12;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.White;
            this.lblInfo.Location = new System.Drawing.Point(276, 31);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(294, 41);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Quiz Application";
            // 
            // WelcomeScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(859, 753);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.WellcomScreenPanel);
            this.MinimumSize = new System.Drawing.Size(834, 700);
            this.Name = "WelcomeScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz Application";
            this.WellcomScreenPanel.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblAdminPortal;
        private System.Windows.Forms.Button btnAdminContinue;
        private System.Windows.Forms.Label lblAdminSubtitle;
        private System.Windows.Forms.Label lblStudentSubtitle;
        private System.Windows.Forms.Button btnStudentContinue;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblStudentPortal;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel WellcomScreenPanel;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblInfo;
    }
}

