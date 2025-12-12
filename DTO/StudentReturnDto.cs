using School_S6.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_S6.DTO
{
    public class StudentReturnDto
    {
        public string Name { get; set; }
        public string Email { get; set; }

  
  
        public Laptop Laptop { get; set; }
    }
}
