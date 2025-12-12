using School_S6.Specifications;

namespace School_S6.Generic
{
    public interface IgenericRepository<T>where T : class

    {

        Task<IEnumerable<T>> GEtAllWithSPec(Ispecification<T>spec);
        Task<T> GEtbyidWithSPec(Ispecification<T> spec);
        Task AddItem(T item);
        Task RemoveItem(T item);
        Task Update(T item);

    }
}
