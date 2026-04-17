using System;
using System.ComponentModel;
using System.Linq; // REQUIRED FOR RUBRIC: LINQ calculations
using System.Threading.Tasks; // REQUIRED FOR RUBRIC: Async/await
using System.Windows.Forms;
using MySql.Data.MySqlClient; // REQUIRED FOR XAMPP DATABASE
using MySql.Data.MySqlClient;

namespace Student_Grade_Manager
{
    public partial class Form1 : Form
    {
        // Our main list of students
        private BindingList<Student> _studentRoster = new BindingList<Student>();

        // XAMPP Database Connection String
        private string connectionString = "Server=localhost;Database=student_manager;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();

            // Bind the student list to the left ListBox
            students.DataSource = _studentRoster;
            students.DisplayMember = "DisplayText";
        }

        // --------------------------------------------------------
        // 0. LOAD DATA WHEN APP STARTS
        // --------------------------------------------------------
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Get all students
                    string getStudentsQuery = "SELECT * FROM students";
                    using (MySqlCommand cmd = new MySqlCommand(getStudentsQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _studentRoster.Add(new Student
                            {
                                Id = reader["Id"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString()
                            });
                        }
                    }

                    // 2. Get all grades for those students
                    foreach (Student student in _studentRoster)
                    {
                        string getGradesQuery = "SELECT * FROM grades WHERE StudentId = @id";
                        using (MySqlCommand cmd = new MySqlCommand(getGradesQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", student.Id);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    student.Grades.Add(new GradeEntry
                                    {
                                        Subject = reader["Subject"].ToString(),
                                        Score = Convert.ToDouble(reader["Score"])
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // If the DB isn't running on first load, we just ignore it so the app still opens.
            }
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

            // Prevent duplicate IDs
            if (_studentRoster.Any(s => s.Id == StudentID.Text))
            {
                MessageBox.Show("A student with this ID already exists!", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (students.SelectedItem is Student selectedStudent)
            {
                Studentname.Text = $"{selectedStudent.FirstName} {selectedStudent.LastName}";
                id.Text = selectedStudent.Id;

                Graderecords.DataSource = selectedStudent.Grades;
                Graderecords.DisplayMember = "DisplayGrade";

                UpdateDashboardStats(selectedStudent);
            }
        }

        // --------------------------------------------------------
        // 3. ADDING A GRADE
        // --------------------------------------------------------
        private async void Addgrade_Click(object sender, EventArgs e)
        {
            if (!(students.SelectedItem is Student selectedStudent))
            {
                MessageBox.Show("Please select a student from the list first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(Subjectname.Text) || !double.TryParse(ScoreInput.Text, out double numericScore))
            {
                MessageBox.Show("Please enter a valid subject and a numeric score.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Addgrade.Enabled = false;
            await Task.Delay(300);

            // Add the grade to the student's list in memory
            selectedStudent.Grades.Add(new GradeEntry
            {
                Subject = Subjectname.Text,
                Score = numericScore
            });

            // ==========================================
            // THE FIX: Force the ListBox to visually refresh!
            // ==========================================
            Graderecords.DataSource = null;
            Graderecords.DataSource = selectedStudent.Grades;
            Graderecords.DisplayMember = "DisplayGrade";

            // Update the math
            UpdateDashboardStats(selectedStudent);

            // Clean up the textboxes
            Subjectname.Clear();
            ScoreInput.Clear();
            Addgrade.Enabled = true;
            Subjectname.Focus();
        }

        // --------------------------------------------------------
        // 4. CALCULATING STATS (LINQ)
        // --------------------------------------------------------
        private void UpdateDashboardStats(Student student)
        {
            if (student.Grades.Count == 0)
            {
                Avgscore.Text = "0";
                Highestscore.Text = "0";
                Lowestscore.Text = "0";
                average.Text = "0.00";
                standing.Text = "N/A";
                bestsub.Text = "None";
                needwork.Text = "None";
                return;
            }

            double calculatedAverage = student.Grades.Average(g => g.Score);
            double highest = student.Grades.Max(g => g.Score);
            double lowest = student.Grades.Min(g => g.Score);

            Avgscore.Text = calculatedAverage.ToString("0.00");
            Highestscore.Text = highest.ToString();
            Lowestscore.Text = lowest.ToString();
            average.Text = calculatedAverage.ToString("0.00");

            if (calculatedAverage >= 90) standing.Text = "Great";
            else if (calculatedAverage >= 75) standing.Text = "Good";
            else standing.Text = "Bad";

            var bestGrade = student.Grades.OrderByDescending(g => g.Score).FirstOrDefault();
            if (bestGrade != null) bestsub.Text = bestGrade.Subject;

            var lowestGrade = student.Grades.OrderBy(g => g.Score).FirstOrDefault();
            if (lowestGrade != null) needwork.Text = lowestGrade.Subject;
        }

        // --------------------------------------------------------
        // 5. SAVE TO DATABASE (STUDENTS & GRADES)
        // --------------------------------------------------------
        private async void SavetoDB_Click(object sender, EventArgs e)
        {
            if (_studentRoster.Count == 0)
            {
                MessageBox.Show("No students to save.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SavetoDB.Enabled = false; // Disable button while saving

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    foreach (Student student in _studentRoster)
                    {
                        // 1. Save the student (INSERT IGNORE skips them if they already exist in the DB)
                        string studentQuery = "INSERT IGNORE INTO students (Id, FirstName, LastName) VALUES (@id, @first, @last)";
                        using (MySqlCommand cmd = new MySqlCommand(studentQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", student.Id);
                            cmd.Parameters.AddWithValue("@first", student.FirstName);
                            cmd.Parameters.AddWithValue("@last", student.LastName);
                            await cmd.ExecuteNonQueryAsync();
                        }

                        // 2. Delete old grades for this student to prevent duplicates when clicking save multiple times
                        string deleteOldGrades = "DELETE FROM grades WHERE StudentId = @id";
                        using (MySqlCommand cmd = new MySqlCommand(deleteOldGrades, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", student.Id);
                            await cmd.ExecuteNonQueryAsync();
                        }

                        // 3. Save all current grades
                        foreach (GradeEntry grade in student.Grades)
                        {
                            string gradeQuery = "INSERT INTO grades (StudentId, Subject, Score) VALUES (@id, @sub, @score)";
                            using (MySqlCommand cmd = new MySqlCommand(gradeQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", student.Id);
                                cmd.Parameters.AddWithValue("@sub", grade.Subject);
                                cmd.Parameters.AddWithValue("@score", grade.Score);
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                    }
                }
                MessageBox.Show("Everything saved to the database successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: Is XAMPP running? \n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SavetoDB.Enabled = true;
            }
        }

        // Empty Handlers
        private void Subjectname_TextChanged(object sender, EventArgs e) { }
        private void Studentname_Click(object sender, EventArgs e) { }
        private void id_Click(object sender, EventArgs e) { }
        private void Avgscore_Click(object sender, EventArgs e) { }
        private void Highestscore_Click(object sender, EventArgs e) { }
        private void Lowestscore_Click(object sender, EventArgs e) { }
        private void Graderecords_SelectedIndexChanged(object sender, EventArgs e) { }
        private void average_Click(object sender, EventArgs e) { }
        private void standing_Click(object sender, EventArgs e) { }
        private void bestsub_Click(object sender, EventArgs e) { }
        private void needwork_Click(object sender, EventArgs e) { }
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

        public BindingList<GradeEntry> Grades { get; set; } = new BindingList<GradeEntry>();
    }

    public class GradeEntry
    {
        public string Subject { get; set; }
        public double Score { get; set; }
        public string DisplayGrade => $"{Subject}: {Score}";
    }
}