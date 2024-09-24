using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using Rule.DalEfCore.Configuration;
using static Google.Cloud.Firestore.V1.StructuredQuery.Types.CompositeFilter.Types;

namespace Rule.Library
{
    [Serializable()]
    public class Patient_Diet_PlanInfo : ReadOnlyBase<Patient_Diet_PlanInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Patient_idProperty = RegisterProperty<int>(c => c.Patient_id);
        [Display(Name = "Patient Id")]
        public int Patient_id
        {
            get { return GetProperty(Patient_idProperty); }
            private set { LoadProperty(Patient_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Provider_idProperty = RegisterProperty<int>(c => c.Provider_id);
        [Display(Name = "Provider Id")]
        public int Provider_id
        {
            get { return GetProperty(Provider_idProperty); }
            private set { LoadProperty(Provider_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Diet_Plan_idProperty = RegisterProperty<int>(c => c.Diet_Plan_id);
        [Display(Name = "Diet Plan Id")]
        public int Diet_Plan_id
        {
            get { return GetProperty(Diet_Plan_idProperty); }
            private set { LoadProperty(Diet_Plan_idProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Start_DateProperty =
RegisterProperty<DateTime?>(nameof(Start_Date));
        [Display(Name = "Satrt Date")]
        public DateTime? Start_Date
        {
            get { return GetProperty(Start_DateProperty); }
            private set { LoadProperty(Start_DateProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> End_DateProperty =
RegisterProperty<DateTime?>(nameof(End_Date));
        [Display(Name = "End Date")]
        public DateTime? End_Date
        {
            get { return GetProperty(End_DateProperty); }
            private set { LoadProperty(End_DateProperty, value); }
        }

        public static readonly PropertyInfo<bool> DeletedProperty = RegisterProperty<bool>(c => c.Deleted);
        [Display(Name = "Deleted")]
        public bool Deleted
        {
            get { return GetProperty(DeletedProperty); }
            private set { LoadProperty(DeletedProperty, value); }
        }
        public static readonly PropertyInfo<bool> AciveProperty = RegisterProperty<bool>(c => c.Acive);
        [Display(Name = "Acive")]
        public bool Acive
        {
            get { return GetProperty(AciveProperty); }
            private set { LoadProperty(AciveProperty, value); }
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

        public static readonly PropertyInfo<string?> Diet_NameProperty =
 RegisterProperty<string?>(nameof(Diet_Name));
        [Display(Name = "Diet_Name")]
        public string? Diet_Name
        {
            get { return GetProperty(Diet_NameProperty); }
            private set { LoadProperty(Diet_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Diet_DescriptionProperty =
RegisterProperty<string?>(nameof(Diet_Description));
        [Display(Name = "Diet_Description")]
        public string? Diet_Description
        {
            get { return GetProperty(Diet_DescriptionProperty); }
            private set { LoadProperty(Diet_DescriptionProperty, value); }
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

//        public static readonly PropertyInfo<List<Diet_Plan_MealsDto>> Diet_Plan_MealsProperty =
//RegisterProperty<List<Diet_Plan_MealsDto>>(nameof(Diet_Plan_Meals));
//        [Display(Name = "Diet Plan Meals")]
//        public List<Diet_Plan_MealsDto> Diet_Plan_Meals
//        {
//            get { return GetProperty(Diet_Plan_MealsProperty); }
//            set { LoadProperty(Diet_Plan_MealsProperty, value); }
//        }


        public static readonly PropertyInfo<List<Patient_Diet_Plan_MealsDto>?> Patient_Diet_Plan_MealsProperty =
RegisterProperty<List<Patient_Diet_Plan_MealsDto>?>(nameof(Patient_Diet_Plan_Meals));
        [Display(Name = "Patient Diet Plan Meals")]
        public List<Patient_Diet_Plan_MealsDto>? Patient_Diet_Plan_Meals
        {
            get { return GetProperty(Patient_Diet_Plan_MealsProperty); }
            set { LoadProperty(Patient_Diet_Plan_MealsProperty, value); }
        }
        public override string ToString()
        {
            return Patient_id + ", " + Provider_id + ", " + Diet_Plan_id + ", ";
        }

        [FetchChild]
        private void Fetch(Patient_Diet_PlanDto item)
        {
            Id = item.Id;
            Patient_id = item.Patient_id;
            Provider_id = item.Provider_id;
            Diet_Plan_id = item.Diet_Plan_id;
            Start_Date = item.Start_Date;
            End_Date = item.End_Date;
            Deleted = item.Deleted;
            Acive = item.Active;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Diet_Description = item.Diet_Description;
            Diet_Name = item.Diet_Name;
            //Diet_Plan_Meals = item.Diet_Plan_Meals;
            Patient_Diet_Plan_Meals = item.Patient_Diet_Plan_Meals;
        }
    }
}