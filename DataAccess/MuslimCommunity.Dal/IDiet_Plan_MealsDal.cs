using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IDiet_Plan_MealsDal
    {
        List<Diet_Plan_MealsDto> Fetch();
        List<Diet_Plan_MealsDto> FetchForDiet(int Diet_Plan_id);
        List<Diet_Plan_MealsDto> FetchForMeal(int Meal_id);
        List<Diet_Plan_MealsDto> FetchForTime(int Time_id);
        List<Diet_Plan_MealsDto> FetchForDay(int Day_id);
        List<Diet_Plan_MealsDto> FetchForDietPlanMeals(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id);
        Diet_Plan_MealsDto Fetch(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id);


        bool Exists(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id);

        void Insert(Diet_Plan_MealsDto item);
        void Update(Diet_Plan_MealsDto item);
        void Delete(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id);
    }
}