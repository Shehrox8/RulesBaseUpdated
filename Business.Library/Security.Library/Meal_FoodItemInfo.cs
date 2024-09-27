using System;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Meal_FoodItemsInfo : ReadOnlyBase<Meal_FoodItemsInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Meal_idProperty = RegisterProperty<int>(c => c.Meal_id);
        [Display(Name = "Meal_id")]
        public int Meal_id
        {
            get { return GetProperty(Meal_idProperty); }
            private set { LoadProperty(Meal_idProperty, value); }
        }

        public static readonly PropertyInfo<int> FoodItem_idProperty = RegisterProperty<int>(c => c.FoodItem_id);
        [Display(Name = "FoodItem_id")]
        public int FoodItem_id
        {
            get { return GetProperty(FoodItem_idProperty); }
            private set { LoadProperty(FoodItem_idProperty, value); }
        }

        public static readonly PropertyInfo<double?> Serving_SizeProperty = RegisterProperty<double?>(c => c.Serving_Size);
        [Display(Name = "Serving_Size")]
        public double? Serving_Size
        {
            get { return GetProperty(Serving_SizeProperty); }
            private set { LoadProperty(Serving_SizeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Serving_UnitProperty =
      RegisterProperty<string?>(c => c.Serving_Unit);
        [Display(Name = "Serving_Unit")]
        public string? Serving_Unit
        {
            get { return GetProperty(Serving_UnitProperty); }
            private set { LoadProperty(Serving_UnitProperty, value); }
        }
        public static readonly PropertyInfo<int?> Serving_Unit_IdProperty =
RegisterProperty<int?>(nameof(Serving_Unit_Id));
        [Display(Name = "Serving_Unit_Id")]
        public int? Serving_Unit_Id
        {
            get { return GetProperty(Serving_Unit_IdProperty); }
            private set { LoadProperty(Serving_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<int> Sequence_noProperty = RegisterProperty<int>(c => c.Sequence_no);
        [Display(Name = "Sequence_no")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            private set { LoadProperty(Sequence_noProperty, value); }
        }

        public static readonly PropertyInfo<int> Catagory_idProperty = RegisterProperty<int>(c => c.Catagory_id);
        [Display(Name = "Catagory_id")]
        public int Catagory_id
        {
            get { return GetProperty(Catagory_idProperty); }
            private set { LoadProperty(Catagory_idProperty, value); }
        }

        public static readonly PropertyInfo<string?> Created_byProperty =
  RegisterProperty<string?>(c => c.Created_by);
        [Display(Name = "Created_by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            private set { LoadProperty(Created_byProperty, value); }
        }

        public static readonly PropertyInfo<string?> Food_Item_NameProperty =
 RegisterProperty<string?>(c => c.Food_Item_Name);
        [Display(Name = "Food_Item_Name")]
        public string? Food_Item_Name
        {
            get { return GetProperty(Food_Item_NameProperty); }
            private set { LoadProperty(Food_Item_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Food_Item_DescriptionProperty =
 RegisterProperty<string?>(c => c.Food_Item_Description);
        [Display(Name = "Food_Item_Description")]
        public string? Food_Item_Description
        {
            get { return GetProperty(Food_Item_DescriptionProperty); }
            private set { LoadProperty(Food_Item_DescriptionProperty, value); }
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
        [FetchChild]
        private void Fetch(Meal_FoodItemsDto item)
        {

            Id = item.Id;
            Meal_id = item.Meal_id;
            FoodItem_id = item.FoodItem_id;
            Serving_Size = item.Serving_Size;
            Serving_Unit = item.Serving_Unit;
            Sequence_no = item.Sequence_no;
            Calories = item.Calories;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Food_Item_Name = item.Food_item_Name;
            Food_Item_Description = item.Food_item_Description;
            Serving_Unit_Id = item.Serving_Unit_Id;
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