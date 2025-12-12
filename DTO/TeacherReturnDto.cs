using School_S6.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_S6.DTO
{
    public class TeacherReturnDto
    {
      
        public int salary { get; set; }

        public ICollection<StudentReturnDto> Studentsdto { get; set; } = new List<StudentReturnDto>();
        public string Name { get; set; }
        public string Subjectname { get; set; }
    }
}
