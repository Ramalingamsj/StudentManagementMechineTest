using Microsoft.Data.SqlClient;
using StudentManagement.ViewModels;
using System.Data;

namespace StudentManagement.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _connectionString;
        public StudentRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public IEnumerable<StudentMarksViewModel> GetMarksByUserId(int userId)
        {
            var list = new List<StudentMarksViewModel>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetMarksByUserId", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new StudentMarksViewModel
                    {
                        StudentId = Convert.ToInt32(dr["StudentId"]),
                        Name = dr["Name"].ToString(),
                        SubjectName = dr["SubjectName"].ToString(),
                        Mark = Convert.ToInt32(dr["Marks"])
                    });
                }
            }

            return list;
        }
    }
}
