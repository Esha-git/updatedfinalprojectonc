
using CMART.GAMES.API.Models;

namespace CMART.GAMES.API.Services
{
    public interface IStudentServices
    {
        List<Student> Get();
        Student Get(string id);
        Student Create(Student student);

        void Update(string id, Student student);

        void Remove(string id);
    }
}
