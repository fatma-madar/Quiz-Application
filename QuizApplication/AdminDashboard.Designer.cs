namespace QuizApplication
{
    partial class AdminDashboard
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.lblAddQues = new System.Windows.Forms.Label();
            this.lblQues = new System.Windows.Forms.Label();
            this.lblOptionA = new System.Windows.Forms.Label();
            this.lblOptionB = new System.Windows.Forms.Label();
            this.lblOptiomC = new System.Windows.Forms.Label();
            this.lblOptionD = new System.Windows.Forms.Label();
            this.lblCorrectAns = new System.Windows.Forms.Label();
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.txtOptionA = new System.Windows.Forms.TextBox();
            this.txtOptionD = new System.Windows.Forms.TextBox();
            this.txtOptionC = new System.Windows.Forms.TextBox();
            this.txtOptionB = new System.Windows.Forms.TextBox();
            this.cmbCorrectOption = new System.Windows.Forms.ComboBox();
            this.btnAddQues = new System.Windows.Forms.Button();
            this.btnClearQues = new System.Windows.Forms.Button();
            this.lblQuesList = new System.Windows.Forms.Label();
            this.dgvQuestions = new System.Windows.Forms.DataGridView();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblDashboardTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(982, 106);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(69)))), ((int)(((byte)(95)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.btnLogout.Location = new System.Drawing.Point(842, 32);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(96, 47);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(253, 32);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(466, 47);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Admin Dashboard";
            this.lblDashboardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.Controls.Add(this.btnDelete);
            this.pnlMain.Controls.Add(this.btnUpdate);
            this.pnlMain.Controls.Add(this.dgvQuestions);
            this.pnlMain.Controls.Add(this.lblQuesList);
            this.pnlMain.Controls.Add(this.lblDashboard);
            this.pnlMain.Controls.Add(this.btnClearQues);
            this.pnlMain.Controls.Add(this.btnAddQues);
            this.pnlMain.Controls.Add(this.cmbCorrectOption);
            this.pnlMain.Controls.Add(this.txtOptionB);
            this.pnlMain.Controls.Add(this.txtOptionC);
            this.pnlMain.Controls.Add(this.txtOptionD);
            this.pnlMain.Controls.Add(this.txtOptionA);
            this.pnlMain.Controls.Add(this.txtQuestion);
            this.pnlMain.Controls.Add(this.lblCorrectAns);
            this.pnlMain.Controls.Add(this.lblOptionD);
            this.pnlMain.Controls.Add(this.lblOptiomC);
            this.pnlMain.Controls.Add(this.lblOptionB);
            this.pnlMain.Controls.Add(this.lblOptionA);
            this.pnlMain.Controls.Add(this.lblQues);
            this.pnlMain.Controls.Add(this.lblAddQues);
            this.pnlMain.Location = new System.Drawing.Point(0, 110);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(982, 930);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // lblDashboard
            // 
            this.lblDashboard.AutoSize = true;
            this.lblDashboard.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblDashboard.Location = new System.Drawing.Point(332, 14);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(318, 38);
            this.lblDashboard.TabIndex = 0;
            this.lblDashboard.Text = "Question Management";
            this.lblDashboard.Click += new System.EventHandler(this.lblDashboard_Click);
            // 
            // lblAddQues
            // 
            this.lblAddQues.AutoSize = true;
            this.lblAddQues.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold);
            this.lblAddQues.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblAddQues.Location = new System.Drawing.Point(54, 92);
            this.lblAddQues.Name = "lblAddQues";
            this.lblAddQues.Size = new System.Drawing.Size(220, 32);
            this.lblAddQues.TabIndex = 0;
            this.lblAddQues.Text = "Add New Question";
            // 
            // lblQues
            // 
            this.lblQues.AutoSize = true;
            this.lblQues.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQues.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblQues.Location = new System.Drawing.Point(55, 183);
            this.lblQues.Name = "lblQues";
            this.lblQues.Size = new System.Drawing.Size(91, 28);
            this.lblQues.TabIndex = 1;
            this.lblQues.Text = "Question";
            // 
            // lblOptionA
            // 
            this.lblOptionA.AutoSize = true;
            this.lblOptionA.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblOptionA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblOptionA.Location = new System.Drawing.Point(54, 254);
            this.lblOptionA.Name = "lblOptionA";
            this.lblOptionA.Size = new System.Drawing.Size(92, 28);
            this.lblOptionA.TabIndex = 2;
            this.lblOptionA.Text = "Option A";
            // 
            // lblOptionB
            // 
            this.lblOptionB.AutoSize = true;
            this.lblOptionB.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblOptionB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblOptionB.Location = new System.Drawing.Point(482, 240);
            this.lblOptionB.Name = "lblOptionB";
            this.lblOptionB.Size = new System.Drawing.Size(90, 28);
            this.lblOptionB.TabIndex = 3;
            this.lblOptionB.Text = "Option B";
            // 
            // lblOptiomC
            // 
            this.lblOptiomC.AutoSize = true;
            this.lblOptiomC.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblOptiomC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblOptiomC.Location = new System.Drawing.Point(55, 297);
            this.lblOptiomC.Name = "lblOptiomC";
            this.lblOptiomC.Size = new System.Drawing.Size(91, 28);
            this.lblOptiomC.TabIndex = 4;
            this.lblOptiomC.Text = "Option C";
            // 
            // lblOptionD
            // 
            this.lblOptionD.AutoSize = true;
            this.lblOptionD.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblOptionD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblOptionD.Location = new System.Drawing.Point(482, 297);
            this.lblOptionD.Name = "lblOptionD";
            this.lblOptionD.Size = new System.Drawing.Size(93, 28);
            this.lblOptionD.TabIndex = 5;
            this.lblOptionD.Text = "Option D";
            // 
            // lblCorrectAns
            // 
            this.lblCorrectAns.AutoSize = true;
            this.lblCorrectAns.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCorrectAns.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblCorrectAns.Location = new System.Drawing.Point(26, 369);
            this.lblCorrectAns.Name = "lblCorrectAns";
            this.lblCorrectAns.Size = new System.Drawing.Size(144, 28);
            this.lblCorrectAns.TabIndex = 6;
            this.lblCorrectAns.Text = "Correct Answer";
            // 
            // txtQuestion
            // 
            this.txtQuestion.Location = new System.Drawing.Point(190, 164);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Size = new System.Drawing.Size(579, 47);
            this.txtQuestion.TabIndex = 7;
            this.txtQuestion.TextChanged += new System.EventHandler(this.txtQuestion_TextChanged);
            // 
            // txtOptionA
            // 
            this.txtOptionA.Location = new System.Drawing.Point(176, 242);
            this.txtOptionA.Multiline = true;
            this.txtOptionA.Name = "txtOptionA";
            this.txtOptionA.Size = new System.Drawing.Size(261, 40);
            this.txtOptionA.TabIndex = 8;
            this.txtOptionA.TextChanged += new System.EventHandler(this.txtOptionA_TextChanged);
            // 
            // txtOptionD
            // 
            this.txtOptionD.Location = new System.Drawing.Point(595, 299);
            this.txtOptionD.Multiline = true;
            this.txtOptionD.Name = "txtOptionD";
            this.txtOptionD.Size = new System.Drawing.Size(261, 40);
            this.txtOptionD.TabIndex = 9;
            this.txtOptionD.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtOptionC
            // 
            this.txtOptionC.Location = new System.Drawing.Point(176, 299);
            this.txtOptionC.Multiline = true;
            this.txtOptionC.Name = "txtOptionC";
            this.txtOptionC.Size = new System.Drawing.Size(261, 36);
            this.txtOptionC.TabIndex = 10;
            this.txtOptionC.TextChanged += new System.EventHandler(this.txtOptionC_TextChanged);
            // 
            // txtOptionB
            // 
            this.txtOptionB.Location = new System.Drawing.Point(595, 242);
            this.txtOptionB.Multiline = true;
            this.txtOptionB.Name = "txtOptionB";
            this.txtOptionB.Size = new System.Drawing.Size(261, 40);
            this.txtOptionB.TabIndex = 11;
            this.txtOptionB.TextChanged += new System.EventHandler(this.txtOptionB_TextChanged);
            // 
            // cmbCorrectOption
            // 
            this.cmbCorrectOption.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorrectOption.FormattingEnabled = true;
            this.cmbCorrectOption.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D"});
            this.cmbCorrectOption.Location = new System.Drawing.Point(190, 371);
            this.cmbCorrectOption.Name = "cmbCorrectOption";
            this.cmbCorrectOption.Size = new System.Drawing.Size(579, 31);
            this.cmbCorrectOption.TabIndex = 12;
            this.cmbCorrectOption.SelectedIndexChanged += new System.EventHandler(this.cmbCorrectOption_SelectedIndexChanged);
            // 
            // btnAddQues
            // 
            this.btnAddQues.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(163)))), ((int)(((byte)(177)))));
            this.btnAddQues.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddQues.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddQues.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.btnAddQues.Location = new System.Drawing.Point(60, 440);
            this.btnAddQues.Name = "btnAddQues";
            this.btnAddQues.Size = new System.Drawing.Size(182, 45);
            this.btnAddQues.TabIndex = 13;
            this.btnAddQues.Text = "Add Question";
            this.btnAddQues.UseVisualStyleBackColor = false;
            this.btnAddQues.Click += new System.EventHandler(this.btnAddQues_Click);
            // 
            // btnClearQues
            // 
            this.btnClearQues.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(215)))), ((int)(((byte)(233)))));
            this.btnClearQues.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearQues.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.btnClearQues.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.btnClearQues.Location = new System.Drawing.Point(261, 440);
            this.btnClearQues.Name = "btnClearQues";
            this.btnClearQues.Size = new System.Drawing.Size(182, 45);
            this.btnClearQues.TabIndex = 14;
            this.btnClearQues.Text = "Clear";
            this.btnClearQues.UseVisualStyleBackColor = false;
            this.btnClearQues.Click += new System.EventHandler(this.btnClearQues_Click);
            // 
            // lblQuesList
            // 
            this.lblQuesList.AutoSize = true;
            this.lblQuesList.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold);
            this.lblQuesList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            this.lblQuesList.Location = new System.Drawing.Point(54, 544);
            this.lblQuesList.Name = "lblQuesList";
            this.lblQuesList.Size = new System.Drawing.Size(157, 32);
            this.lblQuesList.TabIndex = 2;
            this.lblQuesList.Text = "Question List";
            // 
            // dgvQuestions
            // 
            this.dgvQuestions.AllowUserToAddRows = false;
            this.dgvQuestions.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.dgvQuestions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvQuestions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuestions.BackgroundColor = System.Drawing.Color.White;
            this.dgvQuestions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvQuestions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(72)))), ((int)(((byte)(103)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(215)))), ((int)(((byte)(233)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvQuestions.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvQuestions.Location = new System.Drawing.Point(43, 592);
            this.dgvQuestions.MultiSelect = false;
            this.dgvQuestions.Name = "dgvQuestions";
            this.dgvQuestions.ReadOnly = true;
            this.dgvQuestions.RowHeadersVisible = false;
            this.dgvQuestions.RowTemplate.Height = 24;
            this.dgvQuestions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuestions.Size = new System.Drawing.Size(779, 265);
            this.dgvQuestions.TabIndex = 2;
            this.dgvQuestions.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvQuestions_CellClick);
            this.dgvQuestions.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvQuestions_CellContentClick);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(103)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.btnUpdate.Location = new System.Drawing.Point(468, 440);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(182, 45);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Update Question";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(69)))), ((int)(((byte)(95)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.btnDelete.Location = new System.Drawing.Point(674, 440);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(182, 45);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Delete Question";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(982, 1055);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminDashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.TextBox txtOptionB;
        private System.Windows.Forms.TextBox txtOptionC;
        private System.Windows.Forms.TextBox txtOptionD;
        private System.Windows.Forms.TextBox txtOptionA;
        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.Label lblCorrectAns;
        private System.Windows.Forms.Label lblOptionD;
        private System.Windows.Forms.Label lblOptiomC;
        private System.Windows.Forms.Label lblOptionB;
        private System.Windows.Forms.Label lblOptionA;
        private System.Windows.Forms.Label lblQues;
        private System.Windows.Forms.Label lblAddQues;
        private System.Windows.Forms.ComboBox cmbCorrectOption;
        private System.Windows.Forms.Button btnClearQues;
        private System.Windows.Forms.Button btnAddQues;
        private System.Windows.Forms.DataGridView dgvQuestions;
        private System.Windows.Forms.Label lblQuesList;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
    }
}