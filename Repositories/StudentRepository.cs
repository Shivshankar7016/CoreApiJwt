using JwtApiNetCore.Api.Models;
using Microsoft.Data.SqlClient;

namespace JwtApiNetCore.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _conn;
        public StudentRepository(IConfiguration configuration)
        {
            _conn = configuration.GetConnectionString("DefaultConnection");
        }
        public bool AddStudent(Student student)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                try {
                    conn.Open();
                    var cmd = new SqlCommand("sp_AddStudent", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", student.Name);
                    cmd.Parameters.AddWithValue("@Email", student.Email);
                    cmd.Parameters.AddWithValue("@Age", student.Age);
                    cmd.Parameters.AddWithValue("@Course", student.Course);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch(Exception ex)
                {
                    Console.WriteLine("Error While Adding Student: " + ex.Message);
                    return false;
                }
                finally
                    {
                    conn.Close();
                }
            }
        }

        public bool UpdateStudent(Student student)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                try
                {
                    conn.Open();
                    var cmd = new SqlCommand("sp_UpdateStudent", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", student.Id);
                    cmd.Parameters.AddWithValue("@Name", student.Name);
                    cmd.Parameters.AddWithValue("@Email", student.Email);
                    cmd.Parameters.AddWithValue("@Age", student.Age);
                    cmd.Parameters.AddWithValue("@Course", student.Course);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error While Updating Student: " + ex.Message);
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public bool DeleteStudent(int id)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                try
                {
                    conn.Open();
                    var cmd = new SqlCommand("sp_DeleteStudent", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error While Deleting Student: " + ex.Message);
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        public List<Student> GetAllStudents()
        {
            var studentlist = new List<Student>();
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                try
                {
                    conn.Open();
                    var cmd = new SqlCommand("sp_GetAllStudents", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    var dr = cmd.ExecuteReader();
                    while(dr.Read())
                    {
                        var student = new Student
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Name = dr["Name"].ToString(),
                            Email = dr["Email"].ToString(),
                            Age = Convert.ToInt32(dr["Age"]),
                            Course = dr["Course"].ToString(),
                        };
                        studentlist.Add(student);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error While Get Student: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            return studentlist;
        }

        public Student GetStudentById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                try
                {
                    conn.Open();
                    var cmd = new SqlCommand("sp_GetStudentById", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    var dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        var student = new Student
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Name = dr["Name"].ToString(),
                            Email = dr["Email"].ToString(),
                            Age = Convert.ToInt32(dr["Age"]),
                            Course = dr["Course"].ToString(),
                        };
                        return student;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error While Get Student by id: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            return null;
        }
    }
}
