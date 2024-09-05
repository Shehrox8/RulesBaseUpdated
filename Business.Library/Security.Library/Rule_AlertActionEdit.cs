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
using System.Runtime.CompilerServices;

namespace Rule.Library
{
    [Serializable()]
    public class Rule_Alert_ActionEdit : CslaBaseTypes.BusinessBase<Rule_Alert_ActionEdit>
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
            set { SetProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> RuleAlert_idProperty = RegisterProperty<int>(c => c.RuleAlert_id);
        [Display(Name = "RuleAlert Id")]
        public int RuleAlert_id
        {
            get { return GetProperty(RuleAlert_idProperty); }
            set { SetProperty(RuleAlert_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Action_idProperty = RegisterProperty<int>(c => c.Action_id);
        [Display(Name = "Action Id")]
        public int Action_id
        {
            get { return GetProperty(Action_idProperty); }
            set { SetProperty(Action_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Sequence_noProperty = RegisterProperty<int>(c => c.Sequence_no);
        [Display(Name = "Sequence No")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            set { SetProperty(Sequence_noProperty, value); }
        }
        public static readonly PropertyInfo<string?> TextProperty =
RegisterProperty<string?>(nameof(Text));
        [Display(Name = "Text")]
        public string? Text
        {
            get { return GetProperty(TextProperty); }
            set { SetProperty(TextProperty, value); }
        }

        public static readonly PropertyInfo<string?> SeverityProperty =
RegisterProperty<string?>(nameof(Severity));
        [Display(Name = "Severity")]
        public string? Severity
        {
            get { return GetProperty(SeverityProperty); }
            set { SetProperty(SeverityProperty, value); }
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
        public static readonly PropertyInfo<bool?> IsDoneProperty =
RegisterProperty<bool?>(nameof(IsDone));
        [Display(Name = "IsDone")]
        public bool? IsDone
        {
            get { return GetProperty(IsDoneProperty); }
            set { SetProperty(IsDoneProperty, value); }
        }

        //public override string ToString()
        //{
        //    return Id + ": " + Table_User_Friendly_Name;
        //}

        public class Factory
        {
            private IDataPortal<Rule_Alert_ActionEdit> _dataPortal;

            public Factory(IDataPortal<Rule_Alert_ActionEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Rule_Alert_ActionEdit> NewRule_Alert_ActionNewAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Rule_Alert_ActionEdit> GetRule_Alert_ActionNewAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Rule_Alert_ActionEdit NewRule_Alert_ActionNew()
            {
                return _dataPortal.Create();
            }

            public Rule_Alert_ActionEdit GetRule_Alert_ActionNew(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteRule_Alert_ActionNewAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Rule_Alert_ActionNew.CommonRule_Alert_ActionNew.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Rule_Alert_ActionNew.CommonRule_Alert_ActionNew.IsInRole(
                   Csla.Rule_Alert_ActionNew.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Rule_Alert_ActionNewManager"));
              BusinessRules.AddRule(new Csla.Rule_Alert_ActionNew.CommonRule_Alert_ActionNew.IsInRole(
                 Csla.Rule_Alert_ActionNew.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Rule_Alert_ActionNewManager));
               BusinessRules.AddRule(new Csla.Rule_Alert_ActionNew.CommonRule_Alert_ActionNew.IsInRole(
                 Csla.Rule_Alert_ActionNew.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Rule_Alert_ActionNewManager));
               BusinessRules.AddRule(new Csla.Rule_Alert_ActionNew.CommonRule_Alert_ActionNew.IsInRole(
                 Csla.Rule_Alert_ActionNew.AuthorizationActions.WriteProperty, Table_User_Friendly_NameProperty, Security.Roles.Rule_Alert_ActionNewManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Rule_Alert_ActionEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Rule_Alert_ActionEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationRule_Alert_ActionNew([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Rule_Alert_ActionEdit>("Rule_Alert_ActionNew");
            /*Csla.Rule_Alert_ActionNew.BusinessRules.AddRule(
              typeof(Rule_Alert_ActionEdit), 
              new Csla.Rule_Alert_ActionNew.CommonRule_Alert_ActionNew.IsInRole(
                Csla.Rule_Alert_ActionNew.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Rule_Alert_ActionNew.BusinessRules.AddRule(typeof(Rule_Alert_ActionEdit), 
              new Csla.Rule_Alert_ActionNew.CommonRule_Alert_ActionNew.IsInRole(Csla.Rule_Alert_ActionNew.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Rule_Alert_ActionNew.BusinessRules.AddRule(typeof(Rule_Alert_ActionEdit), 
              new Csla.Rule_Alert_ActionNew.CommonRule_Alert_ActionNew.IsInRole(Csla.Rule_Alert_ActionNew.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Rule_Alert_ActionNewResources)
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
                var target = (Rule_Alert_ActionEdit)context.Target;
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
                var target = (Rule_Alert_ActionEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Rule_Alert_ActionEdit> NewRule_Alert_ActionNewAsync()
         {
           return await DataPortal.CreateAsync<Rule_Alert_ActionEdit>();
         }

         public async static Task<Rule_Alert_ActionEdit> GetRule_Alert_ActionNewAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Rule_Alert_ActionEdit>(P_Id);
         }

         public static Rule_Alert_ActionEdit NewRule_Alert_ActionNew()
         {
           return DataPortal.Create<Rule_Alert_ActionEdit>();
         }

         public static Rule_Alert_ActionEdit GetRule_Alert_ActionNew(int p_Id)
         {
           return DataPortal.Fetch<Rule_Alert_ActionEdit>(p_Id);
         }

         public static async Task<POJO> DeleteRule_Alert_ActionNewAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Rule_Alert_ActionEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Rule_Alert_ActionNewExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Rule_Alert_ActionNewExists;
         }*/

        private void UpdateRuleAlertStatus(int ruleAlertId, IRule_Alert_ActionsDal dalActions, IRule_AlertDal dalRuleAlert)
        {
            // Fetch all actions linked to this RuleAlert_Id
            var actions = dalActions.FetchForRuleAlert(ruleAlertId);

            // Check if all actions are marked as done
            bool allActionsDone = actions.All(a => a.IsDone == true);

            // Fetch the corresponding Rule_Alert
            var ruleAlert = dalRuleAlert.Fetch(ruleAlertId);

            if (ruleAlert != null)
            {
                using (BypassPropertyChecks)
                {
                    ruleAlert.Done = allActionsDone;
                }

                // Update the Rule_Alert in the database
                dalRuleAlert.Update(ruleAlert);
            }
        }


        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Rule_Alert_ActionNew_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Rule_Alert_ActionNewResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int id, [Inject] IRule_Alert_ActionsDal dal)
        {
            try
            {
                var data = dal.Fetch(id);
                using (BypassPropertyChecks)
                {
                    id = data.Id;
                    RuleAlert_id = data.RuleAlert_id;
                    Action_id = data.Action_id;
                    Sequence_no = data.Sequence_no;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Text = data.Text;
                    Severity = data.Severity;
                    IsDone = data.IsDone;
                    
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

       
        [Insert]
        private void Insert([Inject] IRule_Alert_ActionsDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Rule_Alert_ActionsDto
                    {
                        RuleAlert_id = RuleAlert_id,
                        Action_id = Action_id,
                        Sequence_no = Sequence_no,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Text = Text,
                        Severity = Severity,
                        IsDone = IsDone,
                    };
                    dal.Insert(item);
                    Id = item.Id;
                    RuleAlert_id = item.RuleAlert_id;
                    Action_id = item.Action_id;
                }
                FieldManager.UpdateChildren(this);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Inserting: " + ex.Message);
            }
        }

        [Update]
        private void Update([Inject] IRule_Alert_ActionsDal dal, [Inject] IRule_AlertDal dalRuleAlert)
        {
            try
            {
                var existingAction = dal.Fetch(Id);

                if (existingAction == null)
                {
                    throw new Exception("Action not found");
                }
                using (BypassPropertyChecks)
                {
                    var item = new Rule_Alert_ActionsDto
                    {
                        Id = Id,
                        RuleAlert_id = RuleAlert_id,
                        Action_id = Action_id,
                        Sequence_no = Sequence_no,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Text = Text,
                        Severity = Severity,
                        IsDone= IsDone,

                        // LastChanged = this.TimeStamp
                    };
                    dal.Update(item);
                    //  TimeStamp = item.LastChanged;
                }
                if ((existingAction.IsDone ?? false) && !(IsDone ?? false))
                {
                    // An action has changed from done to undone, recheck Rule_Alert status
                    UpdateRuleAlertStatus(RuleAlert_id, dal, dalRuleAlert);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IRule_Alert_ActionsDal dal)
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
        private void Delete(int Id,[Inject] IRule_Alert_ActionsDal dal)
        {
            try
            {
                dal.Delete(Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }
    }
}