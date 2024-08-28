using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Rule_ActionsInfo : ReadOnlyBase<Rule_ActionsInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> NoteProperty =
      RegisterProperty<string?>(c => c.Note);
        [Display(Name = "Note")]
        public string? Note
        {
            get { return GetProperty(NoteProperty); }
            private set { LoadProperty(NoteProperty, value); }
        }

        public static readonly PropertyInfo<string?> Rule_NameProperty =
 RegisterProperty<string?>(c => c.Rule_Name);
        [Display(Name = "Rule Name")]
        public string? Rule_Name
        {
            get { return GetProperty(Rule_NameProperty); }
            private set { LoadProperty(Rule_NameProperty, value); }
        }

        public static readonly PropertyInfo<int> Rule_idProperty = RegisterProperty<int>(c => c.Rule_id);
        [Display(Name = "Rule_id")]
        public int Rule_id
        {
            get { return GetProperty(Rule_idProperty); }
            private set { LoadProperty(Rule_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Action_Taker_idProperty = RegisterProperty<int>(c => c.Action_Taker_id);
        [Display(Name = "Action_Taker_id")]
        public int Action_Taker_id
        {
            get { return GetProperty(Action_Taker_idProperty); }
            private set { LoadProperty(Action_Taker_idProperty, value); }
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
        //    return Id + ", " + Module_name + " " + Operator;
        //}

        [FetchChild]
        private void Fetch(Rule_ActionsDto item)
        {

            Id = item.Id;

            Note = item.Note;
            Rule_id = item.Rule_id;
            Rule_Name = item.Rule_Name;
            Action_Taker_id = item.Action_Taker_id;
            Sequence_no = item.Sequence_no;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
        }
    }
}