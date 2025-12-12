using Microsoft.EntityFrameworkCore;

namespace School_S6.Specifications
{
    public static class SpecifactionsEvluator<T>where T : class
    {
        public static IQueryable<T> GetQuery(IQueryable<T>inputQuery,Ispecification<T>spec)
        {
            var query = inputQuery;
            if(spec.Condition != null)
            {
                query=query.Where(spec.Condition);
            }


            query = spec.Includes.Aggregate(query, (curr, next) => curr.Include(next));

        return query;
        }
    }
}
