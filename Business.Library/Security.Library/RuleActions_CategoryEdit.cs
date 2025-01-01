using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using Csla;
using System.ComponentModel;
using System.Threading.Tasks;
using Security.BusinessLibrary.CslaBaseTypes;
using Newtonsoft.Json;

using Rule.Dal;
using Csla.DataPortalClient;


using Utility.Library;
using Rule.DalEfCore;
using Csla.Rules;

namespace Rule.Library
{
    [Serializable()]
    public class RuleActions_CategoryEdit : CslaBaseTypes.BusinessBase<RuleActions_CategoryEdit>
    {
        public static readonly PropertyInfo<byte[]> TimeStampProperty =
          RegisterProperty<byte[]>(nameof(TimeStamp));
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public byte[] TimeStamp
        {
            get { return GetProperty(TimeStampProperty); }
            set { SetProperty(TimeStampProperty, value); }
        }

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = " Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { SetProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> CodeProperty =
  RegisterProperty<string?>(nameof(Code));
        [Display(Name = "Code")]
        [Required]
        [MaxLength(50)]
        public string? Code
        {
            get { return GetProperty(CodeProperty); }
            set { SetProperty(CodeProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
RegisterProperty<string?>(nameof(Description));
        [Display(Name = "Description")]
        [MaxLength(500)]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            set { SetProperty(DescriptionProperty, value); }
        }
        public static readonly PropertyInfo<string?> TypeProperty =
RegisterProperty<string?>(nameof(Type));
        [Display(Name = "Type")]
        public string? Type
        {
            get { return GetProperty(TypeProperty); }
            set { SetProperty(TypeProperty, value); }
        }
        public static readonly PropertyInfo<int?> Parent_CatProperty =
RegisterProperty<int?>(nameof(Parent_Cat));
        [Display(Name = "Parent Category")]
        public int? Parent_Cat
        {
            get { return GetProperty(Parent_CatProperty); }
            set { SetProperty(Parent_CatProperty, value); }
        }

        public static readonly PropertyInfo<string?> Created_byProperty =
  RegisterProperty<string?>(nameof(Created_by));
        [Display(Name = "Created_by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            set { SetProperty(Created_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Created_dtProperty =
RegisterProperty<DateTime?>(nameof(Created_dt));
        [Display(Name = "Created_dt")]
        public DateTime? Created_dt
        {
            get { return GetProperty(Created_dtProperty); }
            set { SetProperty(Created_dtProperty, value); }
        }

        public static readonly PropertyInfo<string?> Updated_byProperty =
RegisterProperty<string?>(nameof(Updated_by));
        [Display(Name = "Updated_by")]
        public string? Updated_by
        {
            get { return GetProperty(Updated_byProperty); }
            set { SetProperty(Updated_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Updated_dtProperty =
RegisterProperty<DateTime?>(nameof(Updated_dt));
        [Display(Name = "Updated_dt")]
        public DateTime? Updated_dt
        {
            get { return GetProperty(Updated_dtProperty); }
            set { SetProperty(Updated_dtProperty, value); }
        }
        public static readonly PropertyInfo<bool> Show_In_MenuProperty =
RegisterProperty<bool>(nameof(Show_In_Menu));
        [Display(Name = "Show In Menu")]
        public bool Show_In_Menu
        {
            get { return GetProperty(Show_In_MenuProperty); }
            set { SetProperty(Show_In_MenuProperty, value); }
        }

        //public override string ToString()
        //{
        //    return Id + ": " + Rule_id;
        //}

        public class Factory
        {
            private IDataPortal<RuleActions_CategoryEdit> _dataPortal;

            public Factory(IDataPortal<RuleActions_CategoryEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<RuleActions_CategoryEdit> NewRuleActions_CategoryAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<RuleActions_CategoryEdit> GetRuleActions_CategoryAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public RuleActions_CategoryEdit NewRuleActions_Category()
            {
                return _dataPortal.Create();
            }

            public RuleActions_CategoryEdit GetRuleActions_Category(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteRuleActions_CategoryAsync(int p_Id)
            {
                POJO model = new POJO();
                try
                {
                    await _dataPortal.DeleteAsync(p_Id);
                    model.Flag = true;
                    model.Message = "Has been Deleted.";
                }
                catch (Exception ex)
                {
                    model.Flag = false;
                    model.Message = ex.ToString();
                }
                return model;
            }
        }

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            //BusinessRuleActions_Category.AddRule(new Csla.RuleActions_Category.CommonRuleActions_Category.Required(NameProperty));
            /*   BusinessRuleActions_Category.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRuleActions_Category.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRuleActions_Category.AddRule(
                 new Csla.RuleActions_Category.CommonRuleActions_Category.IsInRole(
                   Csla.RuleActions_Category.AuthorizationRuleActions_Category.WriteProperty, 
                   NameProperty, 
                   "RuleActions_CategoryManager"));
              BusinessRuleActions_Category.AddRule(new Csla.RuleActions_Category.CommonRuleActions_Category.IsInRole(
                 Csla.RuleActions_Category.AuthorizationRuleActions_Category.WriteProperty, StartedProperty, Security.Roles.RuleActions_CategoryManager));
               BusinessRuleActions_Category.AddRule(new Csla.RuleActions_Category.CommonRuleActions_Category.IsInRole(
                 Csla.RuleActions_Category.AuthorizationRuleActions_Category.WriteProperty, EndedProperty, Security.Roles.RuleActions_CategoryManager));
               BusinessRuleActions_Category.AddRule(new Csla.RuleActions_Category.CommonRuleActions_Category.IsInRole(
                 Csla.RuleActions_Category.AuthorizationRuleActions_Category.WriteProperty, Rule_idProperty, Security.Roles.RuleActions_CategoryManager));
               BusinessRuleActions_Category.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<RuleActions_CategoryEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<RuleActions_CategoryEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationRuleActions_Category([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<RuleActions_CategoryEdit>("RuleActions_Category");
            /*Csla.RuleActions_Category.BusinessRuleActions_Category.AddRule(
              typeof(RuleActions_CategoryEdit), 
              new Csla.RuleActions_Category.CommonRuleActions_Category.IsInRole(
                Csla.RuleActions_Category.AuthorizationRuleActions_Category.CreateObject, 
                "ProjectManager"));
            Csla.RuleActions_Category.BusinessRuleActions_Category.AddRule(typeof(RuleActions_CategoryEdit), 
              new Csla.RuleActions_Category.CommonRuleActions_Category.IsInRole(Csla.RuleActions_Category.AuthorizationRuleActions_Category.EditObject, Security.Roles.ProjectManager));
            Csla.RuleActions_Category.BusinessRuleActions_Category.AddRule(typeof(RuleActions_CategoryEdit), 
              new Csla.RuleActions_Category.CommonRuleActions_Category.IsInRole(Csla.RuleActions_Category.AuthorizationRuleActions_Category.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is RuleActions_CategoryResources)
             {
               BusinessRuleActions_Category.CheckRuleActions_Category(ResourcesProperty);
               OnPropertyChanged(ResourcesProperty);
             }*/
            base.OnChildChanged(e);
        }

        private class NoDuplicateResource : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (RuleActions_CategoryEdit)context.Target;
                /*foreach (var item in target.Resources)
                {
                  var count = target.Resources.Count(r => r.ResourceId == item.ResourceId);
                  if (count > 1)
                  {
                    context.AddErrorResult("Duplicate resources not allowed");
                    return;
                  }
                }*/
            }
        }

        private class StartDateGTEndDate : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (RuleActions_CategoryEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<RuleActions_CategoryEdit> NewRuleActions_CategoryAsync()
         {
           return await DataPortal.CreateAsync<RuleActions_CategoryEdit>();
         }

         public async static Task<RuleActions_CategoryEdit> GetRuleActions_CategoryAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<RuleActions_CategoryEdit>(P_Id);
         }

         public static RuleActions_CategoryEdit NewRuleActions_Category()
         {
           return DataPortal.Create<RuleActions_CategoryEdit>();
         }

         public static RuleActions_CategoryEdit GetRuleActions_Category(int p_Id)
         {
           return DataPortal.Fetch<RuleActions_CategoryEdit>(p_Id);
         }

         public static async Task<POJO> DeleteRuleActions_CategoryAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<RuleActions_CategoryEdit>(p_Id);
                     model.Flag = true;
                     model.Message = "Has been Deleted.";
                 }
                 catch (Exception ex)
                 {
                     model.Flag = false;
                     model.Message = ex.ToString();
                 }
                 return model;
             }

         public static async Task<bool> ExistsAsync(int id)
         {
           var cmd = await DataPortal.CreateAsync<RuleActions_CategoryExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.RuleActions_CategoryExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     RuleActions_Parent_Cat = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<RuleActions_CategoryResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IRuleActions_CategoryDal dal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Code = data.Code;
                    Description = data.Description;
                    Parent_Cat = data.Parent_Cat;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Type = data.Type;
                    Show_In_Menu = data.Show_In_Menu;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IRuleActions_CategoryDal dal)           
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new RuleActions_CategoryDto
                    {
                        Id = Id,
                        Code = Code,
                        Description = Description,
                        Parent_Cat = Parent_Cat,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Type = Type,
                        Show_In_Menu= Show_In_Menu,
                    };
                    dal.Insert(item);
                    Id = item.Id;
                    //TimeStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(this);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Inserting: " + ex.Message);
            }
        }

        [Update]
        private void Update([Inject] IRuleActions_CategoryDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new RuleActions_CategoryDto
                    {
                        Id = Id,   
                        Code = Code,
                        Description = Description,
                        Parent_Cat= Parent_Cat,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Type = Type,
                        Show_In_Menu = Show_In_Menu,

                        // LastChanged = this.TimeStamp
                    };
                    dal.Update(item);
                    //  TimeStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IRuleActions_CategoryDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    //  Resources.Clear();
                    FieldManager.UpdateChildren(this);
                    Delete(Id, dal);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }

        [Delete]
        private void Delete(int p_Id, [Inject] IRuleActions_CategoryDal dal)
        {
            try
            {
                dal.Delete(p_Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }
    }
}