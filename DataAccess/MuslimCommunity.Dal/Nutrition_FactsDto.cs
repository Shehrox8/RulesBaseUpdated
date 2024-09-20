using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Nutrition_FactsDto
    {

        public int Id { get; set; }
        public int Food_id { get; set; }
        public string? Carbs { get; set; }
        public string? Calcium { get; set; }
        public string? Cholesterol { get; set; }
        public string? Dietary_Fiber { get; set; }
        public string? Saturated_Fat { get; set; }
        public string? Polyunsaturated_Fat { get; set; }
        public string? Monounsaturated_Fat { get; set; }
        public string? Trans_Fat { get; set; }
        public string? Total_Fat { get; set; }
        public string? Iron { get; set; }
        public string? Potassium { get; set; }
        public string? Protein { get; set; }
        public string? Sugars { get; set; }
        public string? Sodium { get; set; }
        public string? VitaminA { get; set; }
        public string? VitaminC { get; set; }
        public string? Calories { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }

     
    }
}