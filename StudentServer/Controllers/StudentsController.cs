using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Data;
using StudentServer.Models;

namespace StudentServer.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private string connStr = "";

        public StudentsController(IConfiguration config)
        {
            connStr = config.GetConnectionString("DefaultConnection");
        }

        // 1. 전체 학생 조회 : GET /api/students
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Student> list = new List<Student>();

            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();

            string sql = "select * from students;";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.SelectCommand = cmd;

            DataTable table = new DataTable();
            adapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                Student s = new Student();
                s.StudentId = Convert.ToInt32(row["student_id"]);
                s.StudentName = row["name"].ToString();
                s.Department = row["department"].ToString();
                s.Age = Convert.ToInt32(row["age"]);
                s.Phone = row["phone"].ToString();
                s.Score = Convert.ToInt32(row["score"]);

                list.Add(s);
            }

            cmd.Dispose();
            conn.Close();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();

            string sql = $"select * from students where student_id = {id};";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.SelectCommand = cmd;

            DataTable table = new DataTable();
            adapter.Fill(table);

            cmd.Dispose();
            conn.Close();

            if (table.Rows.Count == 0)
            {
                return NotFound(new { message = "해당 학생 정보를 찾을 수 없습니다." });
            }

            DataRow row = table.Rows[0];

            Student s = new Student();
            s.StudentId = Convert.ToInt32(row["student_id"]);
            s.StudentName = row["name"].ToString();
            s.Department = row["department"].ToString();
            s.Age = Convert.ToInt32(row["age"]);
            s.Phone = row["phone"].ToString();
            s.Score = Convert.ToInt32(row["score"]);

            return Ok(s);
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();

            string sql = $"insert into students (name, department, age, phone, score) values ('{student.StudentName}', '{student.Department}', {student.Age}, '{student.Phone}', {student.Score});";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            cmd.Dispose();

            // 방금 등록된 학생의 학번 가져오기
            string sql2 = "select max(student_id) from students;";
            MySqlCommand cmd2 = new MySqlCommand(sql2, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.SelectCommand = cmd2;

            DataTable table = new DataTable();
            adapter.Fill(table);

            int newId = Convert.ToInt32(table.Rows[0][0]);

            cmd2.Dispose();
            conn.Close();

            return CreatedAtAction(nameof(Get), new { id = newId },
                new { success = true, message = "학생 등록 성공", studentId = newId });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();

            string sql = $"update students set name = '{student.StudentName}', department = '{student.Department}', age = {student.Age}, phone = '{student.Phone}', score = {student.Score} where student_id = {id};";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            int result = cmd.ExecuteNonQuery();
            cmd.Dispose();
            conn.Close();

            if (result == 0)
            {
                return NotFound(new { success = false, message = "수정할 학생 정보가 없습니다." });
            }

            return Ok(new { success = true, message = "학생 정보 수정 성공", studentId = id });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();

            string sql = $"delete from students where student_id = {id};";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            int result = cmd.ExecuteNonQuery();
            cmd.Dispose();
            conn.Close();

            if (result == 0)
            {
                return NotFound(new { success = false, message = "삭제할 학생 정보가 없습니다." });
            }

            return Ok(new { success = true, message = "학생 정보 삭제 성공", studentId = id });
        }

        [HttpGet("search")]
        public IActionResult Search(string name)
        {
            List<Student> list = new List<Student>();

            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();

            string sql = $"select * from students where name like '%{name}%';";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.SelectCommand = cmd;

            DataTable table = new DataTable();
            adapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                Student s = new Student();
                s.StudentId = Convert.ToInt32(row["student_id"]);
                s.StudentName = row["name"].ToString();
                s.Department = row["department"].ToString();
                s.Age = Convert.ToInt32(row["age"]);
                s.Phone = row["phone"].ToString();
                s.Score = Convert.ToInt32(row["score"]);

                list.Add(s);
            }

            cmd.Dispose();
            conn.Close();

            return Ok(list);
        }
    }
}