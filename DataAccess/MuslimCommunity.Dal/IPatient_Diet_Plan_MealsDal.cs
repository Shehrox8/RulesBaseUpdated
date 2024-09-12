using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IPatient_Diet_Plan_MealsDal
    {
        List<Patient_Diet_Plan_MealsDto> Fetch();
        Patient_Diet_Plan_MealsDto Fetch(int id);
        List<Patient_Diet_Plan_MealsDto> FetchForMeal(int Meal_id);
        List<Patient_Diet_Plan_MealsDto> FetchForFood(int Food_id);
        List<Patient_Diet_Plan_MealsDto> FetchForDietPlan(int Patient_Diet_Plan_id);
        List<Patient_Diet_Plan_MealsDto> FetchForDay(int Day_id);
        List<Patient_Diet_Plan_MealsDto> FetchForTime(int Time_Id);


        bool Exists(int id);

        void Insert(Patient_Diet_Plan_MealsDto item);
        void Update(Patient_Diet_Plan_MealsDto item);
        void Delete(int id);
    }
}