using System.Data;

namespace MediBook
{
    internal interface ICrud<T>
    {
        DataTable GetAll();

        void Add(T item);

        bool Update(T item);

        bool Delete(int id);
    }
}