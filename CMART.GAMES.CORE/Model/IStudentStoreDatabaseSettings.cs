namespace CMART.GAMES.CORE
{
    public interface IStudentStoreDatabaseSettings
    {
        string studentsCollectionName { get; set; }
        string ConnectionString { get; set; }
        string DatabaseName { get; set; }
    }
}
