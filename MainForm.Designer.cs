namespace Coursework
{
    partial class MainForm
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
            gridRecords = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            cmbFilterRole = new ComboBox();
            lblFilterRole = new Label();
            btnViewDetails = new Button();
            cmbRole = new ComboBox();
            txtName = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtSubjects = new TextBox();
            lblName = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblSubjects = new Label();
            lblRole = new Label();
            numSalary = new NumericUpDown();
            numWorkingHours = new NumericUpDown();
            lblSalary = new Label();
            lblWorkingHours = new Label();
            chkIsFullTime = new CheckBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            recordsToolStripMenuItem = new ToolStripMenuItem();
            addRecordsToolStripMenuItem = new ToolStripMenuItem();
            viewRecordsToolStripMenuItem = new ToolStripMenuItem();
            allToolStripMenuItem = new ToolStripMenuItem();
            detailToolStripMenuItem = new ToolStripMenuItem();
            teacherToolStripMenuItem = new ToolStripMenuItem();
            administrationToolStripMenuItem = new ToolStripMenuItem();
            studentToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            editRecordToolStripMenuItem = new ToolStripMenuItem();
            deToolStripMenuItem = new ToolStripMenuItem();
            searchRecordToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)gridRecords).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWorkingHours).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // gridRecords
            // 
            gridRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridRecords.Location = new Point(2, 106);
            gridRecords.Name = "gridRecords";
            gridRecords.ReadOnly = true;
            gridRecords.RowHeadersWidth = 70;
            gridRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRecords.Size = new Size(800, 446);
            gridRecords.TabIndex = 0;
            gridRecords.CellContentClick += gridRecords_CellContentClick;
            gridRecords.CellDoubleClick += gridRecords_CellDoubleClick;
            gridRecords.DataBindingComplete += gridRecords_DataBindingComplete;
            gridRecords.SelectionChanged += gridRecords_SelectionChanged;
            gridRecords.MouseDown += gridRecords_MouseDown;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(2, 74);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(282, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(290, 74);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbFilterRole
            // 
            cmbFilterRole.FormattingEnabled = true;
            cmbFilterRole.Items.AddRange(new object[] { "All", "Teacher", "Administration", "Student" });
            cmbFilterRole.Location = new Point(503, 75);
            cmbFilterRole.Name = "cmbFilterRole";
            cmbFilterRole.Size = new Size(121, 23);
            cmbFilterRole.TabIndex = 3;
            cmbFilterRole.DrawItem += cmbFilterRole_DrawItem;
            cmbFilterRole.SelectedIndexChanged += cmbFilterRole_SelectedIndexChanged;
            cmbFilterRole.Click += cmbFilterRole_SelectedIndexChanged;
            // 
            // lblFilterRole
            // 
            lblFilterRole.AutoSize = true;
            lblFilterRole.Location = new Point(432, 78);
            lblFilterRole.Name = "lblFilterRole";
            lblFilterRole.Size = new Size(65, 15);
            lblFilterRole.TabIndex = 4;
            lblFilterRole.Text = "Filtered by:";
            // 
            // btnViewDetails
            // 
            btnViewDetails.Location = new Point(710, 75);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(92, 23);
            btnViewDetails.TabIndex = 5;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Teacher", "Administration", "Student" });
            cmbRole.Location = new Point(931, 103);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(156, 23);
            cmbRole.TabIndex = 6;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(931, 143);
            txtName.Name = "txtName";
            txtName.Size = new Size(156, 23);
            txtName.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(931, 181);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(156, 23);
            txtPhone.TabIndex = 8;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(931, 219);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(156, 23);
            txtEmail.TabIndex = 9;
            // 
            // txtSubjects
            // 
            txtSubjects.Location = new Point(931, 259);
            txtSubjects.Name = "txtSubjects";
            txtSubjects.Size = new Size(156, 23);
            txtSubjects.TabIndex = 10;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(836, 146);
            lblName.Name = "lblName";
            lblName.Size = new Size(39, 15);
            lblName.TabIndex = 11;
            lblName.Text = "Name";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(836, 184);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(41, 15);
            lblPhone.TabIndex = 12;
            lblPhone.Text = "Phone";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(836, 222);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 13;
            lblEmail.Text = "Email";
            // 
            // lblSubjects
            // 
            lblSubjects.AutoSize = true;
            lblSubjects.Location = new Point(836, 262);
            lblSubjects.Name = "lblSubjects";
            lblSubjects.Size = new Size(51, 15);
            lblSubjects.TabIndex = 14;
            lblSubjects.Text = "Subjects";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(836, 106);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(30, 15);
            lblRole.TabIndex = 15;
            lblRole.Text = "Role";
            lblRole.Click += label2_Click;
            // 
            // numSalary
            // 
            numSalary.Location = new Point(931, 327);
            numSalary.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numSalary.Name = "numSalary";
            numSalary.Size = new Size(156, 23);
            numSalary.TabIndex = 16;
            // 
            // numWorkingHours
            // 
            numWorkingHours.Location = new Point(931, 371);
            numWorkingHours.Maximum = new decimal(new int[] { 168, 0, 0, 0 });
            numWorkingHours.Name = "numWorkingHours";
            numWorkingHours.Size = new Size(156, 23);
            numWorkingHours.TabIndex = 17;
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Location = new Point(836, 329);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(38, 15);
            lblSalary.TabIndex = 18;
            lblSalary.Text = "Salary";
            // 
            // lblWorkingHours
            // 
            lblWorkingHours.AutoSize = true;
            lblWorkingHours.Location = new Point(836, 373);
            lblWorkingHours.Name = "lblWorkingHours";
            lblWorkingHours.Size = new Size(87, 15);
            lblWorkingHours.TabIndex = 19;
            lblWorkingHours.Text = "Working Hours";
            // 
            // chkIsFullTime
            // 
            chkIsFullTime.AutoSize = true;
            chkIsFullTime.Location = new Point(931, 414);
            chkIsFullTime.Name = "chkIsFullTime";
            chkIsFullTime.Size = new Size(92, 19);
            chkIsFullTime.TabIndex = 20;
            chkIsFullTime.Text = "Is Full-Time?";
            chkIsFullTime.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(836, 487);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(92, 23);
            btnAdd.TabIndex = 21;
            btnAdd.Text = "Add Record";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(836, 529);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(92, 23);
            btnEdit.TabIndex = 22;
            btnEdit.Text = "Edit Record";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(952, 529);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(92, 23);
            btnDelete.TabIndex = 23;
            btnDelete.Text = "Delete Record";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(836, 443);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(92, 23);
            btnClear.TabIndex = 24;
            btnClear.Text = "Clear Fields";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(2, 30);
            label1.Name = "label1";
            label1.Size = new Size(351, 37);
            label1.TabIndex = 25;
            label1.Text = "Desktop Information System";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { recordsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1114, 24);
            menuStrip1.TabIndex = 26;
            menuStrip1.Text = "menuStrip1";
            // 
            // recordsToolStripMenuItem
            // 
            recordsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addRecordsToolStripMenuItem, viewRecordsToolStripMenuItem, editRecordToolStripMenuItem, deToolStripMenuItem, searchRecordToolStripMenuItem });
            recordsToolStripMenuItem.Name = "recordsToolStripMenuItem";
            recordsToolStripMenuItem.Size = new Size(61, 20);
            recordsToolStripMenuItem.Text = "Records";
            // 
            // addRecordsToolStripMenuItem
            // 
            addRecordsToolStripMenuItem.Name = "addRecordsToolStripMenuItem";
            addRecordsToolStripMenuItem.Size = new Size(109, 22);
            addRecordsToolStripMenuItem.Text = "Add";
            addRecordsToolStripMenuItem.Click += addRecordsToolStripMenuItem_Click;
            // 
            // viewRecordsToolStripMenuItem
            // 
            viewRecordsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { allToolStripMenuItem, detailToolStripMenuItem, detailsToolStripMenuItem });
            viewRecordsToolStripMenuItem.Name = "viewRecordsToolStripMenuItem";
            viewRecordsToolStripMenuItem.Size = new Size(109, 22);
            viewRecordsToolStripMenuItem.Text = "View";
            viewRecordsToolStripMenuItem.Click += viewRecordsToolStripMenuItem_Click;
            // 
            // allToolStripMenuItem
            // 
            allToolStripMenuItem.Name = "allToolStripMenuItem";
            allToolStripMenuItem.Size = new Size(113, 22);
            allToolStripMenuItem.Text = "All";
            allToolStripMenuItem.Click += allToolStripMenuItem_Click;
            // 
            // detailToolStripMenuItem
            // 
            detailToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { teacherToolStripMenuItem, administrationToolStripMenuItem, studentToolStripMenuItem });
            detailToolStripMenuItem.Name = "detailToolStripMenuItem";
            detailToolStripMenuItem.Size = new Size(113, 22);
            detailToolStripMenuItem.Text = "By Role";
            detailToolStripMenuItem.Click += detailToolStripMenuItem_Click;
            // 
            // teacherToolStripMenuItem
            // 
            teacherToolStripMenuItem.Name = "teacherToolStripMenuItem";
            teacherToolStripMenuItem.Size = new Size(153, 22);
            teacherToolStripMenuItem.Text = "Teacher";
            teacherToolStripMenuItem.Click += teacherToolStripMenuItem_Click;
            // 
            // administrationToolStripMenuItem
            // 
            administrationToolStripMenuItem.Name = "administrationToolStripMenuItem";
            administrationToolStripMenuItem.Size = new Size(153, 22);
            administrationToolStripMenuItem.Text = "Administration";
            administrationToolStripMenuItem.Click += administrationToolStripMenuItem_Click;
            // 
            // studentToolStripMenuItem
            // 
            studentToolStripMenuItem.Name = "studentToolStripMenuItem";
            studentToolStripMenuItem.Size = new Size(153, 22);
            studentToolStripMenuItem.Text = "Student";
            studentToolStripMenuItem.Click += studentToolStripMenuItem_Click;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(113, 22);
            detailsToolStripMenuItem.Text = "Details";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // editRecordToolStripMenuItem
            // 
            editRecordToolStripMenuItem.Name = "editRecordToolStripMenuItem";
            editRecordToolStripMenuItem.Size = new Size(109, 22);
            editRecordToolStripMenuItem.Text = "Edit";
            editRecordToolStripMenuItem.Click += editRecordToolStripMenuItem_Click;
            // 
            // deToolStripMenuItem
            // 
            deToolStripMenuItem.Name = "deToolStripMenuItem";
            deToolStripMenuItem.Size = new Size(109, 22);
            deToolStripMenuItem.Text = "Delete";
            deToolStripMenuItem.Click += deToolStripMenuItem_Click;
            // 
            // searchRecordToolStripMenuItem
            // 
            searchRecordToolStripMenuItem.Name = "searchRecordToolStripMenuItem";
            searchRecordToolStripMenuItem.Size = new Size(109, 22);
            searchRecordToolStripMenuItem.Text = "Search";
            searchRecordToolStripMenuItem.Click += searchRecordToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1114, 571);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(chkIsFullTime);
            Controls.Add(lblWorkingHours);
            Controls.Add(lblSalary);
            Controls.Add(numWorkingHours);
            Controls.Add(numSalary);
            Controls.Add(lblRole);
            Controls.Add(lblSubjects);
            Controls.Add(lblEmail);
            Controls.Add(lblPhone);
            Controls.Add(lblName);
            Controls.Add(txtSubjects);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtName);
            Controls.Add(cmbRole);
            Controls.Add(btnViewDetails);
            Controls.Add(lblFilterRole);
            Controls.Add(cmbFilterRole);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(gridRecords);
            Controls.Add(menuStrip1);
            Name = "MainForm";
            Text = "Form";
            Load += MainForm_Load;
            MouseDown += MainForm_MouseDown;
            ((System.ComponentModel.ISupportInitialize)gridRecords).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWorkingHours).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView gridRecords;
        private TextBox txtSearch;
        private Button btnSearch;
        private ComboBox cmbFilterRole;
        private Label lblFilterRole;
        private Button btnViewDetails;
        private ComboBox cmbRole;
        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtSubjects;
        private Label lblName;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblSubjects;
        private Label lblRole;
        private NumericUpDown numSalary;
        private NumericUpDown numWorkingHours;
        private Label lblSalary;
        private Label lblWorkingHours;
        private CheckBox chkIsFullTime;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem recordsToolStripMenuItem;
        private ToolStripMenuItem addRecordsToolStripMenuItem;
        private ToolStripMenuItem viewRecordsToolStripMenuItem;
        private ToolStripMenuItem allToolStripMenuItem;
        private ToolStripMenuItem detailToolStripMenuItem;
        private ToolStripMenuItem editRecordToolStripMenuItem;
        private ToolStripMenuItem deToolStripMenuItem;
        private ToolStripMenuItem teacherToolStripMenuItem;
        private ToolStripMenuItem administrationToolStripMenuItem;
        private ToolStripMenuItem studentToolStripMenuItem;
        private ToolStripMenuItem searchRecordToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
    }
}
