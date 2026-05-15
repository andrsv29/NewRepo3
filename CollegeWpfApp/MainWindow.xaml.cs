using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace CollegeWpfApp
{
    public partial class MainWindow : Window
    {
        string connString = @"Server=WIN-S5M1F3HJU90\SQLEXPRESS;Database=CollegeWpfDB;Trusted_Connection=True;";
        string currentUserRole;
        int currentUserId;

        public MainWindow(string role, int id)
        {
            InitializeComponent();
            currentUserRole = role;
            currentUserId = id;

            SetupUI();
        }

        private void SetupUI()
        {
            if (currentUserRole == "Student")
            {
                tabTeacher.Visibility = Visibility.Collapsed;
                MainTabControl.SelectedItem = tabStudent;
                LoadStudentGrades();
            }
            else if (currentUserRole == "Teacher")
            {         
                tabStudent.Visibility = Visibility.Collapsed;
                LoadAllGradesForTeacher();
            }
        }


        private void LoadStudentGrades()
        {
            string query = @"SELECT d.discipline_name as 'Дисциплина', g.grade_value as 'Оценка' 
                             FROM Grades g 
                             JOIN Disciplines d ON g.discipline_id = d.discipline_id 
                             WHERE g.student_id = @id AND g.is_deleted = 0";
            LoadData(query, dgStudentGrades, currentUserId);
        }

        private void LoadAllGradesForTeacher()
        {
            string query = @"SELECT g.student_id as 'ID Студента', s.full_name as 'ФИО', 
                                    g.discipline_id as 'ID Дисциплины', d.discipline_name as 'Предмет', 
                                    g.grade_value as 'Оценка'
                             FROM Grades g 
                             JOIN Students s ON g.student_id = s.student_id
                             JOIN Disciplines d ON g.discipline_id = d.discipline_id
                             WHERE g.is_deleted = 0";
            LoadData(query, dgTeacherGrades, null);
        }

        private void LoadData(string query, System.Windows.Controls.DataGrid grid, int? paramId)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                if (paramId.HasValue)
                    adapter.SelectCommand.Parameters.AddWithValue("@id", paramId.Value);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                grid.ItemsSource = dt.DefaultView;
            }
        }

        private void btnSaveGrade_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql;
        
                if (string.IsNullOrWhiteSpace(txtGrade.Text))
                {
                    sql = "UPDATE Grades SET is_deleted = 1, grade_value = NULL WHERE student_id = @sId AND discipline_id = @dId";
                }
                else
                {
  
                    sql = @"IF EXISTS (SELECT 1 FROM Grades WHERE student_id = @sId AND discipline_id = @dId)
                            UPDATE Grades SET grade_value = @val, is_deleted = 0 WHERE student_id = @sId AND discipline_id = @dId
                            ELSE
                            INSERT INTO Grades (student_id, discipline_id, grade_value) VALUES (@sId, @dId, @val)";
                }

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sId", int.Parse(txtStudId.Text));
                cmd.Parameters.AddWithValue("@dId", int.Parse(txtDiscId.Text));

                if (!string.IsNullOrWhiteSpace(txtGrade.Text))
                    cmd.Parameters.AddWithValue("@val", int.Parse(txtGrade.Text));

                cmd.ExecuteNonQuery();
                MessageBox.Show("Успешно выполнено!");
                LoadAllGradesForTeacher(); 
            }
        }
    }
}