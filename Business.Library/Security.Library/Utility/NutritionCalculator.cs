using Rule.Dal;
using System.Collections.Generic;
using System.Linq;

namespace Rule.Library.Utility
{
    public static class NutritionCalculator
    {
        public static Nutrition_FactsDto CalculateNutritionFacts(IEnumerable<Meal_FoodItemsDto> mealFoodItems)
        {
            var nutritionFacts = new Nutrition_FactsDto
            {
                Calories = mealFoodItems.Sum(item => item.Calories*item.Serving_Size),
                Protein = mealFoodItems.Sum(item => item.Protein * item.Serving_Size),
                Calcium = mealFoodItems.Sum(item => item.Calcium * item.Serving_Size),
                Carbs = mealFoodItems.Sum(item => item.Carbs * item.Serving_Size),
                Cholesterol = mealFoodItems.Sum(item => item.Cholesterol * item.Serving_Size),
                VitaminC = mealFoodItems.Sum(item => item.VitaminC * item.Serving_Size),
                VitaminA = mealFoodItems.Sum(item => item.VitaminA * item.Serving_Size),
                Dietary_Fiber = mealFoodItems.Sum(item => item.Dietary_Fiber * item.Serving_Size),
                Iron = mealFoodItems.Sum(item => item.Iron * item.Serving_Size),
                Monounsaturated_Fat = mealFoodItems.Sum(item => item.Monounsaturated_Fat * item.Serving_Size),
                Polyunsaturated_Fat = mealFoodItems.Sum(item => item.Polyunsaturated_Fat * item.Serving_Size),
                Potassium = mealFoodItems.Sum(item => item.Potassium * item.Serving_Size),
                Saturated_Fat = mealFoodItems.Sum(item => item.Saturated_Fat * item.Serving_Size),
                Sodium = mealFoodItems.Sum(item => item.Sodium * item.Serving_Size),
                Sugars = mealFoodItems.Sum(item => item.Sugars * item.Serving_Size),
                Total_Fat = mealFoodItems.Sum(item => item.Total_Fat * item.Serving_Size),
                Trans_Fat = mealFoodItems.Sum(item => item.Trans_Fat * item.Serving_Size),
                Titles = string.Join(", ", mealFoodItems.Select(item => item.Food_item_Name)),

                // Assign unit IDs directly from Meal_FoodItemsDto properties
                Calories_Unit_Id = mealFoodItems.FirstOrDefault()?.Calories_Unit_Id,
                Carb_Unit_Id = mealFoodItems.FirstOrDefault()?.Carb_Unit_Id,
                Calcium_Unit_Id = mealFoodItems.FirstOrDefault()?.Calcium_Unit_Id,
                Cholesterol_Unit_Id = mealFoodItems.FirstOrDefault()?.Cholesterol_Unit_Id,
                Dietary_Fiber_Unit_Id = mealFoodItems.FirstOrDefault()?.Dietary_Fiber_Unit_Id,
                Saturated_Fat_Unit_Id = mealFoodItems.FirstOrDefault()?.Saturated_Fat_Unit_Id,
                Polyunsaturated_Fat_Unit_Id = mealFoodItems.FirstOrDefault()?.Polyunsaturated_Fat_Unit_Id,
                Monounsaturated_Fat_Unit_Id = mealFoodItems.FirstOrDefault()?.Monounsaturated_Fat_Unit_Id,
                Trans_Fat_Unit_Id = mealFoodItems.FirstOrDefault()?.Trans_Fat_Unit_Id,
                Total_Fat_Unit_Id = mealFoodItems.FirstOrDefault()?.Total_Fat_Unit_Id,
                Iron_Unit_Id = mealFoodItems.FirstOrDefault()?.Iron_Unit_Id,
                Potassium_Unit_Id = mealFoodItems.FirstOrDefault()?.Potassium_Unit_Id,
                Protein_Unit_Id = mealFoodItems.FirstOrDefault()?.Protein_Unit_Id,
                Sugars_Unit_Id = mealFoodItems.FirstOrDefault()?.Sugars_Unit_Id,
                Sodium_Unit_Id = mealFoodItems.FirstOrDefault()?.Sodium_Unit_Id,
                VitaminA_Unit_Id = mealFoodItems.FirstOrDefault()?.VitaminA_Unit_Id,
                VitaminC_Unit_Id = mealFoodItems.FirstOrDefault()?.VitaminC_Unit_Id
            };

            return nutritionFacts;
        }
    }
}
