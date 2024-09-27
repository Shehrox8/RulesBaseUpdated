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
        [Display(Name = "FoodItem_id")]
        public int FoodItem_id
        {
            get { return GetProperty(FoodItem_idProperty); }
            set { SetProperty(FoodItem_idProperty, value); }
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
        public static readonly PropertyInfo<int> Sequence_noProperty =
RegisterProperty<int>(nameof(Sequence_no));
        [Display(Name = "Sequence_no")]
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

        public static readonly PropertyInfo<int?> CarbUnitIdProperty =
            RegisterProperty<int?>(nameof(CarbUnitId));
        [Display(Name = "Carb Unit Id")]
        public int? CarbUnitId
        {
            get { return GetProperty(CarbUnitIdProperty); }
            set { SetProperty(CarbUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> CalciumProperty =
            RegisterProperty<double?>(nameof(Calcium));
        [Display(Name = "Calcium")]
        public double? Calcium
        {
            get { return GetProperty(CalciumProperty); }
            set { SetProperty(CalciumProperty, value); }
        }

        public static readonly PropertyInfo<int?> CalciumUnitIdProperty =
            RegisterProperty<int?>(nameof(CalciumUnitId));
        [Display(Name = "Calcium Unit Id")]
        public int? CalciumUnitId
        {
            get { return GetProperty(CalciumUnitIdProperty); }
            set { SetProperty(CalciumUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> CholesterolProperty =
            RegisterProperty<double?>(nameof(Cholesterol));
        [Display(Name = "Cholesterol")]
        public double? Cholesterol
        {
            get { return GetProperty(CholesterolProperty); }
            set { SetProperty(CholesterolProperty, value); }
        }

        public static readonly PropertyInfo<int?> CholesterolUnitIdProperty =
            RegisterProperty<int?>(nameof(CholesterolUnitId));
        [Display(Name = "Cholesterol Unit Id")]
        public int? CholesterolUnitId
        {
            get { return GetProperty(CholesterolUnitIdProperty); }
            set { SetProperty(CholesterolUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> DietaryFiberProperty =
            RegisterProperty<double?>(nameof(DietaryFiber));
        [Display(Name = "Dietary Fiber")]
        public double? DietaryFiber
        {
            get { return GetProperty(DietaryFiberProperty); }
            set { SetProperty(DietaryFiberProperty, value); }
        }

        public static readonly PropertyInfo<int?> DietaryFiberUnitIdProperty =
            RegisterProperty<int?>(nameof(DietaryFiberUnitId));
        [Display(Name = "Dietary Fiber Unit Id")]
        public int? DietaryFiberUnitId
        {
            get { return GetProperty(DietaryFiberUnitIdProperty); }
            set { SetProperty(DietaryFiberUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SaturatedFatProperty =
            RegisterProperty<double?>(nameof(SaturatedFat));
        [Display(Name = "Saturated Fat")]
        public double? SaturatedFat
        {
            get { return GetProperty(SaturatedFatProperty); }
            set { SetProperty(SaturatedFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> SaturatedFatUnitIdProperty =
            RegisterProperty<int?>(nameof(SaturatedFatUnitId));
        [Display(Name = "Saturated Fat Unit Id")]
        public int? SaturatedFatUnitId
        {
            get { return GetProperty(SaturatedFatUnitIdProperty); }
            set { SetProperty(SaturatedFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> PolyunsaturatedFatProperty =
            RegisterProperty<double?>(nameof(PolyunsaturatedFat));
        [Display(Name = "Polyunsaturated Fat")]
        public double? PolyunsaturatedFat
        {
            get { return GetProperty(PolyunsaturatedFatProperty); }
            set { SetProperty(PolyunsaturatedFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> PolyunsaturatedFatUnitIdProperty =
            RegisterProperty<int?>(nameof(PolyunsaturatedFatUnitId));
        [Display(Name = "Polyunsaturated Fat Unit Id")]
        public int? PolyunsaturatedFatUnitId
        {
            get { return GetProperty(PolyunsaturatedFatUnitIdProperty); }
            set { SetProperty(PolyunsaturatedFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> MonounsaturatedFatProperty =
            RegisterProperty<double?>(nameof(MonounsaturatedFat));
        [Display(Name = "Monounsaturated Fat")]
        public double? MonounsaturatedFat
        {
            get { return GetProperty(MonounsaturatedFatProperty); }
            set { SetProperty(MonounsaturatedFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> MonounsaturatedFatUnitIdProperty =
            RegisterProperty<int?>(nameof(MonounsaturatedFatUnitId));
        [Display(Name = "Monounsaturated Fat Unit Id")]
        public int? MonounsaturatedFatUnitId
        {
            get { return GetProperty(MonounsaturatedFatUnitIdProperty); }
            set { SetProperty(MonounsaturatedFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> TransFatProperty =
            RegisterProperty<double?>(nameof(TransFat));
        [Display(Name = "Trans Fat")]
        public double? TransFat
        {
            get { return GetProperty(TransFatProperty); }
            set { SetProperty(TransFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> TransFatUnitIdProperty =
            RegisterProperty<int?>(nameof(TransFatUnitId));
        [Display(Name = "Trans Fat Unit Id")]
        public int? TransFatUnitId
        {
            get { return GetProperty(TransFatUnitIdProperty); }
            set { SetProperty(TransFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> TotalFatProperty =
            RegisterProperty<double?>(nameof(TotalFat));
        [Display(Name = "Total Fat")]
        public double? TotalFat
        {
            get { return GetProperty(TotalFatProperty); }
            set { SetProperty(TotalFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> TotalFatUnitIdProperty =
            RegisterProperty<int?>(nameof(TotalFatUnitId));
        [Display(Name = "Total Fat Unit Id")]
        public int? TotalFatUnitId
        {
            get { return GetProperty(TotalFatUnitIdProperty); }
            set { SetProperty(TotalFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> IronProperty =
            RegisterProperty<double?>(nameof(Iron));
        [Display(Name = "Iron")]
        public double? Iron
        {
            get { return GetProperty(IronProperty); }
            set { SetProperty(IronProperty, value); }
        }

        public static readonly PropertyInfo<int?> IronUnitIdProperty =
            RegisterProperty<int?>(nameof(IronUnitId));
        [Display(Name = "Iron Unit Id")]
        public int? IronUnitId
        {
            get { return GetProperty(IronUnitIdProperty); }
            set { SetProperty(IronUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> PotassiumProperty =
            RegisterProperty<double?>(nameof(Potassium));
        [Display(Name = "Potassium")]
        public double? Potassium
        {
            get { return GetProperty(PotassiumProperty); }
            set { SetProperty(PotassiumProperty, value); }
        }

        public static readonly PropertyInfo<int?> PotassiumUnitIdProperty =
            RegisterProperty<int?>(nameof(PotassiumUnitId));
        [Display(Name = "Potassium Unit Id")]
        public int? PotassiumUnitId
        {
            get { return GetProperty(PotassiumUnitIdProperty); }
            set { SetProperty(PotassiumUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> ProteinProperty =
            RegisterProperty<double?>(nameof(Protein));
        [Display(Name = "Protein")]
        public double? Protein
        {
            get { return GetProperty(ProteinProperty); }
            set { SetProperty(ProteinProperty, value); }
        }

        public static readonly PropertyInfo<int?> ProteinUnitIdProperty =
            RegisterProperty<int?>(nameof(ProteinUnitId));
        [Display(Name = "Protein Unit Id")]
        public int? ProteinUnitId
        {
            get { return GetProperty(ProteinUnitIdProperty); }
            set { SetProperty(ProteinUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SugarsProperty =
            RegisterProperty<double?>(nameof(Sugars));
        [Display(Name = "Sugars")]
        public double? Sugars
        {
            get { return GetProperty(SugarsProperty); }
            set { SetProperty(SugarsProperty, value); }
        }

        public static readonly PropertyInfo<int?> SugarsUnitIdProperty =
            RegisterProperty<int?>(nameof(SugarsUnitId));
        [Display(Name = "Sugars Unit Id")]
        public int? SugarsUnitId
        {
            get { return GetProperty(SugarsUnitIdProperty); }
            set { SetProperty(SugarsUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SodiumProperty =
            RegisterProperty<double?>(nameof(Sodium));
        [Display(Name = "Sodium")]
        public double? Sodium
        {
            get { return GetProperty(SodiumProperty); }
            set { SetProperty(SodiumProperty, value); }
        }

        public static readonly PropertyInfo<int?> SodiumUnitIdProperty =
            RegisterProperty<int?>(nameof(SodiumUnitId));
        [Display(Name = "Sodium Unit Id")]
        public int? SodiumUnitId
        {
            get { return GetProperty(SodiumUnitIdProperty); }
            set { SetProperty(SodiumUnitIdProperty, value); }
        }
        public static readonly PropertyInfo<double?> CaloriesProperty =
      RegisterProperty<double?>(nameof(Calories));
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            set { SetProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<int?> CaloriesUnitIdProperty =
            RegisterProperty<int?>(nameof(CaloriesUnitId));
        [Display(Name = "Calories Unit Id")]
        public int? CaloriesUnitId
        {
            get { return GetProperty(CaloriesUnitIdProperty); }
            set { SetProperty(CaloriesUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> VitaminAProperty =
            RegisterProperty<double?>(nameof(VitaminA));
        [Display(Name = "Vitamin A")]
        public double? VitaminA
        {
            get { return GetProperty(VitaminAProperty); }
            set { SetProperty(VitaminAProperty, value); }
        }

        public static readonly PropertyInfo<int?> VitaminAUnitIdProperty =
            RegisterProperty<int?>(nameof(VitaminAUnitId));
        [Display(Name = "Vitamin A Unit Id")]
        public int? VitaminAUnitId
        {
            get { return GetProperty(VitaminAUnitIdProperty); }
            set { SetProperty(VitaminAUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> VitaminCProperty =
            RegisterProperty<double?>(nameof(VitaminC));
        [Display(Name = "Vitamin C")]
        public double? VitaminC
        {
            get { return GetProperty(VitaminCProperty); }
            set { SetProperty(VitaminCProperty, value); }
        }

        public static readonly PropertyInfo<int?> VitaminCUnitIdProperty =
            RegisterProperty<int?>(nameof(VitaminCUnitId));
        [Display(Name = "Vitamin C Unit Id")]
        public int? VitaminCUnitId
        {
            get { return GetProperty(VitaminCUnitIdProperty); }
            set { SetProperty(VitaminCUnitIdProperty, value); }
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
                    CalciumUnitId = data.CalciumUnitId;
                    Calories = data.Calories;
                    CaloriesUnitId = data.CaloriesUnitId;
                    Carbs = data.Carbs;
                    CarbUnitId = data.CarbUnitId;
                    Cholesterol = data.Cholesterol;
                    CholesterolUnitId = data.CholesterolUnitId;
                    VitaminC = data.VitaminC;
                    VitaminA = data.VitaminA;
                    VitaminAUnitId = data.VitaminAUnitId;
                    DietaryFiber = data.DietaryFiber;
                    DietaryFiberUnitId = data.DietaryFiberUnitId;
                    Iron = data.Iron;
                    IronUnitId = data.IronUnitId;
                    MonounsaturatedFatUnitId = data.MonounsaturatedFatUnitId;
                    MonounsaturatedFat = data.MonounsaturatedFat;
                    PolyunsaturatedFat = data.PolyunsaturatedFat;
                    PolyunsaturatedFatUnitId = data.PolyunsaturatedFatUnitId;
                    Potassium = data.Potassium;
                    PotassiumUnitId = data.PotassiumUnitId;
                    Protein = data.Protein;
                    ProteinUnitId = data.ProteinUnitId;
                    SaturatedFat = data.SaturatedFat;
                    SaturatedFatUnitId = data.SaturatedFatUnitId;
                    Sodium = data.Sodium;
                    SodiumUnitId = data.SodiumUnitId;
                    Sugars = data.Sugars;
                    SugarsUnitId = data.SugarsUnitId;
                    TotalFat = data.TotalFat;
                    TotalFatUnitId = data.TotalFatUnitId;
                    TransFat = data.TransFat;
                    TransFatUnitId = data.TransFatUnitId;
                    VitaminCUnitId = data.VitaminCUnitId;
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
                    Calories = data.Calories;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Serving_Unit_Id = data.Serving_Unit_Id;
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
                    Calories = fooditems.Calories * Serving_Size;
                    CaloriesUnitId = fooditems.CaloriesUnitId;

                    Carbs = fooditems.Carbs * Serving_Size;
                    CarbUnitId = fooditems.CarbUnitId;

                    Calcium = fooditems.Calcium * Serving_Size;
                    CalciumUnitId = fooditems.CalciumUnitId;

                    VitaminA = fooditems.VitaminA * Serving_Size;
                    VitaminAUnitId = fooditems.VitaminAUnitId;

                    Cholesterol = fooditems.Cholesterol * Serving_Size;
                    CholesterolUnitId = fooditems.CholesterolUnitId;

                    DietaryFiber = fooditems.DietaryFiber * Serving_Size;
                    DietaryFiberUnitId = fooditems.DietaryFiberUnitId;

                    SaturatedFat = fooditems.SaturatedFat * Serving_Size;
                    SaturatedFatUnitId = fooditems.SaturatedFatUnitId;

                    PolyunsaturatedFat = fooditems.PolyunsaturatedFat * Serving_Size;
                    PolyunsaturatedFatUnitId = fooditems.PolyunsaturatedFatUnitId;

                    MonounsaturatedFat = fooditems.MonounsaturatedFat * Serving_Size;
                    MonounsaturatedFatUnitId = fooditems.MonounsaturatedFatUnitId;

                    TransFat = fooditems.TransFat * Serving_Size;
                    TransFatUnitId = fooditems.TransFatUnitId;

                    TotalFat = fooditems.TotalFat * Serving_Size;
                    TotalFatUnitId = fooditems.TotalFatUnitId;

                    Iron = fooditems.Iron * Serving_Size;
                    IronUnitId = fooditems.IronUnitId;

                    Potassium = fooditems.Potassium * Serving_Size;
                    PotassiumUnitId = fooditems.PotassiumUnitId;

                    Protein = fooditems.Protein * Serving_Size;
                    ProteinUnitId = fooditems.ProteinUnitId;

                    Sugars = fooditems.Sugars * Serving_Size;
                    SugarsUnitId = fooditems.SugarsUnitId;

                    Sodium = fooditems.Sodium * Serving_Size;
                    SodiumUnitId = fooditems.SodiumUnitId;

                    VitaminC = fooditems.VitaminC * Serving_Size;
                    VitaminCUnitId = fooditems.VitaminCUnitId;

                    Serving_Unit =  fooditems.Standard_Unit;
                    Serving_Unit_Id = fooditems.Standard_Unit_Id;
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
                        CalciumUnitId = CalciumUnitId,
                        Calories = Calories,
                        CaloriesUnitId = CaloriesUnitId,
                        Carbs = Carbs,
                        CarbUnitId = CarbUnitId,
                        Cholesterol = Cholesterol,
                        CholesterolUnitId = CholesterolUnitId,
                        VitaminC = VitaminC,
                        VitaminA = VitaminA,
                        VitaminAUnitId = VitaminAUnitId,
                        DietaryFiber = DietaryFiber,
                        DietaryFiberUnitId = DietaryFiberUnitId,
                        Iron = Iron,
                        IronUnitId = IronUnitId,
                        MonounsaturatedFatUnitId = MonounsaturatedFatUnitId,
                        MonounsaturatedFat = MonounsaturatedFat,
                        PolyunsaturatedFat = PolyunsaturatedFat,
                        PolyunsaturatedFatUnitId = PolyunsaturatedFatUnitId,
                        Potassium = Potassium,
                        PotassiumUnitId = PotassiumUnitId,
                        Protein = Protein,
                        ProteinUnitId = ProteinUnitId,
                        SaturatedFat = SaturatedFat,
                        SaturatedFatUnitId = SaturatedFatUnitId,
                        Sodium = Sodium,
                        SodiumUnitId = SodiumUnitId,
                        Sugars = Sugars,
                        SugarsUnitId = SugarsUnitId,
                        TotalFat = TotalFat,
                        TotalFatUnitId = TotalFatUnitId,
                        TransFat = TransFat,
                        TransFatUnitId = TransFatUnitId,
                        VitaminCUnitId = VitaminCUnitId,
                    };
                    dal.Insert(item);

                    Id = item.Id;
                    var Meal_foodItems = dal.FetchForMeal(Meal_id);
                    double tempCalories = 0.0;
                    foreach (var meal in Meal_foodItems)
                    {
                        tempCalories += Convert.ToDouble(meal.Calories);
                    }
                    var meals = mealsEdit.Fetch(Meal_id);
                    MealsDto mealsdto = new MealsDto
                    { 
                        Active= meals.Active,
                        Name = meals.Name,
                        Description = meals.Description,
                        Calories= tempCalories,
                        Deleted = meals.Deleted,
                        Catagory_id = meals.Catagory_id,
                        Updated_by = meals.Updated_by,
                        Created_by = meals.Created_by,
                        Updated_dt = meals.Updated_dt,
                        Created_dt = meals.Created_dt,
                    };
                    mealsdal.Update(mealsdto);
                    //Calories = tempCalories;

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
        private void Update([Inject] IMeal_FoodItemsDal dal, [Inject] IFood_ItemDal foodItemDal,
             [Inject] IDataPortal<MealsEdit> mealsEdit, [Inject] IMealsDal mealsdal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var fooditems = foodItemDal.FetchCalories(FoodItem_id);
                    Calories = fooditems.Calories * Serving_Size;
                    CaloriesUnitId = fooditems.CaloriesUnitId;

                    Carbs = fooditems.Carbs * Serving_Size;
                    CarbUnitId = fooditems.CarbUnitId;

                    Calcium = fooditems.Calcium * Serving_Size;
                    CalciumUnitId = fooditems.CalciumUnitId;

                    VitaminA = fooditems.VitaminA * Serving_Size;
                    VitaminAUnitId = fooditems.VitaminAUnitId;

                    Cholesterol = fooditems.Cholesterol * Serving_Size;
                    CholesterolUnitId = fooditems.CholesterolUnitId;

                    DietaryFiber = fooditems.DietaryFiber * Serving_Size;
                    DietaryFiberUnitId = fooditems.DietaryFiberUnitId;

                    SaturatedFat = fooditems.SaturatedFat * Serving_Size;
                    SaturatedFatUnitId = fooditems.SaturatedFatUnitId;

                    PolyunsaturatedFat = fooditems.PolyunsaturatedFat * Serving_Size;
                    PolyunsaturatedFatUnitId = fooditems.PolyunsaturatedFatUnitId;

                    MonounsaturatedFat = fooditems.MonounsaturatedFat * Serving_Size;
                    MonounsaturatedFatUnitId = fooditems.MonounsaturatedFatUnitId;

                    TransFat = fooditems.TransFat * Serving_Size;
                    TransFatUnitId = fooditems.TransFatUnitId;

                    TotalFat = fooditems.TotalFat * Serving_Size;
                    TotalFatUnitId = fooditems.TotalFatUnitId;

                    Iron = fooditems.Iron * Serving_Size;
                    IronUnitId = fooditems.IronUnitId;

                    Potassium = fooditems.Potassium * Serving_Size;
                    PotassiumUnitId = fooditems.PotassiumUnitId;

                    Protein = fooditems.Protein * Serving_Size;
                    ProteinUnitId = fooditems.ProteinUnitId;

                    Sugars = fooditems.Sugars * Serving_Size;
                    SugarsUnitId = fooditems.SugarsUnitId;

                    Sodium = fooditems.Sodium * Serving_Size;
                    SodiumUnitId = fooditems.SodiumUnitId;

                    VitaminC = fooditems.VitaminC * Serving_Size;
                    VitaminCUnitId = fooditems.VitaminCUnitId;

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
                        CalciumUnitId = CalciumUnitId,
                        Calories = Calories,
                        CaloriesUnitId = CaloriesUnitId,
                        Carbs = Carbs,
                        CarbUnitId = CarbUnitId,
                        Cholesterol = Cholesterol,
                        CholesterolUnitId = CholesterolUnitId,
                        VitaminC = VitaminC,
                        VitaminA = VitaminA,
                        VitaminAUnitId = VitaminAUnitId,
                        DietaryFiber = DietaryFiber,
                        DietaryFiberUnitId = DietaryFiberUnitId,
                        Iron = Iron,
                        IronUnitId = IronUnitId,
                        MonounsaturatedFatUnitId = MonounsaturatedFatUnitId,
                        MonounsaturatedFat = MonounsaturatedFat,
                        PolyunsaturatedFat = PolyunsaturatedFat,
                        PolyunsaturatedFatUnitId = PolyunsaturatedFatUnitId,
                        Potassium = Potassium,
                        PotassiumUnitId = PotassiumUnitId,
                        Protein = Protein,
                        ProteinUnitId = ProteinUnitId,
                        SaturatedFat = SaturatedFat,
                        SaturatedFatUnitId = SaturatedFatUnitId,
                        Sodium = Sodium,
                        SodiumUnitId = SodiumUnitId,
                        Sugars = Sugars,
                        SugarsUnitId = SugarsUnitId,
                        TotalFat = TotalFat,
                        TotalFatUnitId = TotalFatUnitId,
                        TransFat = TransFat,
                        TransFatUnitId = TransFatUnitId,
                        VitaminCUnitId = VitaminCUnitId,
                        // LastChanged = this.TimeStamp
                    };
                    dal.Update(item);
                    var Meal_foodItems = dal.FetchForMeal(Meal_id);
                    double tempCalories = 0.0;
                    foreach (var meal in Meal_foodItems)
                    {
                        tempCalories += Convert.ToDouble(meal.Calories);
                    }
                    var meals = mealsEdit.Fetch(Meal_id);
                    MealsDto mealsdto = new MealsDto
                    {
                        Active = meals.Active,
                        Name = meals.Name,
                        Description = meals.Description,
                        Calories = tempCalories,
                        Deleted = meals.Deleted,
                        Catagory_id = meals.Catagory_id,
                        Updated_by = meals.Updated_by,
                        Created_by = meals.Created_by,
                        Updated_dt = meals.Updated_dt,
                        Created_dt = meals.Created_dt,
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