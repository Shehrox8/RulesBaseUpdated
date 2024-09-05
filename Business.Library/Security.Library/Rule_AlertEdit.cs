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
    public class Rule_AlertEdit : CslaBaseTypes.BusinessBase<Rule_AlertEdit>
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
        [Display(Name = "Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { SetProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Rule_idProperty = RegisterProperty<int>(c => c.Rule_id);
        [Display(Name = "Rule id")]
        public int Rule_id
        {
            get { return GetProperty(Rule_idProperty); }
            set { SetProperty(Rule_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Action_AboutProperty = RegisterProperty<int>(c => c.Action_About);
        [Display(Name = "Action About")]
        public int Action_About
        {
            get { return GetProperty(Action_AboutProperty); }
            set { SetProperty(Action_AboutProperty, value); }
        }

        public static readonly PropertyInfo<int> Receiver_idProperty = RegisterProperty<int>(c => c.Receiver_id);
        [Display(Name = "Receiver Id")]
        public int Receiver_id
        {
            get { return GetProperty(Receiver_idProperty); }
            set { SetProperty(Receiver_idProperty, value); }
        }
        public static readonly PropertyInfo<string?> Receiver_typeProperty =
RegisterProperty<string?>(nameof(Receiver_type));
        [Display(Name = "Receiver Type")]
        public string? Receiver_type
        {
            get { return GetProperty(Receiver_typeProperty); }
            set { SetProperty(Receiver_typeProperty, value); }
        }

        public static readonly PropertyInfo<string?> SeverityProperty =
RegisterProperty<string?>(nameof(Severity));
        [Display(Name = "Severity")]
        public string? Severity
        {
            get { return GetProperty(SeverityProperty); }
            set { SetProperty(SeverityProperty, value); }
        }

        public static readonly PropertyInfo<string?> UserNameProperty =
RegisterProperty<string?>(nameof(UserName));
        [Display(Name = "UserName")]
        public string? UserName
        {
            get { return GetProperty(UserNameProperty); }
            set { SetProperty(UserNameProperty, value); }
        }

        public static readonly PropertyInfo<bool> Read_ReceiptProperty = RegisterProperty<bool>(c => c.Read_Receipt);
        [Display(Name = "Read Receipt")]
        public bool Read_Receipt
        {
            get { return GetProperty(Read_ReceiptProperty); }
            set { SetProperty(Read_ReceiptProperty, value); }
        }

        public static readonly PropertyInfo<int> DeletedProperty = RegisterProperty<int>(c => c.Deleted);
        [Display(Name = "Deleted")]
        public int Deleted
        {
            get { return GetProperty(DeletedProperty); }
            set { SetProperty(DeletedProperty, value); }
        }
        public static readonly PropertyInfo<int> AciveProperty = RegisterProperty<int>(c => c.Acive);
        [Display(Name = "Acive")]
        public int Acive
        {
            get { return GetProperty(AciveProperty); }
            set { SetProperty(AciveProperty, value); }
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

        public static readonly PropertyInfo<bool?> DoneProperty =
RegisterProperty<bool?>(nameof(Done));
        [Display(Name = "Done")]
        public bool? Done
        {
            get { return GetProperty(DoneProperty); }
            set { SetProperty(DoneProperty, value); }
        }



        //public override string ToString()
        //{
        //    return Id + ": " + Table_User_Friendly_Name;
        //}

        public class Factory
        {
            private IDataPortal<Rule_AlertEdit> _dataPortal;

            public Factory(IDataPortal<Rule_AlertEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Rule_AlertEdit> NewRule_AlertNewAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Rule_AlertEdit> GetRule_AlertNewAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Rule_AlertEdit NewRule_AlertNew()
            {
                return _dataPortal.Create();
            }

            public Rule_AlertEdit GetRule_AlertNew(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteRule_AlertNewAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Rule_AlertNew.CommonRule_AlertNew.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Rule_AlertNew.CommonRule_AlertNew.IsInRole(
                   Csla.Rule_AlertNew.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Rule_AlertNewManager"));
              BusinessRules.AddRule(new Csla.Rule_AlertNew.CommonRule_AlertNew.IsInRole(
                 Csla.Rule_AlertNew.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Rule_AlertNewManager));
               BusinessRules.AddRule(new Csla.Rule_AlertNew.CommonRule_AlertNew.IsInRole(
                 Csla.Rule_AlertNew.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Rule_AlertNewManager));
               BusinessRules.AddRule(new Csla.Rule_AlertNew.CommonRule_AlertNew.IsInRole(
                 Csla.Rule_AlertNew.AuthorizationActions.WriteProperty, Table_User_Friendly_NameProperty, Security.Roles.Rule_AlertNewManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Rule_AlertEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Rule_AlertEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationRule_AlertNew([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Rule_AlertEdit>("Rule_AlertNew");
            /*Csla.Rule_AlertNew.BusinessRules.AddRule(
              typeof(Rule_AlertEdit), 
              new Csla.Rule_AlertNew.CommonRule_AlertNew.IsInRole(
                Csla.Rule_AlertNew.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Rule_AlertNew.BusinessRules.AddRule(typeof(Rule_AlertEdit), 
              new Csla.Rule_AlertNew.CommonRule_AlertNew.IsInRole(Csla.Rule_AlertNew.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Rule_AlertNew.BusinessRules.AddRule(typeof(Rule_AlertEdit), 
              new Csla.Rule_AlertNew.CommonRule_AlertNew.IsInRole(Csla.Rule_AlertNew.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Rule_AlertNewResources)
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
                var target = (Rule_AlertEdit)context.Target;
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
                var target = (Rule_AlertEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Rule_AlertEdit> NewRule_AlertNewAsync()
         {
           return await DataPortal.CreateAsync<Rule_AlertEdit>();
         }

         public async static Task<Rule_AlertEdit> GetRule_AlertNewAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Rule_AlertEdit>(P_Id);
         }

         public static Rule_AlertEdit NewRule_AlertNew()
         {
           return DataPortal.Create<Rule_AlertEdit>();
         }

         public static Rule_AlertEdit GetRule_AlertNew(int p_Id)
         {
           return DataPortal.Fetch<Rule_AlertEdit>(p_Id);
         }

         public static async Task<POJO> DeleteRule_AlertNewAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Rule_AlertEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Rule_AlertNewExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Rule_AlertNewExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Rule_AlertNew_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Rule_AlertNewResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int id, [Inject] IRule_AlertDal dal)
        {
            try
            {
                var data = dal.Fetch(id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Rule_id = data.Rule_id;
                    Action_About = data.Action_About;
                    Receiver_id = data.Receiver_id;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Read_Receipt = data.Read_Receipt;
                    Receiver_type = data.Receiver_Type;
                    Acive = data.Active;
                    Deleted = data.Deleted;
                    Severity = data.Severity;
                    UserName = data.UserName;
                    Done = data.Done;
                    
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

       
        [Insert]
        private void Insert([Inject] IRule_AlertDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Rule_AlertDto
                    {
                        Rule_id = Rule_id,
                        Action_About = Action_About,
                        Receiver_id = Receiver_id,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Receiver_Type = Receiver_type,
                        Read_Receipt= Read_Receipt,
                        Active = Acive,
                        Deleted = Deleted,
                        Severity = Severity,
                        UserName = UserName,
                        Done = Done
                    };
                    dal.Insert(item);
                    Rule_id = item.Rule_id;
                    Action_About = item.Action_About;
                    Receiver_id = item.Receiver_id;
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
        private void Update([Inject] IRule_AlertDal dal, [Inject] IRule_Alert_ActionsDal dalActions)
        {
            try
            {
               
                using (BypassPropertyChecks)
                {
                    var item = new Rule_AlertDto
                    {
                        Id = Id,
                        Rule_id = Rule_id,
                        Action_About = Action_About,
                        Receiver_id = Receiver_id,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Receiver_Type = Receiver_type,
                        Read_Receipt = Read_Receipt,
                        Active = Acive,
                        Deleted = Deleted,
                        Severity = Severity,
                        UserName = UserName,
                        Done = Done,
                        
                        // LastChanged = this.TimeStamp
                    };
                    dal.Update(item);
                    //  TimeStamp = item.LastChanged;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IRule_AlertDal dal)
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
        private void Delete(int id,[Inject] IRule_AlertDal dal)
        {
            try
            {
                dal.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }
    }
}