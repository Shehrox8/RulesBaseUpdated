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
        public int? Standard_Unit_Id { get; set; }
        public int? User_Friendly_Quantity { get; set; }
        public string? User_Friendly_Unit { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public bool? Active { get; set; }
        public double? Carbs { get; set; }
        public int? CarbUnitId { get; set; }
        public double? Calcium { get; set; }
        public int? CalciumUnitId { get; set; }
        public double? Cholesterol { get; set; }
        public int? CholesterolUnitId { get; set; }
        public double? DietaryFiber { get; set; }
        public int? DietaryFiberUnitId { get; set; }
        public double? SaturatedFat { get; set; }
        public int? SaturatedFatUnitId { get; set; }
        public double? PolyunsaturatedFat { get; set; }
        public int? PolyunsaturatedFatUnitId { get; set; }
        public double? MonounsaturatedFat { get; set; }
        public int? MonounsaturatedFatUnitId { get; set; }
        public double? TransFat { get; set; }
        public int? TransFatUnitId { get; set; }

        public double? TotalFat { get; set; }
        public int? TotalFatUnitId { get; set; }

        public double? Iron { get; set; }
        public int? IronUnitId { get; set; }

        public double? Potassium { get; set; }
        public int? PotassiumUnitId { get; set; }

        public double? Protein { get; set; }
        public int? ProteinUnitId { get; set; }

        public double? Sugars { get; set; }
        public int? SugarsUnitId { get; set; }

        public double? Sodium { get; set; }
        public int? SodiumUnitId { get; set; }

        public double? VitaminA { get; set; }
        public int? VitaminAUnitId { get; set; }

        public double? VitaminC { get; set; }
        public int? VitaminCUnitId { get; set; }

        public double? Calories { get; set; }
        public int? CaloriesUnitId { get; set; }

    }
}