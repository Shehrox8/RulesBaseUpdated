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
    public class ActionsEdit : CslaBaseTypes.BusinessBase<ActionsEdit>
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
        [Display(Name = "Name")]
        public string? Note
        {
            get { return GetProperty(NoteProperty); }
            set { SetProperty(NoteProperty, value); }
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

        public static readonly PropertyInfo<string?> Action_ForProperty =
RegisterProperty<string?>(nameof(Action_For));
        [Display(Name = "Action For")]
        public string? Action_For
        {
            get { return GetProperty(Action_ForProperty); }
            set { SetProperty(Action_ForProperty, value); }
        }

        public static readonly PropertyInfo<int?> ActiveProperty =
RegisterProperty<int?>(nameof(Active));
        [Display(Name = "Active")]
        public int? Active
        {
            get { return GetProperty(ActiveProperty); }
            set { SetProperty(ActiveProperty, value); }
        }

        public static readonly PropertyInfo<int> Category_idProperty =
RegisterProperty<int>(nameof(Category_id));
        [Display(Name = "Category")]
        public int Category_id
        {
            get { return GetProperty(Category_idProperty); }
            set { SetProperty(Category_idProperty, value); }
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
            private IDataPortal<ActionsEdit> _dataPortal;

            public Factory(IDataPortal<ActionsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<ActionsEdit> NewActionsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<ActionsEdit> GetActionsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public ActionsEdit NewActions()
            {
                return _dataPortal.Create();
            }

            public ActionsEdit GetActions(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteActionsAsync(int p_Id)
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
            //BusinessActions.AddRule(new Csla.Actions.CommonActions.Required(NameProperty));
            /*   BusinessActions.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessActions.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessActions.AddRule(
                 new Csla.Actions.CommonActions.IsInRole(
                   Csla.Actions.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "ActionsManager"));
              BusinessActions.AddRule(new Csla.Actions.CommonActions.IsInRole(
                 Csla.Actions.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.ActionsManager));
               BusinessActions.AddRule(new Csla.Actions.CommonActions.IsInRole(
                 Csla.Actions.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.ActionsManager));
               BusinessActions.AddRule(new Csla.Actions.CommonActions.IsInRole(
                 Csla.Actions.AuthorizationActions.WriteProperty, Rule_idProperty, Security.Roles.ActionsManager));
               BusinessActions.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<ActionsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<ActionsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationActions([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<ActionsEdit>("Actions");
            /*Csla.Actions.BusinessActions.AddRule(
              typeof(ActionsEdit), 
              new Csla.Actions.CommonActions.IsInRole(
                Csla.Actions.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Actions.BusinessActions.AddRule(typeof(ActionsEdit), 
              new Csla.Actions.CommonActions.IsInRole(Csla.Actions.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Actions.BusinessActions.AddRule(typeof(ActionsEdit), 
              new Csla.Actions.CommonActions.IsInRole(Csla.Actions.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is ActionsResources)
             {
               BusinessActions.CheckActions(ResourcesProperty);
               OnPropertyChanged(ResourcesProperty);
             }*/
            base.OnChildChanged(e);
        }

        private class NoDuplicateResource : BusinessRule
        {
            protected override void Execute(IRuleContext context)
            {
                var target = (ActionsEdit)context.Target;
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
                var target = (ActionsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<ActionsEdit> NewActionsAsync()
         {
           return await DataPortal.CreateAsync<ActionsEdit>();
         }

         public async static Task<ActionsEdit> GetActionsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<ActionsEdit>(P_Id);
         }

         public static ActionsEdit NewActions()
         {
           return DataPortal.Create<ActionsEdit>();
         }

         public static ActionsEdit GetActions(int p_Id)
         {
           return DataPortal.Fetch<ActionsEdit>(p_Id);
         }

         public static async Task<POJO> DeleteActionsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<ActionsEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<ActionsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.ActionsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {
                //Category_id = category_id; 

                //     Actions_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<ActionsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IActionsDal dal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Note = data.Note;
                    Code = data.Code;
                    Description = data.Description;
                    Action_For = data.Action_For;
                    Active = data.Active;
                    Category_id = data.Category_id;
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
        private void Insert([Inject] IActionsDal dal) 
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new ActionsDto
                    {
                        Id = Id,
                        Note = Note,
                        Code = Code,
                        Description = Description,
                        Action_For = Action_For,
                        Active = Active,
                        Category_id = Category_id,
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
        private void Update([Inject] IActionsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new ActionsDto
                    {
                        Id = Id,   
                        Note = Note,
                        Description = Description,
                        Category_id= Category_id,
                        Action_For = Action_For,
                        Active = Active,
                        Code = Code,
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
        private void DeleteSelf([Inject] IActionsDal dal)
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
        private void Delete(int p_Id, [Inject] IActionsDal dal)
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