using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using static Google.Cloud.Firestore.V1.StructuredQuery.Types.CompositeFilter.Types;

namespace Rule.Library
{
    [Serializable()]
    public class ModulesInfo : ReadOnlyBase<ModulesInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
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

        public static readonly PropertyInfo<string?> Table_NameProperty =
      RegisterProperty<string?>(c => c.Table_Name);
        [Display(Name = "Table_Name")]
        public string? Table_Name
        {
            get { return GetProperty(Table_NameProperty); }
            private set { LoadProperty(Table_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Table_User_Friendly_NameProperty = RegisterProperty<string?>(c => c.Table_User_Friendly_Name);
        [Display(Name = "Table_User_Friendly_Name")]
        public string? Table_User_Friendly_Name
        {
            get { return GetProperty(Table_User_Friendly_NameProperty); }
            private set { LoadProperty(Table_User_Friendly_NameProperty, value); }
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
        private void Fetch(ModulesDto item)
        {

            Id = item.Id;
            Database_Name = item.Database_Name;
            Schema_Name = item.Schema_Name;
            Table_Name = item.Table_Name;
            Table_User_Friendly_Name = item.Table_User_Friendly_Name;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
        }
    }
}