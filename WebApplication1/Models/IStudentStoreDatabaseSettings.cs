namespace CMART.GAMES.API.Models
{
    public interface IStudentStoreDatabaseSettings
    {
        string studentsCollectionName { get; set; }
        string ConnectionString { get; set; }
        string DatabaseName { get; set; }
    }
}
