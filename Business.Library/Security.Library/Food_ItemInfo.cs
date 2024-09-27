using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Food_ItemInfo : ReadOnlyBase<Food_ItemInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> NameProperty =
      RegisterProperty<string?>(c => c.Name);
        [Display(Name = "Name")]
        public string? Name
        {
            get { return GetProperty(NameProperty); }
            private set { LoadProperty(NameProperty, value); }
        }


        public static readonly PropertyInfo<string?> DescriptionProperty = RegisterProperty<string?>(c => c.Description);
        [Display(Name = "Description")]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            private set { LoadProperty(DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<int?> Standard_QuantityProperty = RegisterProperty<int?>(c => c.Standard_Quantity);
        [Display(Name = "Standard_Quantity")]
        public int? Standard_Quantity
        {
            get { return GetProperty(Standard_QuantityProperty); }
            private set { LoadProperty(Standard_QuantityProperty, value); }
        }

        public static readonly PropertyInfo<string?> Standard_UnitProperty = RegisterProperty<string?>(c => c.Standard_Unit);
        [Display(Name = "Standard_Unit")]
        public string? Standard_Unit
        {
            get { return GetProperty(Standard_UnitProperty); }
            private set { LoadProperty(Standard_UnitProperty, value); }
        }
        public static readonly PropertyInfo<int?> Standard_Unit_IdProperty =
RegisterProperty<int?>(nameof(Standard_Unit_Id));
        [Display(Name = "Standard_Unit_Id")]
        public int? Standard_Unit_Id
        {
            get { return GetProperty(Standard_Unit_IdProperty); }
            private set { LoadProperty(Standard_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<int?> User_Friendly_QuantityProperty = RegisterProperty<int?>(c => c.User_Friendly_Quantity);
        [Display(Name = "User_Friendly_Quantity")]
        public int? User_Friendly_Quantity
        {
            get { return GetProperty(User_Friendly_QuantityProperty); }
            private set { LoadProperty(User_Friendly_QuantityProperty, value); }
        }


        public static readonly PropertyInfo<string?> User_Friendly_UnitProperty = RegisterProperty<string?>(c => c.User_Friendly_Unit);
        [Display(Name = "User_Friendly_Unit")]
        public string? User_Friendly_Unit
        {
            get { return GetProperty(User_Friendly_UnitProperty); }
            private set { LoadProperty(User_Friendly_UnitProperty, value); }
        }

        public static readonly PropertyInfo<bool?> ActiveProperty = RegisterProperty<bool?>(c => c.Active);
        [Display(Name = "Active")]
        public bool? Active
        {
            get { return GetProperty(ActiveProperty); }
            private set { LoadProperty(ActiveProperty, value); }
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

        public static readonly PropertyInfo<double?> CarbsProperty =
            RegisterProperty<double?>(nameof(Carbs));
        [Display(Name = "Carbs")]
        public double? Carbs
        {
            get { return GetProperty(CarbsProperty); }
            private set { LoadProperty(CarbsProperty, value); }
        }

        public static readonly PropertyInfo<int?> CarbUnitIdProperty =
            RegisterProperty<int?>(nameof(CarbUnitId));
        [Display(Name = "Carb Unit Id")]
        public int? CarbUnitId
        {
            get { return GetProperty(CarbUnitIdProperty); }
            private set { LoadProperty(CarbUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> CalciumProperty =
            RegisterProperty<double?>(nameof(Calcium));
        [Display(Name = "Calcium")]
        public double? Calcium
        {
            get { return GetProperty(CalciumProperty); }
            private set { LoadProperty(CalciumProperty, value); }
        }

        public static readonly PropertyInfo<int?> CalciumUnitIdProperty =
            RegisterProperty<int?>(nameof(CalciumUnitId));
        [Display(Name = "Calcium Unit Id")]
        public int? CalciumUnitId
        {
            get { return GetProperty(CalciumUnitIdProperty); }
            private set { LoadProperty(CalciumUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> CholesterolProperty =
            RegisterProperty<double?>(nameof(Cholesterol));
        [Display(Name = "Cholesterol")]
        public double? Cholesterol
        {
            get { return GetProperty(CholesterolProperty); }
            private set { LoadProperty(CholesterolProperty, value); }
        }

        public static readonly PropertyInfo<int?> CholesterolUnitIdProperty =
            RegisterProperty<int?>(nameof(CholesterolUnitId));
        [Display(Name = "Cholesterol Unit Id")]
        public int? CholesterolUnitId
        {
            get { return GetProperty(CholesterolUnitIdProperty); }
            private set { LoadProperty(CholesterolUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> DietaryFiberProperty =
            RegisterProperty<double?>(nameof(DietaryFiber));
        [Display(Name = "Dietary Fiber")]
        public double? DietaryFiber
        {
            get { return GetProperty(DietaryFiberProperty); }
            private set { LoadProperty(DietaryFiberProperty, value); }
        }

        public static readonly PropertyInfo<int?> DietaryFiberUnitIdProperty =
            RegisterProperty<int?>(nameof(DietaryFiberUnitId));
        [Display(Name = "Dietary Fiber Unit Id")]
        public int? DietaryFiberUnitId
        {
            get { return GetProperty(DietaryFiberUnitIdProperty); }
            private set { LoadProperty(DietaryFiberUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SaturatedFatProperty =
            RegisterProperty<double?>(nameof(SaturatedFat));
        [Display(Name = "Saturated Fat")]
        public double? SaturatedFat
        {
            get { return GetProperty(SaturatedFatProperty); }
            private set { LoadProperty(SaturatedFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> SaturatedFatUnitIdProperty =
            RegisterProperty<int?>(nameof(SaturatedFatUnitId));
        [Display(Name = "Saturated Fat Unit Id")]
        public int? SaturatedFatUnitId
        {
            get { return GetProperty(SaturatedFatUnitIdProperty); }
            private set { LoadProperty(SaturatedFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> PolyunsaturatedFatProperty =
            RegisterProperty<double?>(nameof(PolyunsaturatedFat));
        [Display(Name = "Polyunsaturated Fat")]
        public double? PolyunsaturatedFat
        {
            get { return GetProperty(PolyunsaturatedFatProperty); }
            private set { LoadProperty(PolyunsaturatedFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> PolyunsaturatedFatUnitIdProperty =
            RegisterProperty<int?>(nameof(PolyunsaturatedFatUnitId));
        [Display(Name = "Polyunsaturated Fat Unit Id")]
        public int? PolyunsaturatedFatUnitId
        {
            get { return GetProperty(PolyunsaturatedFatUnitIdProperty); }
            private set { LoadProperty(PolyunsaturatedFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> MonounsaturatedFatProperty =
            RegisterProperty<double?>(nameof(MonounsaturatedFat));
        [Display(Name = "Monounsaturated Fat")]
        public double? MonounsaturatedFat
        {
            get { return GetProperty(MonounsaturatedFatProperty); }
            private set { LoadProperty(MonounsaturatedFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> MonounsaturatedFatUnitIdProperty =
            RegisterProperty<int?>(nameof(MonounsaturatedFatUnitId));
        [Display(Name = "Monounsaturated Fat Unit Id")]
        public int? MonounsaturatedFatUnitId
        {
            get { return GetProperty(MonounsaturatedFatUnitIdProperty); }
            private set { LoadProperty(MonounsaturatedFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> TransFatProperty =
            RegisterProperty<double?>(nameof(TransFat));
        [Display(Name = "Trans Fat")]
        public double? TransFat
        {
            get { return GetProperty(TransFatProperty); }
            private set { LoadProperty(TransFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> TransFatUnitIdProperty =
            RegisterProperty<int?>(nameof(TransFatUnitId));
        [Display(Name = "Trans Fat Unit Id")]
        public int? TransFatUnitId
        {
            get { return GetProperty(TransFatUnitIdProperty); }
            private set { LoadProperty(TransFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> TotalFatProperty =
            RegisterProperty<double?>(nameof(TotalFat));
        [Display(Name = "Total Fat")]
        public double? TotalFat
        {
            get { return GetProperty(TotalFatProperty); }
            private set { LoadProperty(TotalFatProperty, value); }
        }

        public static readonly PropertyInfo<int?> TotalFatUnitIdProperty =
            RegisterProperty<int?>(nameof(TotalFatUnitId));
        [Display(Name = "Total Fat Unit Id")]
        public int? TotalFatUnitId
        {
            get { return GetProperty(TotalFatUnitIdProperty); }
            private set { LoadProperty(TotalFatUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> IronProperty =
            RegisterProperty<double?>(nameof(Iron));
        [Display(Name = "Iron")]
        public double? Iron
        {
            get { return GetProperty(IronProperty); }
            private set { LoadProperty(IronProperty, value); }
        }

        public static readonly PropertyInfo<int?> IronUnitIdProperty =
            RegisterProperty<int?>(nameof(IronUnitId));
        [Display(Name = "Iron Unit Id")]
        public int? IronUnitId
        {
            get { return GetProperty(IronUnitIdProperty); }
            private set { LoadProperty(IronUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> PotassiumProperty =
            RegisterProperty<double?>(nameof(Potassium));
        [Display(Name = "Potassium")]
        public double? Potassium
        {
            get { return GetProperty(PotassiumProperty); }
            private set { LoadProperty(PotassiumProperty, value); }
        }

        public static readonly PropertyInfo<int?> PotassiumUnitIdProperty =
            RegisterProperty<int?>(nameof(PotassiumUnitId));
        [Display(Name = "Potassium Unit Id")]
        public int? PotassiumUnitId
        {
            get { return GetProperty(PotassiumUnitIdProperty); }
            private set { LoadProperty(PotassiumUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> ProteinProperty =
            RegisterProperty<double?>(nameof(Protein));
        [Display(Name = "Protein")]
        public double? Protein
        {
            get { return GetProperty(ProteinProperty); }
            private set { LoadProperty(ProteinProperty, value); }
        }

        public static readonly PropertyInfo<int?> ProteinUnitIdProperty =
            RegisterProperty<int?>(nameof(ProteinUnitId));
        [Display(Name = "Protein Unit Id")]
        public int? ProteinUnitId
        {
            get { return GetProperty(ProteinUnitIdProperty); }
            private set { LoadProperty(ProteinUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SugarsProperty =
            RegisterProperty<double?>(nameof(Sugars));
        [Display(Name = "Sugars")]
        public double? Sugars
        {
            get { return GetProperty(SugarsProperty); }
            private set { LoadProperty(SugarsProperty, value); }
        }

        public static readonly PropertyInfo<int?> SugarsUnitIdProperty =
            RegisterProperty<int?>(nameof(SugarsUnitId));
        [Display(Name = "Sugars Unit Id")]
        public int? SugarsUnitId
        {
            get { return GetProperty(SugarsUnitIdProperty); }
            private set { LoadProperty(SugarsUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SodiumProperty =
            RegisterProperty<double?>(nameof(Sodium));
        [Display(Name = "Sodium")]
        public double? Sodium
        {
            get { return GetProperty(SodiumProperty); }
            private set { LoadProperty(SodiumProperty, value); }
        }

        public static readonly PropertyInfo<int?> SodiumUnitIdProperty =
            RegisterProperty<int?>(nameof(SodiumUnitId));
        [Display(Name = "Sodium Unit Id")]
        public int? SodiumUnitId
        {
            get { return GetProperty(SodiumUnitIdProperty); }
            private set { LoadProperty(SodiumUnitIdProperty, value); }
        }
        public static readonly PropertyInfo<double?> CaloriesProperty =
      RegisterProperty<double?>(nameof(Calories));
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            private set { LoadProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<int?> CaloriesUnitIdProperty =
            RegisterProperty<int?>(nameof(CaloriesUnitId));
        [Display(Name = "Calories Unit Id")]
        public int? CaloriesUnitId
        {
            get { return GetProperty(CaloriesUnitIdProperty); }
            private set { LoadProperty(CaloriesUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> VitaminAProperty =
            RegisterProperty<double?>(nameof(VitaminA));
        [Display(Name = "Vitamin A")]
        public double? VitaminA
        {
            get { return GetProperty(VitaminAProperty); }
            private set { LoadProperty(VitaminAProperty, value); }
        }

        public static readonly PropertyInfo<int?> VitaminAUnitIdProperty =
            RegisterProperty<int?>(nameof(VitaminAUnitId));
        [Display(Name = "Vitamin A Unit Id")]
        public int? VitaminAUnitId
        {
            get { return GetProperty(VitaminAUnitIdProperty); }
            private set { LoadProperty(VitaminAUnitIdProperty, value); }
        }

        public static readonly PropertyInfo<double?> VitaminCProperty =
            RegisterProperty<double?>(nameof(VitaminC));
        [Display(Name = "Vitamin C")]
        public double? VitaminC
        {
            get { return GetProperty(VitaminCProperty); }
            private set { LoadProperty(VitaminCProperty, value); }
        }

        public static readonly PropertyInfo<int?> VitaminCUnitIdProperty =
            RegisterProperty<int?>(nameof(VitaminCUnitId));
        [Display(Name = "Vitamin C Unit Id")]
        public int? VitaminCUnitId
        {
            get { return GetProperty(VitaminCUnitIdProperty); }
            private set { LoadProperty(VitaminCUnitIdProperty, value); }
        }

        public override string ToString()
        {
            return Id + ", " + Name;
        }

        [FetchChild]
        private void Fetch(Food_ItemDto item)
        {

            Id = item.Id;
            Name = item.Name;
            Description = item.Description;
            Standard_Quantity = item.Standard_Quantity;
            Standard_Unit = item.Standard_Unit;
            User_Friendly_Quantity = item.User_Friendly_Quantity;
            User_Friendly_Unit = item.User_Friendly_Unit;
            Active = item.Active;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Standard_Unit_Id = item.Standard_Unit_Id;
            Calcium = item.Calcium;
            CalciumUnitId = item.CalciumUnitId;
            Calories = item.Calories;
            CaloriesUnitId = item.CaloriesUnitId;
            Carbs = item.Carbs;
            CarbUnitId = item.CarbUnitId;
            Cholesterol = item.Cholesterol;
            CholesterolUnitId = item.CholesterolUnitId;
            VitaminC = item.VitaminC;
            VitaminA = item.VitaminA;
            VitaminAUnitId = item.VitaminAUnitId;
            DietaryFiber = item.DietaryFiber;
            DietaryFiberUnitId = item.DietaryFiberUnitId;
            Iron = item.Iron;
            IronUnitId = item.IronUnitId;
            MonounsaturatedFatUnitId = item.MonounsaturatedFatUnitId;
            MonounsaturatedFat = item.MonounsaturatedFat;
            PolyunsaturatedFat = item.PolyunsaturatedFat;
            PolyunsaturatedFatUnitId = item.PolyunsaturatedFatUnitId;
            Potassium = item.Potassium;
            PotassiumUnitId = item.PotassiumUnitId;
            Protein = item.Protein;
            ProteinUnitId = item.ProteinUnitId;
            SaturatedFat = item.SaturatedFat;
            SaturatedFatUnitId = item.SaturatedFatUnitId;
            Sodium = item.Sodium;
            SodiumUnitId = item.SodiumUnitId;
            Sugars = item.Sugars;
            SugarsUnitId = item.SugarsUnitId;
            TotalFat = item.TotalFat;
            TotalFatUnitId = item.TotalFatUnitId;
            TransFat = item.TransFat;
            TransFatUnitId = item.TransFatUnitId;
            VitaminCUnitId = item.VitaminCUnitId;
        }
    }
}