#nullable disable
using Microsoft.EntityFrameworkCore;
using ProjectITIEFCore.Context;
using ProjectITIEFCore.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectITIEFCore
{
    public partial class CourseSessionsForm : Form
    {
        private AppContect dbContext;

        public CourseSessionsForm()
        {
            InitializeComponent();
            dbContext = new AppContect();
        }

        private void InitializeComponent()
        {
            this.dataGridViewSessions = new System.Windows.Forms.DataGridView();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cmbCourse = new System.Windows.Forms.ComboBox();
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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSessions)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewSessions
            // 
            this.dataGridViewSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSessions.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewSessions.Name = "dataGridViewSessions";
            this.dataGridViewSessions.Size = new System.Drawing.Size(700, 200);
            this.dataGridViewSessions.TabIndex = 0;
            this.dataGridViewSessions.SelectionChanged += new System.EventHandler(this.dataGridViewSessions_SelectionChanged);
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(100, 250);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(150, 23);
            this.txtTitle.TabIndex = 1;
            // 
            // dtpDate
            // 
            this.dtpDate.Location = new System.Drawing.Point(100, 290);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(150, 23);
            this.dtpDate.TabIndex = 2;
            // 
            // cmbCourse
            // 
            this.cmbCourse.DisplayMember = "Name";
            this.cmbCourse.ValueMember = "Id";
            this.cmbCourse.Location = new System.Drawing.Point(100, 330);
            this.cmbCourse.Name = "cmbCourse";
            this.cmbCourse.Size = new System.Drawing.Size(150, 23);
            this.cmbCourse.TabIndex = 3;
            // 
            // cmbInstructor
            // 
            this.cmbInstructor.DisplayMember = "FirstName";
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
            this.label1.Size = new System.Drawing.Size(27, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "Title:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 293);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 15);
            this.label2.TabIndex = 10;
            this.label2.Text = "Date:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 333);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 15);
            this.label3.TabIndex = 11;
            this.label3.Text = "Course:";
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
            // CourseSessionsForm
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
            this.Controls.Add(this.cmbCourse);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.dataGridViewSessions);
            this.Name = "CourseSessionsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Course Sessions Management";
            this.Load += new System.EventHandler(this.CourseSessionsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSessions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridViewSessions;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbCourse;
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

        private void CourseSessionsForm_Load(object sender, EventArgs e)
        {
            LoadCourses();
            LoadInstructors();
            LoadSessions();
        }

        private void LoadCourses()
        {
            var courses = dbContext.Courses.ToList();
            cmbCourse.DataSource = courses;
        }

        private void LoadInstructors()
        {
            var instructors = dbContext.Instructors.ToList();
            cmbInstructor.DataSource = instructors;
            cmbInstructor.DisplayMember = "FirstName";
        }

        private void LoadSessions()
        {
            var sessions = dbContext.CourseSessions
                .Include(cs => cs.Course)
                .Include(cs => cs.Instructor)
                .ToList();
            dataGridViewSessions.DataSource = sessions.Select(s => new
            {
                s.Id,
                s.Title,
                s.Date,
                CourseName = s.Course?.Name,
                InstructorName = s.Instructor?.FirstName + " " + s.Instructor?.LastName
            }).ToList();
        }

        private void dataGridViewSessions_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewSessions.SelectedRows.Count > 0)
            {
                var row = dataGridViewSessions.SelectedRows[0];
                txtTitle.Text = row.Cells["Title"].Value?.ToString();
                dtpDate.Value = (DateTime)row.Cells["Date"].Value;
                var id = (int)row.Cells["Id"].Value;
                var session = dbContext.CourseSessions.Find(id);
                cmbCourse.SelectedValue = session?.CourseID;
                cmbInstructor.SelectedValue = session?.InstructorID;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || cmbCourse.SelectedValue == null || cmbInstructor.SelectedValue == null)
            {
                lblMessage.Text = "Please fill all fields.";
                return;
            }
            var session = new CourseSession
            {
                Title = txtTitle.Text.Trim(),
                Date = dtpDate.Value,
                CourseID = (int)cmbCourse.SelectedValue,
                InstructorID = (int)cmbInstructor.SelectedValue
            };
            dbContext.CourseSessions.Add(session);
            dbContext.SaveChanges();
            LoadSessions();
            ClearFields();
            lblMessage.Text = "Session added.";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewSessions.SelectedRows.Count == 0) return;
            var id = (int)dataGridViewSessions.SelectedRows[0].Cells["Id"].Value;
            var session = dbContext.CourseSessions.Find(id);
            if (session != null)
            {
                session.Title = txtTitle.Text.Trim();
                session.Date = dtpDate.Value;
                session.CourseID = (int)cmbCourse.SelectedValue;
                session.InstructorID = (int)cmbInstructor.SelectedValue;
                dbContext.SaveChanges();
                LoadSessions();
                ClearFields();
                lblMessage.Text = "Session updated.";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSessions.SelectedRows.Count == 0) return;
            var id = (int)dataGridViewSessions.SelectedRows[0].Cells["Id"].Value;
            var session = dbContext.CourseSessions.Find(id);
            if (session != null)
            {
                dbContext.CourseSessions.Remove(session);
                dbContext.SaveChanges();
                LoadSessions();
                ClearFields();
                lblMessage.Text = "Session deleted.";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSessions();
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtTitle.Text = "";
            dtpDate.Value = DateTime.Now;
            cmbCourse.SelectedIndex = -1;
            cmbInstructor.SelectedIndex = -1;
        }
    }
}