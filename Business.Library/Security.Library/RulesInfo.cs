using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class RulesInfo : ReadOnlyBase<RulesInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> TitleProperty =
      RegisterProperty<string?>(c => c.Title);
        [Display(Name = "Title")]
        public string? Title
        {
            get { return GetProperty(TitleProperty); }
            private set { LoadProperty(TitleProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty = RegisterProperty<string?>(c => c.Description);
        [Display(Name = "Description")]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            private set { LoadProperty(DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<string?> Module_nameProperty =
            RegisterProperty<string?>(c => c.Module_name);
        [Display(Name = "Module_name")]
        public string? Module_name
        {
            get { return GetProperty(Module_nameProperty); }
            private set { LoadProperty(Module_nameProperty, value); }
        }

        public static readonly PropertyInfo<string?> OperatorProperty =
            RegisterProperty<string?>(c => c.Operator);
        [Display(Name = "Display Value")]
        public string? Operator
        {
            get { return GetProperty(OperatorProperty); }
            private set { LoadProperty(OperatorProperty, value); }
        }

        public static readonly PropertyInfo<string?> Compare_value_typeProperty =
            RegisterProperty<string?>(c => c.Compare_value_type);
        [Display(Name = "Compare_value_type")]
        public string? Compare_value_type
        {
            get { return GetProperty(Compare_value_typeProperty); }
            private set { LoadProperty(Compare_value_typeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Compare_valueProperty =
            RegisterProperty<string?>(c => c.Compare_value);
        [Display(Name = "Compare_value")]
        public string? Compare_value
        {
            get { return GetProperty(Compare_valueProperty); }
            private set { LoadProperty(Compare_valueProperty, value); }
        }

        public static readonly PropertyInfo<string?> Target_user_typeProperty =
          RegisterProperty<string?>(c => c.Target_user_type);
        [Display(Name = "Target_user_type")]
        public string? Target_user_type
        {
            get { return GetProperty(Target_user_typeProperty); }
            private set { LoadProperty(Target_user_typeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Field_nameProperty =
  RegisterProperty<string?>(c => c.Field_name);
        [Display(Name = "Field Name")]
        public string? Field_name
        {
            get { return GetProperty(Field_nameProperty); }
            private set { LoadProperty(Field_nameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Where_ClauseProperty =
RegisterProperty<string?>(c => c.Where_Clause);
        [Display(Name = "Where Clause")]
        public string? Where_Clause
        {
            get { return GetProperty(Where_ClauseProperty); }
            private set { LoadProperty(Where_ClauseProperty, value); }
        }
        public static readonly PropertyInfo<string?> Join_ClauseProperty =
RegisterProperty<string?>(nameof(Join_Clause));
        [Display(Name = "Join Clause")]
        public string? Join_Clause
        {
            get { return GetProperty(Join_ClauseProperty); }
            private set { LoadProperty(Join_ClauseProperty, value); }
        }
        public static readonly PropertyInfo<string?> From_ClauseProperty =
RegisterProperty<string?>(nameof(From_Clause));
        [Display(Name = "From Clause")]
        public string? From_Clause
        {
            get { return GetProperty(From_ClauseProperty); }
            private set { LoadProperty(From_ClauseProperty, value); }
        }
        public static readonly PropertyInfo<string?> Select_ClauseProperty =
RegisterProperty<string?>(nameof(Select_Clause));
        [Display(Name = "Select Clause")]
        public string? Select_Clause
        {
            get { return GetProperty(Select_ClauseProperty); }
            private set { LoadProperty(Select_ClauseProperty, value); }
        }
        public static readonly PropertyInfo<int> SmsProperty =
RegisterProperty<int>(c => c.Sms);
        [Display(Name = "Sms")]
        public int Sms
        {
            get { return GetProperty(SmsProperty); }
            private set { LoadProperty(SmsProperty, value); }
        }

        public static readonly PropertyInfo<int> EmailProperty =
RegisterProperty<int>(c => c.Email);
        [Display(Name = "Email")]
        public int Email
        {
            get { return GetProperty(EmailProperty); }
            private set { LoadProperty(EmailProperty, value); }
        }

        public static readonly PropertyInfo<int> ActiveProperty = RegisterProperty<int>(c => c.Active);
        [Display(Name = "Active")]
        public int Active
        {
            get { return GetProperty(ActiveProperty); }
            private set { LoadProperty(ActiveProperty, value); }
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

        public static readonly PropertyInfo<int?> Severity_IdProperty =
RegisterProperty<int?>(nameof(Severity_Id));
        [Display(Name = "Severity Id")]
        public int? Severity_Id
        {
            get { return GetProperty(Severity_IdProperty); }
            private set { LoadProperty(Severity_IdProperty, value); }
        }
        //        public static readonly PropertyInfo<List<Rule_ActionsDto>> NotesProperty =
        //RegisterProperty<List<Rule_ActionsDto>>(nameof(Notes));
        //        public List<Rule_ActionsDto> Notes
        //        {
        //            get { return GetProperty(NotesProperty); }
        //            set { LoadProperty(NotesProperty, value); }
        //        }

        public static readonly PropertyInfo<string?> SeverityProperty =
RegisterProperty<string?>(nameof(Severity));
        [Display(Name = "Severity")]
        public string? Severity
        {
            get { return GetProperty(SeverityProperty); }
            private set { LoadProperty(SeverityProperty, value); }
        }
        public override string ToString()
        {
            return Id + ", " + Module_name + " " + Operator;
        }

        [FetchChild]
        private void Fetch(RulesDto item)
        {

            Id = item.Id;
            //Notes = item.Notes;
            Title = item.Title;
            Description = item.Description;
            //Module_name = item.Module_name;
            //Operator = item.Operator;
            //Compare_value_type = item.Compare_value_type;
            //Compare_value = item.Compare_value;
            //Target_user_type = item.Target_user_type;
            //Field_name = item.Field_name;
            Where_Clause = item.Where_Clause;
            Sms = item.Sms;
            Email = item.Email;
            Active = item.Active;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Severity = item.Severity;
            Join_Clause = item.Join_Clause;
            Select_Clause = item.Select_Clause;
            From_Clause = item.From_Clause;
            Severity_Id = item.Severity_Id;
        }
    }
}