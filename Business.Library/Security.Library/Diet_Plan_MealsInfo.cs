using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Diet_Plan_MealsInfo : ReadOnlyBase<Diet_Plan_MealsInfo>
    {

        public static readonly PropertyInfo<int> Diet_Plan_idProperty = RegisterProperty<int>(c => c.Diet_Plan_id);
        [Display(Name = "Diet_Plan_id")]
        public int Diet_Plan_id
        {
            get { return GetProperty(Diet_Plan_idProperty); }
            private set { LoadProperty(Diet_Plan_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Meal_idProperty = RegisterProperty<int>(c => c.Meal_id);
        [Display(Name = "Meal_id")]
        public int Meal_id
        {
            get { return GetProperty(Meal_idProperty); }
            private set { LoadProperty(Meal_idProperty, value); }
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
        [Display(Name = "Meal Name")]
        public string? Meal_Name
        {
            get { return GetProperty(Meal_NameProperty); }
            private set { LoadProperty(Meal_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Meal_DescriptionProperty =
 RegisterProperty<string?>(c => c.Meal_Description);
        [Display(Name = "Meal Description")]
        public string? Meal_Description
        {
            get { return GetProperty(Meal_DescriptionProperty); }
            private set { LoadProperty(Meal_DescriptionProperty, value); }
        }
        public static readonly PropertyInfo<string?> TimeProperty =
RegisterProperty<string?>(c => c.Time);
        [Display(Name = "Time")]
        public string? Time
        {
            get { return GetProperty(TimeProperty); }
            private set { LoadProperty(TimeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Day_NameProperty =
RegisterProperty<string?>(c => c.Day_Name);
        [Display(Name = "Day Name")]
        public string? Day_Name
        {
            get { return GetProperty(Day_NameProperty); }
            private set { LoadProperty(Day_NameProperty, value); }
        }

        public static readonly PropertyInfo<MealsEdit> MealProperty =
RegisterProperty<MealsEdit>(c => c.Meal);
        [Display(Name = "Meal")]
        public MealsEdit Meal
        {
            get { return GetProperty(MealProperty); }
            private set { LoadProperty(MealProperty, value); }
        }

        [FetchChild]
        private void Fetch(Diet_Plan_MealsDto item, [Inject] IChildDataPortal<MealsEdit> childDataPortal)
        {
            Diet_Plan_id = item.Diet_Plan_id;
            Meal_id = item.Meal_id;
            Time_id = item.Time_id;
            Day_id = item.Day_id;
            Sequence_no = item.Sequence_no;
            Calories = item.Calories;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Meal_Description = item.Meal_Description;
            Meal_Name = item.Meal_Name;
            Time = item.Time;
            Day_Name = item.Day_Name;
            Meal = childDataPortal.FetchChild(Meal_id);
        }
    }
}