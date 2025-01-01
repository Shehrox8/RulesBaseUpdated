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
using Rule.Library.Utility;
using Csla.Server;

namespace Rule.Library
{
    [Serializable()]
    public class MealsEdit : CslaBaseTypes.BusinessBase<MealsEdit>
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
        public static readonly PropertyInfo<int?> Meal_Time_IdProperty =
 RegisterProperty<int?>(c => c.Meal_Time_Id);
        [Display(Name = "Meal Time")]
        public int? Meal_Time_Id
        {
            get { return GetProperty(Meal_Time_IdProperty); }
            set { SetProperty(Meal_Time_IdProperty, value); }
        }

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = " Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { SetProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> NameProperty =
  RegisterProperty<string?>(nameof(Name));
        [Display(Name = "Name")]
        [Required]
        [MaxLength(50)]
        public string? Name
        {
            get { return GetProperty(NameProperty); }
            set { SetProperty(NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
RegisterProperty<string?>(nameof(Description));
        [Display(Name = "Description")]
        [MaxLength(500)]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            set { SetProperty(DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<double?> CaloriesProperty =
RegisterProperty<double?>(nameof(Calories));
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            set { SetProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<bool> ActiveProperty =
RegisterProperty<bool>(nameof(Active));
        [Display(Name = "Active")]
        public bool Active
        {
            get { return GetProperty(ActiveProperty); }
            set { SetProperty(ActiveProperty, value); }
        }

        public static readonly PropertyInfo<bool> DeletedProperty =
RegisterProperty<bool>(nameof(Deleted));
        [Display(Name = "Deleted")]
        public bool Deleted
        {
            get { return GetProperty(DeletedProperty); }
            set { SetProperty(DeletedProperty, value); }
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

        public static readonly PropertyInfo<List<Meal_FoodItemsDto>?> Food_ItemProperty =
RegisterProperty<List<Meal_FoodItemsDto>?>(nameof(Food_Item));
        [Display(Name = "Food_Item")]
        [JsonIgnore]
        public List<Meal_FoodItemsDto>? Food_Item
        {
            get { return GetProperty(Food_ItemProperty); }
            set { SetProperty(Food_ItemProperty, value); }
        }

        public static readonly PropertyInfo<Nutrition_FactsDto?> NutritionsProperty =
 RegisterProperty<Nutrition_FactsDto?>(nameof(Nutritions));
        [Display(Name = "Nutritions")]
        public Nutrition_FactsDto? Nutritions
        {
            get { return GetProperty(NutritionsProperty); }
            set { SetProperty(NutritionsProperty, value); }
        }


        //add foodItems list property
        //add nutritions facts dto property
        //add String of Fooditem Titles property
        // write a function to go through meal_fooditems and sum up all nutritions facts for a meal
        // write a function to comma separated string of list of fooditems of meals
        // Nurtion_factsDto.Carbs += item.Carbs;
        // Nurtion_factsDto.Calories += item.Calories;


        //public override string ToString()
        //{
        //    return Id + ": " + Description;
        //}

        public class Factory
        {
            private IDataPortal<MealsEdit> _dataPortal;

            public Factory(IDataPortal<MealsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<MealsEdit> NewMealsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<MealsEdit> GetMealsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public MealsEdit NewMeals()
            {
                return _dataPortal.Create();
            }

            public MealsEdit GetMeals(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteMealsAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Meals.CommonMeals.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Meals.CommonMeals.IsInRole(
                   Csla.Meals.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "MealsManager"));
              BusinessRules.AddRule(new Csla.Meals.CommonMeals.IsInRole(
                 Csla.Meals.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.MealsManager));
               BusinessRules.AddRule(new Csla.Meals.CommonMeals.IsInRole(
                 Csla.Meals.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.MealsManager));
               BusinessRules.AddRule(new Csla.Meals.CommonMeals.IsInRole(
                 Csla.Meals.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.MealsManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<MealsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<MealsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationMeals([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<MealsEdit>("Meals");
            /*Csla.Meals.BusinessRules.AddRule(
              typeof(MealsEdit), 
              new Csla.Meals.CommonMeals.IsInRole(
                Csla.Meals.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Meals.BusinessRules.AddRule(typeof(MealsEdit), 
              new Csla.Meals.CommonMeals.IsInRole(Csla.Meals.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Meals.BusinessRules.AddRule(typeof(MealsEdit), 
              new Csla.Meals.CommonMeals.IsInRole(Csla.Meals.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is MealsResources)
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
                var target = (MealsEdit)context.Target;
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
                var target = (MealsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Meals_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<MealsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }
        // Helper method to assign nutrition values
        //private void AssignNutritionValues(Nutrition_FactsDto nutritions)
        //{
        //    if (nutritions == null) return;
        //    Nutritions = new Nutrition_FactsDto();
        //    Nutritions.Calcium = nutritions.Calcium;
        //    Nutritions.Calcium_Unit_Id = nutritions.Calcium_Unit_Id;
        //    Nutritions.Calories = nutritions.Calories;
        //    Nutritions.Calories_Unit_Id = nutritions.Calories_Unit_Id;
        //    Nutritions.Carbs = nutritions.Carbs;
        //    Nutritions.Carb_Unit_Id = nutritions.Carb_Unit_Id;
        //    Nutritions.Cholesterol = nutritions.Cholesterol;
        //    Nutritions.Cholesterol_Unit_Id = nutritions.Cholesterol_Unit_Id;
        //    Nutritions.VitaminC = nutritions.VitaminC;
        //    Nutritions.VitaminC_Unit_Id = nutritions.VitaminC_Unit_Id;
        //    Nutritions.VitaminA = nutritions.VitaminA;
        //    Nutritions.VitaminA_Unit_Id = nutritions.VitaminA_Unit_Id;
        //    Nutritions.Dietary_Fiber = nutritions.Dietary_Fiber;
        //    Nutritions.Dietary_Fiber_Unit_Id = nutritions.Dietary_Fiber_Unit_Id;
        //    Nutritions.Iron = nutritions.Iron;
        //    Nutritions.Iron_Unit_Id = nutritions.Iron_Unit_Id;
        //    Nutritions.Monounsaturated_Fat = nutritions.Monounsaturated_Fat;
        //    Nutritions.Monounsaturated_Fat_Unit_Id = nutritions.Monounsaturated_Fat_Unit_Id;
        //    Nutritions.Polyunsaturated_Fat = nutritions.Polyunsaturated_Fat;
        //    Nutritions.Polyunsaturated_Fat_Unit_Id = nutritions.Polyunsaturated_Fat_Unit_Id;
        //    Nutritions.Potassium = nutritions.Potassium;
        //    Nutritions.Potassium_Unit_Id = nutritions.Potassium_Unit_Id;
        //    Nutritions.Protein = nutritions.Protein;
        //    Nutritions.Protein_Unit_Id = nutritions.Protein_Unit_Id;
        //    Nutritions.Saturated_Fat = nutritions.Saturated_Fat;
        //    Nutritions.Saturated_Fat_Unit_Id = nutritions.Saturated_Fat_Unit_Id;
        //    Nutritions.Sodium = nutritions.Sodium;
        //    Nutritions.Sodium_Unit_Id = nutritions.Sodium_Unit_Id;
        //    Nutritions.Sugars = nutritions.Sugars;
        //    Nutritions.Sugars_Unit_Id = nutritions.Sugars_Unit_Id;
        //    Nutritions.Total_Fat = nutritions.Total_Fat;
        //    Nutritions.Total_Fat_Unit_Id = nutritions.Total_Fat_Unit_Id;
        //    Nutritions.Trans_Fat = nutritions.Trans_Fat;
        //    Nutritions.Trans_Fat_Unit_Id = nutritions.Trans_Fat_Unit_Id;
        //}
        [Fetch]
        private void Fetch(int p_Id, [Inject] IMealsDal dal,[Inject] Meal_FoodItemsList.Factory dataPortal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Name = data.Name;
                    Description = data.Description;
                    //Calories = data.Calories;
                    Meal_Time_Id = data.Meal_Time_Id;
                    Active = data.Active;
                    Deleted = data.Deleted;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Food_Item = dataPortal.GetMeal_FoodItemsList(Id);
                    Nutritions = NutritionCalculator.CalculateNutritionFacts(Food_Item);
                    //AssignNutritionValues(data.Nutritions);

                    // call calculate nutrition facts

                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id,bool nofooditems, [Inject] IMealsDal dal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Name = data.Name;
                    Description = data.Description;
                    //Calories = data.Calories;
                    Meal_Time_Id = data.Meal_Time_Id;
                    Active = data.Active;
                    Deleted = data.Deleted;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    //AssignNutritionValues(data.Nutritions);

                    // call calculate nutrition facts

                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [FetchChild]
        private void FetchChild(int p_Id, [Inject] IMealsDal dal, [Inject] Meal_FoodItemsList.Factory dataPortal)
        {
            MealsDto mealDto = new MealsDto();

            try
            {
                var data = dal.Fetch(p_Id);
                if (data == null)
                {
                    throw new Exception("No data found for the provided ID.");
                }

                using (BypassPropertyChecks)
                {
                    // Map primary properties from fetched data
                    Id = data.Id;
                    Name = data.Name;
                    Description = data.Description;
                    Active = data.Active;
                    Meal_Time_Id = data.Meal_Time_Id;
                    Deleted = data.Deleted;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Food_Item = dataPortal.GetMeal_FoodItemsList(Id);
                    Nutritions = NutritionCalculator.CalculateNutritionFacts(Food_Item);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching data: " + ex.Message, ex);
            }
        }


        [Insert]
        private void Insert([Inject] IMealsDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {

                    var item = new MealsDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        //Calories = Calories,
                        Meal_Time_Id = Meal_Time_Id,
                        Active = Active,
                        Deleted = Deleted,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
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
        private void Update([Inject] IMealsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new MealsDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        //Calories = Calories,
                        Meal_Time_Id = Meal_Time_Id,
                        Active = Active,
                        Deleted = Deleted,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,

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
        private void DeleteSelf([Inject] IMealsDal dal)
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
        private void Delete(int p_Id, [Inject] IMealsDal dal)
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