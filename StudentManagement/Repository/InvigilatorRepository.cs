using ClassLibraryADOConnectiion;
using Microsoft.Data.SqlClient;
using NuGet.Protocol.Plugins;
using StudentManagement.ViewModels;
using System.Configuration;
using System.Data;

namespace StudentManagement.Repository
{
    public class InvigilatorRepository : IInvigilatorRepository
    {
        private readonly string _connectionString;
        public InvigilatorRepository(IConfiguration connectionString)
        {
            _connectionString = connectionString.GetConnectionString("ConnStringMVC");
        }

        public IEnumerable<StudentListViewModel> ListAllStudents()
        {
            List<StudentListViewModel> students = new List<StudentListViewModel>();
            using (SqlConnection conn = ConnectionManager.OpenConnection(_connectionString))
            {
                if (conn != null)
                {
                    SqlCommand cmd = new SqlCommand("sp_GetAllStudents", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StudentListViewModel student = new StudentListViewModel
                            {
                                StudentId = Convert.ToInt32(reader["StudentId"]),
                                RollNumber = reader["RollNumber"].ToString(),
                                Name = reader["Name"].ToString(),
                                Gender= reader["Gender"].ToString(),
                                DateOfBirth = DateOnly.FromDateTime(Convert.ToDateTime(reader["DateOfBirth"])),
                                Email = reader["Email"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Address = reader["Address"].ToString()

                            };
                            students.Add(student);
                        }
                    }
                }
                conn.Close();

            }
            return students;
        }
        public List<StudentMarksViewModel> GetStudentMarks(int studentId)
        {
            List<StudentMarksViewModel> marks = new();

            using (SqlConnection con = ConnectionManager.OpenConnection(_connectionString))
            {
                if (con != null)
                {
                    SqlCommand cmd = new SqlCommand("sp_GetStudentMarksById", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            marks.Add(new StudentMarksViewModel
                            {
                                StudentId = Convert.ToInt32(reader["StudentId"]),
                                Name = reader["Name"].ToString(),
                                SubjectName = reader["SubjectName"].ToString(),
                                Mark = Convert.ToInt32(reader["Marks"]) // ✅ FIXED
                            });
                        }
                    }
                }
            }

            return marks;
        }
        // update marks
        public void UpdateStudentMark(int studentId, string subjectName, int mark)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                string query = @"
            UPDATE sm
            SET sm.Marks = @Marks
            FROM StudentMarks sm
            INNER JOIN Subject s ON sm.SubjectId = s.SubjectId
            WHERE sm.StudentId = @StudentId
            AND s.SubjectName = @SubjectName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@SubjectName", subjectName);
                    cmd.Parameters.AddWithValue("@Marks", mark);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public StudentListViewModel GetStudentById(int id)
        {
            StudentListViewModel student = null;

            using SqlConnection con = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetAllStudents", con);
            cmd.CommandType = CommandType.StoredProcedure;

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                if ((int)dr["StudentId"] == id)
                {
                    student = new StudentListViewModel
                    {
                        StudentId = (int)dr["StudentId"],
                        Name = dr["Name"].ToString(),
                        Gender = dr["Gender"]?.ToString(),
                        Email = dr["Email"]?.ToString(),
                        Phone = dr["Phone"]?.ToString(),
                        Address = dr["Address"]?.ToString(),
                        DateOfBirth = DateOnly.FromDateTime(Convert.ToDateTime(dr["DateOfBirth"]))
                    };
                    break;
                }
            }
            con.Close();
            return student;
        }

        public void UpdateStudent(StudentListViewModel model)
        {
            using SqlConnection con = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_UpdateStudent", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StudentId", model.StudentId);
            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@Gender", (object?)model.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)model.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)model.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)model.Address ?? DBNull.Value);

         
            cmd.ExecuteNonQuery();
            con.Close();
        }

    }
    

}

