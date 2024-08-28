using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using static Google.Cloud.Firestore.V1.StructuredQuery.Types.CompositeFilter.Types;

namespace Rule.Library
{
    [Serializable()]
    public class Rule_Alert_ActionsInfo : ReadOnlyBase<Rule_Alert_ActionsInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> RuleAlert_idProperty = RegisterProperty<int>(c => c.RuleAlert_id);
        [Display(Name = "Rule Alert id")]
        public int RuleAlert_id
        {
            get { return GetProperty(RuleAlert_idProperty); }
            private set { LoadProperty(RuleAlert_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Action_idProperty = RegisterProperty<int>(c => c.Action_id);
        [Display(Name = "Action Id")]
        public int Action_id
        {
            get { return GetProperty(Action_idProperty); }
            private set { LoadProperty(Action_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Sequence_noProperty = RegisterProperty<int>(c => c.Sequence_no);
        [Display(Name = "Sequence No")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            private set { LoadProperty(Sequence_noProperty, value); }
        }
        public static readonly PropertyInfo<string?> TextProperty =
RegisterProperty<string?>(nameof(Text));
        [Display(Name = "Text")]
        public string? Text
        {
            get { return GetProperty(TextProperty); }
            private set { LoadProperty(TextProperty, value); }
        }

        public static readonly PropertyInfo<string?> SeverityProperty =
RegisterProperty<string?>(nameof(Severity));
        [Display(Name = "Severity")]
        public string? Severity
        {
            get { return GetProperty(SeverityProperty); }
            private set { LoadProperty(SeverityProperty, value); }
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

        public static readonly PropertyInfo<bool?> IsDoneProperty =
RegisterProperty<bool?>(nameof(IsDone));
        [Display(Name = "IsDone")]
        public bool? IsDone
        {
            get { return GetProperty(IsDoneProperty); }
            private set { LoadProperty(IsDoneProperty, value); }
        }


        public override string ToString()
        {
            return RuleAlert_id + ", " + Action_id + ", " + Sequence_no + ", ";
        }

        [FetchChild]
        private void Fetch(Rule_Alert_ActionsDto item)
        {
            Id = item.Id;
            RuleAlert_id = item.RuleAlert_id;
            Action_id = item.Action_id;
            Sequence_no = item.Sequence_no;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Text = item.Text;
            Severity = item.Severity;
            IsDone = item.IsDone;

        }
    }
}