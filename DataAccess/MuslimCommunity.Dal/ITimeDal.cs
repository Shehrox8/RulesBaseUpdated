using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface ITimeDal
    {
        List<Meal_TimeDto> Fetch();
        Meal_TimeDto Fetch(int id);
        List<Meal_TimeDto> FetchForName(string Name);
        bool Exists(int id);

        void Insert(Meal_TimeDto item);
        void Update(Meal_TimeDto item);
        void Delete(int id);
    }
}