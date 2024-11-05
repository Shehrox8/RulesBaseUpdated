using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Diet_Plan_TimingInfo : ReadOnlyBase<Diet_Plan_TimingInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Diet_Plan_IdProperty =
   RegisterProperty<int>(nameof(Diet_Plan_Id));
        [Display(Name = "Diet Plan")]
        [Required]
        public int Diet_Plan_Id
        {
            get { return GetProperty(Diet_Plan_IdProperty); }
            private set { LoadProperty(Diet_Plan_IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Timing_IdProperty =
RegisterProperty<int>(nameof(Timing_Id));
        [Display(Name = "Timing")]
        [Required]
        public int Timing_Id
        {
            get { return GetProperty(Timing_IdProperty); }
            private set { LoadProperty(Timing_IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> TimeProperty =
RegisterProperty<string?>(nameof(Time));
        [Display(Name = "Time")]
        [Required]
        public string? Time
        {
            get { return GetProperty(TimeProperty); }
            private set { LoadProperty(TimeProperty, value); }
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

        //public override string ToString()
        //{
        //    return Id + ", " + Name;
        //}

        [FetchChild]
        private void Fetch(Diet_Plan_TimingDto item)
        {

            Id = item.Id;
            Diet_Plan_Id = item.Diet_Plan_Id;
            Timing_Id = item.Timing_Id;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Time = item.Time;
        }
    }
}