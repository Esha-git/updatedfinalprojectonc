using System.Collections.Generic;
using CMART.GAMES.CORE;
using CMART.GAMES.INFRASTRUCTURE;

namespace CMART.GAMES.SERVICE
{
    public class StudentServices : IStudentServices
    {
        private readonly IStudentRepo _repo;

        public StudentServices(IStudentRepo repo)
        {
            _repo = repo;
        }

        public Student Create(Student student) => _repo.Create(student);

        public List<Student> Get() => _repo.Get();

        public Student? Get(string id) => _repo.Get(id);

        public void Remove(string id) => _repo.Remove(id);

        public void Update(string id, Student student) => _repo.Update(id, student);
    }
}