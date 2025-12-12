using System.ComponentModel.DataAnnotations.Schema;

namespace School_S6.Model
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int salary { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
        [ForeignKey("Subject")]
        public int SubjectId { get; set; }
        public  Subject Subject { get; set; }

    }
}
