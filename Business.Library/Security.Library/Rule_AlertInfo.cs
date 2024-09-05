using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using static Google.Cloud.Firestore.V1.StructuredQuery.Types.CompositeFilter.Types;

namespace Rule.Library
{
    [Serializable()]
    public class Rule_AlertInfo : ReadOnlyBase<Rule_AlertInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Rule_idProperty = RegisterProperty<int>(c => c.Rule_id);
        [Display(Name = "Rule id")]
        public int Rule_id
        {
            get { return GetProperty(Rule_idProperty); }
            private set { LoadProperty(Rule_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Action_AboutProperty = RegisterProperty<int>(c => c.Action_About);
        [Display(Name = "Action About")]
        public int Action_About
        {
            get { return GetProperty(Action_AboutProperty); }
            private set { LoadProperty(Action_AboutProperty, value); }
        }

        public static readonly PropertyInfo<int> Receiver_idProperty = RegisterProperty<int>(c => c.Receiver_id);
        [Display(Name = "Receiver Id")]
        public int Receiver_id
        {
            get { return GetProperty(Receiver_idProperty); }
            private set { LoadProperty(Receiver_idProperty, value); }
        }
        public static readonly PropertyInfo<string?> Receiver_typeProperty =
RegisterProperty<string?>(nameof(Receiver_type));
        [Display(Name = "Receiver Type")]
        public string? Receiver_type
        {
            get { return GetProperty(Receiver_typeProperty); }
            private set { LoadProperty(Receiver_typeProperty, value); }
        }

        public static readonly PropertyInfo<string?> SeverityProperty =
RegisterProperty<string?>(nameof(Severity));
        [Display(Name = "Severity")]
        public string? Severity
        {
            get { return GetProperty(SeverityProperty); }
            private set { LoadProperty(SeverityProperty, value); }
        }

        public static readonly PropertyInfo<string?> UserNameProperty =
RegisterProperty<string?>(nameof(UserName));
        [Display(Name = "UserName")]
        public string? UserName
        {
            get { return GetProperty(UserNameProperty); }
            private set { LoadProperty(UserNameProperty, value); }
        }

        public static readonly PropertyInfo<bool> Read_ReceiptProperty = RegisterProperty<bool>(c => c.Read_Receipt);
        [Display(Name = "Read Receipt")]
        public bool Read_Receipt
        {
            get { return GetProperty(Read_ReceiptProperty); }
            private set { LoadProperty(Read_ReceiptProperty, value); }
        }

        public static readonly PropertyInfo<int> DeletedProperty = RegisterProperty<int>(c => c.Deleted);
        [Display(Name = "Deleted")]
        public int Deleted
        {
            get { return GetProperty(DeletedProperty); }
            private set { LoadProperty(DeletedProperty, value); }
        }
        public static readonly PropertyInfo<int> AciveProperty = RegisterProperty<int>(c => c.Acive);
        [Display(Name = "Acive")]
        public int Acive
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
        public static readonly PropertyInfo<List<Rule_Alert_ActionsDto>> Rule_Alert_ActionsProperty =
RegisterProperty<List<Rule_Alert_ActionsDto>>(nameof(Rule_Alert_Actions));
        [Display(Name = "Rule Alert Actions")]
        public List<Rule_Alert_ActionsDto> Rule_Alert_Actions
        {
            get { return GetProperty(Rule_Alert_ActionsProperty); }
            set { LoadProperty(Rule_Alert_ActionsProperty, value); }
        }


        public static readonly PropertyInfo<string> Rule_TitleProperty =
RegisterProperty<string>(nameof(Rule_Title));
        [Display(Name = "Rule_Title")]
        public string Rule_Title
        {
            get { return GetProperty(Rule_TitleProperty); }
            private set { LoadProperty(Rule_TitleProperty, value); }
        }

        public static readonly PropertyInfo<bool?> DoneProperty =
RegisterProperty<bool?>(nameof(Done));
        [Display(Name = "Done")]
        public bool? Done
        {
            get { return GetProperty(DoneProperty); }
            private set { LoadProperty(DoneProperty, value); }
        }
        public override string ToString()
        {
            return Rule_id + ", " + Action_About + ", " + Receiver_id + ", ";
        }

        [FetchChild]
        private void Fetch(Rule_AlertDto item)
        {
            Id = item.Id;
            Rule_id = item.Rule_id;
            Action_About = item.Action_About;
            Receiver_id = item.Receiver_id;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Acive = item.Active;
            Read_Receipt = item.Read_Receipt;
            Receiver_type = item.Receiver_Type;
            Deleted = item.Deleted;
            Severity = item.Severity;
            UserName = item.UserName;
            Rule_Alert_Actions = item.Rule_Alert_Actions;
            Rule_Title = item.Rule_Title;
            Done = item.Done;
        }
    }
}