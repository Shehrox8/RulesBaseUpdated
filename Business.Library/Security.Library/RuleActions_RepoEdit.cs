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
    public class RuleActions_RepoEdit : CslaBaseTypes.BusinessBase<RuleActions_RepoEdit>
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
        public string? Code
        {
            get { return GetProperty(CodeProperty); }
            set { SetProperty(CodeProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
RegisterProperty<string?>(nameof(Description));
        [Display(Name = "Description")]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            set { SetProperty(DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<int> Category_idProperty =
RegisterProperty<int>(nameof(Category_id));
        [Display(Name = "Category")]
        public int Category_id
        {
            get { return GetProperty(Category_idProperty); }
            set { SetProperty(Category_idProperty, value); }
        }

        public static readonly PropertyInfo<int> ActiveProperty =
RegisterProperty<int>(nameof(Active));
        [Display(Name = "Active")]
        public int Active
        {
            get { return GetProperty(ActiveProperty); }
            set { SetProperty(ActiveProperty, value); }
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

        //public override string ToString()
        //{
        //    return Id + ": " + Rule_id;
        //}

        public class Factory
        {
            private IDataPortal<RuleActions_RepoEdit> _dataPortal;

            public Factory(IDataPortal<RuleActions_RepoEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<RuleActions_RepoEdit> NewRuleActions_RepoAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<RuleActions_RepoEdit> GetRuleActions_RepoAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public RuleActions_RepoEdit NewRuleActions_Repo()
            {
                return _dataPortal.Create();
            }

            public RuleActions_RepoEdit GetRuleActions_Repo(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteRuleActions_RepoAsync(int p_Id)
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
            //BusinessRuleActions_Repo.AddRule(new Csla.RuleActions_Repo.CommonRuleActions_Repo.Required(NameProperty));
            /*   BusinessRuleActions_Repo.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRuleActions_Repo.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRuleActions_Repo.AddRule(
                 new Csla.RuleActions_Repo.CommonRuleActions_Repo.IsInRole(
                   Csla.RuleActions_Repo.AuthorizationRuleActions_Repo.WriteProperty, 
                   NameProperty, 
                   "RuleActions_RepoManager"));
              BusinessRuleActions_Repo.AddRule(new Csla.RuleActions_Repo.CommonRuleActions_Repo.IsInRole(
                 Csla.RuleActions_Repo.AuthorizationRuleActions_Repo.WriteProperty, StartedProperty, Security.Roles.RuleActions_RepoManager));
               BusinessRuleActions_Repo.AddRule(new Csla.RuleActions_Repo.CommonRuleActions_Repo.IsInRole(
                 Csla.RuleActions_Repo.AuthorizationRuleActions_Repo.WriteProperty, EndedProperty, Security.Roles.RuleActions_RepoManager));
               BusinessRuleActions_Repo.AddRule(new Csla.RuleActions_Repo.CommonRuleActions_Repo.IsInRole(
                 Csla.RuleActions_Repo.AuthorizationRuleActions_Repo.WriteProperty, Rule_idProperty, Security.Roles.RuleActions_RepoManager));
               BusinessRuleActions_Repo.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<RuleActions_RepoEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<RuleActions_RepoEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationRuleActions_Repo([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<RuleActions_RepoEdit>("RuleActions_Repo");
            /*Csla.RuleActions_Repo.BusinessRuleActions_Repo.AddRule(
              typeof(RuleActions_RepoEdit), 
              new Csla.RuleActions_Repo.CommonRuleActions_Repo.IsInRole(
                Csla.RuleActions_Repo.AuthorizationRuleActions_Repo.CreateObject, 
                "ProjectManager"));
            Csla.RuleActions_Repo.BusinessRuleActions_Repo.AddRule(typeof(RuleActions_RepoEdit), 
              new Csla.RuleActions_Repo.CommonRuleActions_Repo.IsInRole(Csla.RuleActions_Repo.AuthorizationRuleActions_Repo.EditObject, Security.Roles.ProjectManager));
            Csla.RuleActions_Repo.BusinessRuleActions_Repo.AddRule(typeof(RuleActions_RepoEdit), 
              new Csla.RuleActions_Repo.CommonRuleActions_Repo.IsInRole(Csla.RuleActions_Repo.AuthorizationRuleActions_Repo.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is RuleActions_RepoResources)
             {
               BusinessRuleActions_Repo.CheckRuleActions_Repo(ResourcesProperty);
               OnPropertyChanged(ResourcesProperty);
             }*/
            base.OnChildChanged(e);
        }

        private class NoDuplicateResource : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (RuleActions_RepoEdit)context.Target;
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
                var target = (RuleActions_RepoEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<RuleActions_RepoEdit> NewRuleActions_RepoAsync()
         {
           return await DataPortal.CreateAsync<RuleActions_RepoEdit>();
         }

         public async static Task<RuleActions_RepoEdit> GetRuleActions_RepoAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<RuleActions_RepoEdit>(P_Id);
         }

         public static RuleActions_RepoEdit NewRuleActions_Repo()
         {
           return DataPortal.Create<RuleActions_RepoEdit>();
         }

         public static RuleActions_RepoEdit GetRuleActions_Repo(int p_Id)
         {
           return DataPortal.Fetch<RuleActions_RepoEdit>(p_Id);
         }

         public static async Task<POJO> DeleteRuleActions_RepoAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<RuleActions_RepoEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<RuleActions_RepoExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.RuleActions_RepoExists;
         }*/

        [Create]
        [RunLocal]
        private void Create(int category_id)
        {
            try
            {
                Category_id = category_id; 

                //     RuleActions_Repo_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<RuleActions_RepoResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IRuleActions_RepoDal dal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Code = data.Code;
                    Description = data.Description;
                    Category_id = data.Category_id;
                    Active = data.Active;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IRuleActions_RepoDal dal) 
            
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new RuleActions_RepoDto
                    {
                        Id = Id,
                        Code = Code,
                        Description = Description,
                        Category_id = Category_id,
                        Active = Active,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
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
        private void Update([Inject] IRuleActions_RepoDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new RuleActions_RepoDto
                    {
                        Id = Id,   
                        Code = Code,
                        Description = Description,
                        Category_id= Category_id,
                        Active = Active,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,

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
        private void DeleteSelf([Inject] IRuleActions_RepoDal dal)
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
        private void Delete(int p_Id, [Inject] IRuleActions_RepoDal dal)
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