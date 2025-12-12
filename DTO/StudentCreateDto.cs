using School_S6.Model;
using System.ComponentModel.DataAnnotations;

namespace School_S6.DTO
{
    public class StudentCreateDto
    {

       
        [Required(ErrorMessage ="name is required")]
        public string Name { get; set; }



        [EmailAddress(ErrorMessage ="Email is not vaild")]        
        public string Email { get; set; }
        public LaptopCreateDto Laptop { get; set; }
        public List<int> ids { get; set; }=new List<int>();
    }
}
