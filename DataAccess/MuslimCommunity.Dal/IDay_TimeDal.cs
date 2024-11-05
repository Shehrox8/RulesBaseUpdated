using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IDay_TimeDal
    {
        List<Day_Meal_TimeDto> Fetch();
        List<Day_Meal_TimeDto> FetchForTime(int Time_id);
        List<Day_Meal_TimeDto> FetchForDay(int Day_id);
        List<Day_Meal_TimeDto> FetchForDayTime(int Time_id, int Day_id);
        Day_Meal_TimeDto Fetch(int Time_id, int Day_id);
        bool Exists(int Time_id, int Day_id);

        void Insert(Day_Meal_TimeDto item);
        void Update(Day_Meal_TimeDto item);
        void Delete(int Time_id, int Day_id);
    }
}