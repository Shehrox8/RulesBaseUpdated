using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.Library
{
    [Serializable()]
    public class Patient_Diet_Plan_MealsInfo : ReadOnlyBase<Patient_Diet_Plan_MealsInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Meal_idProperty = RegisterProperty<int>(c => c.Meal_id);
        [Display(Name = "Meal_id")]
        public int Meal_id
        {
            get { return GetProperty(Meal_idProperty); }
            private set { LoadProperty(Meal_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Food_Item_idProperty = RegisterProperty<int>(c => c.Food_Item_id);
        [Display(Name = "Food_Item_id")]
        public int Food_Item_id
        {
            get { return GetProperty(Food_Item_idProperty); }
            private set { LoadProperty(Food_Item_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Patient_Diet_Plan_idProperty = RegisterProperty<int>(c => c.Patient_Diet_Plan_id);
        [Display(Name = "Patient_Diet_Plan_id")]
        public int Patient_Diet_Plan_id
        {
            get { return GetProperty(Patient_Diet_Plan_idProperty); }
            private set { LoadProperty(Patient_Diet_Plan_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Day_idProperty = RegisterProperty<int>(c => c.Day_id);
        [Display(Name = "Day_id")]
        public int Day_id
        {
            get { return GetProperty(Day_idProperty); }
            private set { LoadProperty(Day_idProperty, value); }
        }

        public static readonly PropertyInfo<double?> Serving_SizeProperty = RegisterProperty<double?>(c => c.Serving_Size);
        [Display(Name = "Serving_Size")]
        public double? Serving_Size
        {
            get { return GetProperty(Serving_SizeProperty); }
            private set { LoadProperty(Serving_SizeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Serving_UnitProperty =
      RegisterProperty<string?>(c => c.Serving_Unit);
        [Display(Name = "Serving_Unit")]
        public string? Serving_Unit
        {
            get { return GetProperty(Serving_UnitProperty); }
            private set { LoadProperty(Serving_UnitProperty, value); }
        }
        public static readonly PropertyInfo<int?> Serving_Unit_IdProperty =
RegisterProperty<int?>(nameof(Serving_Unit_Id));
        [Display(Name = "Serving_Unit_Id")]
        public int? Serving_Unit_Id
        {
            get { return GetProperty(Serving_Unit_IdProperty); }
            private set { LoadProperty(Serving_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<int?> Time_IdProperty = RegisterProperty<int?>(c => c.Time_Id);
        [Display(Name = "Time_Id")]
        public int? Time_Id
        {
            get { return GetProperty(Time_IdProperty); }
            private set { LoadProperty(Time_IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> Time_NameProperty =
     RegisterProperty<string?>(c => c.Time_Name);
        [Display(Name = "Time_Name")]
        public string? Time_Name
        {
            get { return GetProperty(Time_NameProperty); }
            private set { LoadProperty(Time_NameProperty, value); }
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

        public static readonly PropertyInfo<string?> Meal_NameProperty =
 RegisterProperty<string?>(c => c.Meal_Name);
        [Display(Name = "Meal_Name")]
        public string? Meal_Name
        {
            get { return GetProperty(Meal_NameProperty); }
            private set { LoadProperty(Meal_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Food_Item_NameProperty =
RegisterProperty<string?>(c => c.Food_Item_Name);
        [Display(Name = "FoodItem Name")]
        public string? Food_Item_Name
        {
            get { return GetProperty(Food_Item_NameProperty); }
            private set { LoadProperty(Food_Item_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Meal_DescriptionProperty =
 RegisterProperty<string?>(c => c.Meal_Description);
        [Display(Name = "Meal_Description")]
        public string? Meal_Description
        {
            get { return GetProperty(Meal_DescriptionProperty); }
            private set { LoadProperty(Meal_DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<double?> CaloriesProperty =
 RegisterProperty<double?>(c => c.Calories);
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            private set { LoadProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<string?> Day_NameProperty =
 RegisterProperty<string?>(c => c.Day_Name);
        [Display(Name = "Day_Name")]
        public string? Day_Name
        {
            get { return GetProperty(Day_NameProperty); }
            private set { LoadProperty(Day_NameProperty, value); }
        }

        public static readonly PropertyInfo<int?> Sequence_NoProperty =
 RegisterProperty<int?>(c => c.Sequence_No);
        [Display(Name = "Sequence_No")]
        public int? Sequence_No
        {
            get { return GetProperty(Sequence_NoProperty); }
            private set { LoadProperty(Sequence_NoProperty, value); }
        }



        public static readonly PropertyInfo<List<Meal_FoodItemsDto>> Food_ItemProperty =
RegisterProperty<List<Meal_FoodItemsDto>>(c => c.Food_Item);
        [Display(Name = " Food_Item_Description")]
        public List<Meal_FoodItemsDto> Food_Item
        {
            get { return GetProperty(Food_ItemProperty); }
            private set { LoadProperty(Food_ItemProperty, value); }
        }



        [FetchChild]
        private void Fetch(Patient_Diet_Plan_MealsDto item)
        {

            Id = item.Id;
            Meal_id = item.Meal_id;
            Food_Item_id = item.Food_Item_id;
            Patient_Diet_Plan_id = item.Patient_Diet_Plan_id;
            Day_id = item.Day_id;
            Serving_Size = item.Serving_Size;
            Serving_Unit = item.Serving_Unit;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Meal_Name = item.Meal_Name;
            Meal_Description = item.Meal_Description;
            Calories = item.Calories;
            Day_Name = item.Day_Name;
            Time_Id = item.Time_Id;
           Time_Name = item.Time_Name;
            //Food_Item = item.Food_Items;
            Food_Item_Name = item.Food_Item_Name;
            Sequence_No = item.Sequence_No;
            Serving_Unit_Id = item.Serving_Unit_Id;
        }
    }
}