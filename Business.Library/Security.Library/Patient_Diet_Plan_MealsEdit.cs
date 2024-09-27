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

namespace Rule.Library
{
    [Serializable()]
    public class Patient_Diet_Plan_MealsEdit : CslaBaseTypes.BusinessBase<Patient_Diet_Plan_MealsEdit>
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

        public static readonly PropertyInfo<int> Meal_idProperty =
RegisterProperty<int>(nameof(Meal_id));
        [Display(Name = "Meal_id")]
        public int Meal_id
        {
            get { return GetProperty(Meal_idProperty); }
            set { SetProperty(Meal_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Food_Item_idProperty =
RegisterProperty<int>(nameof(Food_Item_id));
        [Display(Name = "Food_Item_id")]
        public int Food_Item_id
        {
            get { return GetProperty(Food_Item_idProperty); }
            set { SetProperty(Food_Item_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Patient_Diet_Plan_idProperty =
RegisterProperty<int>(nameof(Patient_Diet_Plan_id));
        [Display(Name = "Patient_Diet_Plan_id")]
        public int Patient_Diet_Plan_id
        {
            get { return GetProperty(Patient_Diet_Plan_idProperty); }
            set { SetProperty(Patient_Diet_Plan_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Day_idProperty =
RegisterProperty<int>(nameof(Day_id));
        [Display(Name = "Day_id")]
        public int Day_id
        {
            get { return GetProperty(Day_idProperty); }
            set { SetProperty(Day_idProperty, value); }
        }

        public static readonly PropertyInfo<int?> Time_idProperty =
RegisterProperty<int?>(nameof(Time_id));
        [Display(Name = "Day_id")]
        public int? Time_id
        {
            get { return GetProperty(Time_idProperty); }
            set { SetProperty(Time_idProperty, value); }
        }

        public static readonly PropertyInfo<double?> Serving_SizeProperty =
RegisterProperty<double?>(nameof(Serving_Size));
        [Display(Name = "Serving_Size")]
        public double? Serving_Size
        {
            get { return GetProperty(Serving_SizeProperty); }
            set { SetProperty(Serving_SizeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Serving_UnitProperty =
RegisterProperty<string?>(nameof(Serving_Unit));
        [Display(Name = "Serving_Unit")]
        public string? Serving_Unit
        {
            get { return GetProperty(Serving_UnitProperty); }
            set { SetProperty(Serving_UnitProperty, value); }
        }
        public static readonly PropertyInfo<int?> Serving_Unit_IdProperty =
RegisterProperty<int?>(nameof(Serving_Unit_Id));
        [Display(Name = "Serving_Unit_Id")]
        public int? Serving_Unit_Id
        {
            get { return GetProperty(Serving_Unit_IdProperty); }
            set { SetProperty(Serving_Unit_IdProperty, value); }
        }


        public static readonly PropertyInfo<int?> Sequence_NoProperty =
RegisterProperty<int?>(nameof(Sequence_No));
        [Display(Name = "Sequence_No")]
        public int? Sequence_No
        {
            get { return GetProperty(Sequence_NoProperty); }
            set { SetProperty(Sequence_NoProperty, value); }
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

        public static readonly PropertyInfo<string?> Day_NameProperty =
 RegisterProperty<string?>(nameof(Day_Name));
        [Display(Name = "Day_Name")]
        public string? Day_Name
        {
            get { return GetProperty(Day_NameProperty); }
            set { SetProperty(Day_NameProperty, value); }
        }
        public static readonly PropertyInfo<string?> Time_NameProperty =
RegisterProperty<string?>(nameof(Time_Name));
        [Display(Name = "Time_Name")]
        public string? Time_Name
        {
            get { return GetProperty(Time_NameProperty); }
            set { SetProperty(Time_NameProperty, value); }
        }
        public static readonly PropertyInfo<string?> Meal_NameProperty =
  RegisterProperty<string?>(nameof(Meal_Name));
        [Display(Name = "Meal_Name")]
        public string? Meal_Name
        {
            get { return GetProperty(Meal_NameProperty); }
            set { SetProperty(Meal_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Meal_DescriptionProperty =
  RegisterProperty<string?>(nameof(Meal_Description));
        [Display(Name = "Meal_Description")]
        public string? Meal_Description
        {
            get { return GetProperty(Meal_DescriptionProperty); }
            set { SetProperty(Meal_DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<double?> CaloriesProperty =
 RegisterProperty<double?>(nameof(Calories));
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            set { SetProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<string?> FoodItem_NameProperty =
  RegisterProperty<string?>(nameof(FoodItem_Name));
        [Display(Name = "FoodItem_Name")]
        public string? FoodItem_Name
        {
            get { return GetProperty(FoodItem_NameProperty); }
            set { SetProperty(FoodItem_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> FoodItem_DescriptionProperty =
 RegisterProperty<string?>(nameof(FoodItem_Description));
        [Display(Name = "FoodItem_Description")]
        public string? FoodItem_Description
        {
            get { return GetProperty(FoodItem_DescriptionProperty); }
            set { SetProperty(FoodItem_DescriptionProperty, value); }
        }
        //public override string ToString()
        //{
        //    return Id + ": " + Description;
        //}

        public class Factory
        {
            private IDataPortal<Patient_Diet_Plan_MealsEdit> _dataPortal;

            public Factory(IDataPortal<Patient_Diet_Plan_MealsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Patient_Diet_Plan_MealsEdit> NewPatient_Diet_Plan_MealsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Patient_Diet_Plan_MealsEdit> GetPatient_Diet_Plan_MealsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Patient_Diet_Plan_MealsEdit NewPatient_Diet_Plan_Meals()
            {
                return _dataPortal.Create();
            }

            public Patient_Diet_Plan_MealsEdit GetPatient_Diet_Plan_Meals(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeletePatient_Diet_Plan_MealsAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Patient_Diet_Plan_Meals.CommonPatient_Diet_Plan_Meals.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Patient_Diet_Plan_Meals.CommonPatient_Diet_Plan_Meals.IsInRole(
                   Csla.Patient_Diet_Plan_Meals.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Patient_Diet_Plan_MealsManager"));
              BusinessRules.AddRule(new Csla.Patient_Diet_Plan_Meals.CommonPatient_Diet_Plan_Meals.IsInRole(
                 Csla.Patient_Diet_Plan_Meals.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Patient_Diet_Plan_MealsManager));
               BusinessRules.AddRule(new Csla.Patient_Diet_Plan_Meals.CommonPatient_Diet_Plan_Meals.IsInRole(
                 Csla.Patient_Diet_Plan_Meals.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Patient_Diet_Plan_MealsManager));
               BusinessRules.AddRule(new Csla.Patient_Diet_Plan_Meals.CommonPatient_Diet_Plan_Meals.IsInRole(
                 Csla.Patient_Diet_Plan_Meals.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.Patient_Diet_Plan_MealsManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Patient_Diet_Plan_MealsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Patient_Diet_Plan_MealsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationPatient_Diet_Plan_Meals([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Patient_Diet_Plan_MealsEdit>("Patient_Diet_Plan_Meals");
            /*Csla.Patient_Diet_Plan_Meals.BusinessRules.AddRule(
              typeof(Patient_Diet_Plan_MealsEdit), 
              new Csla.Patient_Diet_Plan_Meals.CommonPatient_Diet_Plan_Meals.IsInRole(
                Csla.Patient_Diet_Plan_Meals.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Patient_Diet_Plan_Meals.BusinessRules.AddRule(typeof(Patient_Diet_Plan_MealsEdit), 
              new Csla.Patient_Diet_Plan_Meals.CommonPatient_Diet_Plan_Meals.IsInRole(Csla.Patient_Diet_Plan_Meals.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Patient_Diet_Plan_Meals.BusinessRules.AddRule(typeof(Patient_Diet_Plan_MealsEdit), 
              new Csla.Patient_Diet_Plan_Meals.CommonPatient_Diet_Plan_Meals.IsInRole(Csla.Patient_Diet_Plan_Meals.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Patient_Diet_Plan_MealsResources)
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
                var target = (Patient_Diet_Plan_MealsEdit)context.Target;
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
                var target = (Patient_Diet_Plan_MealsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Patient_Diet_Plan_MealsEdit> NewPatient_Diet_Plan_MealsAsync()
         {
           return await DataPortal.CreateAsync<Patient_Diet_Plan_MealsEdit>();
         }

         public async static Task<Patient_Diet_Plan_MealsEdit> GetPatient_Diet_Plan_MealsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Patient_Diet_Plan_MealsEdit>(P_Id);
         }

         public static Patient_Diet_Plan_MealsEdit NewPatient_Diet_Plan_Meals()
         {
           return DataPortal.Create<Patient_Diet_Plan_MealsEdit>();
         }

         public static Patient_Diet_Plan_MealsEdit GetPatient_Diet_Plan_Meals(int p_Id)
         {
           return DataPortal.Fetch<Patient_Diet_Plan_MealsEdit>(p_Id);
         }

         public static async Task<POJO> DeletePatient_Diet_Plan_MealsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Patient_Diet_Plan_MealsEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Patient_Diet_Plan_MealsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Patient_Diet_Plan_MealsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Patient_Diet_Plan_Meals_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Patient_Diet_Plan_MealsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IPatient_Diet_Plan_MealsDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Meal_id = data.Meal_id;
                    Food_Item_id = data.Food_Item_id;
                    Patient_Diet_Plan_id = data.Patient_Diet_Plan_id;
                    Day_id = data.Day_id;
                    Serving_Size = data.Serving_Size;
                    Serving_Unit = data.Serving_Unit;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Time_id = data.Time_Id;
                    Sequence_No = data.Sequence_No;
                    Serving_Unit_Id = data.Serving_Unit_Id;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [FetchChild]
        private void Fetch(Patient_Diet_Plan_MealsDto data/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Meal_id = data.Meal_id;
                    Food_Item_id = data.Food_Item_id;
                    Patient_Diet_Plan_id = data.Patient_Diet_Plan_id;
                    Day_id = data.Day_id;
                    Day_Name = data.Day_Name;
                    Time_Name = data.Time_Name;
                    Meal_Name = data.Meal_Name;
                    Meal_Description = data.Meal_Description;
                    Calories = data.Calories;
                    FoodItem_Name = data.FoodItem_Name;
                    FoodItem_Description = data.FoodItem_Description;
                    Serving_Size = data.Serving_Size;
                    Serving_Unit = data.Serving_Unit;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Time_id = data.Time_Id;
                    Sequence_No = data.Sequence_No;
                    Serving_Unit_Id = data.Serving_Unit_Id;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IPatient_Diet_Plan_MealsDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Patient_Diet_Plan_MealsDto
                    {
                        Id = Id,
                        Meal_id = Meal_id,
                        Food_Item_id = Food_Item_id,
                        Patient_Diet_Plan_id = Patient_Diet_Plan_id,
                        Day_id = Day_id,
                        Serving_Size = Serving_Size,
                        Serving_Unit = Serving_Unit,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Time_Id = Time_id,
                        Sequence_No = Sequence_No,
                        Serving_Unit_Id = Serving_Unit_Id,
                    };
                    dal.Insert(item);
                    Id = item.Id;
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
        private void Update([Inject] IPatient_Diet_Plan_MealsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Patient_Diet_Plan_MealsDto
                    {
                        Id = Id,
                        Meal_id = Meal_id,
                        Food_Item_id= Food_Item_id,
                        Patient_Diet_Plan_id = Patient_Diet_Plan_id,
                        Day_id = Day_id,
                        Serving_Size = Serving_Size,
                        Serving_Unit = Serving_Unit,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Time_Id = Time_id,
                        Sequence_No = Sequence_No,
                        Serving_Unit_Id = Serving_Unit_Id,

                        // LastChanged = this.TimeStamp
                    };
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
        private void DeleteSelf([Inject] IPatient_Diet_Plan_MealsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    //  Resources.Clear();
                    FieldManager.UpdateChildren(this);
                    Delete(Id, dal);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }

        [Delete]
        private void Delete(int p_Id, [Inject] IPatient_Diet_Plan_MealsDal dal)
        {
            try
            {
                dal.Delete(p_Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }
    }
}