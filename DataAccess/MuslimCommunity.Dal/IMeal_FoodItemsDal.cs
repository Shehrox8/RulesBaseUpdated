using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IMeal_FoodItemsDal
    {
        List<Meal_FoodItemsDto> Fetch();
        Meal_FoodItemsDto Fetch(int id);

        bool Exists(int id);

        void Insert(Meal_FoodItemsDto item);
        void Update(Meal_FoodItemsDto item);
        void Delete(int id);
    }
}