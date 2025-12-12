using System.ComponentModel.DataAnnotations.Schema;

namespace School_S6.Model
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        [ForeignKey("Laptop")]
        public int LaptopID { get; set; }
        public Laptop Laptop { get; set; }

        public ICollection<Teacher>Teachers { get; set; }=new List<Teacher>();



    }
}
