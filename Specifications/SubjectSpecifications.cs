using School_S6.Model;

namespace School_S6.Specifications
{
    public class SubjectSpecifications:BaseSpecifications<Subject>
    {
        public SubjectSpecifications(int id):base(s=>s.Id==id)
        {
            Includes.Add(s => s.teachers);
        }
    }
}
