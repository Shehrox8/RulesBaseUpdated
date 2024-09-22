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
    public class Patient_Diet_Plan_NotesEdit : CslaBaseTypes.BusinessBase<Patient_Diet_Plan_NotesEdit>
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

        public static readonly PropertyInfo<int> Patient_Diet_Plan_IdProperty = RegisterProperty<int>(c => c.Patient_Diet_Plan_Id);
        [Display(Name = " Patient_Diet_Plan_Id")]
        public int Patient_Diet_Plan_Id
        {
            get { return GetProperty(Patient_Diet_Plan_IdProperty); }
            set { SetProperty(Patient_Diet_Plan_IdProperty, value); }
        }



        public static readonly PropertyInfo<DateTime?> DateProperty =
          RegisterProperty<DateTime?>(nameof(Date));
        [Display(Name = "Date")]
        
        public DateTime? Date
        {
            get { return GetProperty(DateProperty); }
            set { SetProperty(DateProperty, value); }
        }

        public static readonly PropertyInfo<string?> NotesProperty =
  RegisterProperty<string?>(nameof(Notes));
        [Display(Name = "Notes")]
        [StringLength(1000)]
        public string? Notes
        {
            get { return GetProperty(NotesProperty); }
            set { SetProperty(NotesProperty, value); }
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
        //    return Id + ": " + Date;
        //}

        public class Factory
        {
            private IDataPortal<Patient_Diet_Plan_NotesEdit> _dataPortal;

            public Factory(IDataPortal<Patient_Diet_Plan_NotesEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Patient_Diet_Plan_NotesEdit> NewPatient_Diet_Plan_NotesAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Patient_Diet_Plan_NotesEdit> GetPatient_Diet_Plan_NotesAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Patient_Diet_Plan_NotesEdit NewPatient_Diet_Plan_Notes()
            {
                return _dataPortal.Create();
            }

            public Patient_Diet_Plan_NotesEdit GetPatient_Diet_Plan_Notes(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeletePatient_Diet_Plan_NotesAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Patient_Diet_Plan_Notes.CommonPatient_Diet_Plan_Notes.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Patient_Diet_Plan_Notes.CommonPatient_Diet_Plan_Notes.IsInRole(
                   Csla.Patient_Diet_Plan_Notes.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Patient_Diet_Plan_NotesManager"));
              BusinessRules.AddRule(new Csla.Patient_Diet_Plan_Notes.CommonPatient_Diet_Plan_Notes.IsInRole(
                 Csla.Patient_Diet_Plan_Notes.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Patient_Diet_Plan_NotesManager));
               BusinessRules.AddRule(new Csla.Patient_Diet_Plan_Notes.CommonPatient_Diet_Plan_Notes.IsInRole(
                 Csla.Patient_Diet_Plan_Notes.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Patient_Diet_Plan_NotesManager));
               BusinessRules.AddRule(new Csla.Patient_Diet_Plan_Notes.CommonPatient_Diet_Plan_Notes.IsInRole(
                 Csla.Patient_Diet_Plan_Notes.AuthorizationActions.WriteProperty, DateProperty, Security.Roles.Patient_Diet_Plan_NotesManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Patient_Diet_Plan_NotesEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Patient_Diet_Plan_NotesEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationPatient_Diet_Plan_Notes([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Patient_Diet_Plan_NotesEdit>("Patient_Diet_Plan_Notes");
            /*Csla.Patient_Diet_Plan_Notes.BusinessRules.AddRule(
              typeof(Patient_Diet_Plan_NotesEdit), 
              new Csla.Patient_Diet_Plan_Notes.CommonPatient_Diet_Plan_Notes.IsInRole(
                Csla.Patient_Diet_Plan_Notes.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Patient_Diet_Plan_Notes.BusinessRules.AddRule(typeof(Patient_Diet_Plan_NotesEdit), 
              new Csla.Patient_Diet_Plan_Notes.CommonPatient_Diet_Plan_Notes.IsInRole(Csla.Patient_Diet_Plan_Notes.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Patient_Diet_Plan_Notes.BusinessRules.AddRule(typeof(Patient_Diet_Plan_NotesEdit), 
              new Csla.Patient_Diet_Plan_Notes.CommonPatient_Diet_Plan_Notes.IsInRole(Csla.Patient_Diet_Plan_Notes.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Patient_Diet_Plan_NotesResources)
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
                var target = (Patient_Diet_Plan_NotesEdit)context.Target;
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
                var target = (Patient_Diet_Plan_NotesEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Patient_Diet_Plan_NotesEdit> NewPatient_Diet_Plan_NotesAsync()
         {
           return await DataPortal.CreateAsync<Patient_Diet_Plan_NotesEdit>();
         }

         public async static Task<Patient_Diet_Plan_NotesEdit> GetPatient_Diet_Plan_NotesAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Patient_Diet_Plan_NotesEdit>(P_Id);
         }

         public static Patient_Diet_Plan_NotesEdit NewPatient_Diet_Plan_Notes()
         {
           return DataPortal.Create<Patient_Diet_Plan_NotesEdit>();
         }

         public static Patient_Diet_Plan_NotesEdit GetPatient_Diet_Plan_Notes(int p_Id)
         {
           return DataPortal.Fetch<Patient_Diet_Plan_NotesEdit>(p_Id);
         }

         public static async Task<POJO> DeletePatient_Diet_Plan_NotesAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Patient_Diet_Plan_NotesEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Patient_Diet_Plan_NotesExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Patient_Diet_Plan_NotesExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Patient_Diet_Plan_Notes_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Patient_Diet_Plan_NotesResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IPatient_Diet_Plan_NotesDal dal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Patient_Diet_Plan_Id = data.Patient_Diet_Plan_Id;
                    Date = data.Date;
                    Notes = data.Notes;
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
        private void Insert([Inject] IPatient_Diet_Plan_NotesDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Patient_Diet_Plan_NotesDto
                    {
                        Id = Id,
                        Patient_Diet_Plan_Id = Patient_Diet_Plan_Id,
                        Date = Date,
                        Notes = Notes,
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
        private void Update([Inject] IPatient_Diet_Plan_NotesDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Patient_Diet_Plan_NotesDto
                    {
                        Id = Id,
                        Patient_Diet_Plan_Id = Patient_Diet_Plan_Id,
                        Date = Date,
                        Notes = Notes,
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
        private void DeleteSelf([Inject] IPatient_Diet_Plan_NotesDal dal)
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
        private void Delete(int p_Id, [Inject] IPatient_Diet_Plan_NotesDal dal)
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