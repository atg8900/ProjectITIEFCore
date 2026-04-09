#nullable disable
using Microsoft.EntityFrameworkCore;
using ProjectITIEFCore.Context;
using ProjectITIEFCore.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectITIEFCore
{
    public partial class CoursesForm : Form
    {
        private AppContect dbContext;

        public CoursesForm()
        {
            InitializeComponent();
            dbContext = new AppContect();
        }

        private void InitializeComponent()
        {
            this.dataGridViewCourses = new System.Windows.Forms.DataGridView();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.cmbInstructor = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCourses)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewCourses
            // 
            this.dataGridViewCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCourses.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewCourses.Name = "dataGridViewCourses";
            this.dataGridViewCourses.Size = new System.Drawing.Size(700, 200);
            this.dataGridViewCourses.TabIndex = 0;
            this.dataGridViewCourses.SelectionChanged += new System.EventHandler(this.dataGridViewCourses_SelectionChanged);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(100, 250);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(150, 23);
            this.txtName.TabIndex = 1;
            // 
            // txtDuration
            // 
            this.txtDuration.Location = new System.Drawing.Point(100, 290);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(150, 23);
            this.txtDuration.TabIndex = 2;
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.DisplayMember = "Name";
            this.cmbDepartment.ValueMember = "DepartmentId";
            this.cmbDepartment.Location = new System.Drawing.Point(100, 330);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(150, 23);
            this.cmbDepartment.TabIndex = 3;
            // 
            // cmbInstructor
            // 
            this.cmbInstructor.DisplayMember = "FirstName"; // Or full name
            this.cmbInstructor.ValueMember = "Id";
            this.cmbInstructor.Location = new System.Drawing.Point(100, 370);
            this.cmbInstructor.Name = "cmbInstructor";
            this.cmbInstructor.Size = new System.Drawing.Size(150, 23);
            this.cmbInstructor.TabIndex = 4;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(300, 250);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(300, 290);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(300, 330);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(300, 370);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 8;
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
            this.label1.TabIndex = 9;
            this.label1.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 293);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 10;
            this.label2.Text = "Duration:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 333);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 15);
            this.label3.TabIndex = 11;
            this.label3.Text = "Department:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 373);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 15);
            this.label4.TabIndex = 12;
            this.label4.Text = "Instructor:";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(20, 410);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 15);
            this.lblMessage.TabIndex = 13;
            // 
            // CoursesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 450);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbInstructor);
            this.Controls.Add(this.cmbDepartment);
            this.Controls.Add(this.txtDuration);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.dataGridViewCourses);
            this.Name = "CoursesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Courses Management";
            this.Load += new System.EventHandler(this.CoursesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCourses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridViewCourses;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.ComboBox cmbInstructor;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblMessage;

        private void CoursesForm_Load(object sender, EventArgs e)
        {
            LoadDepartments();
            LoadInstructors();
            LoadCourses();
        }

        private void LoadDepartments()
        {
            try
            {
                var departments = dbContext.Departments.ToList();
                cmbDepartment.DataSource = departments;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading departments: " + ex.Message;
            }
        }

        private void LoadInstructors()
        {
            try
            {
                var instructors = dbContext.Instructors.ToList();
                cmbInstructor.DataSource = instructors;
                cmbInstructor.DisplayMember = "FirstName"; // Adjust to show full name if needed
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading instructors: " + ex.Message;
            }
        }

        private void LoadCourses()
        {
            try
            {
                var courses = dbContext.Courses
                    .Include(c => c.Department)
                    .Include(c => c.Instructor)
                    .ToList();
                dataGridViewCourses.DataSource = courses.Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Duration,
                    DepartmentName = c.Department?.Name,
                    InstructorName = c.Instructor?.FirstName + " " + c.Instructor?.LastName
                }).ToList();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading courses: " + ex.Message;
            }
        }

        private void dataGridViewCourses_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewCourses.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewCourses.SelectedRows[0];
                txtName.Text = selectedRow.Cells["Name"].Value?.ToString();
                txtDuration.Text = selectedRow.Cells["Duration"].Value?.ToString();
                // For combos, need to set selected value
                var courseId = (int)selectedRow.Cells["Id"].Value;
                var course = dbContext.Courses.Find(courseId);
                if (course != null)
                {
                    cmbDepartment.SelectedValue = course.DepartmentId;
                    cmbInstructor.SelectedValue = course.InstructorId;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbDepartment.SelectedValue == null || cmbInstructor.SelectedValue == null)
            {
                lblMessage.Text = "Please fill all fields.";
                return;
            }

            try
            {
                int duration = 0;
                if (!string.IsNullOrWhiteSpace(txtDuration.Text) && !int.TryParse(txtDuration.Text, out duration))
                {
                    lblMessage.Text = "Duration must be a number.";
                    return;
                }

                var course = new Course
                {
                    Name = txtName.Text.Trim(),
                    Duration = duration,
                    DepartmentId = (int)cmbDepartment.SelectedValue,
                    InstructorId = (int)cmbInstructor.SelectedValue
                };

                dbContext.Courses.Add(course);
                dbContext.SaveChanges();
                LoadCourses();
                ClearFields();
                lblMessage.Text = "Course added successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error adding course: " + ex.Message;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewCourses.SelectedRows.Count == 0)
            {
                lblMessage.Text = "Please select a course to update.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbDepartment.SelectedValue == null || cmbInstructor.SelectedValue == null)
            {
                lblMessage.Text = "Please fill all fields.";
                return;
            }

            try
            {
                var selectedRow = dataGridViewCourses.SelectedRows[0];
                var courseId = (int)selectedRow.Cells["Id"].Value;
                var course = dbContext.Courses.Find(courseId);
                if (course != null)
                {
                    course.Name = txtName.Text.Trim();
                    int duration = 0;
                    if (!string.IsNullOrWhiteSpace(txtDuration.Text) && int.TryParse(txtDuration.Text, out duration))
                    {
                        course.Duration = duration;
                    }
                    course.DepartmentId = (int)cmbDepartment.SelectedValue;
                    course.InstructorId = (int)cmbInstructor.SelectedValue;

                    dbContext.SaveChanges();
                    LoadCourses();
                    ClearFields();
                    lblMessage.Text = "Course updated successfully.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error updating course: " + ex.Message;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewCourses.SelectedRows.Count == 0)
            {
                lblMessage.Text = "Please select a course to delete.";
                return;
            }

            try
            {
                var selectedRow = dataGridViewCourses.SelectedRows[0];
                var courseId = (int)selectedRow.Cells["Id"].Value;
                var course = dbContext.Courses.Find(courseId);
                if (course != null)
                {
                    dbContext.Courses.Remove(course);
                    dbContext.SaveChanges();
                    LoadCourses();
                    ClearFields();
                    lblMessage.Text = "Course deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error deleting course: " + ex.Message;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCourses();
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtDuration.Text = "";
            cmbDepartment.SelectedIndex = -1;
            cmbInstructor.SelectedIndex = -1;
        }
    }
}