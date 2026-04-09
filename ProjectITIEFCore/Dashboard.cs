#nullable disable
using System;
using System.Windows.Forms;

namespace ProjectITIEFCore
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnStudents = new System.Windows.Forms.Button();
            this.btnCourses = new System.Windows.Forms.Button();
            this.btnInstructors = new System.Windows.Forms.Button();
            this.btnDepartments = new System.Windows.Forms.Button();
            this.btnCourseSessions = new System.Windows.Forms.Button();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.btnCourseStudents = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnStudents
            // 
            this.btnStudents.Location = new System.Drawing.Point(50, 50);
            this.btnStudents.Name = "btnStudents";
            this.btnStudents.Size = new System.Drawing.Size(100, 30);
            this.btnStudents.TabIndex = 0;
            this.btnStudents.Text = "Students";
            this.btnStudents.UseVisualStyleBackColor = true;
            this.btnStudents.Click += new System.EventHandler(this.btnStudents_Click);
            // 
            // btnCourses
            // 
            this.btnCourses.Location = new System.Drawing.Point(200, 50);
            this.btnCourses.Name = "btnCourses";
            this.btnCourses.Size = new System.Drawing.Size(100, 30);
            this.btnCourses.TabIndex = 1;
            this.btnCourses.Text = "Courses";
            this.btnCourses.UseVisualStyleBackColor = true;
            this.btnCourses.Click += new System.EventHandler(this.btnCourses_Click);
            // 
            // btnInstructors
            // 
            this.btnInstructors.Location = new System.Drawing.Point(50, 100);
            this.btnInstructors.Name = "btnInstructors";
            this.btnInstructors.Size = new System.Drawing.Size(100, 30);
            this.btnInstructors.TabIndex = 2;
            this.btnInstructors.Text = "Instructors";
            this.btnInstructors.UseVisualStyleBackColor = true;
            this.btnInstructors.Click += new System.EventHandler(this.btnInstructors_Click);
            // 
            // btnDepartments
            // 
            this.btnDepartments.Location = new System.Drawing.Point(200, 100);
            this.btnDepartments.Name = "btnDepartments";
            this.btnDepartments.Size = new System.Drawing.Size(100, 30);
            this.btnDepartments.TabIndex = 3;
            this.btnDepartments.Text = "Departments";
            this.btnDepartments.UseVisualStyleBackColor = true;
            this.btnDepartments.Click += new System.EventHandler(this.btnDepartments_Click);
            // 
            // btnCourseSessions
            // 
            this.btnCourseSessions.Location = new System.Drawing.Point(50, 150);
            this.btnCourseSessions.Name = "btnCourseSessions";
            this.btnCourseSessions.Size = new System.Drawing.Size(120, 30);
            this.btnCourseSessions.TabIndex = 4;
            this.btnCourseSessions.Text = "Course Sessions";
            this.btnCourseSessions.UseVisualStyleBackColor = true;
            this.btnCourseSessions.Click += new System.EventHandler(this.btnCourseSessions_Click);
            // 
            // btnAttendance
            // 
            this.btnAttendance.Location = new System.Drawing.Point(200, 150);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(100, 30);
            this.btnAttendance.TabIndex = 5;
            this.btnAttendance.Text = "Attendance";
            this.btnAttendance.UseVisualStyleBackColor = true;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            // 
            // btnCourseStudents
            // 
            this.btnCourseStudents.Location = new System.Drawing.Point(50, 200);
            this.btnCourseStudents.Name = "btnCourseStudents";
            this.btnCourseStudents.Size = new System.Drawing.Size(120, 30);
            this.btnCourseStudents.TabIndex = 6;
            this.btnCourseStudents.Text = "Course Students";
            this.btnCourseStudents.UseVisualStyleBackColor = true;
            this.btnCourseStudents.Click += new System.EventHandler(this.btnCourseStudents_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(100, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 26);
            this.label1.TabIndex = 6;
            this.label1.Text = "Dashboard";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 250);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCourseStudents);
            this.Controls.Add(this.btnAttendance);
            this.Controls.Add(this.btnCourseSessions);
            this.Controls.Add(this.btnDepartments);
            this.Controls.Add(this.btnInstructors);
            this.Controls.Add(this.btnCourses);
            this.Controls.Add(this.btnStudents);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Dashboard_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Button btnCourses;
        private System.Windows.Forms.Button btnInstructors;
        private System.Windows.Forms.Button btnDepartments;
        private System.Windows.Forms.Button btnCourseSessions;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Button btnCourseStudents;
        private System.Windows.Forms.Label label1;

        private void btnStudents_Click(object sender, EventArgs e)
        {
            StudentsForm studentsForm = new StudentsForm();
            studentsForm.Show();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            CoursesForm coursesForm = new CoursesForm();
            coursesForm.Show();
        }

        private void btnInstructors_Click(object sender, EventArgs e)
        {
            InstructorsForm instructorsForm = new InstructorsForm();
            instructorsForm.Show();
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            DepartmentsForm departmentsForm = new DepartmentsForm();
            departmentsForm.Show();
        }

        private void btnCourseSessions_Click(object sender, EventArgs e)
        {
            CourseSessionsForm courseSessionsForm = new CourseSessionsForm();
            courseSessionsForm.Show();
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            AttendanceForm attendanceForm = new AttendanceForm();
            attendanceForm.Show();
        }

        private void btnCourseStudents_Click(object sender, EventArgs e)
        {
            CourseStudentsForm courseStudentsForm = new CourseStudentsForm();
            courseStudentsForm.Show();
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}