using System.Collections.Generic;
using CMART.GAMES.CORE;
using MongoDB.Bson;
using MongoDB.Driver; // Ensure this using directive is present

namespace CMART.GAMES.INFRASTRUCTURE
{
    public class StudentRepo : IStudentRepo
    {
        private readonly IMongoCollection<Student> _collection;

        public StudentRepo(IStudentStoreDatabaseSettings settings, IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase(settings.DatabaseName);
            _collection = database.GetCollection<Student>(settings.studentsCollectionName);
        }

        public Student Create(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Id) || !ObjectId.TryParse(student.Id, out _))
            {
                student.Id = ObjectId.GenerateNewId().ToString();
            }
            _collection.InsertOne(student);
            return student;
        }

        public List<Student> Get()
        {
            return _collection.Find(_ => true).ToList();
        }

        public Student Get(string id)
        {
            return _collection.Find<Student>(s => s.Id == id).FirstOrDefault();
        }

        public void Remove(string id)
        {
            _collection.DeleteOne(s => s.Id == id);
        }

        public void Update(string id, Student student)
        {
            _collection.ReplaceOne(s => s.Id == id, student);
        }
    }
}
