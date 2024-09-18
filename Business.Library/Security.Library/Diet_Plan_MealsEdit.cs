using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using Csla;
using System.ComponentModel;
using System.Threading.Tasks;
using Security.BusinessLibrary.CslaBaseTypes;
using Newtonsoft.Json;

using Rule.Dal;
using Csla.DataPortalClient;

using Csla.Rules;
using Utility.Library;
using Rule.DalEfCore;
using Rule.DalEfCore.Configuration;

namespace Rule.Library
{
    [Serializable()]
    public class Diet_Plan_MealsEdit : CslaBaseTypes.BusinessBase<Diet_Plan_MealsEdit>
    {
        public static readonly PropertyInfo<byte[]> TimeStampProperty =
          RegisterProperty<byte[]>(nameof(TimeStamp));
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public byte[] TimeStamp
        {
            get { return GetProperty(TimeStampProperty); }
            set { SetProperty(TimeStampProperty, value); }
        }

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = " Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { SetProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Diet_Plan_idProperty =
RegisterProperty<int>(nameof(Diet_Plan_id));
        [Display(Name = "Diet_Plan_id")]
        public int Diet_Plan_id
        {
            get { return GetProperty(Diet_Plan_idProperty); }
            set { SetProperty(Diet_Plan_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Meal_idProperty =
RegisterProperty<int>(nameof(Meal_id));
        [Display(Name = "Meal_id")]
        public int Meal_id
        {
            get { return GetProperty(Meal_idProperty); }
            set { SetProperty(Meal_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Time_idProperty =
RegisterProperty<int>(nameof(Time_id));
        [Display(Name = "Time_id")]
        public int Time_id
        {
            get { return GetProperty(Time_idProperty); }
            set { SetProperty(Time_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Day_idProperty =
RegisterProperty<int>(nameof(Day_id));
        [Display(Name = "Day_id")]
        public int Day_id
        {
            get { return GetProperty(Day_idProperty); }
            set { SetProperty(Day_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Sequence_noProperty =
RegisterProperty<int>(nameof(Sequence_no));
        [Display(Name = "Sequence_no")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            set { SetProperty(Sequence_noProperty, value); }
        }

        public static readonly PropertyInfo<double?> CaloriesProperty =
RegisterProperty<double?>(nameof(Calories));
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            set { SetProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<string?> Created_byProperty =
  RegisterProperty<string?>(nameof(Created_by));
        [Display(Name = "Created_by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            set { SetProperty(Created_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Created_dtProperty =
RegisterProperty<DateTime?>(nameof(Created_dt));
        [Display(Name = "Created_dt")]
        public DateTime? Created_dt
        {
            get { return GetProperty(Created_dtProperty); }
            set { SetProperty(Created_dtProperty, value); }
        }

        public static readonly PropertyInfo<string?> Updated_byProperty =
RegisterProperty<string?>(nameof(Updated_by));
        [Display(Name = "Updated_by")]
        public string? Updated_by
        {
            get { return GetProperty(Updated_byProperty); }
            set { SetProperty(Updated_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Updated_dtProperty =
RegisterProperty<DateTime?>(nameof(Updated_dt));
        [Display(Name = "Updated_dt")]
        public DateTime? Updated_dt
        {
            get { return GetProperty(Updated_dtProperty); }
            set { SetProperty(Updated_dtProperty, value); }
        }


        //public override string ToString()
        //{
        //    return Id + ": " + Description;
        //}

        public class Factory
        {
            private IDataPortal<Diet_Plan_MealsEdit> _dataPortal;

            public Factory(IDataPortal<Diet_Plan_MealsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Diet_Plan_MealsEdit> NewDiet_Plan_MealsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Diet_Plan_MealsEdit> GetDiet_Plan_MealsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Diet_Plan_MealsEdit NewDiet_Plan_Meals()
            {
                return _dataPortal.Create();
            }

            public Diet_Plan_MealsEdit GetDiet_Plan_Meals(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteDiet_Plan_MealsAsync(int p_Id)
            {
                POJO model = new POJO();
                try
                {
                    await _dataPortal.DeleteAsync(p_Id);
                    model.Flag = true;
                    model.Message = "Has been Deleted.";
                }
                catch (Exception ex)
                {
                    model.Flag = false;
                    model.Message = ex.ToString();
                }
                return model;
            }
        }

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            //BusinessRules.AddRule(new Csla.Diet_Plan_Meals.CommonDiet_Plan_Meals.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Diet_Plan_Meals.CommonDiet_Plan_Meals.IsInRole(
                   Csla.Diet_Plan_Meals.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Diet_Plan_MealsManager"));
              BusinessRules.AddRule(new Csla.Diet_Plan_Meals.CommonDiet_Plan_Meals.IsInRole(
                 Csla.Diet_Plan_Meals.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Diet_Plan_MealsManager));
               BusinessRules.AddRule(new Csla.Diet_Plan_Meals.CommonDiet_Plan_Meals.IsInRole(
                 Csla.Diet_Plan_Meals.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Diet_Plan_MealsManager));
               BusinessRules.AddRule(new Csla.Diet_Plan_Meals.CommonDiet_Plan_Meals.IsInRole(
                 Csla.Diet_Plan_Meals.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.Diet_Plan_MealsManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Diet_Plan_MealsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Diet_Plan_MealsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationDiet_Plan_Meals([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Diet_Plan_MealsEdit>("Diet_Plan_Meals");
            /*Csla.Diet_Plan_Meals.BusinessRules.AddRule(
              typeof(Diet_Plan_MealsEdit), 
              new Csla.Diet_Plan_Meals.CommonDiet_Plan_Meals.IsInRole(
                Csla.Diet_Plan_Meals.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Diet_Plan_Meals.BusinessRules.AddRule(typeof(Diet_Plan_MealsEdit), 
              new Csla.Diet_Plan_Meals.CommonDiet_Plan_Meals.IsInRole(Csla.Diet_Plan_Meals.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Diet_Plan_Meals.BusinessRules.AddRule(typeof(Diet_Plan_MealsEdit), 
              new Csla.Diet_Plan_Meals.CommonDiet_Plan_Meals.IsInRole(Csla.Diet_Plan_Meals.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Diet_Plan_MealsResources)
             {
               BusinessRules.CheckRules(ResourcesProperty);
               OnPropertyChanged(ResourcesProperty);
             }*/
            base.OnChildChanged(e);
        }

        private class NoDuplicateResource : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (Diet_Plan_MealsEdit)context.Target;
                /*foreach (var item in target.Resources)
                {
                  var count = target.Resources.Count(r => r.ResourceId == item.ResourceId);
                  if (count > 1)
                  {
                    context.AddErrorResult("Duplicate resources not allowed");
                    return;
                  }
                }*/
            }
        }

        private class StartDateGTEndDate : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (Diet_Plan_MealsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Diet_Plan_MealsEdit> NewDiet_Plan_MealsAsync()
         {
           return await DataPortal.CreateAsync<Diet_Plan_MealsEdit>();
         }

         public async static Task<Diet_Plan_MealsEdit> GetDiet_Plan_MealsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Diet_Plan_MealsEdit>(P_Id);
         }

         public static Diet_Plan_MealsEdit NewDiet_Plan_Meals()
         {
           return DataPortal.Create<Diet_Plan_MealsEdit>();
         }

         public static Diet_Plan_MealsEdit GetDiet_Plan_Meals(int p_Id)
         {
           return DataPortal.Fetch<Diet_Plan_MealsEdit>(p_Id);
         }

         public static async Task<POJO> DeleteDiet_Plan_MealsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Diet_Plan_MealsEdit>(p_Id);
                     model.Flag = true;
                     model.Message = "Has been Deleted.";
                 }
                 catch (Exception ex)
                 {
                     model.Flag = false;
                     model.Message = ex.ToString();
                 }
                 return model;
             }

         public static async Task<bool> ExistsAsync(int id)
         {
           var cmd = await DataPortal.CreateAsync<Diet_Plan_MealsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Diet_Plan_MealsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Diet_Plan_Meals_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Diet_Plan_MealsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id, [Inject] IDiet_Plan_MealsDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                var data = dal.Fetch(Diet_Plan_id, Meal_id, Time_id, Day_id);
                using (BypassPropertyChecks)
                {
                    Diet_Plan_id = data.Diet_Plan_id;
                    Meal_id = data.Meal_id;
                    Time_id = data.Time_id;
                    Day_id = data.Day_id;
                    Sequence_no = data.Sequence_no;
                    Calories = data.Calories;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IDiet_Plan_MealsDal dal, [Inject] IMeal_FoodItemsDal meal_FoodItemsDal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Diet_Plan_MealsDto
                    {
                        Diet_Plan_id = Diet_Plan_id,
                        Meal_id = Meal_id,
                        Time_id = Time_id,
                        Day_id = Day_id,
                        Sequence_no = Sequence_no,
                        Calories = Calories,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                    };
                    var Meal_foodItems = meal_FoodItemsDal.FetchForMeal(Meal_id);
                    double tempCalories = 0.0;
                    foreach (var meal in Meal_foodItems) {
                        tempCalories += Convert.ToDouble(meal.Calories);
                            }
                    Calories = tempCalories;
                    dal.Insert(item);
                    //TimeStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(this);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Inserting: " + ex.Message);
            }
        }

        [Update]
        private void Update([Inject] IDiet_Plan_MealsDal dal, [Inject] IMeal_FoodItemsDal meal_FoodItemsDal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Diet_Plan_MealsDto
                    {
                        Diet_Plan_id = Diet_Plan_id,
                        Meal_id= Meal_id,
                        Time_id=Time_id,
                        Day_id = Day_id,
                        Sequence_no = Sequence_no,
                        Calories= Calories,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,

                        // LastChanged = this.TimeStamp
                    };
                    var Meal_foodItems = meal_FoodItemsDal.FetchForMeal(Meal_id);
                    double tempCalories = 0.0;
                    foreach (var meal in Meal_foodItems)
                    {
                        tempCalories += Convert.ToDouble(meal.Calories);
                    }
                    Calories = tempCalories;
                    dal.Update(item);
                    //  TimeStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IDiet_Plan_MealsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    //  Resources.Clear();
                    FieldManager.UpdateChildren(this);
                    Delete(Diet_Plan_id, Meal_id, Time_id, Day_id, dal);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }

        [Delete]
        private void Delete(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id, [Inject] IDiet_Plan_MealsDal dal)
        {
            try
            {
                dal.Delete(Diet_Plan_id, Meal_id, Time_id, Day_id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }
    }
}