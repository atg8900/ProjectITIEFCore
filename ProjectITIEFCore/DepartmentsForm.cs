#nullable disable
using Microsoft.EntityFrameworkCore;
using ProjectITIEFCore.Context;
using ProjectITIEFCore.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectITIEFCore
{
    public partial class DepartmentsForm : Form
    {
        private AppContect dbContext;

        public DepartmentsForm()
        {
            InitializeComponent();
            dbContext = new AppContect();
        }

        private void InitializeComponent()
        {
            this.dataGridViewDepartments = new System.Windows.Forms.DataGridView();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.cmbManager = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDepartments)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewDepartments
            // 
            this.dataGridViewDepartments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDepartments.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewDepartments.Name = "dataGridViewDepartments";
            this.dataGridViewDepartments.Size = new System.Drawing.Size(700, 200);
            this.dataGridViewDepartments.TabIndex = 0;
            this.dataGridViewDepartments.SelectionChanged += new System.EventHandler(this.dataGridViewDepartments_SelectionChanged);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(100, 250);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(150, 23);
            this.txtName.TabIndex = 1;
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(100, 290);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(150, 23);
            this.txtLocation.TabIndex = 2;
            // 
            // cmbManager
            // 
            this.cmbManager.DisplayMember = "FirstName";
            this.cmbManager.ValueMember = "Id";
            this.cmbManager.Location = new System.Drawing.Point(100, 330);
            this.cmbManager.Name = "cmbManager";
            this.cmbManager.Size = new System.Drawing.Size(150, 23);
            this.cmbManager.TabIndex = 3;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(300, 250);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(300, 290);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(300, 330);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(400, 250);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 253);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 293);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 15);
            this.label2.TabIndex = 9;
            this.label2.Text = "Location:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 333);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 15);
            this.label3.TabIndex = 10;
            this.label3.Text = "Manager:";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(20, 370);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 15);
            this.lblMessage.TabIndex = 11;
            // 
            // DepartmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 400);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbManager);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.dataGridViewDepartments);
            this.Name = "DepartmentsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Departments Management";
            this.Load += new System.EventHandler(this.DepartmentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDepartments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridViewDepartments;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.ComboBox cmbManager;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblMessage;

        private void DepartmentsForm_Load(object sender, EventArgs e)
        {
            LoadManagers();
            LoadDepartments();
        }

        private void LoadManagers()
        {
            try
            {
                var instructors = dbContext.Instructors.ToList();
                cmbManager.DataSource = instructors;
                cmbManager.DisplayMember = "FirstName"; // Adjust
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading managers: " + ex.Message;
            }
        }

        private void LoadDepartments()
        {
            try
            {
                var departments = dbContext.Departments
                    .Include(d => d.Manager)
                    .ToList();
                dataGridViewDepartments.DataSource = departments.Select(d => new
                {
                    d.DepartmentId,
                    d.Name,
                    d.Location,
                    ManagerName = d.Manager?.FirstName + " " + d.Manager?.LastName
                }).ToList();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading departments: " + ex.Message;
            }
        }

        private void dataGridViewDepartments_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewDepartments.SelectedRows[0];
                txtName.Text = selectedRow.Cells["Name"].Value?.ToString();
                txtLocation.Text = selectedRow.Cells["Location"].Value?.ToString();
                var deptId = (int)selectedRow.Cells["DepartmentId"].Value;
                var dept = dbContext.Departments.Find(deptId);
                if (dept != null)
                {
                    cmbManager.SelectedValue = dept.ManagerId;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                lblMessage.Text = "Please fill Name and Location.";
                return;
            }

            try
            {
                var department = new Department
                {
                    Name = txtName.Text.Trim(),
                    Location = txtLocation.Text.Trim(),
                    ManagerId = cmbManager.SelectedValue != null ? (int?)cmbManager.SelectedValue : null
                };

                dbContext.Departments.Add(department);
                dbContext.SaveChanges();
                LoadDepartments();
                ClearFields();
                lblMessage.Text = "Department added successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error adding department: " + ex.Message;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.SelectedRows.Count == 0)
            {
                lblMessage.Text = "Please select a department to update.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                lblMessage.Text = "Please fill Name and Location.";
                return;
            }

            try
            {
                var selectedRow = dataGridViewDepartments.SelectedRows[0];
                var deptId = (int)selectedRow.Cells["DepartmentId"].Value;
                var department = dbContext.Departments.Find(deptId);
                if (department != null)
                {
                    department.Name = txtName.Text.Trim();
                    department.Location = txtLocation.Text.Trim();
                    department.ManagerId = cmbManager.SelectedValue != null ? (int?)cmbManager.SelectedValue : null;

                    dbContext.SaveChanges();
                    LoadDepartments();
                    ClearFields();
                    lblMessage.Text = "Department updated successfully.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error updating department: " + ex.Message;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.SelectedRows.Count == 0)
            {
                lblMessage.Text = "Please select a department to delete.";
                return;
            }

            try
            {
                var selectedRow = dataGridViewDepartments.SelectedRows[0];
                var deptId = (int)selectedRow.Cells["DepartmentId"].Value;
                var department = dbContext.Departments.Find(deptId);
                if (department != null)
                {
                    dbContext.Departments.Remove(department);
                    dbContext.SaveChanges();
                    LoadDepartments();
                    ClearFields();
                    lblMessage.Text = "Department deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error deleting department: " + ex.Message;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDepartments();
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtLocation.Text = "";
            cmbManager.SelectedIndex = -1;
        }
    }
}