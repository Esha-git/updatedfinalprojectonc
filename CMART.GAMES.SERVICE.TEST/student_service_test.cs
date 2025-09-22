using System.Collections.Generic;
using CMART.GAMES.CORE;
using CMART.GAMES.INFRASTRUCTURE;
using CMART.GAMES.SERVICE;
using Moq;
using Xunit;

namespace CMART.GAMES.SERVICE.TEST
{
    public class StudentServicesTests
    {
        [Fact]
        public void Create_CallsRepoCreate_AndReturnsStudent()
        {
            var student = new Student { Name = "Alice", Age = 20, Gender = "F", Isgraduated = false };
            var mockRepo = new Mock<IStudentRepo>();
            mockRepo.Setup(r => r.Create(student)).Returns(student);

            var service = new StudentServices(mockRepo.Object);

            var result = service.Create(student);

            Assert.Equal(student, result);
            mockRepo.Verify(r => r.Create(student), Times.Once);
        }

        [Fact]
        public void Get_ReturnsAllStudents()
        {
            var students = new List<Student> { new Student { Id = "1" }, new Student { Id = "2" } };
            var mockRepo = new Mock<IStudentRepo>();
            mockRepo.Setup(r => r.Get()).Returns(students);

            var service = new StudentServices(mockRepo.Object);

            var result = service.Get();

            Assert.Equal(2, result.Count);
            Assert.Contains(result, s => s.Id == "1");
            Assert.Contains(result, s => s.Id == "2");
        }

        [Fact]
        public void Get_ById_ReturnsStudent()
        {
            var student = new Student { Id = "1", Name = "Bob" };
            var mockRepo = new Mock<IStudentRepo>();
            mockRepo.Setup(r => r.Get("1")).Returns(student);

            var service = new StudentServices(mockRepo.Object);

            var result = service.Get("1");

            Assert.Equal(student, result);
            mockRepo.Verify(r => r.Get("1"), Times.Once);
        }

        [Fact]
        public void Remove_CallsRepoRemove()
        {
            var mockRepo = new Mock<IStudentRepo>();
            var service = new StudentServices(mockRepo.Object);

            service.Remove("1");

            mockRepo.Verify(r => r.Remove("1"), Times.Once);
        }

        [Fact]
        public void Update_CallsRepoUpdate()
        {
            var student = new Student { Id = "1", Name = "Charlie" };
            var mockRepo = new Mock<IStudentRepo>();
            var service = new StudentServices(mockRepo.Object);

            service.Update("1", student);

            mockRepo.Verify(r => r.Update("1", student), Times.Once);
        }
    }
}