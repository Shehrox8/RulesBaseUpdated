using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class MealsDto
    {

        public int Id { get; set; }
        public int? Meal_Time_Id { get; set; }
        public string? Meal_Time { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        //public double? Calories { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public Nutrition_FactsDto Nutritions { get; set; }
     
    }
}