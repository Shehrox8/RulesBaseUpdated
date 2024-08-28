using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Meal_PlanInfo : ReadOnlyBase<Meal_PlanInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Item_idProperty = RegisterProperty<int>(c => c.Item_id);
        [Display(Name = "Item_id")]
        public int Item_id
        {
            get { return GetProperty(Item_idProperty); }
            private set { LoadProperty(Item_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Time_idProperty = RegisterProperty<int>(c => c.Time_id);
        [Display(Name = "Time_id")]
        public int Time_id
        {
            get { return GetProperty(Time_idProperty); }
            private set { LoadProperty(Time_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Day_idProperty = RegisterProperty<int>(c => c.Day_id);
        [Display(Name = "Day_id")]
        public int Day_id
        {
            get { return GetProperty(Day_idProperty); }
            private set { LoadProperty(Day_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Diet_Plan_idProperty = RegisterProperty<int>(c => c.Diet_Plan_id);
        [Display(Name = "Diet_Plan_id")]
        public int Diet_Plan_id
        {
            get { return GetProperty(Diet_Plan_idProperty); }
            private set { LoadProperty(Diet_Plan_idProperty, value); }
        }

        public static readonly PropertyInfo<int> QuantityProperty = RegisterProperty<int>(c => c.Quantity);
        [Display(Name = "Quantity")]
        public int Quantity
        {
            get { return GetProperty(QuantityProperty); }
            private set { LoadProperty(QuantityProperty, value); }
        }

        public static readonly PropertyInfo<int> UnitProperty = RegisterProperty<int>(c => c.Unit);
        [Display(Name = "Unit")]
        public int Unit
        {
            get { return GetProperty(UnitProperty); }
            private set { LoadProperty(UnitProperty, value); }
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
        private void Fetch(Meal_PlanDto item)
        {

            Id = item.Id;
            Item_id = item.Item_id;
            Time_id = item.Time_id;
            Day_id = item.Day_id;
            Diet_Plan_id = item.Diet_Plan_id;
            Quantity = item.Quantity;
            Unit = item.Unit;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
        }
    }
}