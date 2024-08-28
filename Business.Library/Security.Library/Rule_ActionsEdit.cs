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
    public class Rule_ActionsEdit : CslaBaseTypes.BusinessBase<Rule_ActionsEdit>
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

        public static readonly PropertyInfo<string?> NoteProperty =
  RegisterProperty<string?>(nameof(Note));
        [Display(Name = "Note")]
        public string? Note
        {
            get { return GetProperty(NoteProperty); }
            set { SetProperty(NoteProperty, value); }
        }

        public static readonly PropertyInfo<int> Rule_idProperty =
          RegisterProperty<int>(nameof(Rule_id));
        [Display(Name = "Rule")]
        public int Rule_id
        {
            get { return GetProperty(Rule_idProperty); }
            set { SetProperty(Rule_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Action_Taker_idProperty =
RegisterProperty<int>(nameof(Action_Taker_id));
        [Display(Name = "Action Taker")]
        public int Action_Taker_id
        {
            get { return GetProperty(Action_Taker_idProperty); }
            set { SetProperty(Action_Taker_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Sequence_noProperty =
RegisterProperty<int>(nameof(Sequence_no));
        [Display(Name = "Sequence_no")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            set { SetProperty(Sequence_noProperty, value); }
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
        public static readonly PropertyInfo<string?> SeverityProperty =
RegisterProperty<string?>(nameof(Severity));
        [Display(Name = "Severity")]
        public string? Severity
        {
            get { return GetProperty(SeverityProperty); }
            set { SetProperty(SeverityProperty, value); }
        }
        //public override string ToString()
        //{
        //    return Id + ": " + Rule_id;
        //}

        public class Factory
        {
            private IDataPortal<Rule_ActionsEdit> _dataPortal;

            public Factory(IDataPortal<Rule_ActionsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Rule_ActionsEdit> NewRule_ActionsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Rule_ActionsEdit> GetRule_ActionsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Rule_ActionsEdit NewRule_Actions()
            {
                return _dataPortal.Create();
            }

            public Rule_ActionsEdit GetRule_Actions(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteRule_ActionsAsync(int p_Id)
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
            //BusinessRule_Actions.AddRule(new Csla.Rule_Actions.CommonRule_Actions.Required(NameProperty));
            /*   BusinessRule_Actions.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRule_Actions.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRule_Actions.AddRule(
                 new Csla.Rule_Actions.CommonRule_Actions.IsInRole(
                   Csla.Rule_Actions.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Rule_ActionsManager"));
              BusinessRule_Actions.AddRule(new Csla.Rule_Actions.CommonRule_Actions.IsInRole(
                 Csla.Rule_Actions.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Rule_ActionsManager));
               BusinessRule_Actions.AddRule(new Csla.Rule_Actions.CommonRule_Actions.IsInRole(
                 Csla.Rule_Actions.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Rule_ActionsManager));
               BusinessRule_Actions.AddRule(new Csla.Rule_Actions.CommonRule_Actions.IsInRole(
                 Csla.Rule_Actions.AuthorizationActions.WriteProperty, Rule_idProperty, Security.Roles.Rule_ActionsManager));
               BusinessRule_Actions.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Rule_ActionsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Rule_ActionsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationRule_Actions([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Rule_ActionsEdit>("Rule_Actions");
            /*Csla.Rule_Actions.BusinessRule_Actions.AddRule(
              typeof(Rule_ActionsEdit), 
              new Csla.Rule_Actions.CommonRule_Actions.IsInRole(
                Csla.Rule_Actions.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Rule_Actions.BusinessRule_Actions.AddRule(typeof(Rule_ActionsEdit), 
              new Csla.Rule_Actions.CommonRule_Actions.IsInRole(Csla.Rule_Actions.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Rule_Actions.BusinessRule_Actions.AddRule(typeof(Rule_ActionsEdit), 
              new Csla.Rule_Actions.CommonRule_Actions.IsInRole(Csla.Rule_Actions.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Rule_ActionsResources)
             {
               BusinessRule_Actions.CheckRule_Actions(ResourcesProperty);
               OnPropertyChanged(ResourcesProperty);
             }*/
            base.OnChildChanged(e);
        }

        private class NoDuplicateResource : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (Rule_ActionsEdit)context.Target;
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
                var target = (Rule_ActionsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Rule_ActionsEdit> NewRule_ActionsAsync()
         {
           return await DataPortal.CreateAsync<Rule_ActionsEdit>();
         }

         public async static Task<Rule_ActionsEdit> GetRule_ActionsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Rule_ActionsEdit>(P_Id);
         }

         public static Rule_ActionsEdit NewRule_Actions()
         {
           return DataPortal.Create<Rule_ActionsEdit>();
         }

         public static Rule_ActionsEdit GetRule_Actions(int p_Id)
         {
           return DataPortal.Fetch<Rule_ActionsEdit>(p_Id);
         }

         public static async Task<POJO> DeleteRule_ActionsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Rule_ActionsEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Rule_ActionsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Rule_ActionsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create(int rule_id, int careTeam_id)
        {
            try
            {
                Rule_id = rule_id;
                Action_Taker_id = careTeam_id; 

                //     Rule_Actions_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Rule_ActionsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IRule_ActionsDal dal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Note = data.Note;
                    Rule_id = data.Rule_id;
                    Action_Taker_id = data.Action_Taker_id;
                    Sequence_no = data.Sequence_no;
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
        private void Insert([Inject] IRule_ActionsDal dal) 
            
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Rule_ActionsDto
                    {
                        Id = Id,
                        Note = Note,
                        Rule_id = Rule_id,
                        Action_Taker_id = Action_Taker_id,
                        Sequence_no = Sequence_no,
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
        private void Update([Inject] IRule_ActionsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Rule_ActionsDto
                    {
                        Id = Id,   
                        Note = Note,
                        Rule_id = Rule_id,
                        Action_Taker_id= Action_Taker_id,
                        Sequence_no = Sequence_no,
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
        private void DeleteSelf([Inject] IRule_ActionsDal dal)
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
        private void Delete(int p_Id, [Inject] IRule_ActionsDal dal)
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