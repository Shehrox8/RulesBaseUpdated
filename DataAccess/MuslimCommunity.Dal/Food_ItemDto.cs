using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Food_ItemDto
    {

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Standard_Quantity { get; set; }
        public string? Standard_Unit { get; set; }
        public int? User_Friendly_Quantity { get; set; }
        public string? User_Friendly_Unit { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public string? Calories { get; set; }
        public bool? Active { get; set; }
        public Nutrition_FactsDto? NutritionFacts { get; set; }





    }
}