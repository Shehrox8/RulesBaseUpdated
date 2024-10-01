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

        public static readonly PropertyInfo<int?> ActiveProperty = RegisterProperty<int?>(c => c.Active);
        [Display(Name = "Active")]
        public int? Active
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

        public static readonly PropertyInfo<int?> Carb_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Carb_Unit_Id));
        [Display(Name = "Carb _Unit_ Id")]
        public int? Carb_Unit_Id
        {
            get { return GetProperty(Carb_Unit_IdProperty); }
            private set { LoadProperty(Carb_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> CalciumProperty =
            RegisterProperty<double?>(nameof(Calcium));
        [Display(Name = "Calcium")]
        public double? Calcium
        {
            get { return GetProperty(CalciumProperty); }
            private set { LoadProperty(CalciumProperty, value); }
        }

        public static readonly PropertyInfo<int?> Calcium_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Calcium_Unit_Id));
        [Display(Name = "Calcium _Unit_ Id")]
        public int? Calcium_Unit_Id
        {
            get { return GetProperty(Calcium_Unit_IdProperty); }
            private set { LoadProperty(Calcium_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> CholesterolProperty =
            RegisterProperty<double?>(nameof(Cholesterol));
        [Display(Name = "Cholesterol")]
        public double? Cholesterol
        {
            get { return GetProperty(CholesterolProperty); }
            private set { LoadProperty(CholesterolProperty, value); }
        }

        public static readonly PropertyInfo<int?> Cholesterol_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Cholesterol_Unit_Id));
        [Display(Name = "Cholesterol _Unit_ Id")]
        public int? Cholesterol_Unit_Id
        {
            get { return GetProperty(Cholesterol_Unit_IdProperty); }
            private set { LoadProperty(Cholesterol_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Dietary_FiberProperty =
            RegisterProperty<double?>(nameof(Dietary_Fiber));
        [Display(Name = "Dietary Fiber")]
        public double? Dietary_Fiber
        {
            get { return GetProperty(Dietary_FiberProperty); }
            private set { LoadProperty(Dietary_FiberProperty, value); }
        }

        public static readonly PropertyInfo<int?> Dietary_Fiber_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Dietary_Fiber_Unit_Id));
        [Display(Name = "Dietary Fiber _Unit_ Id")]
        public int? Dietary_Fiber_Unit_Id
        {
            get { return GetProperty(Dietary_Fiber_Unit_IdProperty); }
            private set { LoadProperty(Dietary_Fiber_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Saturated_FatProperty =
            RegisterProperty<double?>(nameof(Saturated_Fat));
        [Display(Name = "Saturated Fat")]
        public double? Saturated_Fat
        {
            get { return GetProperty(Saturated_FatProperty); }
            private set { LoadProperty(Saturated_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Saturated_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Saturated_Fat_Unit_Id));
        [Display(Name = "Saturated Fat _Unit_ Id")]
        public int? Saturated_Fat_Unit_Id
        {
            get { return GetProperty(Saturated_Fat_Unit_IdProperty); }
            private set { LoadProperty(Saturated_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Polyunsaturated_FatProperty =
            RegisterProperty<double?>(nameof(Polyunsaturated_Fat));
        [Display(Name = "Polyunsaturated Fat")]
        public double? Polyunsaturated_Fat
        {
            get { return GetProperty(Polyunsaturated_FatProperty); }
            private set { LoadProperty(Polyunsaturated_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Polyunsaturated_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Polyunsaturated_Fat_Unit_Id));
        [Display(Name = "Polyunsaturated Fat _Unit_ Id")]
        public int? Polyunsaturated_Fat_Unit_Id
        {
            get { return GetProperty(Polyunsaturated_Fat_Unit_IdProperty); }
            private set { LoadProperty(Polyunsaturated_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Monounsaturated_FatProperty =
            RegisterProperty<double?>(nameof(Monounsaturated_Fat));
        [Display(Name = "Monounsaturated Fat")]
        public double? Monounsaturated_Fat
        {
            get { return GetProperty(Monounsaturated_FatProperty); }
            private set { LoadProperty(Monounsaturated_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Monounsaturated_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Monounsaturated_Fat_Unit_Id));
        [Display(Name = "Monounsaturated Fat _Unit_ Id")]
        public int? Monounsaturated_Fat_Unit_Id
        {
            get { return GetProperty(Monounsaturated_Fat_Unit_IdProperty); }
            private set { LoadProperty(Monounsaturated_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Trans_FatProperty =
            RegisterProperty<double?>(nameof(Trans_Fat));
        [Display(Name = "Trans Fat")]
        public double? Trans_Fat
        {
            get { return GetProperty(Trans_FatProperty); }
            private set { LoadProperty(Trans_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Trans_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Trans_Fat_Unit_Id));
        [Display(Name = "Trans Fat _Unit_ Id")]
        public int? Trans_Fat_Unit_Id
        {
            get { return GetProperty(Trans_Fat_Unit_IdProperty); }
            private set { LoadProperty(Trans_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> Total_FatProperty =
            RegisterProperty<double?>(nameof(Total_Fat));
        [Display(Name = "Total Fat")]
        public double? Total_Fat
        {
            get { return GetProperty(Total_FatProperty); }
            private set { LoadProperty(Total_FatProperty, value); }
        }

        public static readonly PropertyInfo<int?> Total_Fat_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Total_Fat_Unit_Id));
        [Display(Name = "Total Fat _Unit_ Id")]
        public int? Total_Fat_Unit_Id
        {
            get { return GetProperty(Total_Fat_Unit_IdProperty); }
            private set { LoadProperty(Total_Fat_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> IronProperty =
            RegisterProperty<double?>(nameof(Iron));
        [Display(Name = "Iron")]
        public double? Iron
        {
            get { return GetProperty(IronProperty); }
            private set { LoadProperty(IronProperty, value); }
        }

        public static readonly PropertyInfo<int?> Iron_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Iron_Unit_Id));
        [Display(Name = "Iron _Unit_ Id")]
        public int? Iron_Unit_Id
        {
            get { return GetProperty(Iron_Unit_IdProperty); }
            private set { LoadProperty(Iron_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> PotassiumProperty =
            RegisterProperty<double?>(nameof(Potassium));
        [Display(Name = "Potassium")]
        public double? Potassium
        {
            get { return GetProperty(PotassiumProperty); }
            private set { LoadProperty(PotassiumProperty, value); }
        }

        public static readonly PropertyInfo<int?> Potassium_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Potassium_Unit_Id));
        [Display(Name = "Potassium _Unit_ Id")]
        public int? Potassium_Unit_Id
        {
            get { return GetProperty(Potassium_Unit_IdProperty); }
            private set { LoadProperty(Potassium_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> ProteinProperty =
            RegisterProperty<double?>(nameof(Protein));
        [Display(Name = "Protein")]
        public double? Protein
        {
            get { return GetProperty(ProteinProperty); }
            private set { LoadProperty(ProteinProperty, value); }
        }

        public static readonly PropertyInfo<int?> Protein_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Protein_Unit_Id));
        [Display(Name = "Protein _Unit_ Id")]
        public int? Protein_Unit_Id
        {
            get { return GetProperty(Protein_Unit_IdProperty); }
            private set { LoadProperty(Protein_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SugarsProperty =
            RegisterProperty<double?>(nameof(Sugars));
        [Display(Name = "Sugars")]
        public double? Sugars
        {
            get { return GetProperty(SugarsProperty); }
            private set { LoadProperty(SugarsProperty, value); }
        }

        public static readonly PropertyInfo<int?> Sugars_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Sugars_Unit_Id));
        [Display(Name = "Sugars _Unit_ Id")]
        public int? Sugars_Unit_Id
        {
            get { return GetProperty(Sugars_Unit_IdProperty); }
            private set { LoadProperty(Sugars_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> SodiumProperty =
            RegisterProperty<double?>(nameof(Sodium));
        [Display(Name = "Sodium")]
        public double? Sodium
        {
            get { return GetProperty(SodiumProperty); }
            private set { LoadProperty(SodiumProperty, value); }
        }

        public static readonly PropertyInfo<int?> Sodium_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Sodium_Unit_Id));
        [Display(Name = "Sodium _Unit_ Id")]
        public int? Sodium_Unit_Id
        {
            get { return GetProperty(Sodium_Unit_IdProperty); }
            private set { LoadProperty(Sodium_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<double?> CaloriesProperty =
      RegisterProperty<double?>(nameof(Calories));
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            private set { LoadProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<int?> Calories_Unit_IdProperty =
            RegisterProperty<int?>(nameof(Calories_Unit_Id));
        [Display(Name = "Calories _Unit_ Id")]
        public int? Calories_Unit_Id
        {
            get { return GetProperty(Calories_Unit_IdProperty); }
            private set { LoadProperty(Calories_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> VitaminAProperty =
            RegisterProperty<double?>(nameof(VitaminA));
        [Display(Name = "Vitamin A")]
        public double? VitaminA
        {
            get { return GetProperty(VitaminAProperty); }
            private set { LoadProperty(VitaminAProperty, value); }
        }

        public static readonly PropertyInfo<int?> VitaminA_Unit_IdProperty =
            RegisterProperty<int?>(nameof(VitaminA_Unit_Id));
        [Display(Name = "Vitamin A _Unit_ Id")]
        public int? VitaminA_Unit_Id
        {
            get { return GetProperty(VitaminA_Unit_IdProperty); }
            private set { LoadProperty(VitaminA_Unit_IdProperty, value); }
        }

        public static readonly PropertyInfo<double?> VitaminCProperty =
            RegisterProperty<double?>(nameof(VitaminC));
        [Display(Name = "Vitamin C")]
        public double? VitaminC
        {
            get { return GetProperty(VitaminCProperty); }
            private set { LoadProperty(VitaminCProperty, value); }
        }

        public static readonly PropertyInfo<int?> VitaminC_Unit_IdProperty =
            RegisterProperty<int?>(nameof(VitaminC_Unit_Id));
        [Display(Name = "Vitamin C _Unit_ Id")]
        public int? VitaminC_Unit_Id
        {
            get { return GetProperty(VitaminC_Unit_IdProperty); }
            private set { LoadProperty(VitaminC_Unit_IdProperty, value); }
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
            Calcium_Unit_Id = item.Calcium_Unit_Id;
            Calories = item.Calories;
            Calories_Unit_Id = item.Calories_Unit_Id;
            Carbs = item.Carbs;
            Carb_Unit_Id = item.Carb_Unit_Id;
            Cholesterol = item.Cholesterol;
            Cholesterol_Unit_Id = item.Cholesterol_Unit_Id;
            VitaminC = item.VitaminC;
            VitaminA = item.VitaminA;
            VitaminA_Unit_Id = item.VitaminA_Unit_Id;
            Dietary_Fiber = item.Dietary_Fiber;
            Dietary_Fiber_Unit_Id = item.Dietary_Fiber_Unit_Id;
            Iron = item.Iron;
            Iron_Unit_Id = item.Iron_Unit_Id;
            Monounsaturated_Fat_Unit_Id = item.Monounsaturated_Fat_Unit_Id;
            Monounsaturated_Fat = item.Monounsaturated_Fat;
            Polyunsaturated_Fat = item.Polyunsaturated_Fat;
            Polyunsaturated_Fat_Unit_Id = item.Polyunsaturated_Fat_Unit_Id;
            Potassium = item.Potassium;
            Potassium_Unit_Id = item.Potassium_Unit_Id;
            Protein = item.Protein;
            Protein_Unit_Id = item.Protein_Unit_Id;
            Saturated_Fat = item.Saturated_Fat;
            Saturated_Fat_Unit_Id = item.Saturated_Fat_Unit_Id;
            Sodium = item.Sodium;
            Sodium_Unit_Id = item.Sodium_Unit_Id;
            Sugars = item.Sugars;
            Sugars_Unit_Id = item.Sugars_Unit_Id;
            Total_Fat = item.Total_Fat;
            Total_Fat_Unit_Id = item.Total_Fat_Unit_Id;
            Trans_Fat = item.Trans_Fat;
            Trans_Fat_Unit_Id = item.Trans_Fat_Unit_Id;
            VitaminC_Unit_Id = item.VitaminC_Unit_Id;
        }
    }
}