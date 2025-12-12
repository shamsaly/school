using System.Linq.Expressions;

namespace School_S6.Specifications
{
    public interface Ispecification<T> where T : class
    {

        public Expression<Func<T,bool>> Condition { get; set; }
        public List<Expression<Func<T,object>>> Includes { get; set; }
    }
    
}
