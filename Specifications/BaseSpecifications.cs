using System.Linq.Expressions;

namespace School_S6.Specifications
{
    public class BaseSpecifications<T> : Ispecification<T> where T : class
    {
        public Expression<Func<T, bool>> Condition { get;set;}
        public List<Expression<Func<T, object>>> Includes { get; set; } = new List<Expression<Func<T, object>>>();


        public BaseSpecifications()
        {
            
        }
        public BaseSpecifications(Expression<Func<T,bool>>expression)
        {
         
            Condition = expression; 
        }

    }
}
