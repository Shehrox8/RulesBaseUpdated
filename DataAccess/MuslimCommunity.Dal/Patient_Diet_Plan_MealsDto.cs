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
        public double? Serving_Size { get; set; }
        public string? Serving_Unit { get; set; }
        public int? Serving_Unit_Id { get; set; }
        public string? Created_by { get; set; }
        public string? Meal_Name { get; set; }
        public string? Food_Item_Name { get; set; }
        public string? Meal_Description { get; set; }
        public double? Calories { get; set; }
        public string? Day_Name { get; set; }
        public string? FoodItem_Name { get; set; }
        public string? FoodItem_Description { get; set; }
        public int? Time_Id { get; set; }
        public string? Time_Name { get; set; }
        public int? Sequence_No { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        //public List<Meal_FoodItemsDto> Food_Items { get; set; }
       


    }
}