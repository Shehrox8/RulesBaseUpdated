using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using System.Collections.Generic;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class RuleActions_CategoryInfo : ReadOnlyBase<RuleActions_CategoryInfo>
    {
        // Properties
        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            set { LoadProperty(IdProperty, value); } // Use LoadProperty
        }

        public static readonly PropertyInfo<string?> CodeProperty =
            RegisterProperty<string?>(c => c.Code);
        [Display(Name = "Code")]
        public string? Code
        {
            get { return GetProperty(CodeProperty); }
            set { LoadProperty(CodeProperty, value); } // Use LoadProperty
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
            RegisterProperty<string?>(c => c.Description);
        [Display(Name = "Description")]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            set { LoadProperty(DescriptionProperty, value); } // Use LoadProperty
        }
        public static readonly PropertyInfo<string?> TypeProperty =
         RegisterProperty<string?>(c => c.Type);
        [Display(Name = "Type")]
        public string? Type
        {
            get { return GetProperty(TypeProperty); }
            set { LoadProperty(TypeProperty, value); } // Use LoadProperty
        }
        public static readonly PropertyInfo<int?> Parent_CatProperty = RegisterProperty<int?>(c => c.Parent_Cat);
        [Display(Name = "Parent_Cat")]
        public int? Parent_Cat
        {
            get { return GetProperty(Parent_CatProperty); }
            set { LoadProperty(Parent_CatProperty, value); } // Use LoadProperty
        }

        public static readonly PropertyInfo<string?> Created_byProperty =
            RegisterProperty<string?>(c => c.Created_by);
        [Display(Name = "Created_by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            set { LoadProperty(Created_byProperty, value); } // Use LoadProperty
        }

        public static readonly PropertyInfo<DateTime?> Created_dtProperty =
            RegisterProperty<DateTime?>(c => c.Created_dt);
        [Display(Name = "Created_dt")]
        public DateTime? Created_dt
        {
            get { return GetProperty(Created_dtProperty); }
            set { LoadProperty(Created_dtProperty, value); } // Use LoadProperty
        }

        public static readonly PropertyInfo<string?> Updated_byProperty =
            RegisterProperty<string?>(c => c.Updated_by);
        [Display(Name = "Updated_by")]
        public string? Updated_by
        {
            get { return GetProperty(Updated_byProperty); }
            set { LoadProperty(Updated_byProperty, value); } // Use LoadProperty
        }

        public static readonly PropertyInfo<DateTime?> Updated_dtProperty =
            RegisterProperty<DateTime?>(c => c.Updated_dt);
        [Display(Name = "Updated_dt")]
        public DateTime? Updated_dt
        {
            get { return GetProperty(Updated_dtProperty); }
            set { LoadProperty(Updated_dtProperty, value); } // Use LoadProperty
        }

        public static readonly PropertyInfo<List<RuleActions_CategoryInfo>> ChildrenProperty =
            RegisterProperty<List<RuleActions_CategoryInfo>>(c => c.Children);
        [Display(Name = "Children")]
        public List<RuleActions_CategoryInfo> Children
        {
            get { return GetProperty(ChildrenProperty); }
            set { LoadProperty(ChildrenProperty, value); } // Use LoadProperty
        }

        public static readonly PropertyInfo<bool> IsExpandedProperty =
         RegisterProperty<bool>(c => c.IsExpanded);
        [Display(Name = "IsExpanded")]
        public bool IsExpanded
        {
            get { return GetProperty(IsExpandedProperty); }
            set { LoadProperty(IsExpandedProperty, value); } // Use LoadProperty
        }
        public static readonly PropertyInfo<bool> Show_In_MenuProperty =
        RegisterProperty<bool>(nameof(Show_In_Menu));
        [Display(Name = "Show In Menu")]
        public bool Show_In_Menu
        {
            get { return GetProperty(Show_In_MenuProperty); }
            set { LoadProperty(Show_In_MenuProperty, value); }
        }
        // Constructor
        public RuleActions_CategoryInfo()
        {
            Children = new List<RuleActions_CategoryInfo>();
        }

        // Fetch method to populate the business object with data from DTO
        [FetchChild]
        private void Fetch(RuleActions_CategoryDto item, [Inject] IChildDataPortal<RuleActions_CategoryInfo> childDataPortal)
        {
            Id = item.Id;
            Code = item.Code;
            Description = item.Description;
            Parent_Cat = item.Parent_Cat;
            Created_by = item.Created_by;
            Created_dt = item.Created_dt;
            Updated_by = item.Updated_by;
            Updated_dt = item.Updated_dt;
            IsExpanded = item.IsExpanded;
            Type = item.Type;
            Show_In_Menu = item.Show_In_Menu;

            // If this object has children, add them using ChildDataPortal
            if (item.Childeran != null)
            {
                foreach (var childDto in item.Childeran)
                {
                    var childInfo = childDataPortal.FetchChild(childDto);
                    Children.Add(childInfo);
                }
            }
        }
    }
}
