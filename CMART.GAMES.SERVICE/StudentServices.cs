using System.Collections.Generic;
using CMART.GAMES.CORE;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CMART.GAMES.SERVICE
{

    using MongoDB.Bson;
    using MongoDB.Driver;

    namespace CMART.GAMES.API.Services
    {
        public class StudentServices : IStudentServices
        {
            private readonly IMongoCollection<Student> _student;

            public StudentServices(IStudentStoreDatabaseSettings settings, IMongoClient mongoClient)
            {
                var database = mongoClient.GetDatabase(settings.DatabaseName);
                _student = database.GetCollection<Student>(settings.studentsCollectionName);

            }
            public Student Create(Student student)
            {
                // If Id is missing or invalid, generate a new ObjectId string
                if (string.IsNullOrWhiteSpace(student.Id) || !ObjectId.TryParse(student.Id, out _))
                {
                    student.Id = ObjectId.GenerateNewId().ToString();
                }

                _student.InsertOne(student);
                return student;
            }


            public List<Student> Get()
            {

                return _student.Find(student => true).ToList();

            }

            public Student Get(string id)
            {
                return _student.Find<Student>(student => student.Id == id).FirstOrDefault();
            }

            public void Remove(string id)
            {
                _student.DeleteOne(student => student.Id == id);
            }

            public void Update(string id, Student student)
            {
                _student.ReplaceOne(s => s.Id == id, student);
            }
        }
    }
}