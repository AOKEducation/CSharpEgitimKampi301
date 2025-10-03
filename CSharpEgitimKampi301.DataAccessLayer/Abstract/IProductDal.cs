using CSharpEgitimKampi301.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.DataAccessLayer.Abstract
{
    // Dal uzantısının anlamı : Data Accsess Layer dan gelir.
    public interface IProductDal:IGenericDal<Product>
    {
        List<Object> GetProductWithCategory();

    }
}
