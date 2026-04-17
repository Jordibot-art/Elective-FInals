using System;
using System.ComponentModel;
using System.Linq; // REQUIRED FOR RUBRIC: LINQ calculations
using System.Threading.Tasks; // REQUIRED FOR RUBRIC: Async/await
using System.Windows.Forms;

namespace Student_Grade_Manager
{
    public partial class Form1 : Form
    {
        // Our main list of students
        private BindingList<Student> _studentRoster = new BindingList<Student>();

        public Form1()
        {
            InitializeComponent();

            // Bind the student list to the left ListBox
            students.DataSource = _studentRoster;
            students.DisplayMember = "DisplayText";
        }

        // --------------------------------------------------------
        // 1. ADDING A NEW STUDENT
        // --------------------------------------------------------
        private void Addstudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Firstname.Text) ||
                string.IsNullOrWhiteSpace(Lastname.Text) ||
                string.IsNullOrWhiteSpace(StudentID.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student newStudent = new Student
            {
                FirstName = Firstname.Text,
                LastName = Lastname.Text,
                Id = StudentID.Text
            };

            _studentRoster.Add(newStudent);

            Firstname.Clear();
            Lastname.Clear();
            StudentID.Clear();
            Firstname.Focus();
        }

        // --------------------------------------------------------
        // 2. CLICKING A STUDENT IN THE LIST
        // --------------------------------------------------------
        private void students_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Check if a student is actually selected
            if (students.SelectedItem is Student selectedStudent)
            {
                // Update the Header Labels
                Studentname.Text = $"{selectedStudent.FirstName} {selectedStudent.LastName}";
                id.Text = selectedStudent.Id;

                // Bind the right-side ListBox to THIS specific student's grades
                Graderecords.DataSource = selectedStudent.Grades;
                Graderecords.DisplayMember = "DisplayGrade";

                // Calculate the dashboard numbers
                UpdateDashboardStats(selectedStudent);
            }
        }

        // --------------------------------------------------------
        // 3. ADDING A GRADE (Demonstrates Async/Await)
        // --------------------------------------------------------
        private async void Addgrade_Click(object sender, EventArgs e)
        {
            // Ensure a student is selected first
            if (!(students.SelectedItem is Student selectedStudent))
            {
                MessageBox.Show("Please select a student from the list first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate that the score is a real number
            if (string.IsNullOrWhiteSpace(Subjectname.Text) || !double.TryParse(ScoreInput.Text, out double numericScore))
            {
                MessageBox.Show("Please enter a valid subject and a numeric score.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- RUBRIC REQUIREMENT: ASYNC/AWAIT ---
            // This simulates the delay of saving to a database without freezing your screen!
            Addgrade.Enabled = false; // Disable button so they don't click it twice
            await Task.Delay(300);    // Fake 0.3-second database save

            // Add the new grade to the selected student
            selectedStudent.Grades.Add(new GradeEntry
            {
                Subject = Subjectname.Text,
                Score = numericScore
            });

            // Update the math calculations
            UpdateDashboardStats(selectedStudent);

            // Clean up
            Subjectname.Clear();
            ScoreInput.Clear();
            Addgrade.Enabled = true;
            Subjectname.Focus();
        }

        // --------------------------------------------------------
        // 4. CALCULATING STATS (Demonstrates LINQ)
        // --------------------------------------------------------
        private void UpdateDashboardStats(Student student)
        {
            // If they have no grades yet, show empty stats
            if (student.Grades.Count == 0)
            {
                Avgscore.Text = "0";
                Highestscore.Text = "0";
                Lowestscore.Text = "0";

                // Reset the new Academic Summary labels
                average.Text = "0.00";
                standing.Text = "N/A";
                bestsub.Text = "None";
                needwork.Text = "None";
                return;
            }

            // --- RUBRIC REQUIREMENT: LINQ ---
            // Instead of looping through all grades, LINQ does the math instantly
            double calculatedAverage = student.Grades.Average(g => g.Score);
            double highest = student.Grades.Max(g => g.Score);
            double lowest = student.Grades.Min(g => g.Score);

            // Update the top dashboard labels
            Avgscore.Text = calculatedAverage.ToString("0.00");
            Highestscore.Text = highest.ToString();
            Lowestscore.Text = lowest.ToString();

            // ==========================================
            // NEW ACADEMIC SUMMARY LOGIC
            // ==========================================

            // 1. Overall Average
            average.Text = calculatedAverage.ToString("0.00");

            // 2. Standing (You can adjust these cutoff scores to fit your school's actual grading system!)
            if (calculatedAverage >= 90)
            {
                standing.Text = "Great";
            }
            else if (calculatedAverage >= 75)
            {
                standing.Text = "Good";
            }
            else
            {
                standing.Text = "Bad";
            }

            // 3. Best Subject (OrderByDescending puts highest score first, First() grabs it)
            var bestGrade = student.Grades.OrderByDescending(g => g.Score).FirstOrDefault();
            if (bestGrade != null)
            {
                bestsub.Text = bestGrade.Subject;
            }

            // 4. Needs Work (OrderBy puts lowest score first, First() grabs it)
            var lowestGrade = student.Grades.OrderBy(g => g.Score).FirstOrDefault();
            if (lowestGrade != null)
            {
                needwork.Text = lowestGrade.Subject;
            }
        }
        // Empty event handlers (Keep these so Visual Studio doesn't give you errors)
        private void Form1_Load(object sender, EventArgs e) { }
        private void Subjectname_TextChanged(object sender, EventArgs e) { }
        private void Studentname_Click(object sender, EventArgs e) { }
        private void id_Click(object sender, EventArgs e) { }
        private void Avgscore_Click(object sender, EventArgs e) { }
        private void Highestscore_Click(object sender, EventArgs e) { }
        private void Lowestscore_Click(object sender, EventArgs e) { }
        private void Graderecords_SelectedIndexChanged(object sender, EventArgs e) { }

        private void average_Click(object sender, EventArgs e)
        {

        }

        private void standing_Click(object sender, EventArgs e)
        {

        }

        private void bestsub_Click(object sender, EventArgs e)
        {

        }

        private void needwork_Click(object sender, EventArgs e)
        {

        }
    }

    // ========================================================
    // DATA MODELS
    // ========================================================
    public class Student
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayText => $"[{Id}] {LastName}, {FirstName}";

        // This list holds ONLY the grades for this specific student!
        public BindingList<GradeEntry> Grades { get; set; } = new BindingList<GradeEntry>();
    }

    // New class to hold the Subject and Score
    public class GradeEntry
    {
        public string Subject { get; set; }
        public double Score { get; set; }

        // This formats how it looks inside the GradeRecords ListBox
        public string DisplayGrade => $"{Subject}: {Score}";
    }
}