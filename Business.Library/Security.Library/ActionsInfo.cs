using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class ActionsInfo : ReadOnlyBase<ActionsInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> CategoryCodeProperty =
      RegisterProperty<string?>(c => c.CategoryCode);
        [Display(Name = "Category Code")]
        public string? CategoryCode
        {
            get { return GetProperty(CategoryCodeProperty); }
            private set { LoadProperty(CategoryCodeProperty, value); }
        }


        public static readonly PropertyInfo<string?> CodeProperty =
RegisterProperty<string?>(c => c.Code);
        [Display(Name = "Code")]
        public string? Code
        {
            get { return GetProperty(CodeProperty); }
            private set { LoadProperty(CodeProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
RegisterProperty<string?>(c => c.Description);
        [Display(Name = "Description")]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            private set { LoadProperty(DescriptionProperty, value); }
        }


        public static readonly PropertyInfo<string?> NoteProperty =
RegisterProperty<string?>(c => c.Note);
        [Display(Name = "Name")]
        public string? Note
        {
            get { return GetProperty(NoteProperty); }
            private set { LoadProperty(NoteProperty, value); }
        }

        public static readonly PropertyInfo<string?> Action_ForProperty =
RegisterProperty<string?>(c => c.Action_For);
        [Display(Name = "Action For")]
        public string? Action_For
        {
            get { return GetProperty(Action_ForProperty); }
            private set { LoadProperty(Action_ForProperty, value); }
        }


        public static readonly PropertyInfo<int?> ActiveProperty = RegisterProperty<int?>(c => c.Active);
        [Display(Name = "Active")]
        public int? Active
        {
            get { return GetProperty(ActiveProperty); }
            private set { LoadProperty(ActiveProperty, value); }
        }

        public static readonly PropertyInfo<int> Category_idProperty = RegisterProperty<int>(c => c.Category_id);
        [Display(Name = "Category_id")]
        public int Category_id
        {
            get { return GetProperty(Category_idProperty); }
            private set { LoadProperty(Category_idProperty, value); }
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
        private void Fetch(ActionsDto item)
        {

            Id = item.Id;
            CategoryCode = item.CategoryCode;
            Note = item.Note;
            Code = item.Code;
            Description = item.Description;
            Action_For = item.Action_For;
            Active = item.Active;
            Category_id = item.Category_id;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
        }
    }
}