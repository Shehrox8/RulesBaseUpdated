using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Meal_FoodItemsInfo : ReadOnlyBase<Meal_FoodItemsInfo>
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

        public static readonly PropertyInfo<int> FoodItem_idProperty = RegisterProperty<int>(c => c.FoodItem_id);
        [Display(Name = "FoodItem_id")]
        public int FoodItem_id
        {
            get { return GetProperty(FoodItem_idProperty); }
            private set { LoadProperty(FoodItem_idProperty, value); }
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
        public static readonly PropertyInfo<int> Sequence_noProperty = RegisterProperty<int>(c => c.Sequence_no);
        [Display(Name = "Sequence_no")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            private set { LoadProperty(Sequence_noProperty, value); }
        }

        public static readonly PropertyInfo<double?> CaloriesProperty = RegisterProperty<double?>(c => c.Calories);
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            private set { LoadProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<int> Catagory_idProperty = RegisterProperty<int>(c => c.Catagory_id);
        [Display(Name = "Catagory_id")]
        public int Catagory_id
        {
            get { return GetProperty(Catagory_idProperty); }
            private set { LoadProperty(Catagory_idProperty, value); }
        }

        public static readonly PropertyInfo<string?> Created_byProperty =
  RegisterProperty<string?>(c => c.Created_by);
        [Display(Name = "Created_by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            private set { LoadProperty(Created_byProperty, value); }
        }

        public static readonly PropertyInfo<string?> Food_Item_NameProperty =
 RegisterProperty<string?>(c => c.Food_Item_Name);
        [Display(Name = "Food_Item_Name")]
        public string? Food_Item_Name
        {
            get { return GetProperty(Food_Item_NameProperty); }
            private set { LoadProperty(Food_Item_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Food_Item_DescriptionProperty =
 RegisterProperty<string?>(c => c.Food_Item_Description);
        [Display(Name = "Food_Item_Description")]
        public string? Food_Item_Description
        {
            get { return GetProperty(Food_Item_DescriptionProperty); }
            private set { LoadProperty(Food_Item_DescriptionProperty, value); }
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

        [FetchChild]
        private void Fetch(Meal_FoodItemsDto item)
        {

            Id = item.Id;
            Meal_id = item.Meal_id;
            FoodItem_id = item.FoodItem_id;
            Serving_Size = item.Serving_Size;
            Serving_Unit = item.Serving_Unit;
            Sequence_no = item.Sequence_no;
            Calories = item.Calories;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Food_Item_Name = item.Food_item_Name;
            Food_Item_Description = item.Food_item_Description;
            Serving_Unit_Id = item.Serving_Unit_Id;
        }
    }
}