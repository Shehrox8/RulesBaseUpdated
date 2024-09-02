using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Diet_Plan_MealsDto
    {

        public int Diet_Plan_id { get; set; }
        public int Meal_id { get; set; }
        public int Time_id { get; set; }
        public int Day_id { get; set; }
        public int Sequence_no { get; set; }
        public float Calories { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }

     
    }
}