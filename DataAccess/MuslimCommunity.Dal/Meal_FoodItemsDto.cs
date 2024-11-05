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
        public string? Meal_Name { get; set; }
        public int FoodItem_id { get; set; }
        public double Serving_Size { get; set; }
        public string? Serving_Unit { get; set; }
        public int? Serving_Unit_Id { get; set; }
        public int Sequence_no { get; set; }
        public string? Created_by { get; set; }
        public string? Food_item_Name { get; set; }
        public string? Food_item_Description { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public double? Carbs { get; set; }
        public int? Carb_Unit_Id { get; set; }
        public double? Calcium { get; set; }
        public int? Calcium_Unit_Id { get; set; }
        public double? Cholesterol { get; set; }
        public int? Cholesterol_Unit_Id { get; set; }
        public double? Dietary_Fiber { get; set; }
        public int? Dietary_Fiber_Unit_Id { get; set; }
        public double? Saturated_Fat { get; set; }
        public int? Saturated_Fat_Unit_Id { get; set; }
        public double? Polyunsaturated_Fat { get; set; }
        public int? Polyunsaturated_Fat_Unit_Id { get; set; }
        public double? Monounsaturated_Fat { get; set; }
        public int? Monounsaturated_Fat_Unit_Id { get; set; }
        public double? Trans_Fat { get; set; }
        public int? Trans_Fat_Unit_Id { get; set; }

        public double? Total_Fat { get; set; }
        public int? Total_Fat_Unit_Id { get; set; }

        public double? Iron { get; set; }
        public int? Iron_Unit_Id { get; set; }

        public double? Potassium { get; set; }
        public int? Potassium_Unit_Id { get; set; }

        public double? Protein { get; set; }
        public int? Protein_Unit_Id { get; set; }

        public double? Sugars { get; set; }
        public int? Sugars_Unit_Id { get; set; }

        public double? Sodium { get; set; }
        public int? Sodium_Unit_Id { get; set; }

        public double? VitaminA { get; set; }
        public int? VitaminA_Unit_Id { get; set; }

        public double? VitaminC { get; set; }
        public int? VitaminC_Unit_Id { get; set; }

        public double? Calories { get; set; }
        public int? Calories_Unit_Id { get; set; }

    }
}