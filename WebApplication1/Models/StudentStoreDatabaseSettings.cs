namespace CMART.GAMES.API.Models
{
    public class StudentStoreDatabaseSettings :IStudentStoreDatabaseSettings
    {
        public string studentsCollectionName { get; set; }=string.Empty;
        public string ConnectionString { get; set; }=string.Empty;
        public string DatabaseName { get; set; }=string.Empty;
    }
    
    }

