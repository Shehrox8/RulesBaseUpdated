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
    public class Rule_ActionsNewEdit : CslaBaseTypes.BusinessBase<Rule_ActionsNewEdit>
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

        public static readonly PropertyInfo<int> Rule_idProperty = RegisterProperty<int>(c => c.Rule_id);
        [Display(Name = " Rule id")]
        public int Rule_id
        {
            get { return GetProperty(Rule_idProperty); }
            set { SetProperty(Rule_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Actions_idProperty = RegisterProperty<int>(c => c.Actions_id);
        [Display(Name = " Actions")]
        public int Actions_id
        {
            get { return GetProperty(Actions_idProperty); }
            set { SetProperty(Actions_idProperty, value); }
        }

        public static readonly PropertyInfo<int> ActionTaker_idProperty = RegisterProperty<int>(c => c.ActionTaker_id);
        [Display(Name = " ActionTaker id")]
        public int ActionTaker_id
        {
            get { return GetProperty(ActionTaker_idProperty); }
            set { SetProperty(ActionTaker_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Sequence_noProperty = RegisterProperty<int>(c => c.Sequence_no);
        [Display(Name = " Seq. No")]
        public int Sequence_no
        {
            get { return GetProperty(Sequence_noProperty); }
            set { SetProperty(Sequence_noProperty, value); }
        }

        public static readonly PropertyInfo<string?> Created_byProperty =
  RegisterProperty<string?>(nameof(Created_by));
        [Display(Name = "Created by")]
        public string? Created_by
        {
            get { return GetProperty(Created_byProperty); }
            set { SetProperty(Created_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Created_dtProperty =
RegisterProperty<DateTime?>(nameof(Created_dt));
        [Display(Name = "Created dt")]
        public DateTime? Created_dt
        {
            get { return GetProperty(Created_dtProperty); }
            set { SetProperty(Created_dtProperty, value); }
        }

        public static readonly PropertyInfo<string?> Updated_byProperty =
RegisterProperty<string?>(nameof(Updated_by));
        [Display(Name = "Updated by")]
        public string? Updated_by
        {
            get { return GetProperty(Updated_byProperty); }
            set { SetProperty(Updated_byProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> Updated_dtProperty =
RegisterProperty<DateTime?>(nameof(Updated_dt));
        [Display(Name = "Updated dt")]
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
        public static readonly PropertyInfo<string?> Actions_NoteProperty =
RegisterProperty<string?>(nameof(Actions_Note));
        [Display(Name = "Actions_Note")]
        public string? Actions_Note
        {
            get { return GetProperty(Actions_NoteProperty); }
            set { SetProperty(Actions_NoteProperty, value); }
        }

        public static readonly PropertyInfo<int?> Severity_IdProperty =
RegisterProperty<int?>(nameof(Severity_Id));
        [Display(Name = "Severity Id")]
        public int? Severity_Id
        {
            get { return GetProperty(Severity_IdProperty); }
            set { SetProperty(Severity_IdProperty, value); }
        }
        //public override string ToString()
        //{
        //    return Id + ": " + Table_User_Friendly_Name;
        //}

        public class Factory
        {
            private IDataPortal<Rule_ActionsNewEdit> _dataPortal;

            public Factory(IDataPortal<Rule_ActionsNewEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Rule_ActionsNewEdit> NewRule_ActionsNewAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Rule_ActionsNewEdit> GetRule_ActionsNewAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Rule_ActionsNewEdit NewRule_ActionsNew()
            {
                return _dataPortal.Create();
            }

            public Rule_ActionsNewEdit GetRule_ActionsNew(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteRule_ActionsNewAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Rule_ActionsNew.CommonRule_ActionsNew.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Rule_ActionsNew.CommonRule_ActionsNew.IsInRole(
                   Csla.Rule_ActionsNew.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Rule_ActionsNewManager"));
              BusinessRules.AddRule(new Csla.Rule_ActionsNew.CommonRule_ActionsNew.IsInRole(
                 Csla.Rule_ActionsNew.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Rule_ActionsNewManager));
               BusinessRules.AddRule(new Csla.Rule_ActionsNew.CommonRule_ActionsNew.IsInRole(
                 Csla.Rule_ActionsNew.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Rule_ActionsNewManager));
               BusinessRules.AddRule(new Csla.Rule_ActionsNew.CommonRule_ActionsNew.IsInRole(
                 Csla.Rule_ActionsNew.AuthorizationActions.WriteProperty, Table_User_Friendly_NameProperty, Security.Roles.Rule_ActionsNewManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Rule_ActionsNewEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Rule_ActionsNewEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationRule_ActionsNew([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Rule_ActionsNewEdit>("Rule_ActionsNew");
            /*Csla.Rule_ActionsNew.BusinessRules.AddRule(
              typeof(Rule_ActionsNewEdit), 
              new Csla.Rule_ActionsNew.CommonRule_ActionsNew.IsInRole(
                Csla.Rule_ActionsNew.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Rule_ActionsNew.BusinessRules.AddRule(typeof(Rule_ActionsNewEdit), 
              new Csla.Rule_ActionsNew.CommonRule_ActionsNew.IsInRole(Csla.Rule_ActionsNew.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Rule_ActionsNew.BusinessRules.AddRule(typeof(Rule_ActionsNewEdit), 
              new Csla.Rule_ActionsNew.CommonRule_ActionsNew.IsInRole(Csla.Rule_ActionsNew.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Rule_ActionsNewResources)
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
                var target = (Rule_ActionsNewEdit)context.Target;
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
                var target = (Rule_ActionsNewEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Rule_ActionsNewEdit> NewRule_ActionsNewAsync()
         {
           return await DataPortal.CreateAsync<Rule_ActionsNewEdit>();
         }

         public async static Task<Rule_ActionsNewEdit> GetRule_ActionsNewAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Rule_ActionsNewEdit>(P_Id);
         }

         public static Rule_ActionsNewEdit NewRule_ActionsNew()
         {
           return DataPortal.Create<Rule_ActionsNewEdit>();
         }

         public static Rule_ActionsNewEdit GetRule_ActionsNew(int p_Id)
         {
           return DataPortal.Fetch<Rule_ActionsNewEdit>(p_Id);
         }

         public static async Task<POJO> DeleteRule_ActionsNewAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Rule_ActionsNewEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Rule_ActionsNewExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Rule_ActionsNewExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Rule_ActionsNew_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Rule_ActionsNewResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int Rule_id, int Actions_id, int ActionTaker_id, [Inject] IRule_ActionsNewDal dal)
        {
            try
            {
                var data = dal.Fetch(Rule_id, Actions_id, ActionTaker_id);
                using (BypassPropertyChecks)
                {
                    Rule_id = data.Rule_id;
                    Actions_id = data.Actions_id;
                    ActionTaker_id = data.ActionTaker_id;
                    Sequence_no = data.Sequence_no;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Severity = data.Severity;
                   Actions_Note = data.Actions_Note;
                    Severity_Id = data.Severity_Id;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IRule_ActionsNewDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Rule_ActionsNewDto
                    {
                        Rule_id = Rule_id,
                        Actions_id = Actions_id,
                        ActionTaker_id = ActionTaker_id,
                        Sequence_no = Sequence_no,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Severity = Severity,
                        Actions_Note = Actions_Note,
                        Severity_Id=Severity_Id,
                    };
                    dal.Insert(item);
                    Rule_id = item.Rule_id;
                    Actions_id = item.Actions_id;
                    ActionTaker_id = item.Actions_id;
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
        private void Update([Inject] IRule_ActionsNewDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Rule_ActionsNewDto
                    {
                        Rule_id = Rule_id,
                        Actions_id = Actions_id,
                        ActionTaker_id = ActionTaker_id,
                        Sequence_no = Sequence_no,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Severity = Severity,
                        Actions_Note = Actions_Note,
                        Severity_Id = Severity_Id,

                        // LastChanged = this.TimeStamp
                    };
                    dal.Update(item);
                    //  TimeStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(Rule_id, Actions_id, ActionTaker_id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IRule_ActionsNewDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    //  Resources.Clear();
                    FieldManager.UpdateChildren(this);
                    Delete(Rule_id, Actions_id, ActionTaker_id, dal);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }

        [Delete]
        private void Delete(int Rule_id, int Actions_id, int ActionTaker_id, [Inject] IRule_ActionsNewDal dal)
        {
            try
            {
                dal.Delete(Rule_id, Actions_id, ActionTaker_id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }
    }
}