using School_S6.Model;

namespace School_S6.Specifications
{
    public class Teacherwithrelateddata:BaseSpecifications<Teacher>
    {

        public Teacherwithrelateddata(int id):base(T=>T.Id==id)
        {
            Includes.Add(T => T.Students);
            Includes.Add(T => T.Subject);
        }

    }
}
