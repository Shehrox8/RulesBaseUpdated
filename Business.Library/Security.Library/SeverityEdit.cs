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

using Csla.Rules;
using Utility.Library;
using Rule.DalEfCore;

namespace Rule.Library
{
    [Serializable()]
    public class SeverityEdit : CslaBaseTypes.BusinessBase<SeverityEdit>
    {
        public static readonly PropertyInfo<byte[]> SeverityStampProperty =
          RegisterProperty<byte[]>(nameof(SeverityStamp));
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public byte[] SeverityStamp
        {
            get { return GetProperty(SeverityStampProperty); }
            set { SetProperty(SeverityStampProperty, value); }
        }

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = " Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { SetProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<string?> NameProperty =
  RegisterProperty<string?>(nameof(Name));
        [Display(Name = "Name")]
        [Required]
        public string? Name
        {
            get { return GetProperty(NameProperty); }
            set { SetProperty(NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> CodeProperty =
  RegisterProperty<string?>(nameof(Code));
        [Display(Name = "Code")]
        [Required]
        public string? Code
        {
            get { return GetProperty(CodeProperty); }
            set { SetProperty(CodeProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
 RegisterProperty<string?>(nameof(Description));
        [Display(Name = "Description")]
        [Required]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            set { SetProperty(DescriptionProperty, value); }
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

        public static readonly PropertyInfo<int> ActiveProperty =
RegisterProperty<int>(nameof(Active));
        [Display(Name = "Active")]
        public int Active
        {
            get { return GetProperty(ActiveProperty); }
            set { SetProperty(ActiveProperty, value); }
        }

        //public override string ToString()
        //{
        //    return Id + ": " + Description;
        //}

        public class Factory
        {
            private IDataPortal<SeverityEdit> _dataPortal;

            public Factory(IDataPortal<SeverityEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<SeverityEdit> NewSeverityAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<SeverityEdit> GetSeverityAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public SeverityEdit NewSeverity()
            {
                return _dataPortal.Create();
            }

            public SeverityEdit GetSeverity(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteSeverityAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Severity.CommonSeverity.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Severity.CommonSeverity.IsInRole(
                   Csla.Severity.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "SeverityManager"));
              BusinessRules.AddRule(new Csla.Severity.CommonSeverity.IsInRole(
                 Csla.Severity.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.SeverityManager));
               BusinessRules.AddRule(new Csla.Severity.CommonSeverity.IsInRole(
                 Csla.Severity.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.SeverityManager));
               BusinessRules.AddRule(new Csla.Severity.CommonSeverity.IsInRole(
                 Csla.Severity.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.SeverityManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<SeverityEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<SeverityEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationSeverity([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<SeverityEdit>("Severity");
            /*Csla.Severity.BusinessRules.AddRule(
              typeof(SeverityEdit), 
              new Csla.Severity.CommonSeverity.IsInRole(
                Csla.Severity.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Severity.BusinessRules.AddRule(typeof(SeverityEdit), 
              new Csla.Severity.CommonSeverity.IsInRole(Csla.Severity.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Severity.BusinessRules.AddRule(typeof(SeverityEdit), 
              new Csla.Severity.CommonSeverity.IsInRole(Csla.Severity.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is SeverityResources)
             {
               BusinessRules.CheckRules(ResourcesProperty);
               OnPropertyChanged(ResourcesProperty);
             }*/
            base.OnChildChanged(e);
        }

        private class NoDuplicateResource : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (SeverityEdit)context.Target;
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
                var target = (SeverityEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<SeverityEdit> NewSeverityAsync()
         {
           return await DataPortal.CreateAsync<SeverityEdit>();
         }

         public async static Task<SeverityEdit> GetSeverityAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<SeverityEdit>(P_Id);
         }

         public static SeverityEdit NewSeverity()
         {
           return DataPortal.Create<SeverityEdit>();
         }

         public static SeverityEdit GetSeverity(int p_Id)
         {
           return DataPortal.Fetch<SeverityEdit>(p_Id);
         }

         public static async Task<POJO> DeleteSeverityAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<SeverityEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<SeverityExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.SeverityExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Severity_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<SeverityResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] ISeverityDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Name = data.Name;
                    Code = data.Code;
                    Description = data.Description;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Active = data.Active;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] ISeverityDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new SeverityDto
                    {
                        Id = Id,
                        Name = Name,
                        Code = Code,
                        Description = Description,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Active = Active
                    };
                    dal.Insert(item);
                    Id = item.Id;
                    //SeverityStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(this);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Inserting: " + ex.Message);
            }
        }

        [Update]
        private void Update([Inject] ISeverityDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new SeverityDto
                    {
                        Id = Id,
                        Name = Name,
                        Code = Code,
                        Description =Description,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Active= Active
                        // LastChanged = this.SeverityStamp
                    };
                    dal.Update(item);
                    //  SeverityStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] ISeverityDal dal)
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
        private void Delete(int p_Id, [Inject] ISeverityDal dal)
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