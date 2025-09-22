using CMART.GAMES.CORE;
using Xunit;

namespace GAMES.API.CORE.TEST
{
    public class StudentCoreTests
    {
        [Fact]
        public void CanCreateStudent_WithValidProperties()
        {
            var student = new Student
            {
                Id = "123",
                Name = "John Doe",
                Age = 20,
                Isgraduated = false,
                Gender = "M",
                Courses = new[] { "Math", "Science" }
            };

            Assert.Equal("123", student.Id);
            Assert.Equal("John Doe", student.Name);
            Assert.Equal(20, student.Age);
            Assert.False(student.Isgraduated);
            Assert.Equal("M", student.Gender);
            Assert.Contains("Math", student.Courses);
            Assert.Contains("Science", student.Courses);
        }

        [Fact]
        public void Student_CanBeGraduated()
        {
            var student = new Student { Isgraduated = false };
            student.Isgraduated = true;
            Assert.True(student.Isgraduated);
        }

        [Fact]
        public void Student_CoursesCanBeUpdated()
        {
            var student = new Student { Courses = new[] { "Math" } };
            student.Courses = new[] { "Math", "English" };
            Assert.Equal(2, student.Courses.Length);
            Assert.Contains("English", student.Courses);
        }
    }
}