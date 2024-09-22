using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using static Google.Cloud.Firestore.V1.StructuredQuery.Types.CompositeFilter.Types;

namespace Rule.Library
{
    [Serializable()]
    public class Patient_Diet_Plan_NotesInfo : ReadOnlyBase<Patient_Diet_Plan_NotesInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Patient_Diet_PlanIdProperty = RegisterProperty<int>(c => c.Patient_Diet_PlanId);
        [Display(Name = "Patient_Diet_PlanId")]
        public int Patient_Diet_PlanId
        {
            get { return GetProperty(Patient_Diet_PlanIdProperty); }
            private set { LoadProperty(Patient_Diet_PlanIdProperty, value); }
        }



        public static readonly PropertyInfo<DateTime?> DateProperty = RegisterProperty<DateTime?>(c => c.Date);
        [Display(Name = "Date")]
        public DateTime? Date
        {
            get { return GetProperty(DateProperty); }
            private set { LoadProperty(DateProperty, value); }
        }

        public static readonly PropertyInfo<string?> NotesProperty = RegisterProperty<string?>(c => c.Notes);
        [Display(Name = "Notes")]
        public string? Notes
        {
            get { return GetProperty(NotesProperty); }
            private set { LoadProperty(NotesProperty, value); }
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


        public override string ToString()
        {
            return Id + ", ";
        }

        [FetchChild]
        private void Fetch(Patient_Diet_Plan_NotesDto item)
        {

            Id = item.Id;
            Patient_Diet_PlanId = item.Patient_Diet_Plan_Id;
            Date = item.Date;
            Notes = item.Notes;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
        }
    }
}