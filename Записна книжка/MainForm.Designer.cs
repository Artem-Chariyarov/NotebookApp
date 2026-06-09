namespace Записна_книжка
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
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            label1 = new Label();
            dgvContacts = new DataGridView();
            label3 = new Label();
            txtFullName = new TextBox();
            label4 = new Label();
            txtPhone = new TextBox();
            label5 = new Label();
            txtAddress = new TextBox();
            label6 = new Label();
            txtWorkplace = new TextBox();
            label7 = new Label();
            txtPosition = new TextBox();
            label8 = new Label();
            cmbRelationship = new ComboBox();
            label9 = new Label();
            txtQualities = new TextBox();
            label10 = new Label();
            dtpBirthday = new DateTimePicker();
            label11 = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblGreetings = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClearSearch = new Button();
            label2 = new Label();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvContacts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 40);
            label1.Name = "label1";
            label1.Size = new Size(156, 20);
            label1.TabIndex = 0;
            label1.Text = "Пошук за шаблоном:";
            label1.Click += label1_Click;
            // 
            // dgvContacts
            // 
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = SystemColors.Control;
            dataGridViewCellStyle13.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle13.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
            dgvContacts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            dgvContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = SystemColors.Window;
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle14.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.False;
            dgvContacts.DefaultCellStyle = dataGridViewCellStyle14;
            dgvContacts.Location = new Point(33, 135);
            dgvContacts.Name = "dgvContacts";
            dgvContacts.ReadOnly = true;
            dgvContacts.RowHeadersWidth = 51;
            dgvContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContacts.Size = new Size(741, 751);
            dgvContacts.TabIndex = 6;
            dgvContacts.CellContentClick += dgvContacts_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(816, 135);
            label3.Name = "label3";
            label3.Size = new Size(36, 20);
            label3.TabIndex = 7;
            label3.Text = "ПІБ:";
            label3.Click += label3_Click;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(816, 158);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(450, 27);
            txtFullName.TabIndex = 8;
            txtFullName.TextChanged += txtFullName_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(816, 205);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 9;
            label4.Text = "Телефон:";
            label4.Click += label4_Click;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(816, 228);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(450, 27);
            txtPhone.TabIndex = 10;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(816, 277);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 11;
            label5.Text = "Адреса:";
            label5.Click += label5_Click;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(816, 300);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(450, 27);
            txtAddress.TabIndex = 12;
            txtAddress.TextChanged += txtAddress_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(816, 354);
            label6.Name = "label6";
            label6.Size = new Size(169, 20);
            label6.TabIndex = 13;
            label6.Text = "Місце праці/навчання:";
            label6.Click += label6_Click;
            // 
            // txtWorkplace
            // 
            txtWorkplace.Location = new Point(816, 377);
            txtWorkplace.Name = "txtWorkplace";
            txtWorkplace.Size = new Size(450, 27);
            txtWorkplace.TabIndex = 14;
            txtWorkplace.TextChanged += txtWorkplace_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(816, 436);
            label7.Name = "label7";
            label7.Size = new Size(63, 20);
            label7.TabIndex = 15;
            label7.Text = "Посада:";
            label7.Click += label7_Click;
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(816, 459);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(450, 27);
            txtPosition.TabIndex = 16;
            txtPosition.TextChanged += txtPosition_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(816, 513);
            label8.Name = "label8";
            label8.Size = new Size(162, 20);
            label8.TabIndex = 17;
            label8.Text = "Характер знайомства:";
            label8.Click += label8_Click;
            // 
            // cmbRelationship
            // 
            cmbRelationship.FormattingEnabled = true;
            cmbRelationship.Items.AddRange(new object[] { "Друг", "Знайомий", "Родич", "Колега" });
            cmbRelationship.Location = new Point(816, 536);
            cmbRelationship.Name = "cmbRelationship";
            cmbRelationship.Size = new Size(215, 28);
            cmbRelationship.TabIndex = 18;
            cmbRelationship.Text = "Друг";
            cmbRelationship.SelectedIndexChanged += cmbRelationship_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(816, 595);
            label9.Name = "label9";
            label9.Size = new Size(100, 20);
            label9.TabIndex = 19;
            label9.Text = "Ділові якості:";
            label9.Click += label9_Click;
            // 
            // txtQualities
            // 
            txtQualities.Location = new Point(816, 618);
            txtQualities.Multiline = true;
            txtQualities.Name = "txtQualities";
            txtQualities.Size = new Size(450, 92);
            txtQualities.TabIndex = 20;
            txtQualities.TextChanged += txtQualities_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(816, 740);
            label10.Name = "label10";
            label10.Size = new Size(139, 20);
            label10.TabIndex = 21;
            label10.Text = "День народження:";
            label10.Click += label10_Click;
            // 
            // dtpBirthday
            // 
            dtpBirthday.Format = DateTimePickerFormat.Short;
            dtpBirthday.Location = new Point(816, 763);
            dtpBirthday.Name = "dtpBirthday";
            dtpBirthday.Size = new Size(139, 27);
            dtpBirthday.TabIndex = 22;
            dtpBirthday.ValueChanged += dtpBirthday_ValueChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(816, 822);
            label11.Name = "label11";
            label11.Size = new Size(90, 20);
            label11.TabIndex = 23;
            label11.Text = "Управління";
            label11.Click += label11_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(816, 857);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(134, 29);
            btnAdd.TabIndex = 24;
            btnAdd.Text = "Додати контакт";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(969, 857);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(137, 29);
            btnUpdate.TabIndex = 25;
            btnUpdate.Text = "Зберегти зміни";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1129, 857);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(137, 29);
            btnDelete.TabIndex = 26;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblGreetings
            // 
            lblGreetings.AutoSize = true;
            lblGreetings.Font = new Font("Segoe UI", 15F);
            lblGreetings.ForeColor = Color.ForestGreen;
            lblGreetings.Location = new Point(142, 912);
            lblGreetings.Name = "lblGreetings";
            lblGreetings.Size = new Size(440, 35);
            lblGreetings.TabIndex = 27;
            lblGreetings.Text = "🎉 Днів народження сьогодні немає";
            lblGreetings.Click += lblGreetings_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(195, 37);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(795, 27);
            txtSearch.TabIndex = 28;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(996, 35);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(113, 29);
            btnSearch.TabIndex = 29;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(1115, 36);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(108, 29);
            btnClearSearch.TabIndex = 30;
            btnClearSearch.Text = "Очистити";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(95, 85);
            label2.Name = "label2";
            label2.Size = new Size(94, 20);
            label2.TabIndex = 31;
            label2.Text = "Сортування:";
            label2.Click += label2_Click_1;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Без сортування", "", "", "За алфавітом (А-Я)", "", "", "За датою редагування" });
            comboBox1.Location = new Point(195, 82);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(298, 28);
            comboBox1.TabIndex = 32;
            comboBox1.Text = "Без сортування\n\n";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1304, 980);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(btnClearSearch);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblGreetings);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(label11);
            Controls.Add(dtpBirthday);
            Controls.Add(label10);
            Controls.Add(txtQualities);
            Controls.Add(label9);
            Controls.Add(cmbRelationship);
            Controls.Add(label8);
            Controls.Add(txtPosition);
            Controls.Add(label7);
            Controls.Add(txtWorkplace);
            Controls.Add(label6);
            Controls.Add(txtAddress);
            Controls.Add(label5);
            Controls.Add(txtPhone);
            Controls.Add(label4);
            Controls.Add(txtFullName);
            Controls.Add(label3);
            Controls.Add(dgvContacts);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvContacts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cmbSort;
        private DataGridView dgvContacts;
        private Label label3;
        private TextBox txtFullName;
        private Label label4;
        private TextBox txtPhone;
        private Label label5;
        private TextBox txtAddress;
        private Label label6;
        private TextBox txtWorkplace;
        private Label label7;
        private TextBox txtPosition;
        private Label label8;
        private ComboBox cmbRelationship;
        private Label label9;
        private TextBox txtQualities;
        private Label label10;
        private DateTimePicker dtpBirthday;
        private Label label11;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label lblGreetings;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClearSearch;
        private ComboBox comboBox1;
    }
}
