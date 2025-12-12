using School_S6.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_S6.DTO
{
    public class StudentReturnallDto
    {
       
        public string Name { get; set; }
        public string Email { get; set; }


 
        public LaptopCreateDto Laptop { get; set; }

        public ICollection<TeacherwithStudentDto> Teachersdto { get; set; } = new List<TeacherwithStudentDto>();


    }
}
