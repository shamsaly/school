using School_S6.Model;
using System.Linq.Expressions;

namespace School_S6.Specifications
{
    public class StudentSpec:BaseSpecifications<Student>
    {

        public StudentSpec():base()
        {

            Includes.Add(s => s.Teachers);

            Includes.Add(s => s.Laptop);
        }
        public StudentSpec(int id) : base(S=>S.Id==id)
        {

            Includes.Add(s => s.Teachers);

            Includes.Add(s => s.Laptop);
        }

    }
}
