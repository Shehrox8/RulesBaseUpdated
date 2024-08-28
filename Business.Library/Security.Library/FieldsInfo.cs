using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using static Google.Cloud.Firestore.V1.StructuredQuery.Types.CompositeFilter.Types;

namespace Rule.Library
{
    [Serializable()]
    public class FieldsInfo : ReadOnlyBase<FieldsInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> Table_NameProperty =
RegisterProperty<string?>(c => c.Table_Name);
        [Display(Name = "Table_Name")]
        public string? Table_Name
        {
            get { return GetProperty(Table_NameProperty); }
            private set { LoadProperty(Table_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Field_NameProperty =
      RegisterProperty<string?>(c => c.Field_Name);
        [Display(Name = "Field_Name")]
        public string? Field_Name
        {
            get { return GetProperty(Field_NameProperty); }
            private set { LoadProperty(Field_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Field_Data_TypeProperty = RegisterProperty<string?>(c => c.Field_Data_Type);
        [Display(Name = "Field_Data_Type")]
        public string? Field_Data_Type
        {
            get { return GetProperty(Field_Data_TypeProperty); }
            private set { LoadProperty(Field_Data_TypeProperty, value); }
        }

        public static readonly PropertyInfo<int> Field_LengthProperty = RegisterProperty<int>(c => c.Field_Length);
        [Display(Name = "Field_Length")]
        public int Field_Length
        {
            get { return GetProperty(Field_LengthProperty); }
            private set { LoadProperty(Field_LengthProperty, value); }
        }


        public static readonly PropertyInfo<string?> Field_User_Friendly_NameProperty = RegisterProperty<string?>(c => c.Field_User_Friendly_Name);
        [Display(Name = "Field_User_Friendly_Name")]
        public string? Field_User_Friendly_Name
        {
            get { return GetProperty(Field_User_Friendly_NameProperty); }
            private set { LoadProperty(Field_User_Friendly_NameProperty, value); }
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
        public static readonly PropertyInfo<string?> Database_NameProperty = RegisterProperty<string?>(c => c.Database_Name);
        [Display(Name = "Database_Name")]
        public string? Database_Name
        {
            get { return GetProperty(Database_NameProperty); }
            private set { LoadProperty(Database_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Schema_NameProperty = RegisterProperty<string?>(c => c.Schema_Name);
        [Display(Name = "Schema_Name")]
        public string? Schema_Name
        {
            get { return GetProperty(Schema_NameProperty); }
            private set { LoadProperty(Schema_NameProperty, value); }
        }

        public override string ToString()
        {
            return Id + ", ";
        }

        [FetchChild]
        private void Fetch(FieldsDto item)
        {

            Id = item.Id;
            Table_Name = item.Table_Name;
            Field_Name = item.Field_Name;
            Field_Data_Type = item.Field_Data_Type;
            Field_Length = item.Field_Length;
            Field_User_Friendly_Name = item.Field_User_Friendly_Name;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            Schema_Name = item.Schema_Name;
            Database_Name = item.Database_Name;
        }
    }
}