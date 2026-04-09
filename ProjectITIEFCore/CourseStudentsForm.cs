#nullable disable
using Microsoft.EntityFrameworkCore;
using ProjectITIEFCore.Context;
using ProjectITIEFCore.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectITIEFCore
{
    public partial class CourseStudentsForm : Form
    {
        private AppContect dbContext;

        public CourseStudentsForm()
        {
            InitializeComponent();
            dbContext = new AppContect();
        }

        private void InitializeComponent()
        {
            this.dataGridViewCourseStudents = new System.Windows.Forms.DataGridView();
            this.cmbCourse = new System.Windows.Forms.ComboBox();
            this.cmbStudent = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCourseStudents)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewCourseStudents
            // 
            this.dataGridViewCourseStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCourseStudents.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewCourseStudents.Name = "dataGridViewCourseStudents";
            this.dataGridViewCourseStudents.Size = new System.Drawing.Size(600, 200);
            this.dataGridViewCourseStudents.TabIndex = 0;
            this.dataGridViewCourseStudents.SelectionChanged += new System.EventHandler(this.dataGridViewCourseStudents_SelectionChanged);
            // 
            // cmbCourse
            // 
            this.cmbCourse.DisplayMember = "Name";
            this.cmbCourse.ValueMember = "Id";
            this.cmbCourse.Location = new System.Drawing.Point(100, 250);
            this.cmbCourse.Name = "cmbCourse";
            this.cmbCourse.Size = new System.Drawing.Size(150, 23);
            this.cmbCourse.TabIndex = 1;
            // 
            // cmbStudent
            // 
            this.cmbStudent.DisplayMember = "FirstName";
            this.cmbStudent.ValueMember = "Id";
            this.cmbStudent.Location = new System.Drawing.Point(100, 290);
            this.cmbStudent.Name = "cmbStudent";
            this.cmbStudent.Size = new System.Drawing.Size(150, 23);
            this.cmbStudent.TabIndex = 2;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(300, 250);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(300, 290);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(400, 250);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 253);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "Course:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 293);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "Student:";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(20, 330);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 15);
            this.lblMessage.TabIndex = 8;
            // 
            // CourseStudentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 370);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbStudent);
            this.Controls.Add(this.cmbCourse);
            this.Controls.Add(this.dataGridViewCourseStudents);
            this.Name = "CourseStudentsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Course Students Management";
            this.Load += new System.EventHandler(this.CourseStudentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCourseStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridViewCourseStudents;
        private System.Windows.Forms.ComboBox cmbCourse;
        private System.Windows.Forms.ComboBox cmbStudent;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblMessage;

        private void CourseStudentsForm_Load(object sender, EventArgs e)
        {
            LoadCourses();
            LoadStudents();
            LoadCourseStudents();
        }

        private void LoadCourses()
        {
            var courses = dbContext.Courses.ToList();
            cmbCourse.DataSource = courses;
        }

        private void LoadStudents()
        {
            var students = dbContext.Students.ToList();
            cmbStudent.DataSource = students;
            cmbStudent.DisplayMember = "FirstName";
        }

        private void LoadCourseStudents()
        {
            var courseStudents = dbContext.CourseStudents
                .Include(cs => cs.Course)
                .Include(cs => cs.Student)
                .ToList();
            dataGridViewCourseStudents.DataSource = courseStudents.Select(cs => new
            {
                cs.CourseID,
                cs.StudentID,
                CourseName = cs.Course?.Name,
                StudentName = cs.Student?.FirstName + " " + cs.Student?.LastName
            }).ToList();
        }

        private void dataGridViewCourseStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewCourseStudents.SelectedRows.Count > 0)
            {
                var row = dataGridViewCourseStudents.SelectedRows[0];
                cmbCourse.SelectedValue = (int)row.Cells["CourseID"].Value;
                cmbStudent.SelectedValue = (int)row.Cells["StudentID"].Value;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbCourse.SelectedValue == null || cmbStudent.SelectedValue == null)
            {
                lblMessage.Text = "Please select Course and Student.";
                return;
            }
            var existing = dbContext.CourseStudents.Find((int)cmbCourse.SelectedValue, (int)cmbStudent.SelectedValue);
            if (existing != null)
            {
                lblMessage.Text = "This enrollment already exists.";
                return;
            }
            var courseStudent = new CourseStudent
            {
                CourseID = (int)cmbCourse.SelectedValue,
                StudentID = (int)cmbStudent.SelectedValue
            };
            dbContext.CourseStudents.Add(courseStudent);
            dbContext.SaveChanges();
            LoadCourseStudents();
            ClearFields();
            lblMessage.Text = "Enrollment added.";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewCourseStudents.SelectedRows.Count == 0) return;
            var row = dataGridViewCourseStudents.SelectedRows[0];
            var courseId = (int)row.Cells["CourseID"].Value;
            var studentId = (int)row.Cells["StudentID"].Value;
            var courseStudent = dbContext.CourseStudents.Find(courseId, studentId);
            if (courseStudent != null)
            {
                dbContext.CourseStudents.Remove(courseStudent);
                dbContext.SaveChanges();
                LoadCourseStudents();
                ClearFields();
                lblMessage.Text = "Enrollment deleted.";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCourseStudents();
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            cmbCourse.SelectedIndex = -1;
            cmbStudent.SelectedIndex = -1;
        }
    }
}