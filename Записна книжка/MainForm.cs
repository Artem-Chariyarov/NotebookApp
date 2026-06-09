using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Записна_книжка
{
    public partial class MainForm : Form
    {
       
        private List<Contact> contacts = new List<Contact>();

        public MainForm()
        {
            InitializeComponent();
            SetupDefaultData();
            CheckTodayBirthdays();
        }

      
        private void SetupDefaultData()
        {
            if (dgvContacts.ColumnCount == 0)
            {
                dgvContacts.Columns.Add("FullName", "ПІБ");
                dgvContacts.Columns.Add("Phone", "Телефон");
                dgvContacts.Columns.Add("Address", "Адреса");
                dgvContacts.Columns.Add("Relationship", "Тип знайомства");
            }

            
            if (comboBox1.Items.Count <= 3)
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Без сортування");
                comboBox1.Items.Add("За алфавітом (А-Я)");
            }
        }


        private void ApplyFilterAndSort()
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            List<Contact> filtered = contacts;

            
            if (!string.IsNullOrEmpty(keyword))
            {
                filtered = contacts.Where(c => c.FullName.ToLower().Contains(keyword) ||
                                               c.Phone.Contains(keyword) ||
                                               c.Address.ToLower().Contains(keyword)).ToList();
            }

            
            if (comboBox1.SelectedItem != null)
            {
                string selectedSort = comboBox1.SelectedItem.ToString().Trim();

                if (selectedSort.Contains("За алфавітом"))
                {
                    filtered = filtered.OrderBy(c => c.FullName).ToList();
                }
                
                else if (selectedSort.Contains("За датою") || selectedSort.Contains("редагування"))
                {
                    filtered = filtered.OrderByDescending(c => c.DateModified).ToList();
                }
            }

            
            dgvContacts.Rows.Clear();
            foreach (var c in filtered)
            {
                dgvContacts.Rows.Add(c.FullName, c.Phone, c.Address, c.Relationship);
            }
        }


        private void CheckTodayBirthdays()
        {
            var today = DateTime.Today;
            var birthdayBoys = contacts.Where(c => c.Birthday.Day == today.Day && c.Birthday.Month == today.Month).ToList();

            if (birthdayBoys.Any())
            {
                string names = string.Join(", ", birthdayBoys.Select(b => b.FullName));
                lblGreetings.Text = $"🎉 Сьогодні день народження: {names}!";
                lblGreetings.ForeColor = Color.Red; // Чтобы бросалось в глаза
            }
            else
            {
                lblGreetings.Text = "🎉 Днів народження сьогодні немає";
                lblGreetings.ForeColor = Color.ForestGreen;
            }
        }

        private void ClearAnketaFields()
        {
            txtFullName.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtWorkplace.Text = string.Empty;
            txtPosition.Text = string.Empty;
            txtQualities.Text = string.Empty;
            if (cmbRelationship.Items.Count > 0) cmbRelationship.SelectedIndex = 0;
            dtpBirthday.Value = DateTime.Now;
        }

        
        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            
        }

        
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            ApplyFilterAndSort();
        }

        
        private void btnClearSearch_Click_1(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ApplyFilterAndSort();
        }

        
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSort();
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Будь ласка, заповніть ПІБ та Телефон!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Contact newContact = new Contact
            {
                FullName = txtFullName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Workplace = txtWorkplace.Text.Trim(),
                Position = txtPosition.Text.Trim(),
                Relationship = cmbRelationship.SelectedItem?.ToString() ?? "Друг",
                Qualities = txtQualities.Text.Trim(),
                Birthday = dtpBirthday.Value
            };

            contacts.Add(newContact);
            ApplyFilterAndSort();
            CheckTodayBirthdays();
            ClearAnketaFields();
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null || dgvContacts.CurrentRow.Index < 0) return;

            int selectedIndex = dgvContacts.CurrentRow.Index;
            if (selectedIndex >= 0 && selectedIndex < contacts.Count)
            {
                contacts[selectedIndex].FullName = txtFullName.Text.Trim();
                contacts[selectedIndex].Phone = txtPhone.Text.Trim();
                contacts[selectedIndex].Address = txtAddress.Text.Trim();
                contacts[selectedIndex].Workplace = txtWorkplace.Text.Trim();
                contacts[selectedIndex].Position = txtPosition.Text.Trim();
                contacts[selectedIndex].Relationship = cmbRelationship.SelectedItem?.ToString() ?? "Друг";
                contacts[selectedIndex].Qualities = txtQualities.Text.Trim();
                contacts[selectedIndex].Birthday = dtpBirthday.Value;

                ApplyFilterAndSort();
                CheckTodayBirthdays();
                MessageBox.Show("Контакт успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

       
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null || dgvContacts.CurrentRow.Index < 0) return;

            int selectedIndex = dgvContacts.CurrentRow.Index;
            if (selectedIndex >= 0 && selectedIndex < contacts.Count)
            {
                contacts.RemoveAt(selectedIndex);
                ApplyFilterAndSort();
                CheckTodayBirthdays();
                ClearAnketaFields();
            }
        }

        
        private void dgvContacts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < contacts.Count)
            {
                var contact = contacts[e.RowIndex];
                txtFullName.Text = contact.FullName;
                txtPhone.Text = contact.Phone;
                txtAddress.Text = contact.Address;
                txtWorkplace.Text = contact.Workplace;
                txtPosition.Text = contact.Position;
                txtQualities.Text = contact.Qualities;
                dtpBirthday.Value = contact.Birthday;
                cmbRelationship.SelectedItem = contact.Relationship;
            }
        }

        
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void label2_Click_1(object sender, EventArgs e) { }
        private void lblGreetings_Click(object sender, EventArgs e) { }
        private void cmbRelationship_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dtpBirthday_ValueChanged(object sender, EventArgs e) { }
        private void txtFullName_TextChanged(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }
        private void txtAddress_TextChanged(object sender, EventArgs e) { }
        private void txtWorkplace_TextChanged(object sender, EventArgs e) { }
        private void txtPosition_TextChanged(object sender, EventArgs e) { }
        private void txtQualities_TextChanged(object sender, EventArgs e) { }
    }

    
    public class Contact
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Workplace { get; set; }
        public string Position { get; set; }
        public string Relationship { get; set; }
        public string Qualities { get; set; }
        public DateTime Birthday { get; set; }

        public DateTime DateModified { get; set; } = DateTime.Now;
    }
}