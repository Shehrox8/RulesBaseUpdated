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
    public class Meal_FoodItemsEdit : CslaBaseTypes.BusinessBase<Meal_FoodItemsEdit>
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

        public static readonly PropertyInfo<int> FoodItem_idProperty =
RegisterProperty<int>(nameof(FoodItem_id));
        [Display(Name = "FoodItem id")]
        public int FoodItem_id
        {
            get { return GetProperty(FoodItem_idProperty); }
            set { SetProperty(FoodItem_idProperty, value); }
        }

        public static readonly PropertyInfo<double> Serving_SizeProperty =
RegisterProperty<double>(nameof(Serving_Size));
        [Display(Name = "Serving Size")]
        public double Serving_Size
        {
            get { return GetProperty(Serving_SizeProperty); }
            set { SetProperty(Serving_SizeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Serving_UnitProperty =
RegisterProperty<string?>(nameof(Serving_Unit));
        [Display(Name = "Serving Unit")]
        public string? Serving_Unit
        {
            get { return GetProperty(Serving_UnitProperty); }
            set { SetProperty(Serving_UnitProperty, value); }
        }
        public static readonly PropertyInfo<int?> Serving_Unit_IdProperty =
RegisterProperty<int?>(nameof(Serving_Unit_Id));
        [Display(Name = "Serving Unit Id")]
        public int? Serving_Unit_Id
        {
            get { return GetProperty(Serving_Unit_IdProperty); }
            set { SetProperty(Serving_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<int> Sequence_noProperty =
RegisterProperty<int>(nameof(Sequence_no));
        [Display(Name = "Sequence no")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            set { SetProperty(Sequence_noProperty, value); }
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


        public static readonly PropertyInfo<double?> CarbsProperty =
            RegisterProperty<double?>(nameof(Carbs));
        [Display(Name = "Carbs")]
        public double? Carbs
        {
            get { return GetProperty(CarbsProperty); }
            set { SetProperty(CarbsProperty, value); }
        }

        public static readonly PropertyInfo<int?> Carb_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Carb_Unit_Id));
        [Display(Name = "Carb Unit Id")]
        public int? Carb_Unit_Id
        {
            get { return GetProperty(Carb_Unit_IdProperty); }
            set { SetProperty(Carb_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> CalciumProperty =
            RegisterProperty<double?>(nameof(Calcium));
        [Display(Name = "Calcium")]
        public double? Calcium
        {
            get { return GetProperty(CalciumProperty); }
            set { SetProperty(CalciumProperty, value); }
        }

        public static readonly PropertyInfo<int?> Calcium_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Calcium_Unit_Id));
        [Display(Name = "Calcium Unit Id")]
        public int? Calcium_Unit_Id
        {
            get { return GetProperty(Calcium_Unit_IdProperty); }
            set { SetProperty(Calcium_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> CholesterolProperty =
            RegisterProperty<double?>(nameof(Cholesterol));
        [Display(Name = "Cholesterol")]
        public double? Cholesterol
        {
            get { return GetProperty(CholesterolProperty); }
            set { SetProperty(CholesterolProperty, value); }
        }

        public static readonly PropertyInfo<int?> Cholesterol_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Cholesterol_Unit_Id));
        [Display(Name = "Cholesterol Unit Id")]
        public int? Cholesterol_Unit_Id
        {
            get { return GetProperty(Cholesterol_Unit_IdProperty); }
            set { SetProperty(Cholesterol_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Dietary_FiberProperty =
            RegisterProperty<double?>(nameof(Dietary_Fiber));
        [Display(Name = "Dietary Fiber")]
        public double? Dietary_Fiber
        {
            get { return GetProperty(Dietary_FiberProperty); }
            set { SetProperty(Dietary_FiberProperty, value); }
        }

        public static readonly PropertyInfo<int?> Dietary_Fiber_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Dietary_Fiber_Unit_Id));
        [Display(Name = "Dietary Fiber Unit Id")]
        public int? Dietary_Fiber_Unit_Id
        {
            get { return GetProperty(Dietary_Fiber_Unit_IdProperty); }
            set { SetProperty(Dietary_Fiber_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Saturated_FatProperty =
            RegisterProperty<double?>(nameof(Saturated_Fat));
        [Display(Name = "Saturated Fat")]
        public double? Saturated_Fat
        {
            get { return GetProperty(Saturated_FatProperty); }
            set { SetProperty(Saturated_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Saturated_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Saturated_Fat_Unit_Id));
        [Display(Name = "Saturated Fat Unit Id")]
        public int? Saturated_Fat_Unit_Id
        {
            get { return GetProperty(Saturated_Fat_Unit_IdProperty); }
            set { SetProperty(Saturated_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Polyunsaturated_FatProperty =
            RegisterProperty<double?>(nameof(Polyunsaturated_Fat));
        [Display(Name = "Polyunsaturated Fat")]
        public double? Polyunsaturated_Fat
        {
            get { return GetProperty(Polyunsaturated_FatProperty); }
            set { SetProperty(Polyunsaturated_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Polyunsaturated_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Polyunsaturated_Fat_Unit_Id));
        [Display(Name = "Polyunsaturated Fat Unit Id")]
        public int? Polyunsaturated_Fat_Unit_Id
        {
            get { return GetProperty(Polyunsaturated_Fat_Unit_IdProperty); }
            set { SetProperty(Polyunsaturated_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Monounsaturated_FatProperty =
            RegisterProperty<double?>(nameof(Monounsaturated_Fat));
        [Display(Name = "Monounsaturated Fat")]
        public double? Monounsaturated_Fat
        {
            get { return GetProperty(Monounsaturated_FatProperty); }
            set { SetProperty(Monounsaturated_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Monounsaturated_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Monounsaturated_Fat_Unit_Id));
        [Display(Name = "Monounsaturated Fat Unit Id")]
        public int? Monounsaturated_Fat_Unit_Id
        {
            get { return GetProperty(Monounsaturated_Fat_Unit_IdProperty); }
            set { SetProperty(Monounsaturated_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Trans_FatProperty =
            RegisterProperty<double?>(nameof(Trans_Fat));
        [Display(Name = "Trans Fat")]
        public double? Trans_Fat
        {
            get { return GetProperty(Trans_FatProperty); }
            set { SetProperty(Trans_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Trans_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Trans_Fat_Unit_Id));
        [Display(Name = "Trans Fat Unit Id")]
        public int? Trans_Fat_Unit_Id
        {
            get { return GetProperty(Trans_Fat_Unit_IdProperty); }
            set { SetProperty(Trans_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Total_FatProperty =
            RegisterProperty<double?>(nameof(Total_Fat));
        [Display(Name = "Total Fat")]
        public double? Total_Fat
        {
            get { return GetProperty(Total_FatProperty); }
            set { SetProperty(Total_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Total_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Total_Fat_Unit_Id));
        [Display(Name = "Total Fat Unit Id")]
        public int? Total_Fat_Unit_Id
        {
            get { return GetProperty(Total_Fat_Unit_IdProperty); }
            set { SetProperty(Total_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> IronProperty =
            RegisterProperty<double?>(nameof(Iron));
        [Display(Name = "Iron")]
        public double? Iron
        {
            get { return GetProperty(IronProperty); }
            set { SetProperty(IronProperty, value); }
        }

        public static readonly PropertyInfo<int?> Iron_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Iron_Unit_Id));
        [Display(Name = "Iron Unit Id")]
        public int? Iron_Unit_Id
        {
            get { return GetProperty(Iron_Unit_IdProperty); }
            set { SetProperty(Iron_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> PotassiumProperty =
            RegisterProperty<double?>(nameof(Potassium));
        [Display(Name = "Potassium")]
        public double? Potassium
        {
            get { return GetProperty(PotassiumProperty); }
            set { SetProperty(PotassiumProperty, value); }
        }

        public static readonly PropertyInfo<int?> Potassium_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Potassium_Unit_Id));
        [Display(Name = "Potassium Unit Id")]
        public int? Potassium_Unit_Id
        {
            get { return GetProperty(Potassium_Unit_IdProperty); }
            set { SetProperty(Potassium_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> ProteinProperty =
            RegisterProperty<double?>(nameof(Protein));
        [Display(Name = "Protein")]
        public double? Protein
        {
            get { return GetProperty(ProteinProperty); }
            set { SetProperty(ProteinProperty, value); }
        }

        public static readonly PropertyInfo<int?> Protein_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Protein_Unit_Id));
        [Display(Name = "Protein Unit Id")]
        public int? Protein_Unit_Id
        {
            get { return GetProperty(Protein_Unit_IdProperty); }
            set { SetProperty(Protein_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SugarsProperty =
            RegisterProperty<double?>(nameof(Sugars));
        [Display(Name = "Sugars")]
        public double? Sugars
        {
            get { return GetProperty(SugarsProperty); }
            set { SetProperty(SugarsProperty, value); }
        }

        public static readonly PropertyInfo<int?> Sugars_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Sugars_Unit_Id));
        [Display(Name = "Sugars Unit Id")]
        public int? Sugars_Unit_Id
        {
            get { return GetProperty(Sugars_Unit_IdProperty); }
            set { SetProperty(Sugars_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SodiumProperty =
            RegisterProperty<double?>(nameof(Sodium));
        [Display(Name = "Sodium")]
        public double? Sodium
        {
            get { return GetProperty(SodiumProperty); }
            set { SetProperty(SodiumProperty, value); }
        }

        public static readonly PropertyInfo<int?> Sodium_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Sodium_Unit_Id));
        [Display(Name = "Sodium Unit Id")]
        public int? Sodium_Unit_Id
        {
            get { return GetProperty(Sodium_Unit_IdProperty); }
            set { SetProperty(Sodium_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<double?> CaloriesProperty =
      RegisterProperty<double?>(nameof(Calories));
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            set { SetProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<int?> Calories_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Calories_Unit_Id));
        [Display(Name = "Calories Unit Id")]
        public int? Calories_Unit_Id
        {
            get { return GetProperty(Calories_Unit_IdProperty); }
            set { SetProperty(Calories_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> VitaminAProperty =
            RegisterProperty<double?>(nameof(VitaminA));
        [Display(Name = "Vitamin A")]
        public double? VitaminA
        {
            get { return GetProperty(VitaminAProperty); }
            set { SetProperty(VitaminAProperty, value); }
        }

        public static readonly PropertyInfo<int?> VitaminA_Unit_IdProperty =
            RegisterProperty<int?>(nameof(VitaminA_Unit_Id));
        [Display(Name = "Vitamin A Unit Id")]
        public int? VitaminA_Unit_Id
        {
            get { return GetProperty(VitaminA_Unit_IdProperty); }
            set { SetProperty(VitaminA_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> VitaminCProperty =
            RegisterProperty<double?>(nameof(VitaminC));
        [Display(Name = "Vitamin C")]
        public double? VitaminC
        {
            get { return GetProperty(VitaminCProperty); }
            set { SetProperty(VitaminCProperty, value); }
        }

        public static readonly PropertyInfo<int?> VitaminC_Unit_IdProperty =
            RegisterProperty<int?>(nameof(VitaminC_Unit_Id));
        [Display(Name = "Vitamin C Unit Id")]
        public int? VitaminC_Unit_Id
        {
            get { return GetProperty(VitaminC_Unit_IdProperty); }
            set { SetProperty(VitaminC_Unit_IdProperty, value); }
        }

        //public override string ToString()
        //{
        //    return Id + ": " + Description;
        //}

        public class Factory
        {
            private IDataPortal<Meal_FoodItemsEdit> _dataPortal;

            public Factory(IDataPortal<Meal_FoodItemsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Meal_FoodItemsEdit> NewMeal_FoodItemsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Meal_FoodItemsEdit> GetMeal_FoodItemsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Meal_FoodItemsEdit NewMeal_FoodItems()
            {
                return _dataPortal.Create();
            }

            public Meal_FoodItemsEdit GetMeal_FoodItems(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteMeal_FoodItemsAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Meal_FoodItems.CommonMeal_FoodItems.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Meal_FoodItems.CommonMeal_FoodItems.IsInRole(
                   Csla.Meal_FoodItems.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Meal_FoodItemsManager"));
              BusinessRules.AddRule(new Csla.Meal_FoodItems.CommonMeal_FoodItems.IsInRole(
                 Csla.Meal_FoodItems.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Meal_FoodItemsManager));
               BusinessRules.AddRule(new Csla.Meal_FoodItems.CommonMeal_FoodItems.IsInRole(
                 Csla.Meal_FoodItems.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Meal_FoodItemsManager));
               BusinessRules.AddRule(new Csla.Meal_FoodItems.CommonMeal_FoodItems.IsInRole(
                 Csla.Meal_FoodItems.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.Meal_FoodItemsManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Meal_FoodItemsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Meal_FoodItemsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationMeal_FoodItems([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Meal_FoodItemsEdit>("Meal_FoodItems");
            /*Csla.Meal_FoodItems.BusinessRules.AddRule(
              typeof(Meal_FoodItemsEdit), 
              new Csla.Meal_FoodItems.CommonMeal_FoodItems.IsInRole(
                Csla.Meal_FoodItems.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Meal_FoodItems.BusinessRules.AddRule(typeof(Meal_FoodItemsEdit), 
              new Csla.Meal_FoodItems.CommonMeal_FoodItems.IsInRole(Csla.Meal_FoodItems.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Meal_FoodItems.BusinessRules.AddRule(typeof(Meal_FoodItemsEdit), 
              new Csla.Meal_FoodItems.CommonMeal_FoodItems.IsInRole(Csla.Meal_FoodItems.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Meal_FoodItemsResources)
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
                var target = (Meal_FoodItemsEdit)context.Target;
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
                var target = (Meal_FoodItemsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Meal_FoodItemsEdit> NewMeal_FoodItemsAsync()
         {
           return await DataPortal.CreateAsync<Meal_FoodItemsEdit>();
         }

         public async static Task<Meal_FoodItemsEdit> GetMeal_FoodItemsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Meal_FoodItemsEdit>(P_Id);
         }

         public static Meal_FoodItemsEdit NewMeal_FoodItems()
         {
           return DataPortal.Create<Meal_FoodItemsEdit>();
         }

         public static Meal_FoodItemsEdit GetMeal_FoodItems(int p_Id)
         {
           return DataPortal.Fetch<Meal_FoodItemsEdit>(p_Id);
         }

         public static async Task<POJO> DeleteMeal_FoodItemsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Meal_FoodItemsEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Meal_FoodItemsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Meal_FoodItemsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Meal_FoodItems_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Meal_FoodItemsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IMeal_FoodItemsDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Meal_id = data.Meal_id;
                    FoodItem_id = data.FoodItem_id;
                    Serving_Size = data.Serving_Size;
                    Serving_Unit = data.Serving_Unit;
                    Sequence_no = data.Sequence_no;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Serving_Unit_Id = data.Serving_Unit_Id;
                    Calcium = data.Calcium;
                    Calcium_Unit_Id = data.Calcium_Unit_Id;
                    Calories = data.Calories;
                    Calories_Unit_Id = data.Calories_Unit_Id;
                    Carbs = data.Carbs;
                    Carb_Unit_Id = data.Carb_Unit_Id;
                    Cholesterol = data.Cholesterol;
                    Cholesterol_Unit_Id = data.Cholesterol_Unit_Id;
                    VitaminC = data.VitaminC;
                    VitaminA = data.VitaminA;
                    VitaminA_Unit_Id = data.VitaminA_Unit_Id;
                    Dietary_Fiber = data.Dietary_Fiber;
                    Dietary_Fiber_Unit_Id = data.Dietary_Fiber_Unit_Id;
                    Iron = data.Iron;
                    Iron_Unit_Id = data.Iron_Unit_Id;
                    Monounsaturated_Fat_Unit_Id = data.Monounsaturated_Fat_Unit_Id;
                    Monounsaturated_Fat = data.Monounsaturated_Fat;
                    Polyunsaturated_Fat = data.Polyunsaturated_Fat;
                    Polyunsaturated_Fat_Unit_Id = data.Polyunsaturated_Fat_Unit_Id;
                    Potassium = data.Potassium;
                    Potassium_Unit_Id = data.Potassium_Unit_Id;
                    Protein = data.Protein;
                    Protein_Unit_Id = data.Protein_Unit_Id;
                    Saturated_Fat = data.Saturated_Fat;
                    Saturated_Fat_Unit_Id = data.Saturated_Fat_Unit_Id;
                    Sodium = data.Sodium;
                    Sodium_Unit_Id = data.Sodium_Unit_Id;
                    Sugars = data.Sugars;
                    Sugars_Unit_Id = data.Sugars_Unit_Id;
                    Total_Fat = data.Total_Fat;
                    Total_Fat_Unit_Id = data.Total_Fat_Unit_Id;
                    Trans_Fat = data.Trans_Fat;
                    Trans_Fat_Unit_Id = data.Trans_Fat_Unit_Id;
                    VitaminC_Unit_Id = data.VitaminC_Unit_Id;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [FetchChild]
        private void Fetch(Meal_FoodItemsDto data/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Meal_id = data.Meal_id;
                    FoodItem_id = data.FoodItem_id;
                    Serving_Size = data.Serving_Size;
                    Serving_Unit = data.Serving_Unit;
                    Sequence_no = data.Sequence_no;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Serving_Unit_Id = data.Serving_Unit_Id;
                    Calcium = data.Calcium;
                    Calcium_Unit_Id = data.Calcium_Unit_Id;
                    Calories = data.Calories;
                    Calories_Unit_Id = data.Calories_Unit_Id;
                    Carbs = data.Carbs;
                    Carb_Unit_Id = data.Carb_Unit_Id;
                    Cholesterol = data.Cholesterol;
                    Cholesterol_Unit_Id = data.Cholesterol_Unit_Id;
                    VitaminC = data.VitaminC;
                    VitaminA = data.VitaminA;
                    VitaminA_Unit_Id = data.VitaminA_Unit_Id;
                    Dietary_Fiber = data.Dietary_Fiber;
                    Dietary_Fiber_Unit_Id = data.Dietary_Fiber_Unit_Id;
                    Iron = data.Iron;
                    Iron_Unit_Id = data.Iron_Unit_Id;
                    Monounsaturated_Fat_Unit_Id = data.Monounsaturated_Fat_Unit_Id;
                    Monounsaturated_Fat = data.Monounsaturated_Fat;
                    Polyunsaturated_Fat = data.Polyunsaturated_Fat;
                    Polyunsaturated_Fat_Unit_Id = data.Polyunsaturated_Fat_Unit_Id;
                    Potassium = data.Potassium;
                    Potassium_Unit_Id = data.Potassium_Unit_Id;
                    Protein = data.Protein;
                    Protein_Unit_Id = data.Protein_Unit_Id;
                    Saturated_Fat = data.Saturated_Fat;
                    Saturated_Fat_Unit_Id = data.Saturated_Fat_Unit_Id;
                    Sodium = data.Sodium;
                    Sodium_Unit_Id = data.Sodium_Unit_Id;
                    Sugars = data.Sugars;
                    Sugars_Unit_Id = data.Sugars_Unit_Id;
                    Total_Fat = data.Total_Fat;
                    Total_Fat_Unit_Id = data.Total_Fat_Unit_Id;
                    Trans_Fat = data.Trans_Fat;
                    Trans_Fat_Unit_Id = data.Trans_Fat_Unit_Id;
                    VitaminC_Unit_Id = data.VitaminC_Unit_Id;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }



        [Insert]
        private void Insert([Inject] IMeal_FoodItemsDal dal, [Inject] IFood_ItemDal fooditemdal, [Inject] IMealsDal mealsdal,
            [Inject] IDataPortal<MealsEdit> mealsEdit)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var fooditems = fooditemdal.FetchCalories(FoodItem_id);
                    //Calories = fooditems.Calories * Serving_Size;
                    //Calories_Unit_Id = fooditems.Calories_Unit_Id;

                    //Carbs = fooditems.Carbs * Serving_Size;
                    //Carb_Unit_Id = fooditems.Carb_Unit_Id;

                    //Calcium = fooditems.Calcium * Serving_Size;
                    //Calcium_Unit_Id = fooditems.Calcium_Unit_Id;

                    //VitaminA = fooditems.VitaminA * Serving_Size;
                    //VitaminA_Unit_Id = fooditems.VitaminA_Unit_Id;

                    //Cholesterol = fooditems.Cholesterol * Serving_Size;
                    //Cholesterol_Unit_Id = fooditems.Cholesterol_Unit_Id;

                    //Dietary_Fiber = fooditems.Dietary_Fiber * Serving_Size;
                    //Dietary_Fiber_Unit_Id = fooditems.Dietary_Fiber_Unit_Id;

                    //Saturated_Fat = fooditems.Saturated_Fat * Serving_Size;
                    //Saturated_Fat_Unit_Id = fooditems.Saturated_Fat_Unit_Id;

                    //Polyunsaturated_Fat = fooditems.Polyunsaturated_Fat * Serving_Size;
                    //Polyunsaturated_Fat_Unit_Id = fooditems.Polyunsaturated_Fat_Unit_Id;

                    //Monounsaturated_Fat = fooditems.Monounsaturated_Fat * Serving_Size;
                    //Monounsaturated_Fat_Unit_Id = fooditems.Monounsaturated_Fat_Unit_Id;

                    //Trans_Fat = fooditems.Trans_Fat * Serving_Size;
                    //Trans_Fat_Unit_Id = fooditems.Trans_Fat_Unit_Id;

                    //Total_Fat = fooditems.Total_Fat * Serving_Size;
                    //Total_Fat_Unit_Id = fooditems.Total_Fat_Unit_Id;

                    //Iron = fooditems.Iron * Serving_Size;
                    //Iron_Unit_Id = fooditems.Iron_Unit_Id;

                    //Potassium = fooditems.Potassium * Serving_Size;
                    //Potassium_Unit_Id = fooditems.Potassium_Unit_Id;

                    //Protein = fooditems.Protein * Serving_Size;
                    //Protein_Unit_Id = fooditems.Protein_Unit_Id;

                    //Sugars = fooditems.Sugars * Serving_Size;
                    //Sugars_Unit_Id = fooditems.Sugars_Unit_Id;

                    //Sodium = fooditems.Sodium * Serving_Size;
                    //Sodium_Unit_Id = fooditems.Sodium_Unit_Id;

                    //VitaminC = fooditems.VitaminC * Serving_Size;
                    //VitaminC_Unit_Id = fooditems.VitaminC_Unit_Id;

                    //Serving_Unit =  fooditems.Standard_Unit;
                    //Serving_Unit_Id = fooditems.Standard_Unit_Id;
                    var item = new Meal_FoodItemsDto
                    {
                        Id = Id,
                        Meal_id = Meal_id,
                        FoodItem_id = FoodItem_id,
                        Serving_Size = Serving_Size,
                        Serving_Unit = Serving_Unit,
                        Sequence_no = Sequence_no,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Serving_Unit_Id = Serving_Unit_Id,
                        Calcium = Calcium,
                        Calcium_Unit_Id = Calcium_Unit_Id,
                        Calories = Calories,
                        Calories_Unit_Id = Calories_Unit_Id,
                        Carbs = Carbs,
                        Carb_Unit_Id = Carb_Unit_Id,
                        Cholesterol = Cholesterol,
                        Cholesterol_Unit_Id = Cholesterol_Unit_Id,
                        VitaminC = VitaminC,
                        VitaminA = VitaminA,
                        VitaminA_Unit_Id = VitaminA_Unit_Id,
                        Dietary_Fiber = Dietary_Fiber,
                        Dietary_Fiber_Unit_Id = Dietary_Fiber_Unit_Id,
                        Iron = Iron,
                        Iron_Unit_Id = Iron_Unit_Id,
                        Monounsaturated_Fat_Unit_Id = Monounsaturated_Fat_Unit_Id,
                        Monounsaturated_Fat = Monounsaturated_Fat,
                        Polyunsaturated_Fat = Polyunsaturated_Fat,
                        Polyunsaturated_Fat_Unit_Id = Polyunsaturated_Fat_Unit_Id,
                        Potassium = Potassium,
                        Potassium_Unit_Id = Potassium_Unit_Id,
                        Protein = Protein,
                        Protein_Unit_Id = Protein_Unit_Id,
                        Saturated_Fat = Saturated_Fat,
                        Saturated_Fat_Unit_Id = Saturated_Fat_Unit_Id,
                        Sodium = Sodium,
                        Sodium_Unit_Id = Sodium_Unit_Id,
                        Sugars = Sugars,
                        Sugars_Unit_Id = Sugars_Unit_Id,
                        Total_Fat = Total_Fat,
                        Total_Fat_Unit_Id = Total_Fat_Unit_Id,
                        Trans_Fat = Trans_Fat,
                        Trans_Fat_Unit_Id = Trans_Fat_Unit_Id,
                        VitaminC_Unit_Id = VitaminC_Unit_Id,
                    };
                    dal.Insert(item);

                    Id = item.Id;
                    if(Id != 0)
                    {

                    
                    var Meal_foodItems = dal.FetchForMeal(Meal_id);
                    double totalCalories = 0;

                    double totalCalcium = 0;
                    double totalCarbs = 0;
                    double totalCholesterol = 0;
                    double totalVitaminC = 0;
                    double totalVitaminA = 0;
                    double totalDietaryFiber = 0;
                    double totalIron = 0;
                    double totalMonounsaturatedFat = 0;
                    double totalPolyunsaturatedFat = 0;
                    double totalPotassium = 0;
                    double totalProtein = 0;
                    double totalSaturatedFat = 0;
                    double totalSodium = 0;
                    double totalSugars = 0;
                    double totalTotalFat = 0;
                    double totalTransFat = 0;

                    foreach (var meal in Meal_foodItems)
                    {
                        totalCalories += Convert.ToDouble(meal.Calories * meal.Serving_Size);
                        totalCalcium += Convert.ToDouble(meal.Calcium * meal.Serving_Size);
                        totalCarbs += Convert.ToDouble(meal.Carbs * meal.Serving_Size);
                        totalCholesterol += Convert.ToDouble(meal.Cholesterol * meal.Serving_Size);
                        totalVitaminC += Convert.ToDouble(meal.VitaminC * meal.Serving_Size);
                        totalVitaminA += Convert.ToDouble(meal.VitaminA * meal.Serving_Size);
                        totalDietaryFiber += Convert.ToDouble(meal.Dietary_Fiber * meal.Serving_Size);
                        totalIron += Convert.ToDouble(meal.Iron);
                        totalMonounsaturatedFat += Convert.ToDouble(meal.Monounsaturated_Fat * meal.Serving_Size);
                        totalPolyunsaturatedFat += Convert.ToDouble(meal.Polyunsaturated_Fat * meal.Serving_Size);
                        totalPotassium += Convert.ToDouble(meal.Potassium * meal.Serving_Size);
                        totalProtein += Convert.ToDouble(meal.Protein * meal.Serving_Size);
                        totalSaturatedFat += Convert.ToDouble(meal.Saturated_Fat * meal.Serving_Size);
                        totalSodium += Convert.ToDouble(meal.Sodium * meal.Serving_Size);
                        totalSugars += Convert.ToDouble(meal.Sugars * meal.Serving_Size);
                        totalTotalFat += Convert.ToDouble(meal.Total_Fat * meal.Serving_Size);
                        totalTransFat += Convert.ToDouble(meal.Trans_Fat * meal.Serving_Size);
                        Calories_Unit_Id = meal.Calories_Unit_Id;
                        Carb_Unit_Id = meal.Carb_Unit_Id;
                        Calcium_Unit_Id = meal.Calcium_Unit_Id;
                        VitaminA_Unit_Id = meal.VitaminA_Unit_Id;
                        Cholesterol_Unit_Id = meal.Cholesterol_Unit_Id;
                        Dietary_Fiber_Unit_Id = meal.Dietary_Fiber_Unit_Id;
                        Saturated_Fat_Unit_Id = meal.Saturated_Fat_Unit_Id;
                        Polyunsaturated_Fat_Unit_Id = meal.Polyunsaturated_Fat_Unit_Id;
                        Monounsaturated_Fat_Unit_Id = meal.Monounsaturated_Fat_Unit_Id;
                        Trans_Fat_Unit_Id = meal.Trans_Fat_Unit_Id;
                        Total_Fat_Unit_Id = meal.Total_Fat_Unit_Id;
                        Iron_Unit_Id = meal.Iron_Unit_Id;
                        Potassium_Unit_Id = meal.Potassium_Unit_Id;
                        Protein_Unit_Id = meal.Protein_Unit_Id;
                        Sugars_Unit_Id = meal.Sugars_Unit_Id;
                        Sodium_Unit_Id = meal.Sodium_Unit_Id;
                        VitaminC_Unit_Id = meal.VitaminC_Unit_Id;
                    }
                    var meals = mealsEdit.Fetch(Meal_id);
                    MealsDto mealsdto = new MealsDto
                    {
                        Id = meals.Id,
                        Active = meals.Active,
                        Name = meals.Name,
                        Description = meals.Description,
                        Deleted = meals.Deleted,
                        Updated_by = meals.Updated_by,
                        Created_by = meals.Created_by,
                        Updated_dt = meals.Updated_dt,
                        Created_dt = meals.Created_dt,
                        Nutritions = new Nutrition_FactsDto
                        {
                            Calories = totalCalories,
                            Calories_Unit_Id = Calories_Unit_Id,
                            Calcium = totalCalcium,
                            Calcium_Unit_Id = Calcium_Unit_Id,
                            Carbs = totalCarbs,
                            Carb_Unit_Id = Carb_Unit_Id,
                            Cholesterol = totalCholesterol,
                            Cholesterol_Unit_Id = Cholesterol_Unit_Id,
                            VitaminA = totalVitaminA,
                            VitaminA_Unit_Id = VitaminA_Unit_Id,
                            VitaminC = totalVitaminC,
                            VitaminC_Unit_Id = VitaminC_Unit_Id,
                            Dietary_Fiber = totalDietaryFiber,
                            Dietary_Fiber_Unit_Id = Dietary_Fiber_Unit_Id,
                            Iron = totalIron,
                            Iron_Unit_Id = Iron_Unit_Id,
                            Monounsaturated_Fat = totalMonounsaturatedFat,
                            Monounsaturated_Fat_Unit_Id = Monounsaturated_Fat_Unit_Id,
                            Polyunsaturated_Fat = totalPolyunsaturatedFat,
                            Polyunsaturated_Fat_Unit_Id = Polyunsaturated_Fat_Unit_Id,
                            Potassium = totalPotassium,
                            Potassium_Unit_Id = Potassium_Unit_Id,
                            Protein = totalProtein,
                            Protein_Unit_Id = Protein_Unit_Id,
                            Saturated_Fat = totalSaturatedFat,
                            Saturated_Fat_Unit_Id = Saturated_Fat_Unit_Id,
                            Sodium = totalSodium,
                            Sodium_Unit_Id = Sodium_Unit_Id,
                            Total_Fat = totalTotalFat,
                            Total_Fat_Unit_Id = Total_Fat_Unit_Id,
                            Trans_Fat = totalTransFat,
                            Trans_Fat_Unit_Id = Trans_Fat_Unit_Id,
                        }
                    };
                    mealsdal.Update(mealsdto);
                    //Calories = tempCalories;

                    //TimeStamp = item.LastChanged;
                    }
                }
                FieldManager.UpdateChildren(this);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Inserting: " + ex.Message);
            }
        }

        [Update]
        private void Update([Inject] IMeal_FoodItemsDal dal, [Inject] IFood_ItemDal foodItemDal,
             [Inject] IDataPortal<MealsEdit> mealsEdit, [Inject] IMealsDal mealsdal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var fooditems = foodItemDal.FetchCalories(FoodItem_id);
                    //Calories = fooditems.Calories * Serving_Size;
                    //Calories_Unit_Id = fooditems.Calories_Unit_Id;

                    //Carbs = fooditems.Carbs * Serving_Size;
                    //Carb_Unit_Id = fooditems.Carb_Unit_Id;

                    //Calcium = fooditems.Calcium * Serving_Size;
                    //Calcium_Unit_Id = fooditems.Calcium_Unit_Id;

                    //VitaminA = fooditems.VitaminA * Serving_Size;
                    //VitaminA_Unit_Id = fooditems.VitaminA_Unit_Id;

                    //Cholesterol = fooditems.Cholesterol * Serving_Size;
                    //Cholesterol_Unit_Id = fooditems.Cholesterol_Unit_Id;

                    //Dietary_Fiber = fooditems.Dietary_Fiber * Serving_Size;
                    //Dietary_Fiber_Unit_Id = fooditems.Dietary_Fiber_Unit_Id;

                    //Saturated_Fat = fooditems.Saturated_Fat * Serving_Size;
                    //Saturated_Fat_Unit_Id = fooditems.Saturated_Fat_Unit_Id;

                    //Polyunsaturated_Fat = fooditems.Polyunsaturated_Fat * Serving_Size;
                    //Polyunsaturated_Fat_Unit_Id = fooditems.Polyunsaturated_Fat_Unit_Id;

                    //Monounsaturated_Fat = fooditems.Monounsaturated_Fat * Serving_Size;
                    //Monounsaturated_Fat_Unit_Id = fooditems.Monounsaturated_Fat_Unit_Id;

                    //Trans_Fat = fooditems.Trans_Fat * Serving_Size;
                    //Trans_Fat_Unit_Id = fooditems.Trans_Fat_Unit_Id;

                    //Total_Fat = fooditems.Total_Fat * Serving_Size;
                    //Total_Fat_Unit_Id = fooditems.Total_Fat_Unit_Id;

                    //Iron = fooditems.Iron * Serving_Size;
                    //Iron_Unit_Id = fooditems.Iron_Unit_Id;

                    //Potassium = fooditems.Potassium * Serving_Size;
                    //Potassium_Unit_Id = fooditems.Potassium_Unit_Id;

                    //Protein = fooditems.Protein * Serving_Size;
                    //Protein_Unit_Id = fooditems.Protein_Unit_Id;

                    //Sugars = fooditems.Sugars * Serving_Size;
                    //Sugars_Unit_Id = fooditems.Sugars_Unit_Id;

                    //Sodium = fooditems.Sodium * Serving_Size;
                    //Sodium_Unit_Id = fooditems.Sodium_Unit_Id;

                    //VitaminC = fooditems.VitaminC * Serving_Size;
                    //VitaminC_Unit_Id = fooditems.VitaminC_Unit_Id;

                    Serving_Unit = fooditems.Standard_Unit;
                    Serving_Unit_Id = fooditems.Standard_Unit_Id;
                    var item = new Meal_FoodItemsDto
                    {
                        Id = Id,
                        Meal_id = Meal_id,
                        FoodItem_id= FoodItem_id,
                        Serving_Size = Serving_Size,
                        Serving_Unit = Serving_Unit,
                        Sequence_no = Sequence_no,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Serving_Unit_Id = Serving_Unit_Id,
                        Calcium = Calcium,
                        Calcium_Unit_Id = Calcium_Unit_Id,
                        Calories = Calories,
                        Calories_Unit_Id = Calories_Unit_Id,
                        Carbs = Carbs,
                        Carb_Unit_Id = Carb_Unit_Id,
                        Cholesterol = Cholesterol,
                        Cholesterol_Unit_Id = Cholesterol_Unit_Id,
                        VitaminC = VitaminC,
                        VitaminA = VitaminA,
                        VitaminA_Unit_Id = VitaminA_Unit_Id,
                        Dietary_Fiber = Dietary_Fiber,
                        Dietary_Fiber_Unit_Id = Dietary_Fiber_Unit_Id,
                        Iron = Iron,
                        Iron_Unit_Id = Iron_Unit_Id,
                        Monounsaturated_Fat_Unit_Id = Monounsaturated_Fat_Unit_Id,
                        Monounsaturated_Fat = Monounsaturated_Fat,
                        Polyunsaturated_Fat = Polyunsaturated_Fat,
                        Polyunsaturated_Fat_Unit_Id = Polyunsaturated_Fat_Unit_Id,
                        Potassium = Potassium,
                        Potassium_Unit_Id = Potassium_Unit_Id,
                        Protein = Protein,
                        Protein_Unit_Id = Protein_Unit_Id,
                        Saturated_Fat = Saturated_Fat,
                        Saturated_Fat_Unit_Id = Saturated_Fat_Unit_Id,
                        Sodium = Sodium,
                        Sodium_Unit_Id = Sodium_Unit_Id,
                        Sugars = Sugars,
                        Sugars_Unit_Id = Sugars_Unit_Id,
                        Total_Fat = Total_Fat,
                        Total_Fat_Unit_Id = Total_Fat_Unit_Id,
                        Trans_Fat = Trans_Fat,
                        Trans_Fat_Unit_Id = Trans_Fat_Unit_Id,
                        VitaminC_Unit_Id = VitaminC_Unit_Id,
                        // LastChanged = this.TimeStamp
                    };
                    dal.Update(item);
                    var Meal_foodItems = dal.FetchForMeal(Meal_id);
                    double totalCalories = 0;
                    
                    double totalCalcium = 0;
                    double totalCarbs = 0;
                    double totalCholesterol = 0;
                    double totalVitaminC = 0;
                    double totalVitaminA = 0;
                    double totalDietaryFiber = 0;
                    double totalIron = 0;
                    double totalMonounsaturatedFat = 0;
                    double totalPolyunsaturatedFat = 0;
                    double totalPotassium = 0;
                    double totalProtein = 0;
                    double totalSaturatedFat = 0;
                    double totalSodium = 0;
                    double totalSugars = 0;
                    double totalTotalFat = 0;
                    double totalTransFat = 0;

                    foreach (var meal in Meal_foodItems)
                    {
                        totalCalories += Convert.ToDouble(meal.Calories * meal.Serving_Size);
                        totalCalcium += Convert.ToDouble(meal.Calcium * meal.Serving_Size);
                        totalCarbs += Convert.ToDouble(meal.Carbs * meal.Serving_Size);
                        totalCholesterol += Convert.ToDouble(meal.Cholesterol * meal.Serving_Size);
                        totalVitaminC += Convert.ToDouble(meal.VitaminC * meal.Serving_Size);
                        totalVitaminA += Convert.ToDouble(meal.VitaminA * meal.Serving_Size);
                        totalDietaryFiber += Convert.ToDouble(meal.Dietary_Fiber * meal.Serving_Size);
                        totalIron += Convert.ToDouble(meal.Iron);
                        totalMonounsaturatedFat += Convert.ToDouble(meal.Monounsaturated_Fat * meal.Serving_Size);
                        totalPolyunsaturatedFat += Convert.ToDouble(meal.Polyunsaturated_Fat * meal.Serving_Size);
                        totalPotassium += Convert.ToDouble(meal.Potassium * meal.Serving_Size);
                        totalProtein += Convert.ToDouble(meal.Protein * meal.Serving_Size);
                        totalSaturatedFat += Convert.ToDouble(meal.Saturated_Fat * meal.Serving_Size);
                        totalSodium += Convert.ToDouble(meal.Sodium * meal.Serving_Size);
                        totalSugars += Convert.ToDouble(meal.Sugars * meal.Serving_Size);
                        totalTotalFat += Convert.ToDouble(meal.Total_Fat * meal.Serving_Size);
                        totalTransFat += Convert.ToDouble(meal.Trans_Fat * meal.Serving_Size);
                        Calories_Unit_Id = meal.Calories_Unit_Id;
                        Carb_Unit_Id = meal.Carb_Unit_Id;
                        Calcium_Unit_Id = meal.Calcium_Unit_Id;
                        VitaminA_Unit_Id = meal.VitaminA_Unit_Id;
                        Cholesterol_Unit_Id = meal.Cholesterol_Unit_Id;
                        Dietary_Fiber_Unit_Id = meal.Dietary_Fiber_Unit_Id;
                        Saturated_Fat_Unit_Id = meal.Saturated_Fat_Unit_Id;
                        Polyunsaturated_Fat_Unit_Id = meal.Polyunsaturated_Fat_Unit_Id;
                        Monounsaturated_Fat_Unit_Id = meal.Monounsaturated_Fat_Unit_Id;
                        Trans_Fat_Unit_Id = meal.Trans_Fat_Unit_Id;
                        Total_Fat_Unit_Id = meal.Total_Fat_Unit_Id;
                        Iron_Unit_Id = meal.Iron_Unit_Id;
                        Potassium_Unit_Id = meal.Potassium_Unit_Id;
                        Protein_Unit_Id = meal.Protein_Unit_Id;
                        Sugars_Unit_Id = meal.Sugars_Unit_Id;
                        Sodium_Unit_Id = meal.Sodium_Unit_Id;
                        VitaminC_Unit_Id = meal.VitaminC_Unit_Id;
                    }
                    var meals = mealsEdit.Fetch(Meal_id);
                    MealsDto mealsdto = new MealsDto
                    {
                        Id = meals.Id,
                        Active = meals.Active,
                        Name = meals.Name,
                        Description = meals.Description,
                        Deleted = meals.Deleted,
                        Updated_by = meals.Updated_by,
                        Created_by = meals.Created_by,
                        Updated_dt = meals.Updated_dt,
                        Created_dt = meals.Created_dt,
                        Nutritions = new Nutrition_FactsDto
                        {
                            Calories = totalCalories,
                            Calories_Unit_Id = Calories_Unit_Id,
                            Calcium = totalCalcium,
                            Calcium_Unit_Id= Calcium_Unit_Id,
                            Carbs = totalCarbs,
                            Carb_Unit_Id = Carb_Unit_Id,
                            Cholesterol = totalCholesterol,
                            Cholesterol_Unit_Id = Cholesterol_Unit_Id,
                            VitaminA = totalVitaminA,
                            VitaminA_Unit_Id = VitaminA_Unit_Id,
                            VitaminC = totalVitaminC,
                            VitaminC_Unit_Id = VitaminC_Unit_Id,
                            Dietary_Fiber = totalDietaryFiber,
                            Dietary_Fiber_Unit_Id = Dietary_Fiber_Unit_Id,
                            Iron = totalIron,
                            Iron_Unit_Id = Iron_Unit_Id,
                            Monounsaturated_Fat = totalMonounsaturatedFat,
                            Monounsaturated_Fat_Unit_Id = Monounsaturated_Fat_Unit_Id,
                            Polyunsaturated_Fat = totalPolyunsaturatedFat,
                            Polyunsaturated_Fat_Unit_Id = Polyunsaturated_Fat_Unit_Id,
                            Potassium = totalPotassium,
                            Potassium_Unit_Id = Potassium_Unit_Id,
                            Protein = totalProtein,
                            Protein_Unit_Id = Protein_Unit_Id,
                            Saturated_Fat = totalSaturatedFat,
                            Saturated_Fat_Unit_Id = Saturated_Fat_Unit_Id,
                            Sodium = totalSodium,
                            Sodium_Unit_Id = Sodium_Unit_Id,
                            Total_Fat = totalTotalFat,
                            Total_Fat_Unit_Id = Total_Fat_Unit_Id,
                            Trans_Fat = totalTransFat,
                           Trans_Fat_Unit_Id = Trans_Fat_Unit_Id,
                        }
                    };
                    mealsdal.Update(mealsdto);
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
        private void DeleteSelf([Inject] IMeal_FoodItemsDal dal)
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
        private void Delete(int p_Id, [Inject] IMeal_FoodItemsDal dal)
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