using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http;
using Newtonsoft.Json;

namespace _1125
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : Window
    {
        private HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("http://localhost:5000");
        }

        private async Task LoadStudents()
        {
            HttpResponseMessage responseMessage = await client.GetAsync("api/students");
            string json = await responseMessage.Content.ReadAsStringAsync();

            List<Student> list = JsonConvert.DeserializeObject<List<Student>>(json);
            dgStudents.ItemsSource = list;
        }

        //btnInsert		학생 등록			btnInsert_Click        
        private async void btnInsert_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Student student = new Student();
                student.StudentName = txtName.Text;
                student.Department = txtDepartment.Text;
                student.Age = int.Parse(txtAge.Text);
                student.Phone = txtPhone.Text;
                student.Score = int.Parse(txtScore.Text);

                string json = JsonConvert.SerializeObject(student);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                
                HttpResponseMessage response = await client.PostAsync("api/students", content);
                response.EnsureSuccessStatusCode();

                string resultJson = await response.Content.ReadAsStringAsync();
                Result result = JsonConvert.DeserializeObject<Result>(resultJson);

                MessageBox.Show(result.Message + " (학번: " + result.StudentId + ")");

                await LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 등록 실패\n" + ex.Message);
            }
        }

        //btnUpdate 학생 수정 btnUpdate_Click
        private async void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (txtStudentId.Text == "")
            {
                MessageBox.Show("수정할 학생을 선택하세요");
                return;
            }


            try
            {
                int id = int.Parse(txtStudentId.Text);

                Student student = new Student();
                student.StudentName = txtName.Text;
                student.Department = txtDepartment.Text;
                student.Age = int.Parse(txtAge.Text);
                student.Phone = txtPhone.Text;
                student.Score = int.Parse(txtScore.Text);

                string json = JsonConvert.SerializeObject(student);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("api/students/" + id, content);

                string resultJson = await response.Content.ReadAsStringAsync();
                Result result = JsonConvert.DeserializeObject<Result>(resultJson);

                MessageBox.Show(result.Message);

                await LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 수정 실패\n" + ex.Message);
            }
        }

        //btnDelete 학생 삭제 btnDelete_Click
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (txtStudentId.Text == "")
            {
                MessageBox.Show("삭제할 학생을 선택하세요.");
                return;
            }

            try
            {
                int id = int.Parse(txtStudentId.Text);

                HttpResponseMessage response = await client.DeleteAsync("api/students/" + id);

                string resultJson = await response.Content.ReadAsStringAsync();
                Result result = JsonConvert.DeserializeObject<Result>(resultJson);

                MessageBox.Show(result.Message);

                await LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 삭제 실패\n" + ex.Message);
            }
        }

        //btnClear 입력 초기화 btnClear_Click
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtStudentId.Text = "";
            txtName.Text = "";
            txtDepartment.Text = "";
            txtAge.Text = "";
            txtPhone.Text = "";
            txtScore.Text = "";
        }

        //btnSearch 이름 검색 btnSearch_Click
        private async void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (txtSearch.Text == "")
            {
                MessageBox.Show("검색할 이름을 입력하세요.");
                return;
            }

            try
            {
                string name = Uri.EscapeDataString(txtSearch.Text);

                HttpResponseMessage response = await client.GetAsync("api/students/search?name=" + name);
                string json = await response.Content.ReadAsStringAsync();

                List<Student> list = JsonConvert.DeserializeObject<List<Student>>(json);

                if (list.Count == 0)
                    MessageBox.Show("검색 결과가 없습니다.");

                dgStudents.ItemsSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("검색 실패\n" + ex.Message);
            }
        }

        //btnRefresh 전체 조회 btnRefresh_Click
        private async void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("서버 연결에 실패했습니다.\n" + ex.Message);
            }
        }

        //dgStudents 학생 목록 dgStudents_SelectionChanged
        private async void dgStudents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Student student = dgStudents.SelectedItem as Student;
            if (student == null)
                return;
            try
            {
                HttpResponseMessage response = await client.GetAsync("api/students/" + student.StudentId);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                Student s = JsonConvert.DeserializeObject<Student>(json);

                txtStudentId.Text = s.StudentId.ToString();
                txtName.Text = s.StudentName;
                txtDepartment.Text = s.Department;
                txtAge.Text = s.Age.ToString();
                txtPhone.Text = s.Phone;
                txtScore.Text = s.Score.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 정보를 가져오지 못했습니다.\n" + ex.Message);
            }
        }
    }
}
