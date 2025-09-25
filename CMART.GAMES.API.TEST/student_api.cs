using CMART.GAMES.API.Controllers;
using CMART.GAMES.CORE;
using CMART.GAMES.SERVICE;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using Xunit;

namespace CMART.GAMES.API.TEST
{
    public class StudentControllerTests
    {
        private static Student SampleStudent(string id = "1") =>
            new Student { Id = id, Name = "Alice", Age = 21, Isgraduated = false, Gender = "F", Courses = new[] { "Math" } };

        [Fact]
        public void Get_ReturnsListOfStudents()
        {
            // Arrange
            var students = new List<Student>
    {
        new Student { Id = "1", Name = "Alice", Age = 21 },
        new Student { Id = "2", Name = "Bob", Age = 22 }
    };

            // Mock the student service
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get()).Returns(students);

            // Mock logger
            var mockLogger = new Mock<ILogger<StudentController>>();

            // Inject both mocks
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            // Act
            var result = controller.Get();

            // Assert
            var actionResult = Assert.IsType<ActionResult<List<Student>>>(result);
            var returned = Assert.IsType<List<Student>>(actionResult.Value);
            Assert.Equal(2, returned.Count);
        }


        [Fact]
        public void Get_ById_ReturnsNotFound_WhenMissing()
        {
            var missingId = "missing";

            // Mock the student service
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(missingId)).Returns((Student?)null);

            // Mock logger
            var mockLogger = new Mock<ILogger<StudentController>>();

            // Inject both mocks into the controller
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            // Act
            var action = controller.Get(missingId);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Student>>(action);
            var notFound = Assert.IsType<NotFoundObjectResult>(actionResult.Result);
            Assert.Equal($"Student with Id = {missingId} not found", notFound.Value);
        }


        [Fact]
        public void Get_ById_ReturnsStudent_WhenFound()
        {
            var id = "42";
            var student = new Student { Id = id, Name = "Alice", Age = 21 };

            // Mock the student service
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns(student);

            // Mock logger
            var mockLogger = new Mock<ILogger<StudentController>>();

            // Inject mocks
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            // Act
            var action = controller.Get(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(action.Result);
            Assert.Equal(student, okResult.Value);
        }



        [Fact]
        public void Post_ReturnsCreatedAtAction_WithStudent()
        {
            var student = new Student { Id = "1", Name = "Alice", Age = 21 };

            // Mock the student service
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Create(student)).Returns(student);

            // Mock the logger
            var mockLogger = new Mock<ILogger<StudentController>>();

            // Inject both mocks
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            // Act
            var result = controller.Post(student);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(StudentController.Get), created.ActionName);
            Assert.Equal(student, created.Value);
        }


        [Fact]
        public void Put_ReturnsNoContent_WhenStudentExists()
        {
            var id = "10";
            var student = new Student { Id = id, Name = "Alice", Age = 21 };

            // Mock the student service
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns(student);

            // Mock logger
            var mockLogger = new Mock<ILogger<StudentController>>();

            // Inject both mocks
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            // Act
            var result = controller.Put(id, student);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Student>>(result);
            Assert.IsType<NoContentResult>(actionResult.Result);

            mockSvc.Verify(s => s.Update(id, student), Times.Once);
        }


        [Fact]
        public void Put_ReturnsNotFound_WhenStudentMissing()
        {
            var id = "missing";
            var student = new Student { Id = id, Name = "Alice", Age = 21 };

            // Mock the student service
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns((Student?)null);

            // Mock logger
            var mockLogger = new Mock<ILogger<StudentController>>();

            // Inject both mocks
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            // Act
            var result = controller.Put(id, student);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Student>>(result);
            var notFound = Assert.IsType<NotFoundObjectResult>(actionResult.Result);
            Assert.Equal($"Student with Id = {id} not found", notFound.Value);

            // Verify Update was never called
            mockSvc.Verify(s => s.Update(It.IsAny<string>(), It.IsAny<Student>()), Times.Never);
        }


        [Fact]
        public void Delete_ReturnsOk_WhenStudentExists()
        {
            var id = "7";
            var student = new Student { Id = id, Name = "Alice", Age = 21 };

            // Mock the student service
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns(student);

            // Mock the logger
            var mockLogger = new Mock<ILogger<StudentController>>();

            // Inject both mocks into the controller
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            // Act
            var result = controller.Delete(id);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Student>>(result);
            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            Assert.Equal(student, ok.Value);

            // Ensure Remove was called once
            mockSvc.Verify(s => s.Remove(id), Times.Once);
        }


        [Fact]
        public void Delete_ReturnsNotFound_WhenStudentMissing()
        {
            var id = "missing";
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns((Student?)null);

            var mockLogger = new Mock<ILogger<StudentController>>();
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            var result = controller.Delete(id);

            var actionResult = Assert.IsType<ActionResult<Student>>(result);
            var notFound = Assert.IsType<NotFoundObjectResult>(actionResult.Result);
            Assert.Equal($"Student with Id = {id} not found", notFound.Value);

            mockSvc.Verify(s => s.Remove(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void Post_ReturnsBadRequest_WhenStudentIsNull()
        {
            var mockSvc = new Mock<IStudentServices>();
            var mockLogger = new Mock<ILogger<StudentController>>();
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            var result = controller.Post(null);

            var badRequest = Assert.IsType<BadRequestResult>(result.Result);
        }

        [Fact]
        public void Get_ThrowsException_Returns500()
        {
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get()).Throws(new Exception("DB failure"));

            var mockLogger = new Mock<ILogger<StudentController>>();
            var controller = new StudentController(mockSvc.Object, mockLogger.Object);

            var result = Assert.Throws<Exception>(() => controller.Get());
            Assert.Equal("DB failure", result.Message);
        }


    }
}
