using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using Rule.DalEfCore.Configuration;
using Rule.Library.Utility;

namespace Rule.Library
{
    [Serializable()]
    public class MealsInfo : ReadOnlyBase<MealsInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> NameProperty =
      RegisterProperty<string?>(c => c.Name);
        [Display(Name = "Name")]
        public string? Name
        {
            get { return GetProperty(NameProperty); }
            private set { LoadProperty(NameProperty, value); }
        }

        public static readonly PropertyInfo<int?> Meal_Time_IdProperty =
      RegisterProperty<int?>(c => c.Meal_Time_Id);
        [Display(Name = "Meal Time")]
        public int? Meal_Time_Id
        {
            get { return GetProperty(Meal_Time_IdProperty); }
            private set { LoadProperty(Meal_Time_IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
        RegisterProperty<string?>(c => c.Description);
        [Display(Name = "Description")]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            private set { LoadProperty(DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<string?> TimeProperty =
        RegisterProperty<string?>(c => c.Time);
        [Display(Name = "Time")]
        public string? Time
        {
            get { return GetProperty(TimeProperty); }
            private set { LoadProperty(TimeProperty, value); }
        }

        public static readonly PropertyInfo<bool> ActiveProperty = RegisterProperty<bool>(c => c.Active);
        [Display(Name = "Active")]
        public bool Active
        {
            get { return GetProperty(ActiveProperty); }
            private set { LoadProperty(ActiveProperty, value); }
        }

        public static readonly PropertyInfo<bool> DeletedProperty = RegisterProperty<bool>(c => c.Deleted);
        [Display(Name = "Deleted")]
        public bool Deleted
        {
            get { return GetProperty(DeletedProperty); }
            private set { LoadProperty(DeletedProperty, value); }
        }

        public static readonly PropertyInfo<string?> Created_byProperty =
  RegisterProperty<string?>(c => c.Created_by);
        [Display(Name = "Created_by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            private set { LoadProperty(Created_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Created_dtProperty =
  RegisterProperty<DateTime?>(c => c.Created_dt);
        [Display(Name = "Created_dt")]
        public DateTime? Created_dt
        {
            get { return GetProperty(Created_dtProperty); }
            private set { LoadProperty(Created_dtProperty, value); }
        }

        public static readonly PropertyInfo<string?> Updated_byProperty =
  RegisterProperty<string?>(c => c.Updated_by);
        [Display(Name = "Updated_by")]
        public string? Updated_by
        {
            get { return GetProperty(Updated_byProperty); }
            private set { LoadProperty(Updated_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Updated_dtProperty =
  RegisterProperty<DateTime?>(c => c.Updated_dt);
        [Display(Name = "Updated_dt")]
        public DateTime? Updated_dt
        {
            get { return GetProperty(Updated_dtProperty); }
            private set { LoadProperty(Updated_dtProperty, value); }
        }

        public static readonly PropertyInfo<Nutrition_FactsDto> NutritionsProperty =
 RegisterProperty<Nutrition_FactsDto>(c => c.MealNutritionsFacts);
        [Display(Name = "Nutritions")]
        public Nutrition_FactsDto MealNutritionsFacts
        {
            get { return GetProperty(NutritionsProperty); }
            private set { LoadProperty(NutritionsProperty, value); }
        }

        public static readonly PropertyInfo<List<Meal_FoodItemsDto>> MealFoodItemssProperty =
RegisterProperty<List<Meal_FoodItemsDto>>(c => c.MealFoodItems);
        [Display(Name = "MealFoodItems")]
        public List<Meal_FoodItemsDto> MealFoodItems
        {
            get { return GetProperty(MealFoodItemssProperty); }
            set { LoadProperty(MealFoodItemssProperty, value); }
        }

        //declare and populate mealfooditems
        // property coma separated titles of fooditems

        public MealsInfo()
        {
            MealNutritionsFacts = new Nutrition_FactsDto();
        }

        public override string ToString()
        {
            return Id + ", " + Name;
        }

        [FetchChild]
        private async void Fetch(MealsDto item, [Inject] Meal_FoodItemsList.Factory dataPortal)
        {
            Id = item.Id;
            Name = item.Name;
            Description = item.Description;
            Active = item.Active;
            Meal_Time_Id = item.Meal_Time_Id;
            Deleted = item.Deleted;
            Time = item.Meal_Time;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            MealFoodItems = dataPortal.GetMeal_FoodItemsList(item.Id);
            MealNutritionsFacts = NutritionCalculator.CalculateNutritionFacts(MealFoodItems);

            // utility class will be called and passed mealfooditems as collection and assign it to nutrition facts of this item
        }
    }
}