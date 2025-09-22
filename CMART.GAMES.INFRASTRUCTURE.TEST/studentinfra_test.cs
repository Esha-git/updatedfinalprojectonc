using System.Collections.Generic;
using System.Threading;
using CMART.GAMES.CORE;
using CMART.GAMES.INFRASTRUCTURE;
using MongoDB.Driver;
using Moq;
using Xunit;

namespace CMART.GAMES.INFRASTRUCTURE.TEST
{
    public class StudentRepoTests
    {
        [Fact]
        public void Create_AddsStudentWithGeneratedId_WhenIdIsMissing()
        {
            // Arrange
            var mockCollection = new Mock<IMongoCollection<Student>>();
            var mockDatabase = new Mock<IMongoDatabase>();
            var mockClient = new Mock<IMongoClient>();

            mockDatabase
                .Setup(db => db.GetCollection<Student>("students", null))
                .Returns(mockCollection.Object);
            mockClient
                .Setup(c => c.GetDatabase("test", null))
                .Returns(mockDatabase.Object);

            var settings = new DummySettings();
            var repo = new StudentRepo(settings, mockClient.Object);

            var student = new Student
            {
                Name = "Bob",
                Age = 22,
                Gender = "M",
                Isgraduated = false
            };

            // Act
            var result = repo.Create(student);

            // Assert: ensure repo generated an Id and InsertOne was called with the stored student
            Assert.False(string.IsNullOrWhiteSpace(result.Id));
            mockCollection.Verify(c =>
                c.InsertOne(
                    It.Is<Student>(s => s == result && !string.IsNullOrWhiteSpace(s.Id)),
                    It.IsAny<InsertOneOptions>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public void Get_ReturnsAllStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { Id = "1" },
                new Student { Id = "2" }
            };

            var mockCollection = new Mock<IMongoCollection<Student>>();
            var mockCursor = new Mock<IAsyncCursor<Student>>();
            var mockDatabase = new Mock<IMongoDatabase>();
            var mockClient = new Mock<IMongoClient>();

            // Simulate cursor returning one batch with two students
            mockCursor.SetupSequence(c => c.MoveNext(It.IsAny<CancellationToken>()))
                      .Returns(true)
                      .Returns(false);
            mockCursor.SetupGet(c => c.Current).Returns(students);

            mockCollection
                .Setup(c => c.FindSync(It.IsAny<FilterDefinition<Student>>(), null, default))
                .Returns(mockCursor.Object);
            mockDatabase
                .Setup(db => db.GetCollection<Student>("students", null))
                .Returns(mockCollection.Object);
            mockClient
                .Setup(c => c.GetDatabase("test", null))
                .Returns(mockDatabase.Object);

            var settings = new DummySettings();
            var repo = new StudentRepo(settings, mockClient.Object);

            // Act
            var result = repo.Get();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, s => s.Id == "1");
            Assert.Contains(result, s => s.Id == "2");
        }

        // Minimal settings object for the repo (implements required setters)
        private class DummySettings : IStudentStoreDatabaseSettings
        {
            public string DatabaseName { get; set; } = "test";
            public string studentsCollectionName { get; set; } = "students";
            public string ConnectionString { get; set; } = "mongodb://localhost";
        }
    }
}
