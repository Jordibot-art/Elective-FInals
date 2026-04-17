namespace Student_Grade_Manager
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
            components = new System.ComponentModel.Container();
            students = new ListBox();
            label1 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            Firstname = new TextBox();
            contextMenuStrip2 = new ContextMenuStrip(components);
            Lastname = new TextBox();
            StudentID = new TextBox();
            Addstudent = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            Addgrade = new Button();
            label2 = new Label();
            ScoreInput = new TextBox();
            Subjectname = new TextBox();
            panel3 = new Panel();
            needwork = new Label();
            bestsub = new Label();
            standing = new Label();
            average = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            Summary = new Label();
            Studentname = new Label();
            id = new Label();
            panel4 = new Panel();
            label10 = new Label();
            Avgscore = new Label();
            labl = new Label();
            panel5 = new Panel();
            Highestscore = new Label();
            label3 = new Label();
            panel6 = new Panel();
            Lowestscore = new Label();
            label4 = new Label();
            Graderecords = new ListBox();
            label5 = new Label();
            SavetoDB = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // students
            // 
            students.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            students.FormattingEnabled = true;
            students.Location = new Point(-1, -1);
            students.Name = "students";
            students.Size = new Size(242, 292);
            students.TabIndex = 0;
            students.SelectedIndexChanged += students_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(45, 13);
            label1.Name = "label1";
            label1.Size = new Size(154, 18);
            label1.TabIndex = 1;
            label1.Text = "ADD NEW STUDENT";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Firstname
            // 
            Firstname.Location = new Point(13, 40);
            Firstname.Multiline = true;
            Firstname.Name = "Firstname";
            Firstname.PlaceholderText = "First name";
            Firstname.Size = new Size(113, 29);
            Firstname.TabIndex = 3;
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(61, 4);
            // 
            // Lastname
            // 
            Lastname.Location = new Point(132, 40);
            Lastname.Multiline = true;
            Lastname.Name = "Lastname";
            Lastname.PlaceholderText = "Last name";
            Lastname.Size = new Size(100, 29);
            Lastname.TabIndex = 5;
            // 
            // StudentID
            // 
            StudentID.Location = new Point(13, 75);
            StudentID.Multiline = true;
            StudentID.Name = "StudentID";
            StudentID.PlaceholderText = "Student ID";
            StudentID.Size = new Size(219, 29);
            StudentID.TabIndex = 6;
            // 
            // Addstudent
            // 
            Addstudent.BackColor = Color.CornflowerBlue;
            Addstudent.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Addstudent.Location = new Point(13, 110);
            Addstudent.Name = "Addstudent";
            Addstudent.Size = new Size(113, 42);
            Addstudent.TabIndex = 7;
            Addstudent.Text = "+Add Student";
            Addstudent.UseVisualStyleBackColor = false;
            Addstudent.Click += Addstudent_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(SavetoDB);
            panel1.Controls.Add(Firstname);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(Lastname);
            panel1.Controls.Add(Addstudent);
            panel1.Controls.Add(StudentID);
            panel1.Location = new Point(-1, 281);
            panel1.Name = "panel1";
            panel1.Size = new Size(242, 166);
            panel1.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(Addgrade);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(ScoreInput);
            panel2.Controls.Add(Subjectname);
            panel2.Location = new Point(240, 321);
            panel2.Name = "panel2";
            panel2.Size = new Size(324, 126);
            panel2.TabIndex = 9;
            // 
            // Addgrade
            // 
            Addgrade.BackColor = Color.CornflowerBlue;
            Addgrade.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold);
            Addgrade.Location = new Point(7, 70);
            Addgrade.Name = "Addgrade";
            Addgrade.Size = new Size(314, 42);
            Addgrade.TabIndex = 9;
            Addgrade.Text = "+Add Grade";
            Addgrade.UseVisualStyleBackColor = false;
            Addgrade.Click += Addgrade_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(7, 8);
            label2.Name = "label2";
            label2.Size = new Size(134, 18);
            label2.TabIndex = 8;
            label2.Text = "ADD NEW GRADE";
            // 
            // ScoreInput
            // 
            ScoreInput.Location = new Point(217, 35);
            ScoreInput.Multiline = true;
            ScoreInput.Name = "ScoreInput";
            ScoreInput.PlaceholderText = "Score";
            ScoreInput.Size = new Size(104, 29);
            ScoreInput.TabIndex = 1;
            // 
            // Subjectname
            // 
            Subjectname.Location = new Point(7, 35);
            Subjectname.Multiline = true;
            Subjectname.Name = "Subjectname";
            Subjectname.PlaceholderText = "Subject name";
            Subjectname.Size = new Size(204, 29);
            Subjectname.TabIndex = 0;
            Subjectname.TextChanged += Subjectname_TextChanged;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(needwork);
            panel3.Controls.Add(bestsub);
            panel3.Controls.Add(standing);
            panel3.Controls.Add(average);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(Summary);
            panel3.Location = new Point(564, 321);
            panel3.Name = "panel3";
            panel3.Size = new Size(245, 126);
            panel3.TabIndex = 10;
            // 
            // needwork
            // 
            needwork.AutoSize = true;
            needwork.Font = new Font("Arial", 9F);
            needwork.Location = new Point(149, 97);
            needwork.Name = "needwork";
            needwork.Size = new Size(47, 15);
            needwork.TabIndex = 8;
            needwork.Text = "label11";
            needwork.Click += needwork_Click;
            // 
            // bestsub
            // 
            bestsub.AutoSize = true;
            bestsub.Font = new Font("Arial", 9F);
            bestsub.Location = new Point(149, 70);
            bestsub.Name = "bestsub";
            bestsub.Size = new Size(47, 15);
            bestsub.TabIndex = 7;
            bestsub.Text = "label11";
            bestsub.Click += bestsub_Click;
            // 
            // standing
            // 
            standing.AutoSize = true;
            standing.Font = new Font("Arial", 9F);
            standing.Location = new Point(149, 49);
            standing.Name = "standing";
            standing.Size = new Size(47, 15);
            standing.TabIndex = 6;
            standing.Text = "label11";
            standing.Click += standing_Click;
            // 
            // average
            // 
            average.AutoSize = true;
            average.Font = new Font("Arial", 9F);
            average.Location = new Point(149, 24);
            average.Name = "average";
            average.Size = new Size(47, 15);
            average.TabIndex = 5;
            average.Text = "label11";
            average.Click += average_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial", 9F);
            label9.Location = new Point(6, 97);
            label9.Name = "label9";
            label9.Size = new Size(73, 15);
            label9.TabIndex = 4;
            label9.Text = "Needs work";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial", 9F);
            label8.Location = new Point(6, 70);
            label8.Name = "label8";
            label8.Size = new Size(75, 15);
            label8.TabIndex = 3;
            label8.Text = "Best subject";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 9F);
            label7.Location = new Point(6, 49);
            label7.Name = "label7";
            label7.Size = new Size(56, 15);
            label7.TabIndex = 2;
            label7.Text = "Standing";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 24);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 1;
            label6.Text = "Overall average";
            // 
            // Summary
            // 
            Summary.AutoSize = true;
            Summary.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Summary.Location = new Point(6, 2);
            Summary.Name = "Summary";
            Summary.Size = new Size(122, 15);
            Summary.TabIndex = 0;
            Summary.Text = "Academic Summary";
            // 
            // Studentname
            // 
            Studentname.AutoSize = true;
            Studentname.Font = new Font("Arial", 11.25F, FontStyle.Bold);
            Studentname.Location = new Point(250, 5);
            Studentname.Name = "Studentname";
            Studentname.Size = new Size(108, 18);
            Studentname.TabIndex = 11;
            Studentname.Text = "Student Name";
            Studentname.Click += Studentname_Click;
            // 
            // id
            // 
            id.AutoSize = true;
            id.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            id.Location = new Point(546, 7);
            id.Name = "id";
            id.Size = new Size(65, 15);
            id.TabIndex = 12;
            id.Text = "Student ID";
            id.Click += id_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(label10);
            panel4.Controls.Add(Avgscore);
            panel4.Controls.Add(labl);
            panel4.Location = new Point(242, 26);
            panel4.Name = "panel4";
            panel4.Size = new Size(189, 46);
            panel4.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial", 9F, FontStyle.Bold);
            label10.Location = new Point(20, 27);
            label10.Name = "label10";
            label10.Size = new Size(63, 15);
            label10.TabIndex = 2;
            label10.Text = "out of 100";
            // 
            // Avgscore
            // 
            Avgscore.AutoSize = true;
            Avgscore.Font = new Font("Arial", 11.25F, FontStyle.Bold);
            Avgscore.Location = new Point(114, 15);
            Avgscore.Name = "Avgscore";
            Avgscore.Size = new Size(0, 18);
            Avgscore.TabIndex = 1;
            Avgscore.Click += Avgscore_Click;
            // 
            // labl
            // 
            labl.AutoSize = true;
            labl.Font = new Font("Arial", 9F, FontStyle.Bold);
            labl.Location = new Point(7, 1);
            labl.Name = "labl";
            labl.Size = new Size(91, 15);
            labl.TabIndex = 0;
            labl.Text = "Average Score";
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(Highestscore);
            panel5.Controls.Add(label3);
            panel5.Location = new Point(435, 26);
            panel5.Name = "panel5";
            panel5.Size = new Size(183, 46);
            panel5.TabIndex = 14;
            // 
            // Highestscore
            // 
            Highestscore.AutoSize = true;
            Highestscore.Font = new Font("Arial", 9F, FontStyle.Bold);
            Highestscore.Location = new Point(118, 17);
            Highestscore.Name = "Highestscore";
            Highestscore.Size = new Size(0, 15);
            Highestscore.TabIndex = 3;
            Highestscore.Click += Highestscore_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 9F, FontStyle.Bold);
            label3.Location = new Point(7, 1);
            label3.Name = "label3";
            label3.Size = new Size(87, 15);
            label3.TabIndex = 2;
            label3.Text = "Highest Score";
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(Lowestscore);
            panel6.Controls.Add(label4);
            panel6.Location = new Point(624, 27);
            panel6.Name = "panel6";
            panel6.Size = new Size(173, 45);
            panel6.TabIndex = 15;
            // 
            // Lowestscore
            // 
            Lowestscore.AutoSize = true;
            Lowestscore.Font = new Font("Arial", 9F, FontStyle.Bold);
            Lowestscore.Location = new Point(118, 17);
            Lowestscore.Name = "Lowestscore";
            Lowestscore.Size = new Size(0, 15);
            Lowestscore.TabIndex = 17;
            Lowestscore.Click += Lowestscore_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 9F, FontStyle.Bold);
            label4.Location = new Point(7, 1);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 16;
            label4.Text = "Lowest Score";
            // 
            // Graderecords
            // 
            Graderecords.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold);
            Graderecords.FormattingEnabled = true;
            Graderecords.Location = new Point(249, 95);
            Graderecords.Name = "Graderecords";
            Graderecords.Size = new Size(521, 212);
            Graderecords.TabIndex = 19;
            Graderecords.SelectedIndexChanged += Graderecords_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 11.25F, FontStyle.Bold);
            label5.Location = new Point(250, 75);
            label5.Name = "label5";
            label5.Size = new Size(116, 18);
            label5.TabIndex = 20;
            label5.Text = "Grade Records";
            // 
            // SavetoDB
            // 
            SavetoDB.BackColor = Color.CornflowerBlue;
            SavetoDB.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold);
            SavetoDB.Location = new Point(132, 110);
            SavetoDB.Name = "SavetoDB";
            SavetoDB.Size = new Size(100, 42);
            SavetoDB.TabIndex = 8;
            SavetoDB.Text = "Save to DB";
            SavetoDB.UseVisualStyleBackColor = false;
            SavetoDB.Click += SavetoDB_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(Graderecords);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(id);
            Controls.Add(Studentname);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(students);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox students;
        private Label label1;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox Firstname;
        private ContextMenuStrip contextMenuStrip2;
        private TextBox Lastname;
        private TextBox StudentID;
        private Button Addstudent;
        private Panel panel1;
        private Panel panel2;
        private TextBox Subjectname;
        private Label label2;
        private TextBox ScoreInput;
        private Button Addgrade;
        private Panel panel3;
        private Label Studentname;
        private Label id;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Label Avgscore;
        private Label labl;
        private Label Highestscore;
        private Label label3;
        private Label Lowestscore;
        private Label label4;
        private ListBox Graderecords;
        private Label label5;
        private Label Summary;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label10;
        private Label needwork;
        private Label bestsub;
        private Label standing;
        private Label average;
        private Button SavetoDB;
    }
}
