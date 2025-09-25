using CMART.GAMES.CORE;
using CMART.GAMES.SERVICE;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMART.GAMES.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ✅ Require JWT for all actions
    public class StudentController : ControllerBase
    {
        private readonly IStudentServices studentservice;
        private readonly ILogger<StudentController> logger;

        public StudentController(IStudentServices studentservice, ILogger<StudentController> logger)
        {
            this.studentservice = studentservice ?? throw new ArgumentNullException(nameof(studentservice));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // ✅ Admin & Moderator can view all students
        [Authorize(Roles = "Admin,Moderator")]
        [HttpGet]
        public ActionResult<List<Student>> Get()
        {
            logger.LogInformation("Fetching all students");
            return studentservice.Get();
        }

        // ✅ Everyone (Admin, Moderator, ReadOnly) can view a student
        [Authorize(Roles = "Admin,Moderator,ReadOnly")]
        [HttpGet("{id}")]
        public ActionResult<Student?> Get(string id)
        {
            var student = studentservice.Get(id);
            if (student == null)
            {
                return NotFound($"Student with Id = {id} not found");
            }

            return Ok(student);
        }

        // ✅ Only Admin can add students
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult<Student> Post([FromBody] Student student)
        {
            if (student == null)
            {
                return BadRequest();
            }
            studentservice.Create(student);
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        // ✅ Admin & Moderator can update students
        [Authorize(Roles = "Admin,Moderator")]
        [HttpPut("{id}")]
        public ActionResult<Student> Put(string id, [FromBody] Student student)
        {
            var existingstudent = studentservice.Get(id);
            if (existingstudent == null)
            {
                return NotFound($"Student with Id = {id} not found");
            }
            studentservice.Update(id, student);
            return NoContent();
        }

        // ✅ Only Admin can delete students
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public ActionResult<Student> Delete(string id)
        {
            var student = studentservice.Get(id);
            if (student == null)
            {
                return NotFound($"Student with Id = {id} not found");
            }
            studentservice.Remove(student.Id);
            return Ok(student);
        }
    }
}
