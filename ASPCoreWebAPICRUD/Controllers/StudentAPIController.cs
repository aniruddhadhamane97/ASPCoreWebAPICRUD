using ASPCoreWebAPICRUD.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreWebAPICRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAPIController : ControllerBase
    {
        private readonly MyDbContext context;

        public StudentAPIController(MyDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = context.StudentTables.ToList();
            return Ok(students);
        }

        [HttpPost]  
        public IActionResult AddStudent(StudentTable student)
        {
            context.StudentTables.Add(student);
            context.SaveChanges();
            return Ok(student);
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetStudentById(string id)
        {
            var student = context.StudentTables.Find(id);
            if (student is null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPut]
        [Route("{id}")] 
        public IActionResult UpdateStudent(string id, StudentTable updatedStudent)
        {
            var student = context.StudentTables.Find(id);
            if (student is null)
            {
                return NotFound();
            }
            student.StudentName = updatedStudent.StudentName;
            student.StudentGender = updatedStudent.StudentGender;
            student.Age = updatedStudent.Age;
            student.Standard = updatedStudent.Standard;
            student.FatherName = updatedStudent.FatherName;
            context.SaveChanges();
            return Ok(student);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteStudent(string id) {
            var student = context.StudentTables.Find(id);
            if (student is null)
            {
                return NotFound();
            }
            context.StudentTables.Remove(student);
            context.SaveChanges();
            return Ok();
        }
    }
}
