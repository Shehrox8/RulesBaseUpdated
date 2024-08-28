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
    public class Action_TakerEdit : CslaBaseTypes.BusinessBase<Action_TakerEdit>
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

        public static readonly PropertyInfo<string?> NameProperty =
  RegisterProperty<string?>(nameof(Name));
        [Display(Name = "Name")]
        [Required]
        public string? Name
        {
            get { return GetProperty(NameProperty); }
            set { SetProperty(NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
          RegisterProperty<string?>(nameof(Description));
        [Display(Name = "Description")]
        [StringLength(500)]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            set { SetProperty(DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<string?> Receiver_TypeProperty =
  RegisterProperty<string?>(nameof(Receiver_Type));
        [Display(Name = "Receiver Type")]
        [StringLength(500)]
        public string? Receiver_Type
        {
            get { return GetProperty(Receiver_TypeProperty); }
            set { SetProperty(Receiver_TypeProperty, value); }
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
            private IDataPortal<Action_TakerEdit> _dataPortal;

            public Factory(IDataPortal<Action_TakerEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Action_TakerEdit> NewAction_TakerAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Action_TakerEdit> GetAction_TakerAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Action_TakerEdit NewAction_Taker()
            {
                return _dataPortal.Create();
            }

            public Action_TakerEdit GetAction_Taker(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteAction_TakerAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Action_Taker.CommonAction_Taker.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Action_Taker.CommonAction_Taker.IsInRole(
                   Csla.Action_Taker.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Action_TakerManager"));
              BusinessRules.AddRule(new Csla.Action_Taker.CommonAction_Taker.IsInRole(
                 Csla.Action_Taker.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Action_TakerManager));
               BusinessRules.AddRule(new Csla.Action_Taker.CommonAction_Taker.IsInRole(
                 Csla.Action_Taker.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Action_TakerManager));
               BusinessRules.AddRule(new Csla.Action_Taker.CommonAction_Taker.IsInRole(
                 Csla.Action_Taker.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.Action_TakerManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Action_TakerEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Action_TakerEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationAction_Taker([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Action_TakerEdit>("Action_Taker");
            /*Csla.Action_Taker.BusinessRules.AddRule(
              typeof(Action_TakerEdit), 
              new Csla.Action_Taker.CommonAction_Taker.IsInRole(
                Csla.Action_Taker.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Action_Taker.BusinessRules.AddRule(typeof(Action_TakerEdit), 
              new Csla.Action_Taker.CommonAction_Taker.IsInRole(Csla.Action_Taker.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Action_Taker.BusinessRules.AddRule(typeof(Action_TakerEdit), 
              new Csla.Action_Taker.CommonAction_Taker.IsInRole(Csla.Action_Taker.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Action_TakerResources)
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
                var target = (Action_TakerEdit)context.Target;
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
                var target = (Action_TakerEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Action_TakerEdit> NewAction_TakerAsync()
         {
           return await DataPortal.CreateAsync<Action_TakerEdit>();
         }

         public async static Task<Action_TakerEdit> GetAction_TakerAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Action_TakerEdit>(P_Id);
         }

         public static Action_TakerEdit NewAction_Taker()
         {
           return DataPortal.Create<Action_TakerEdit>();
         }

         public static Action_TakerEdit GetAction_Taker(int p_Id)
         {
           return DataPortal.Fetch<Action_TakerEdit>(p_Id);
         }

         public static async Task<POJO> DeleteAction_TakerAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Action_TakerEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Action_TakerExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Action_TakerExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Action_Taker_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Action_TakerResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IAction_TakerDal dal,[Inject] IChildDataPortal<Rule_ActionsList> childData)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Name = data.Name;
                    Description = data.Description;
                    Receiver_Type = data.Receiver_Type;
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
        private void Insert([Inject] IAction_TakerDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Action_TakerDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        Receiver_Type = Receiver_Type,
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
        private void Update([Inject] IAction_TakerDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Action_TakerDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        Receiver_Type = Receiver_Type,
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
        private void DeleteSelf([Inject] IAction_TakerDal dal)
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
        private void Delete(int p_Id, [Inject] IAction_TakerDal dal)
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