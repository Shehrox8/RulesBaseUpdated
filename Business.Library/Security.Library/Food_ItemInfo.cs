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


        public static readonly PropertyInfo<double?> Standard_QuantityProperty =
        RegisterProperty<double?>(nameof(Standard_Quantity));
        [Display(Name = "Standard Quantity")]
        public double? Standard_Quantity
        {
            get { return GetProperty(Standard_QuantityProperty); }
            private set { LoadProperty(Standard_QuantityProperty, value); }
        }

        public static readonly PropertyInfo<string?> Standard_UnitProperty =
        RegisterProperty<string?>(nameof(Standard_Unit));
        [Display(Name = "Standard Unit")]
        public string? Standard_Unit
        {
            get { return GetProperty(Standard_UnitProperty); }
            private set { LoadProperty(Standard_UnitProperty, value); }
        }

        public static readonly PropertyInfo<int?> Category_IdProperty =
        RegisterProperty<int?>(nameof(Category_Id));
        [Display(Name = "Category")]
        public int? Category_Id
        {
            get { return GetProperty(Category_IdProperty); }
            private set { LoadProperty(Category_IdProperty, value); }
        }

        public static readonly PropertyInfo<int?> Standard_Unit_IdProperty =
        RegisterProperty<int?>(nameof(Standard_Unit_Id));
        [Display(Name = "Standard Unit")]
        public int? Standard_Unit_Id
        {
            get { return GetProperty(Standard_Unit_IdProperty); }
            private set { LoadProperty(Standard_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<double?> User_Friendly_QuantityProperty =
        RegisterProperty<double?>(nameof(User_Friendly_Quantity));
        [Display(Name = "User Friendly Quantity")]
        public double? User_Friendly_Quantity
        {
            get { return GetProperty(User_Friendly_QuantityProperty); }
            private set { LoadProperty(User_Friendly_QuantityProperty, value); }
        }

        public static readonly PropertyInfo<string?> User_Friendly_UnitProperty =
        RegisterProperty<string?>(nameof(User_Friendly_Unit));
        [Display(Name = "User Friendly Unit")]
        public string? User_Friendly_Unit
        {
            get { return GetProperty(User_Friendly_UnitProperty); }
            private set { LoadProperty(User_Friendly_UnitProperty, value); }
        }

        public static readonly PropertyInfo<bool> ActiveProperty =
        RegisterProperty<bool>(nameof(Active));
        [Display(Name = "Active")]
        public bool Active
        {
            get { return GetProperty(ActiveProperty); }
            private set { LoadProperty(ActiveProperty, value); }
        }
        public static readonly PropertyInfo<string?> Created_byProperty =
        RegisterProperty<string?>(nameof(Created_by));
        [Display(Name = "Created_by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            private set { LoadProperty(Created_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Created_dtProperty =
        RegisterProperty<DateTime?>(nameof(Created_dt));
        [Display(Name = "Created_dt")]
        public DateTime? Created_dt
        {
            get { return GetProperty(Created_dtProperty); }
            private set { LoadProperty(Created_dtProperty, value); }
        }

        public static readonly PropertyInfo<string?> Updated_byProperty =
        RegisterProperty<string?>(nameof(Updated_by));
        [Display(Name = "Updated_by")]
        public string? Updated_by
        {
            get { return GetProperty(Updated_byProperty); }
            private set { LoadProperty(Updated_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Updated_dtProperty =
        RegisterProperty<DateTime?>(nameof(Updated_dt));
        [Display(Name = "Updated_dt")]
        public DateTime? Updated_dt
        {
            get { return GetProperty(Updated_dtProperty); }
            private set { LoadProperty(Updated_dtProperty, value); }
        }

        public static readonly PropertyInfo<Nutrition_FactsDto> NutritionsProperty =
        RegisterProperty<Nutrition_FactsDto>(nameof(Nutritions));
        [Display(Name = "Nutritions")]
        public Nutrition_FactsDto Nutritions
        {
            get { return GetProperty(NutritionsProperty); }
            private set { LoadProperty(NutritionsProperty, value); }
        }
        // Constructor to initialize Nutritions
        public Food_ItemInfo()
        {
            Nutritions = new Nutrition_FactsDto();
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
            Nutritions = item.Nutritions;
        }
    }
}