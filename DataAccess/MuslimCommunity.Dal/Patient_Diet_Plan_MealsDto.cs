using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Patient_Diet_Plan_MealsDto
    {

        public int Id { get; set; }
        public int Meal_id { get; set; }
        public int Food_Item_id { get; set; }
        public int Patient_Diet_Plan_id { get; set; }
        public int Day_id { get; set; }
        public float Serving_Size { get; set; }
        public string? Serving_Unit { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }

     
    }
}