using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IProductService
{

List<Products> GetProductsByCategory(string category);
List<string> GetUniqueMonufacturer();
List<Products> GetProductsOrdersStatistic();

}
