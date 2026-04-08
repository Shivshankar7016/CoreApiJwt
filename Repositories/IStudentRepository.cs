using JwtApiNetCore.Api.Models;

namespace JwtApiNetCore.Repositories
{
    public interface IStudentRepository
    {
        bool AddStudent(Student student);
        bool UpdateStudent(Student student);
        bool DeleteStudent(int id);

        List<Student> GetAllStudents();
        Student GetStudentById(int id);
    }
}
