#nullable disable
using Microsoft.EntityFrameworkCore;
using ProjectITIEFCore.Context;
using ProjectITIEFCore.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectITIEFCore
{
    public partial class InstructorsForm : Form
    {
        private AppContect dbContext;

        public InstructorsForm()
        {
            InitializeComponent();
            dbContext = new AppContect();
        }

        private void InitializeComponent()
        {
            dataGridViewInstructors = new DataGridView();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtPhone = new TextBox();
            cmbDepartment = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblMessage = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInstructors).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewInstructors
            // 
            dataGridViewInstructors.ColumnHeadersHeight = 29;
            dataGridViewInstructors.Location = new Point(20, 20);
            dataGridViewInstructors.Name = "dataGridViewInstructors";
            dataGridViewInstructors.RowHeadersWidth = 51;
            dataGridViewInstructors.Size = new Size(700, 200);
            dataGridViewInstructors.TabIndex = 0;
            dataGridViewInstructors.SelectionChanged += dataGridViewInstructors_SelectionChanged;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(100, 250);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(100, 27);
            txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(100, 290);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(100, 27);
            txtLastName.TabIndex = 2;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(100, 330);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(100, 27);
            txtPhone.TabIndex = 3;
            // 
            // cmbDepartment
            // 
            cmbDepartment.DisplayMember = "Name";
            cmbDepartment.Location = new Point(100, 370);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(121, 28);
            cmbDepartment.TabIndex = 4;
            cmbDepartment.ValueMember = "DepartmentId";
            // 
            // label1
            // 
            label1.Location = new Point(20, 250);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 5;
            label1.Text = "First Name:";
            // 
            // label2
            // 
            label2.Location = new Point(20, 290);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 6;
            label2.Text = "Last Name:";
            // 
            // label3
            // 
            label3.Location = new Point(20, 330);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 7;
            label3.Text = "Phone:";
            // 
            // label4
            // 
            label4.Location = new Point(20, 370);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 8;
            label4.Text = "Department:";
            // 
            // lblMessage
            // 
            lblMessage.Location = new Point(20, 410);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(300, 30);
            lblMessage.TabIndex = 13;
            // 
            // button1
            // 
            button1.Location = new Point(450, 250);
            button1.Name = "button1";
            button1.Size = new Size(86, 27);
            button1.TabIndex = 9;
            button1.Text = "Refresh";
            button1.Click += btnRefresh_Click;
            // 
            // button2
            // 
            button2.Location = new Point(340, 350);
            button2.Name = "button2";
            button2.Size = new Size(84, 30);
            button2.TabIndex = 10;
            button2.Text = "Delete";
            button2.Click += btnDelete_Click;
            // 
            // button3
            // 
            button3.Location = new Point(340, 300);
            button3.Name = "button3";
            button3.Size = new Size(84, 25);
            button3.TabIndex = 11;
            button3.Text = "Update";
            button3.Click += btnUpdate_Click;
            // 
            // button4
            // 
            button4.Location = new Point(340, 250);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 12;
            button4.Text = "Add";
            button4.Click += btnAdd_Click;
            // 
            // InstructorsForm
            // 
            ClientSize = new Size(750, 450);
            Controls.Add(dataGridViewInstructors);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(txtPhone);
            Controls.Add(cmbDepartment);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(lblMessage);
            Name = "InstructorsForm";
            Text = "Instructors Management";
            Load += InstructorsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewInstructors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dataGridViewInstructors;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private ComboBox cmbDepartment;
        private Label label1, label2, label3, label4, lblMessage;
        private Button button1, button2, button3, button4;

        private void InstructorsForm_Load(object sender, EventArgs e)
        {
            LoadDepartments();
            LoadInstructors();
        }

        private void LoadDepartments()
        {
            cmbDepartment.DataSource = dbContext.Departments.ToList();
        }

        private void LoadInstructors()
        {
            var instructors = dbContext.Instructors.Include(i => i.Department).ToList();

            dataGridViewInstructors.DataSource = instructors.Select(i => new
            {
                i.Id,
                i.FirstName,
                i.LastName,
                i.Phone,
                DepartmentName = i.Department.Name
            }).ToList();
        }

        private void dataGridViewInstructors_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewInstructors.SelectedRows.Count > 0)
            {
                var row = dataGridViewInstructors.SelectedRows[0];

                txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
                txtLastName.Text = row.Cells["LastName"].Value?.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString();

                int id = (int)row.Cells["Id"].Value;
                var instructor = dbContext.Instructors.Find(id);

                if (instructor != null)
                    cmbDepartment.SelectedValue = instructor.DepartmentId;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var instructor = new Instructor
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Phone = txtPhone.Text,
                DepartmentId = (int)cmbDepartment.SelectedValue
            };

            dbContext.Instructors.Add(instructor);
            dbContext.SaveChanges();

            LoadInstructors();
            ClearFields();
            lblMessage.Text = "Added";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewInstructors.SelectedRows.Count == 0) return;

            int id = (int)dataGridViewInstructors.SelectedRows[0].Cells["Id"].Value;
            var instructor = dbContext.Instructors.Find(id);

            if (instructor != null)
            {
                instructor.FirstName = txtFirstName.Text;
                instructor.LastName = txtLastName.Text;
                instructor.Phone = txtPhone.Text;
                instructor.DepartmentId = (int)cmbDepartment.SelectedValue;

                dbContext.SaveChanges();
                LoadInstructors();
                ClearFields();
                lblMessage.Text = "Updated";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewInstructors.SelectedRows.Count == 0) return;

            int id = (int)dataGridViewInstructors.SelectedRows[0].Cells["Id"].Value;
            var instructor = dbContext.Instructors.Find(id);

            if (instructor != null)
            {
                dbContext.Instructors.Remove(instructor);
                dbContext.SaveChanges();

                LoadInstructors();
                ClearFields();
                lblMessage.Text = "Deleted";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadInstructors();
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPhone.Text = "";
            cmbDepartment.SelectedIndex = -1;
        }
    }
}