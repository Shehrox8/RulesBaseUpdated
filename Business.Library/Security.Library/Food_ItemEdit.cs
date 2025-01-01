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
    public class Food_ItemEdit : CslaBaseTypes.BusinessBase<Food_ItemEdit>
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

        public static readonly PropertyInfo<double?> Standard_QuantityProperty =
RegisterProperty<double?>(nameof(Standard_Quantity));
        [Display(Name = "Standard Quantity")]
        public double? Standard_Quantity
        {
            get { return GetProperty(Standard_QuantityProperty); }
            set { SetProperty(Standard_QuantityProperty, value); }
        }

        public static readonly PropertyInfo<string?> Standard_UnitProperty =
RegisterProperty<string?>(nameof(Standard_Unit));
        [Display(Name = "Standard Unit")]
        public string? Standard_Unit
        {
            get { return GetProperty(Standard_UnitProperty); }
            set { SetProperty(Standard_UnitProperty, value); }
        }

        public static readonly PropertyInfo<int?> Standard_Unit_IdProperty =
RegisterProperty<int?>(nameof(Standard_Unit_Id));
        [Display(Name = "Standard Unit")]
        public int? Standard_Unit_Id
        {
            get { return GetProperty(Standard_Unit_IdProperty); }
            set { SetProperty(Standard_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<int?> Category_IdProperty =
RegisterProperty<int?>(nameof(Category_Id));
        [Display(Name = "Category")]
        public int? Category_Id
        {
            get { return GetProperty(Category_IdProperty); }
            set { SetProperty(Category_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> User_Friendly_QuantityProperty =
RegisterProperty<double?>(nameof(User_Friendly_Quantity));
        [Display(Name = "User Friendly Quantity")]
        public double? User_Friendly_Quantity
        {
            get { return GetProperty(User_Friendly_QuantityProperty); }
            set { SetProperty(User_Friendly_QuantityProperty, value); }
        }

        public static readonly PropertyInfo<string?> User_Friendly_UnitProperty =
RegisterProperty<string?>(nameof(User_Friendly_Unit));
        [Display(Name = "User Friendly Unit")]
        public string? User_Friendly_Unit
        {
            get { return GetProperty(User_Friendly_UnitProperty); }
            set { SetProperty(User_Friendly_UnitProperty, value); }
        }

        public static readonly PropertyInfo<bool> ActiveProperty =
RegisterProperty<bool>(nameof(Active));
        [Display(Name = "Active")]
        public bool Active
        {
            get { return GetProperty(ActiveProperty); }
            set { SetProperty(ActiveProperty, value); }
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
        [Display(Name = "Carb Unit")]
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
        [Display(Name = "Calcium Unit")]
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
        [Display(Name = "Cholesterol Unit")]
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
        [Display(Name = "Dietary Fiber Unit")]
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
        [Display(Name = "Saturated FatUnit")]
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
        [Display(Name = "Polyunsaturated Fat Unit")]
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
        [Display(Name = "Monounsaturated Fat Unit")]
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
        [Display(Name = "Trans Fat Unit")]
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
        [Display(Name = "Total Fat Unit")]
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
        [Display(Name = "Iron Unit")]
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
        [Display(Name = "Potassium Unit")]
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
        [Display(Name = "Protein Unit")]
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
        [Display(Name = "Sugars Unit")]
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
        [Display(Name = "Sodium Unit")]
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
        [Display(Name = "Calories Unit")]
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
        [Display(Name = "Vitamin A Unit")]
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
        [Display(Name = "Vitamin C Unit")]
        public int? VitaminC_Unit_Id
        {
            get { return GetProperty(VitaminC_Unit_IdProperty); }
            set { SetProperty(VitaminC_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<Nutrition_FactsDto> NutritionsProperty =
         RegisterProperty<Nutrition_FactsDto>(nameof(Nutritions));
        [Display(Name = "Nutritions")]
        public Nutrition_FactsDto Nutritions
        {
            get { return GetProperty(NutritionsProperty); }
            set { SetProperty(NutritionsProperty, value); }
        }


        public class Factory
        {
            private IDataPortal<Food_ItemEdit> _dataPortal;

            public Factory(IDataPortal<Food_ItemEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Food_ItemEdit> NewFood_ItemAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Food_ItemEdit> GetFood_ItemAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Food_ItemEdit NewFood_Item()
            {
                return _dataPortal.Create();
            }

            public Food_ItemEdit GetFood_Item(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteFood_ItemAsync(int p_Id)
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
           

        }
        protected static IDataPortal<Food_ItemEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Food_ItemEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationFood_Item([Inject] AddObjectAuthorizationRulesContext authContext)
        {
     
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            
            base.OnChildChanged(e);
        }

        private class NoDuplicateResource : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (Food_ItemEdit)context.Target;
            }
        }

        private class StartDateGTEndDate : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (Food_ItemEdit)context.Target;

            }
        }
       

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        // Helper method to assign nutrition values
        private void AssignNutritionValues(Nutrition_FactsDto nutritions)
        {
            if (nutritions == null) return;
            //Nutritions = new Nutrition_FactsDto();
            Calcium = nutritions.Calcium;
             Calcium_Unit_Id = nutritions.Calcium_Unit_Id;
             Calories = nutritions.Calories;
             Calories_Unit_Id = nutritions.Calories_Unit_Id;
             Carbs = nutritions.Carbs;
             Carb_Unit_Id = nutritions.Carb_Unit_Id;
             Cholesterol = nutritions.Cholesterol;
             Cholesterol_Unit_Id = nutritions.Cholesterol_Unit_Id;
             VitaminC = nutritions.VitaminC;
             VitaminC_Unit_Id = nutritions.VitaminC_Unit_Id;
             VitaminA = nutritions.VitaminA;
             VitaminA_Unit_Id = nutritions.VitaminA_Unit_Id;
             Dietary_Fiber = nutritions.Dietary_Fiber;
             Dietary_Fiber_Unit_Id = nutritions.Dietary_Fiber_Unit_Id;
             Iron = nutritions.Iron;
             Iron_Unit_Id = nutritions.Iron_Unit_Id;
             Monounsaturated_Fat = nutritions.Monounsaturated_Fat;
             Monounsaturated_Fat_Unit_Id = nutritions.Monounsaturated_Fat_Unit_Id;
             Polyunsaturated_Fat = nutritions.Polyunsaturated_Fat;
             Polyunsaturated_Fat_Unit_Id = nutritions.Polyunsaturated_Fat_Unit_Id;
             Potassium = nutritions.Potassium;
             Potassium_Unit_Id = nutritions.Potassium_Unit_Id;
             Protein = nutritions.Protein;
             Protein_Unit_Id = nutritions.Protein_Unit_Id;
             Saturated_Fat = nutritions.Saturated_Fat;
             Saturated_Fat_Unit_Id = nutritions.Saturated_Fat_Unit_Id;
             Sodium = nutritions.Sodium;
             Sodium_Unit_Id = nutritions.Sodium_Unit_Id;
             Sugars = nutritions.Sugars;
             Sugars_Unit_Id = nutritions.Sugars_Unit_Id;
             Total_Fat = nutritions.Total_Fat;
             Total_Fat_Unit_Id = nutritions.Total_Fat_Unit_Id;
             Trans_Fat = nutritions.Trans_Fat;
             Trans_Fat_Unit_Id = nutritions.Trans_Fat_Unit_Id;
        }

        [Fetch]
        private  void Fetch(int p_Id, [Inject] IFood_ItemDal dal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                             Id = data.Id;
                             Name = data.Name;
                             Description = data.Description;
                             Standard_Quantity = data.Standard_Quantity;
                             Standard_Unit = data.Standard_Unit;
                             User_Friendly_Quantity = data.User_Friendly_Quantity;
                             User_Friendly_Unit = data.User_Friendly_Unit;
                             Active = data.Active;
                             Created_by = data.Created_by;
                             Created_dt = data.Created_dt;
                             Updated_by = data.Updated_by;
                             Updated_dt = data.Updated_dt;
                             Standard_Unit_Id = data.Standard_Unit_Id;
                             Category_Id = data.Category_Id;
                            AssignNutritionValues(data.Nutritions);


                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IFood_ItemDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Food_ItemDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        Standard_Quantity = Standard_Quantity,
                        Standard_Unit = Standard_Unit,
                        User_Friendly_Quantity = User_Friendly_Quantity,
                        User_Friendly_Unit = User_Friendly_Unit,
                        Active = Active,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Standard_Unit_Id = Standard_Unit_Id,
                        Category_Id = Category_Id,
                        Nutritions = new Nutrition_FactsDto
                        {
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
                        }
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
        private void Update([Inject] IFood_ItemDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Food_ItemDto
                    {
                        Id = this.Id,
                        Name = this.Name,
                        Description = this.Description,
                        Standard_Quantity = this.Standard_Quantity,
                        Standard_Unit = this.Standard_Unit,
                        User_Friendly_Quantity = this.User_Friendly_Quantity,
                        User_Friendly_Unit = this.User_Friendly_Unit,
                        Active = this.Active,
                        Created_by = this.Created_by,
                        Created_dt = this.Created_dt,
                        Updated_by = this.Updated_by,
                        Updated_dt = this.Updated_dt,
                        Standard_Unit_Id = this.Standard_Unit_Id,
                        Category_Id = this.Category_Id,
                        Nutritions = new Nutrition_FactsDto
                        {
                            Calcium = this.Calcium,
                            Calcium_Unit_Id = this.Calcium_Unit_Id,
                            Calories = this.Calories,
                            Calories_Unit_Id = this.Calories_Unit_Id,
                            Carbs = this.Carbs,
                            Carb_Unit_Id = this.Carb_Unit_Id,
                            Cholesterol = this.Cholesterol,
                            Cholesterol_Unit_Id = this.Cholesterol_Unit_Id,
                            VitaminC = this.VitaminC,
                            VitaminA = this.VitaminA,
                            VitaminA_Unit_Id = this.VitaminA_Unit_Id,
                            Dietary_Fiber = this.Dietary_Fiber,
                            Dietary_Fiber_Unit_Id = this.Dietary_Fiber_Unit_Id,
                            Iron = this.Iron,
                            Iron_Unit_Id = this.Iron_Unit_Id,
                            Monounsaturated_Fat_Unit_Id = this.Monounsaturated_Fat_Unit_Id,
                            Monounsaturated_Fat = this.Monounsaturated_Fat,
                            Polyunsaturated_Fat = this.Polyunsaturated_Fat,
                            Polyunsaturated_Fat_Unit_Id = this.Polyunsaturated_Fat_Unit_Id,
                            Potassium = this.Potassium,
                            Potassium_Unit_Id = this.Potassium_Unit_Id,
                            Protein = this.Protein,
                            Protein_Unit_Id = this.Protein_Unit_Id,
                            Saturated_Fat = this.Saturated_Fat,
                            Saturated_Fat_Unit_Id = this.Saturated_Fat_Unit_Id,
                            Sodium = this.Sodium,
                            Sodium_Unit_Id = this.Sodium_Unit_Id,
                            Sugars = this.Sugars,
                            Sugars_Unit_Id = this.Sugars_Unit_Id,
                            Total_Fat = this.Total_Fat,
                            Total_Fat_Unit_Id = this.Total_Fat_Unit_Id,
                            Trans_Fat = this.Trans_Fat,
                            Trans_Fat_Unit_Id = this.Trans_Fat_Unit_Id,
                            VitaminC_Unit_Id = this.VitaminC_Unit_Id,
                        }
                    };
                    dal.Update(item);
                }
                FieldManager.UpdateChildren(Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IFood_ItemDal dal)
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
        private void Delete(int p_Id, [Inject] IFood_ItemDal dal)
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