using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IFood_ItemDal
    {
        List<Food_ItemDto> Fetch();
        List<Food_ItemDto> FetchPaginated( int pageSize, int currentPage, ref int totalCount);
        Food_ItemDto Fetch(int id);
        Food_ItemDto FetchCalories(int id);
        List<Food_ItemDto> FetchForName(string Name);
        List<Food_ItemDto> FetchForCategoryId(int CategoryId);
        List<Food_ItemDto> FetchForNamePaginated(string Name, int pageSize, int currentPage, ref int totalCount);

        bool Exists(int id);

        void Insert(Food_ItemDto item);
        void Update(Food_ItemDto item);
        void Delete(int id);
    }
}