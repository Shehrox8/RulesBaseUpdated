using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using static Google.Cloud.Firestore.V1.StructuredQuery.Types.CompositeFilter.Types;

namespace Rule.Library
{
    [Serializable()]
    public class Rule_ActionsNewInfo : ReadOnlyBase<Rule_ActionsNewInfo>
    {

        public static readonly PropertyInfo<int> Rule_idProperty = RegisterProperty<int>(c => c.Rule_id);
        [Display(Name = "Rule_id")]
        public int Rule_id
        {
            get { return GetProperty(Rule_idProperty); }
            private set { LoadProperty(Rule_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Actions_idProperty = RegisterProperty<int>(c => c.Actions_id);
        [Display(Name = "Actions_id")]
        public int Actions_id
        {
            get { return GetProperty(Actions_idProperty); }
            private set { LoadProperty(Actions_idProperty, value); }
        }

        public static readonly PropertyInfo<int> ActionTaker_idProperty = RegisterProperty<int>(c => c.ActionTaker_id);
        [Display(Name = "ActionTaker_id")]
        public int ActionTaker_id
        {
            get { return GetProperty(ActionTaker_idProperty); }
            private set { LoadProperty(ActionTaker_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Sequence_noProperty = RegisterProperty<int>(c => c.Sequence_no);
        [Display(Name = "Sequence_no")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            private set { LoadProperty(Sequence_noProperty, value); }
        }

        public static readonly PropertyInfo<string?> Created_byProperty =
  RegisterProperty<string?>(c => c.Created_by);
        [Display(Name = "Created_by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            private set { LoadProperty(Created_byProperty, value); }
        }
        public static readonly PropertyInfo<string?> Action_NameyProperty =
 RegisterProperty<string?>(c => c.Action_Name);
        [Display(Name = "Action Name")]
        public string? Action_Name
        {
            get { return GetProperty(Action_NameyProperty); }
            private set { LoadProperty(Action_NameyProperty, value); }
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

        public static readonly PropertyInfo<string?> Severity_NameeProperty =
RegisterProperty<string?>(c => c.Severity_Name);
        [Display(Name = "Severity Name")]
        public string? Severity_Name
        {
            get { return GetProperty(Severity_NameeProperty); }
            private set { LoadProperty(Severity_NameeProperty, value); }
        }
        public static readonly PropertyInfo<int?> Severity_IdProperty =
RegisterProperty<int?>(nameof(Severity_Id));
        [Display(Name = "Severity")]
        public int? Severity_Id
        {
            get { return GetProperty(Severity_IdProperty); }
            private set { LoadProperty(Severity_IdProperty, value); }
        }
        public override string ToString()
        {
            return Rule_id + ", " + Actions_id + ", " + ActionTaker_id + ", ";
        }

        [FetchChild]
        private void Fetch(Rule_ActionsNewDto item)
        {

            Rule_id = item.Rule_id;
            Actions_id = item.Actions_id;
            ActionTaker_id = item.ActionTaker_id;
            Sequence_no = item.Sequence_no;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Severity_Name = item.Severity_Name;
            Action_Name = item.Actions_Note;
            Severity_Id = item.Severity_Id;
        }
    }
}