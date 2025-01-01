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
        public double? Standard_Quantity { get; set; }
        public string? Standard_Unit { get; set; }
        public int? Standard_Unit_Id { get; set; }
        public int? Category_Id { get; set; }
        public double? User_Friendly_Quantity { get; set; }
        public string? User_Friendly_Unit { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public bool Active { get; set; }
        //public double? Carbs { get; set; }
        //public int? Carb_Unit_Id { get; set; }
        //public double? Calcium { get; set; }
        //public int? Calcium_Unit_Id { get; set; }
        //public double? Cholesterol { get; set; }
        //public int? Cholesterol_Unit_Id { get; set; }
        //public double? Dietary_Fiber { get; set; }
        //public int? Dietary_Fiber_Unit_Id { get; set; }
        //public double? Saturated_Fat { get; set; }
        //public int? Saturated_Fat_Unit_Id { get; set; }
        //public double? Polyunsaturated_Fat { get; set; }
        //public int? Polyunsaturated_Fat_Unit_Id { get; set; }
        //public double? Monounsaturated_Fat { get; set; }
        //public int? Monounsaturated_Fat_Unit_Id { get; set; }
        //public double? Trans_Fat { get; set; }
        //public int? Trans_Fat_Unit_Id { get; set; }

        //public double? Total_Fat { get; set; }
        //public int? Total_Fat_Unit_Id { get; set; }

        //public double? Iron { get; set; }
        //public int? Iron_Unit_Id { get; set; }

        //public double? Potassium { get; set; }
        //public int? Potassium_Unit_Id { get; set; }

        //public double? Protein { get; set; }
        //public int? Protein_Unit_Id { get; set; }

        //public double? Sugars { get; set; }
        //public int? Sugars_Unit_Id { get; set; }

        //public double? Sodium { get; set; }
        //public int? Sodium_Unit_Id { get; set; }

        //public double? VitaminA { get; set; }
        //public int? VitaminA_Unit_Id { get; set; }

        //public double? VitaminC { get; set; }
        //public int? VitaminC_Unit_Id { get; set; }

        //public double? Calories { get; set; }
        //public int? Calories_Unit_Id { get; set; }

        public Nutrition_FactsDto? Nutritions { get; set; }

    }
}