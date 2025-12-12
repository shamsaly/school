using Microsoft.EntityFrameworkCore;
using School_S6.Data;
using School_S6.Specifications;

namespace School_S6.Generic
{
    public class GenericRpository<T> : IgenericRepository<T> where T : class
    {
        private readonly StoreDbCoontext storeDbCoontext;

        public GenericRpository(StoreDbCoontext storeDbCoontext)
        {
            this.storeDbCoontext = storeDbCoontext;
        }


        public async Task AddItem(T item)
        {
            await storeDbCoontext.AddAsync(item);
            await storeDbCoontext.SaveChangesAsync();


        }

        public async Task<IEnumerable<T>> GEtAllWithSPec(Ispecification<T> spec)
        {
            return await SpecifactionsEvluator<T>.GetQuery(storeDbCoontext.Set<T>(),spec).ToListAsync();
        }

        public async Task<T> GEtbyidWithSPec(Ispecification<T> spec)
        {
            return await SpecifactionsEvluator<T>.GetQuery(storeDbCoontext.Set<T>(), spec).FirstOrDefaultAsync();
        }

        public async Task RemoveItem(T item)
        {
            storeDbCoontext.Set<T>().Remove(item);
            await storeDbCoontext.SaveChangesAsync();
        }

        public async Task Update(T item)
        {
           storeDbCoontext.Update(item);
            await storeDbCoontext.SaveChangesAsync();
        }
    }
}
