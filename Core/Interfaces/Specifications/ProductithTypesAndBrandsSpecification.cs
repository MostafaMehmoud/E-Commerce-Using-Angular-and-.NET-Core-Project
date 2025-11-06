using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.Specifications
{
    public class ProductithTypesAndBrandsSpecification : BaseSpecification<Product>
    {
        public ProductithTypesAndBrandsSpecification() 
        {
            AddIncludes(p => p.Brand);
            AddIncludes(p => p.Type);
        }
        public ProductithTypesAndBrandsSpecification(int id): base(p => p.Id == id)
        {
            AddIncludes(p => p.Brand);
            AddIncludes(p => p.Type);
        }
    }
}
