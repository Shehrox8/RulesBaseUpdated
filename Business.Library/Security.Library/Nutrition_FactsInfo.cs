//using System;
//using System.ComponentModel.DataAnnotations;
//using System.Drawing;
//using Csla;
//using Rule.Dal;

//namespace Rule.Library
//{
//    [Serializable()]
//    public class Nutrition_FactsInfo : ReadOnlyBase<Nutrition_FactsInfo>
//    {

//        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
//        [Display(Name = "Id")]
//        public int Id
//        {
//            get { return GetProperty(IdProperty); }
//            private set { LoadProperty(IdProperty, value); }
//        }

//        public static readonly PropertyInfo<int> Food_idProperty = RegisterProperty<int>(c => c.Food_id);
//        [Display(Name = "Food_id")]
//        public int Food_id
//        {
//            get { return GetProperty(Food_idProperty); }
//            private set { LoadProperty(Food_idProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> CarbsProperty =
//      RegisterProperty<string?>(c => c.Carbs);
//        [Display(Name = "Carbs")]
//        public string? Carbs
//        {
//            get { return GetProperty(CarbsProperty); }
//            private set { LoadProperty(CarbsProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> CalciumProperty =
//      RegisterProperty<string?>(c => c.Calcium);
//        [Display(Name = "Calcium")]
//        public string? Calcium
//        {
//            get { return GetProperty(CalciumProperty); }
//            private set { LoadProperty(CalciumProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> CholesterolProperty =
//      RegisterProperty<string?>(c => c.Cholesterol);
//        [Display(Name = "Cholesterol")]
//        public string? Cholesterol
//        {
//            get { return GetProperty(CholesterolProperty); }
//            private set { LoadProperty(CholesterolProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Dietary_FiberProperty =
//      RegisterProperty<string?>(c => c.Dietary_Fiber);
//        [Display(Name = "Dietary Fiber")]
//        public string? Dietary_Fiber
//        {
//            get { return GetProperty(Dietary_FiberProperty); }
//            private set { LoadProperty(Dietary_FiberProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Saturated_FatProperty =
//      RegisterProperty<string?>(c => c.Saturated_Fat);
//        [Display(Name = "Saturated Fat")]
//        public string? Saturated_Fat
//        {
//            get { return GetProperty(Saturated_FatProperty); }
//            private set { LoadProperty(Saturated_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Polyunsaturated_FatProperty =
//      RegisterProperty<string?>(c => c.Polyunsaturated_Fat);
//        [Display(Name = "Polyunsaturated Fat")]
//        public string? Polyunsaturated_Fat
//        {
//            get { return GetProperty(Polyunsaturated_FatProperty); }
//            private set { LoadProperty(Polyunsaturated_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Monounsaturated_FatProperty =
//      RegisterProperty<string?>(c => c.Monounsaturated_Fat);
//        [Display(Name = "Monounsaturated Fat")]
//        public string? Monounsaturated_Fat
//        {
//            get { return GetProperty(Monounsaturated_FatProperty); }
//            private set { LoadProperty(Monounsaturated_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Trans_FatProperty =
//      RegisterProperty<string?>(c => c.Trans_Fat);
//        [Display(Name = "Trans Fat")]
//        public string? Trans_Fat
//        {
//            get { return GetProperty(Trans_FatProperty); }
//            private set { LoadProperty(Trans_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Total_FatProperty =
//      RegisterProperty<string?>(c => c.Total_Fat);
//        [Display(Name = "Total Fat")]
//        public string? Total_Fat
//        {
//            get { return GetProperty(Total_FatProperty); }
//            private set { LoadProperty(Total_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> IronProperty =
//      RegisterProperty<string?>(c => c.Iron);
//        [Display(Name = "Iron")]
//        public string? Iron
//        {
//            get { return GetProperty(IronProperty); }
//            private set { LoadProperty(IronProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> PotassiumProperty =
//      RegisterProperty<string?>(c => c.Potassium);
//        [Display(Name = "Potassium")]
//        public string? Potassium
//        {
//            get { return GetProperty(PotassiumProperty); }
//            private set { LoadProperty(PotassiumProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> ProteinProperty =
//      RegisterProperty<string?>(c => c.Protein);
//        [Display(Name = "Protein")]
//        public string? Protein
//        {
//            get { return GetProperty(ProteinProperty); }
//            private set { LoadProperty(ProteinProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> SugarsProperty =
//      RegisterProperty<string?>(c => c.Sugars);
//        [Display(Name = "Sugars")]
//        public string? Sugars
//        {
//            get { return GetProperty(SugarsProperty); }
//            private set { LoadProperty(SugarsProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> SodiumProperty =
//      RegisterProperty<string?>(c => c.Sodium);
//        [Display(Name = "Sodium")]
//        public string? Sodium
//        {
//            get { return GetProperty(SodiumProperty); }
//            private set { LoadProperty(SodiumProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> VitaminAProperty =
//      RegisterProperty<string?>(c => c.VitaminA);
//        [Display(Name = "VitaminA")]
//        public string? VitaminA
//        {
//            get { return GetProperty(VitaminAProperty); }
//            private set { LoadProperty(VitaminAProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> VitaminCProperty =
//      RegisterProperty<string?>(c => c.VitaminC);
//        [Display(Name = "VitaminC")]
//        public string? VitaminC
//        {
//            get { return GetProperty(VitaminCProperty); }
//            private set { LoadProperty(VitaminCProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> CaloriesProperty =
//      RegisterProperty<string?>(c => c.Calories);
//        [Display(Name = "Calories")]
//        public string? Calories
//        {
//            get { return GetProperty(CaloriesProperty); }
//            private set { LoadProperty(CaloriesProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Created_byProperty =
//  RegisterProperty<string?>(c => c.Created_by);
//        [Display(Name = "Created_by")]
//        public string? Created_by
//        {
//            get { return GetProperty(Created_byProperty); }
//            private set { LoadProperty(Created_byProperty, value); }
//        }

//        public static readonly PropertyInfo<DateTime?> Created_dtProperty =
//  RegisterProperty<DateTime?>(c => c.Created_dt);
//        [Display(Name = "Created_dt")]
//        public DateTime? Created_dt
//        {
//            get { return GetProperty(Created_dtProperty); }
//            private set { LoadProperty(Created_dtProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Updated_byProperty =
//  RegisterProperty<string?>(c => c.Updated_by);
//        [Display(Name = "Updated_by")]
//        public string? Updated_by
//        {
//            get { return GetProperty(Updated_byProperty); }
//            private set { LoadProperty(Updated_byProperty, value); }
//        }

//        public static readonly PropertyInfo<DateTime?> Updated_dtProperty =
//  RegisterProperty<DateTime?>(c => c.Updated_dt);
//        [Display(Name = "Updated_dt")]
//        public DateTime? Updated_dt
//        {
//            get { return GetProperty(Updated_dtProperty); }
//            private set { LoadProperty(Updated_dtProperty, value); }
//        }

//        [FetchChild]
//        private void Fetch(Nutrition_FactsDto item)
//        {

//            Id = item.Id;
//            Carbs = item.Carbs;
//            Calcium = item.Calcium;
//            Cholesterol = item.Cholesterol;
//            Dietary_Fiber = item.Dietary_Fiber;
//            Saturated_Fat = item.Saturated_Fat;
//            Polyunsaturated_Fat = item.Polyunsaturated_Fat;
//            Monounsaturated_Fat = item.Monounsaturated_Fat;
//            Trans_Fat = item.Trans_Fat;
//            Total_Fat = item.Total_Fat;
//            Iron = item.Iron;
//            Potassium = item.Potassium;
//            Protein = item.Protein;
//            Sugars = item.Sugars;
//            Sodium = item.Sodium;
//            VitaminA = item.VitaminA;
//            VitaminC = item.VitaminC;
//            Calories = item.Calories;
//            Created_by = item.Created_by;
//            Created_dt = item.Created_dt;
//            Updated_by = item.Updated_by;
//            Updated_dt = item.Updated_dt;
//        }
//    }
//}