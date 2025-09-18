using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace CMART.GAMES.API.Models
{
    [BsonIgnoreExtraElements]
    public class Student
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;
        [BsonElement("age")]
        public int Age { get; set; }
        [BsonElement("isgraduated")]
        public bool Isgraduated { get; set; }
        [BsonElement("Gender")]
        public string Gender { get; set; }=string.Empty;
       [BsonElement("courses")]
        public string[]? Courses { get; set; }
    }
}
