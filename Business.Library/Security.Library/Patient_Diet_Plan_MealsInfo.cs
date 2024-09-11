using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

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

        public static readonly PropertyInfo<float> Serving_SizeProperty = RegisterProperty<float>(c => c.Serving_Size);
        [Display(Name = "Serving_Size")]
        public float Serving_Size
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
        }
    }
}