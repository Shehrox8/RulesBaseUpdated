using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IFood_ItemDal
    {
        List<Food_ItemDto> Fetch();
        Food_ItemDto Fetch(int id);
        Food_ItemDto FetchCalories(int id);
        List<Food_ItemDto> FetchForName(string Name);

        bool Exists(int id);

        void Insert(Food_ItemDto item);
        void Update(Food_ItemDto item);
        void Delete(int id);
    }
}