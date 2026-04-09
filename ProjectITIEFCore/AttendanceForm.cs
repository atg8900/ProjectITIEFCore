#nullable disable
using Microsoft.EntityFrameworkCore;
using ProjectITIEFCore.Context;
using ProjectITIEFCore.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectITIEFCore
{
    public partial class AttendanceForm : Form
    {
        private AppContect dbContext;

        public AttendanceForm()
        {
            InitializeComponent();
            dbContext = new AppContect();
        }

        private void InitializeComponent()
        {
            this.dataGridViewAttendance = new System.Windows.Forms.DataGridView();
            this.cmbCourseSession = new System.Windows.Forms.ComboBox();
            this.cmbStudent = new System.Windows.Forms.ComboBox();
            this.txtGrade = new System.Windows.Forms.TextBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAttendance)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewAttendance
            // 
            this.dataGridViewAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAttendance.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewAttendance.Name = "dataGridViewAttendance";
            this.dataGridViewAttendance.Size = new System.Drawing.Size(700, 200);
            this.dataGridViewAttendance.TabIndex = 0;
            this.dataGridViewAttendance.SelectionChanged += new System.EventHandler(this.dataGridViewAttendance_SelectionChanged);
            // 
            // cmbCourseSession
            // 
            this.cmbCourseSession.DisplayMember = "Title";
            this.cmbCourseSession.ValueMember = "Id";
            this.cmbCourseSession.Location = new System.Drawing.Point(100, 250);
            this.cmbCourseSession.Name = "cmbCourseSession";
            this.cmbCourseSession.Size = new System.Drawing.Size(150, 23);
            this.cmbCourseSession.TabIndex = 1;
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
            // txtGrade
            // 
            this.txtGrade.Location = new System.Drawing.Point(100, 330);
            this.txtGrade.Name = "txtGrade";
            this.txtGrade.Size = new System.Drawing.Size(150, 23);
            this.txtGrade.TabIndex = 3;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(100, 370);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(150, 23);
            this.txtNotes.TabIndex = 4;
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
            this.label1.Size = new System.Drawing.Size(85, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "Course Session:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 293);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 15);
            this.label2.TabIndex = 10;
            this.label2.Text = "Student:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 333);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 15);
            this.label3.TabIndex = 11;
            this.label3.Text = "Grade:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 373);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 15);
            this.label4.TabIndex = 12;
            this.label4.Text = "Notes:";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(20, 410);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 15);
            this.lblMessage.TabIndex = 13;
            // 
            // AttendanceForm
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
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.txtGrade);
            this.Controls.Add(this.cmbStudent);
            this.Controls.Add(this.cmbCourseSession);
            this.Controls.Add(this.dataGridViewAttendance);
            this.Name = "AttendanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Attendance Management";
            this.Load += new System.EventHandler(this.AttendanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAttendance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridViewAttendance;
        private System.Windows.Forms.ComboBox cmbCourseSession;
        private System.Windows.Forms.ComboBox cmbStudent;
        private System.Windows.Forms.TextBox txtGrade;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblMessage;

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            LoadCourseSessions();
            LoadStudents();
            LoadAttendance();
        }

        private void LoadCourseSessions()
        {
            var sessions = dbContext.CourseSessions.ToList();
            cmbCourseSession.DataSource = sessions;
        }

        private void LoadStudents()
        {
            var students = dbContext.Students.ToList();
            cmbStudent.DataSource = students;
            cmbStudent.DisplayMember = "FirstName";
        }

        private void LoadAttendance()
        {
            var attendance = dbContext.CourseSessionAttendances
                .Include(a => a.CourseSession)
                .Include(a => a.Student)
                .ToList();
            dataGridViewAttendance.DataSource = attendance.Select(a => new
            {
                a.Id,
                CourseSessionTitle = a.CourseSession?.Title,
                StudentName = a.Student?.FirstName + " " + a.Student?.LastName,
                a.Grade,
                a.Notes
            }).ToList();
        }

        private void dataGridViewAttendance_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewAttendance.SelectedRows.Count > 0)
            {
                var row = dataGridViewAttendance.SelectedRows[0];
                var id = (int)row.Cells["Id"].Value;
                var att = dbContext.CourseSessionAttendances.Find(id);
                cmbCourseSession.SelectedValue = att?.CourseSessionId;
                cmbStudent.SelectedValue = att?.StudentId;
                txtGrade.Text = att?.Grade?.ToString();
                txtNotes.Text = att?.Notes;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbCourseSession.SelectedValue == null || cmbStudent.SelectedValue == null)
            {
                lblMessage.Text = "Please select Course Session and Student.";
                return;
            }
            int? grade = null;
            if (!string.IsNullOrWhiteSpace(txtGrade.Text) && int.TryParse(txtGrade.Text, out int g))
            {
                grade = g;
            }
            var attendance = new CourseSessionAttendance
            {
                CourseSessionId = (int)cmbCourseSession.SelectedValue,
                StudentId = (int)cmbStudent.SelectedValue,
                Grade = grade,
                Notes = txtNotes.Text.Trim()
            };
            dbContext.CourseSessionAttendances.Add(attendance);
            dbContext.SaveChanges();
            LoadAttendance();
            ClearFields();
            lblMessage.Text = "Attendance added.";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewAttendance.SelectedRows.Count == 0) return;
            var id = (int)dataGridViewAttendance.SelectedRows[0].Cells["Id"].Value;
            var attendance = dbContext.CourseSessionAttendances.Find(id);
            if (attendance != null)
            {
                attendance.CourseSessionId = (int)cmbCourseSession.SelectedValue;
                attendance.StudentId = (int)cmbStudent.SelectedValue;
                int? grade = null;
                if (!string.IsNullOrWhiteSpace(txtGrade.Text) && int.TryParse(txtGrade.Text, out int g))
                {
                    grade = g;
                }
                attendance.Grade = grade;
                attendance.Notes = txtNotes.Text.Trim();
                dbContext.SaveChanges();
                LoadAttendance();
                ClearFields();
                lblMessage.Text = "Attendance updated.";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewAttendance.SelectedRows.Count == 0) return;
            var id = (int)dataGridViewAttendance.SelectedRows[0].Cells["Id"].Value;
            var attendance = dbContext.CourseSessionAttendances.Find(id);
            if (attendance != null)
            {
                dbContext.CourseSessionAttendances.Remove(attendance);
                dbContext.SaveChanges();
                LoadAttendance();
                ClearFields();
                lblMessage.Text = "Attendance deleted.";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAttendance();
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            cmbCourseSession.SelectedIndex = -1;
            cmbStudent.SelectedIndex = -1;
            txtGrade.Text = "";
            txtNotes.Text = "";
        }
    }
}