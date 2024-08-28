using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IMeal_PlanDal
    {
        List<Meal_PlanDto> Fetch();
        Meal_PlanDto Fetch(int id);
        List<Meal_PlanDto> FetchForItem(int Item_id);
        List<Meal_PlanDto> FetchForTime(int Time_id);
        List<Meal_PlanDto> FetchForDiet_Plan(int Diet_Plan_id);
        List<Meal_PlanDto> FetchForMeal(int Diet_Plan_id, int Time_id);
        bool Exists(int id);

        void Insert(Meal_PlanDto item);
        void Update(Meal_PlanDto item);
        void Delete(int id);
    }
}