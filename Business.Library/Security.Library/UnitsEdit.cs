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
    public class UnitsEdit : CslaBaseTypes.BusinessBase<UnitsEdit>
    {
        public static readonly PropertyInfo<byte[]> UnitsStampProperty =
          RegisterProperty<byte[]>(nameof(UnitsStamp));
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public byte[] UnitsStamp
        {
            get { return GetProperty(UnitsStampProperty); }
            set { SetProperty(UnitsStampProperty, value); }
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
        [MaxLength(50)]
        public string? Name
        {
            get { return GetProperty(NameProperty); }
            set { SetProperty(NameProperty, value); }
        }

        public static readonly PropertyInfo<bool> ActiveProperty =
  RegisterProperty<bool>(nameof(Active));
        [Display(Name = "Active")]
        [Required]
        public bool Active
        {
            get { return GetProperty(ActiveProperty); }
            set { SetProperty(ActiveProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
 RegisterProperty<string?>(nameof(Description));
        [Display(Name = "Description")]
        [Required]
        [MaxLength(500)]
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


        //public override string ToString()
        //{
        //    return Id + ": " + Description;
        //}

        public class Factory
        {
            private IDataPortal<UnitsEdit> _dataPortal;

            public Factory(IDataPortal<UnitsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<UnitsEdit> NewUnitsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<UnitsEdit> GetUnitsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public UnitsEdit NewUnits()
            {
                return _dataPortal.Create();
            }

            public UnitsEdit GetUnits(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteUnitsAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Units.CommonUnits.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Units.CommonUnits.IsInRole(
                   Csla.Units.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "UnitsManager"));
              BusinessRules.AddRule(new Csla.Units.CommonUnits.IsInRole(
                 Csla.Units.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.UnitsManager));
               BusinessRules.AddRule(new Csla.Units.CommonUnits.IsInRole(
                 Csla.Units.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.UnitsManager));
               BusinessRules.AddRule(new Csla.Units.CommonUnits.IsInRole(
                 Csla.Units.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.UnitsManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<UnitsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<UnitsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationUnits([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<UnitsEdit>("Units");
            /*Csla.Units.BusinessRules.AddRule(
              typeof(UnitsEdit), 
              new Csla.Units.CommonUnits.IsInRole(
                Csla.Units.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Units.BusinessRules.AddRule(typeof(UnitsEdit), 
              new Csla.Units.CommonUnits.IsInRole(Csla.Units.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Units.BusinessRules.AddRule(typeof(UnitsEdit), 
              new Csla.Units.CommonUnits.IsInRole(Csla.Units.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is UnitsResources)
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
                var target = (UnitsEdit)context.Target;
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
                var target = (UnitsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<UnitsEdit> NewUnitsAsync()
         {
           return await DataPortal.CreateAsync<UnitsEdit>();
         }

         public async static Task<UnitsEdit> GetUnitsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<UnitsEdit>(P_Id);
         }

         public static UnitsEdit NewUnits()
         {
           return DataPortal.Create<UnitsEdit>();
         }

         public static UnitsEdit GetUnits(int p_Id)
         {
           return DataPortal.Fetch<UnitsEdit>(p_Id);
         }

         public static async Task<POJO> DeleteUnitsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<UnitsEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<UnitsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.UnitsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Units_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<UnitsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IUnitsDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Name = data.Name;
                    Active = data.Active;
                    Description = data.Description;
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
        private void Insert([Inject] IUnitsDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new UnitsDto
                    {
                        Id = Id,
                        Name = Name,
                        Active = Active,
                        Description = Description,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                    };
                    dal.Insert(item);
                    Id = item.Id;
                    //UnitsStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(this);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Inserting: " + ex.Message);
            }
        }

        [Update]
        private void Update([Inject] IUnitsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new UnitsDto
                    {
                        Id = Id,
                        Name = Name,
                        Active = Active,
                        Description =Description,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,

                        // LastChanged = this.UnitsStamp
                    };
                    dal.Update(item);
                    //  UnitsStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IUnitsDal dal)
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
        private void Delete(int p_Id, [Inject] IUnitsDal dal)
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