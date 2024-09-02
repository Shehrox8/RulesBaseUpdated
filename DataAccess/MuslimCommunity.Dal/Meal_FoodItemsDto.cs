using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Meal_FoodItemsDto
    {

        public int Id { get; set; }
        public int Meal_id { get; set; }
        public int FoodItem_id { get; set; }
        public float Serving_Size { get; set; }
        public string? Serving_Unit { get; set; }
        public int Sequence_no { get; set; }
        public float Calories { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }

     
    }
}