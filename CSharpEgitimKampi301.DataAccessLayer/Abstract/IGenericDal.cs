using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.DataAccessLayer.Abstract
{

    // Dal uzantısının anlamı : Data Accsess Layer dan gelir.
    // generic -> hepsini kapsayacak anlamına geliyor
    // T mutlaka Class olsun diyoruz.
    // T sırasıyla bütün entity lerimiz olacak
    public interface IGenericDal<T> where T : class
    {
        // Merkeziyetli bir işlem
        void Insert(T entity); // T sırasıyla customer, catagory, product vs. hepsi olacak
        void Update(T entity);
        void Delete(T entity);
        List<T> GetAll(); // Bütün verileri getirecek olan metod
        T GetById(int id); 


    }
}
