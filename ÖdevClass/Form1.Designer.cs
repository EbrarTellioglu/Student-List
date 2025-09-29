namespace ÖdevClass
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
            dgrwStudents = new DataGridView();
            tbxStudentId = new TextBox();
            tbxId = new TextBox();
            tbxFirstName = new TextBox();
            tbxLastName = new TextBox();
            tbxGender = new TextBox();
            tbxClass = new TextBox();
            lblStudentId = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblGender = new Label();
            lblId = new Label();
            lblClass = new Label();
            btnAdd = new Button();
            gbxAdd = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgrwStudents).BeginInit();
            gbxAdd.SuspendLayout();
            SuspendLayout();
            // 
            // dgrwStudents
            // 
            dgrwStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgrwStudents.Dock = DockStyle.Top;
            dgrwStudents.Location = new Point(0, 0);
            dgrwStudents.Name = "dgrwStudents";
            dgrwStudents.Size = new Size(800, 170);
            dgrwStudents.TabIndex = 0;
            // 
            // tbxStudentId
            // 
            tbxStudentId.Location = new Point(127, 22);
            tbxStudentId.Name = "tbxStudentId";
            tbxStudentId.Size = new Size(178, 23);
            tbxStudentId.TabIndex = 1;
            // 
            // tbxId
            // 
            tbxId.Location = new Point(127, 51);
            tbxId.Name = "tbxId";
            tbxId.Size = new Size(178, 23);
            tbxId.TabIndex = 2;
            // 
            // tbxFirstName
            // 
            tbxFirstName.Location = new Point(127, 80);
            tbxFirstName.Name = "tbxFirstName";
            tbxFirstName.Size = new Size(178, 23);
            tbxFirstName.TabIndex = 3;
            // 
            // tbxLastName
            // 
            tbxLastName.Location = new Point(127, 109);
            tbxLastName.Name = "tbxLastName";
            tbxLastName.Size = new Size(178, 23);
            tbxLastName.TabIndex = 4;
            // 
            // tbxGender
            // 
            tbxGender.Location = new Point(127, 138);
            tbxGender.Name = "tbxGender";
            tbxGender.Size = new Size(178, 23);
            tbxGender.TabIndex = 5;
            // 
            // tbxClass
            // 
            tbxClass.Location = new Point(127, 167);
            tbxClass.Name = "tbxClass";
            tbxClass.Size = new Size(178, 23);
            tbxClass.TabIndex = 6;
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Location = new Point(44, 30);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(62, 15);
            lblStudentId.TabIndex = 7;
            lblStudentId.Text = "Student ID";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(45, 88);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(64, 15);
            lblFirstName.TabIndex = 8;
            lblFirstName.Text = "First Name";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(45, 117);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(63, 15);
            lblLastName.TabIndex = 9;
            lblLastName.Text = "Last Name";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(44, 146);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(45, 15);
            lblGender.TabIndex = 10;
            lblGender.Text = "Gender";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(44, 59);
            lblId.Name = "lblId";
            lblId.Size = new Size(18, 15);
            lblId.TabIndex = 11;
            lblId.Text = "ID";
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Location = new Point(44, 175);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(34, 15);
            lblClass.TabIndex = 12;
            lblClass.Text = "Class";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(230, 196);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // gbxAdd
            // 
            gbxAdd.Controls.Add(tbxStudentId);
            gbxAdd.Controls.Add(btnAdd);
            gbxAdd.Controls.Add(lblFirstName);
            gbxAdd.Controls.Add(tbxId);
            gbxAdd.Controls.Add(lblClass);
            gbxAdd.Controls.Add(tbxFirstName);
            gbxAdd.Controls.Add(lblId);
            gbxAdd.Controls.Add(tbxLastName);
            gbxAdd.Controls.Add(lblGender);
            gbxAdd.Controls.Add(tbxGender);
            gbxAdd.Controls.Add(lblLastName);
            gbxAdd.Controls.Add(tbxClass);
            gbxAdd.Controls.Add(lblStudentId);
            gbxAdd.Location = new Point(12, 197);
            gbxAdd.Name = "gbxAdd";
            gbxAdd.Size = new Size(367, 226);
            gbxAdd.TabIndex = 14;
            gbxAdd.TabStop = false;
            gbxAdd.Text = "Add Student";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gbxAdd);
            Controls.Add(dgrwStudents);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgrwStudents).EndInit();
            gbxAdd.ResumeLayout(false);
            gbxAdd.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgrwStudents;
        private TextBox tbxStudentId;
        private TextBox tbxId;
        private TextBox tbxFirstName;
        private TextBox tbxLastName;
        private TextBox tbxGender;
        private TextBox tbxClass;
        private Label lblStudentId;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblGender;
        private Label lblId;
        private Label lblClass;
        private Button btnAdd;
        private GroupBox gbxAdd;
    }
}
