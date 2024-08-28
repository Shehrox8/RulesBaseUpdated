using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Rule.Dal;
using static Google.Cloud.Firestore.V1.StructuredQuery.Types.CompositeFilter.Types;

namespace Rule.Library
{
    [Serializable()]
    public class OperatorsInfo : ReadOnlyBase<OperatorsInfo>
    {

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { LoadProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> Field_Data_TypeProperty = RegisterProperty<string?>(c => c.Field_Data_Type);
        [Display(Name = "Field_Data_Type")]
        public string? Field_Data_Type
        {
            get { return GetProperty(Field_Data_TypeProperty); }
            private set { LoadProperty(Field_Data_TypeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Operator_User_Friendly_NameProperty = RegisterProperty<string?>(c => c.Operator_User_Friendly_Name);
        [Display(Name = "Operator_User_Friendly_Name")]
        public string? Operator_User_Friendly_Name
        {
            get { return GetProperty(Operator_User_Friendly_NameProperty); }
            private set { LoadProperty(Operator_User_Friendly_NameProperty, value); }
        }


        public static readonly PropertyInfo<string?> OperatorProperty =
RegisterProperty<string?>(c => c.Operator);
        [Display(Name = "Operator")]
        public string? Operator
        {
            get { return GetProperty(OperatorProperty); }
            private set { LoadProperty(OperatorProperty, value); }
        }

        public static readonly PropertyInfo<string?> FormatProperty =
      RegisterProperty<string?>(c => c.Format);
        [Display(Name = "Format")]
        public string? Format
        {
            get { return GetProperty(FormatProperty); }
            private set { LoadProperty(FormatProperty, value); }
        }

        public static readonly PropertyInfo<string?> Like_OperatorProperty = RegisterProperty<string?>(c => c.Like_Operator);
        [Display(Name = "Like_Operator")]
        public string? Like_Operator
        {
            get { return GetProperty(Like_OperatorProperty); }
            private set { LoadProperty(Like_OperatorProperty, value); }
        }

        public static readonly PropertyInfo<string?> EnclosureProperty = RegisterProperty<string?>(c => c.Enclosure);
        [Display(Name = "Enclosure")]
        public string? Enclosure
        {
            get { return GetProperty(EnclosureProperty); }
            private set { LoadProperty(EnclosureProperty, value); }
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
        private void Fetch(OperatorsDto item)
        {

            Id = item.Id;
            Field_Data_Type = item.Field_Data_Type;
            Operator_User_Friendly_Name = item.Operator_User_Friendly_Name;
            Operator = item.Operator;
            Format = item.Format;
            Like_Operator = item.Like_Operator;
            Enclosure = item.Enclosure;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
        }
    }
}