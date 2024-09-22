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
    public class Patient_Diet_PlanEdit : CslaBaseTypes.BusinessBase<Patient_Diet_PlanEdit>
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

        public static readonly PropertyInfo<int> Patient_idProperty = RegisterProperty<int>(c => c.Patient_id);
        [Display(Name = "Patient Id")]
        public int Patient_id
        {
            get { return GetProperty(Patient_idProperty); }
            set { SetProperty(Patient_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Provider_idProperty = RegisterProperty<int>(c => c.Provider_id);
        [Display(Name = "Provider Id")]
        public int Provider_id
        {
            get { return GetProperty(Provider_idProperty); }
            set { SetProperty(Provider_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Diet_Plan_idProperty = RegisterProperty<int>(c => c.Diet_Plan_id);
        [Display(Name = "Diet Plan Id")]
        public int Diet_Plan_id
        {
            get { return GetProperty(Diet_Plan_idProperty); }
            set { SetProperty(Diet_Plan_idProperty, value); }
        }
        public static readonly PropertyInfo<DateTime?> Start_DateProperty =
RegisterProperty<DateTime?>(nameof(Start_Date));
        [Display(Name = "Start Date")]
        public DateTime? Start_Date
        {
            get { return GetProperty(Start_DateProperty); }
            set { SetProperty(Start_DateProperty, value); }
        }

        public static readonly PropertyInfo<DateTime?> End_DateProperty =
RegisterProperty<DateTime?>(nameof(End_Date));
        [Display(Name = "End Date")]
        public DateTime? End_Date
        {
            get { return GetProperty(End_DateProperty); }
            set { SetProperty(End_DateProperty, value); }
        }

        public static readonly PropertyInfo<bool> DeletedProperty = RegisterProperty<bool>(c => c.Deleted);
        [Display(Name = "Deleted")]
        public bool Deleted
        {
            get { return GetProperty(DeletedProperty); }
            set { SetProperty(DeletedProperty, value); }
        }
        public static readonly PropertyInfo<bool> AciveProperty = RegisterProperty<bool>(c => c.Acive);
        [Display(Name = "Acive")]
        public bool Acive
        {
            get { return GetProperty(AciveProperty); }
            set { SetProperty(AciveProperty, value); }
        }

        public static readonly PropertyInfo<string?> Diet_NameProperty =
  RegisterProperty<string?>(nameof(Diet_Name));
        [Display(Name = "Diet_Name")]
        public string? Diet_Name
        {
            get { return GetProperty(Diet_NameProperty); }
            set { SetProperty(Diet_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Diet_DescriptionProperty =
 RegisterProperty<string?>(nameof(Diet_Description));
        [Display(Name = "Diet_Description")]
        public string? Diet_Description
        {
            get { return GetProperty(Diet_DescriptionProperty); }
            set { SetProperty(Diet_DescriptionProperty, value); }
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

        public static readonly PropertyInfo<Patient_Diet_PlanMeals> Patient_Diet_PlanMealsProperty =
RegisterProperty<Patient_Diet_PlanMeals>(nameof(Patient_Diet_PlanMeals));
        [Display(Name = "Patient_Diet_PlanMeals")]
        public Patient_Diet_PlanMeals Patient_Diet_PlanMeals
        {
            get { return GetProperty(Patient_Diet_PlanMealsProperty); }
            set { SetProperty(Patient_Diet_PlanMealsProperty, value); }
        }


        //public override string ToString()
        //{
        //    return Id + ": " + Table_User_Friendly_Name;
        //}

        public class Factory
        {
            private IDataPortal<Patient_Diet_PlanEdit> _dataPortal;

            public Factory(IDataPortal<Patient_Diet_PlanEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Patient_Diet_PlanEdit> NewPatient_Diet_PlanNewAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Patient_Diet_PlanEdit> GetPatient_Diet_PlanNewAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Patient_Diet_PlanEdit NewPatient_Diet_PlanNew()
            {
                return _dataPortal.Create();
            }

            public Patient_Diet_PlanEdit GetPatient_Diet_PlanNew(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeletePatient_Diet_PlanNewAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Patient_Diet_PlanNew.CommonPatient_Diet_PlanNew.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Patient_Diet_PlanNew.CommonPatient_Diet_PlanNew.IsInRole(
                   Csla.Patient_Diet_PlanNew.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Patient_Diet_PlanNewManager"));
              BusinessRules.AddRule(new Csla.Patient_Diet_PlanNew.CommonPatient_Diet_PlanNew.IsInRole(
                 Csla.Patient_Diet_PlanNew.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Patient_Diet_PlanNewManager));
               BusinessRules.AddRule(new Csla.Patient_Diet_PlanNew.CommonPatient_Diet_PlanNew.IsInRole(
                 Csla.Patient_Diet_PlanNew.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Patient_Diet_PlanNewManager));
               BusinessRules.AddRule(new Csla.Patient_Diet_PlanNew.CommonPatient_Diet_PlanNew.IsInRole(
                 Csla.Patient_Diet_PlanNew.AuthorizationActions.WriteProperty, Table_User_Friendly_NameProperty, Security.Roles.Patient_Diet_PlanNewManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Patient_Diet_PlanEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Patient_Diet_PlanEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationPatient_Diet_PlanNew([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Patient_Diet_PlanEdit>("Patient_Diet_PlanNew");
            /*Csla.Patient_Diet_PlanNew.BusinessRules.AddRule(
              typeof(Patient_Diet_PlanEdit), 
              new Csla.Patient_Diet_PlanNew.CommonPatient_Diet_PlanNew.IsInRole(
                Csla.Patient_Diet_PlanNew.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Patient_Diet_PlanNew.BusinessRules.AddRule(typeof(Patient_Diet_PlanEdit), 
              new Csla.Patient_Diet_PlanNew.CommonPatient_Diet_PlanNew.IsInRole(Csla.Patient_Diet_PlanNew.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Patient_Diet_PlanNew.BusinessRules.AddRule(typeof(Patient_Diet_PlanEdit), 
              new Csla.Patient_Diet_PlanNew.CommonPatient_Diet_PlanNew.IsInRole(Csla.Patient_Diet_PlanNew.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Patient_Diet_PlanNewResources)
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
                var target = (Patient_Diet_PlanEdit)context.Target;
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
                var target = (Patient_Diet_PlanEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Patient_Diet_PlanEdit> NewPatient_Diet_PlanNewAsync()
         {
           return await DataPortal.CreateAsync<Patient_Diet_PlanEdit>();
         }

         public async static Task<Patient_Diet_PlanEdit> GetPatient_Diet_PlanNewAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Patient_Diet_PlanEdit>(P_Id);
         }

         public static Patient_Diet_PlanEdit NewPatient_Diet_PlanNew()
         {
           return DataPortal.Create<Patient_Diet_PlanEdit>();
         }

         public static Patient_Diet_PlanEdit GetPatient_Diet_PlanNew(int p_Id)
         {
           return DataPortal.Fetch<Patient_Diet_PlanEdit>(p_Id);
         }

         public static async Task<POJO> DeletePatient_Diet_PlanNewAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Patient_Diet_PlanEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Patient_Diet_PlanNewExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Patient_Diet_PlanNewExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Patient_Diet_PlanNew_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Patient_Diet_PlanNewResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int id, int patient_Id, bool isCurrent,[Inject] IPatient_Diet_PlanDal dal,
            [Inject] IChildDataPortal<Patient_Diet_PlanMeals> childdatapatient)
        {
            try
            {
                Patient_Diet_PlanDto data = null;
                if (id != 0)
                {
                    data = dal.Fetch(id);
                    using (BypassPropertyChecks)
                    {
                        Id = data.Id;
                        Patient_id = data.Patient_id;
                        Provider_id = data.Provider_id;
                        Diet_Plan_id = data.Diet_Plan_id;
                        Start_Date = data.Start_Date;
                        End_Date = data.End_Date;
                        Deleted = data.Deleted;
                        Acive = data.Active;
                        Created_by = data.Created_by;
                        Created_dt = data.Created_dt;
                        Updated_by = data.Updated_by;
                        Updated_dt = data.Updated_dt;
                        //Patient_Diet_PlanMeals = childdatapatient.FetchChild(id);

                    }
                }
                else if (patient_Id > 0 && isCurrent == true)
                {
                    data = dal.FetchForPatientEdit(patient_Id);
                    if (data != null)
                    {


                        using (BypassPropertyChecks)
                        {
                            Id = data.Id;
                            Patient_id = data.Patient_id;
                            Provider_id = data.Provider_id;
                            Diet_Plan_id = data.Diet_Plan_id;
                            Start_Date = data.Start_Date;
                            End_Date = data.End_Date;
                            Deleted = data.Deleted;
                            Acive = data.Active;
                            Diet_Name = data.Diet_Name;
                            Diet_Description = data.Diet_Description;
                            Created_by = data.Created_by;
                            Created_dt = data.Created_dt;
                            Updated_by = data.Updated_by;
                            Updated_dt = data.Updated_dt;
                            Patient_Diet_PlanMeals = childdatapatient.FetchChild(Id);

                        }

                    }
                }
                else if (patient_Id > 0 && isCurrent == false)
                {
                    data = dal.FetchForPatientHistoricEdit(patient_Id);
                    if (data != null)
                    {


                        using (BypassPropertyChecks)
                        {
                            Id = data.Id;
                            Patient_id = data.Patient_id;
                            Provider_id = data.Provider_id;
                            Diet_Plan_id = data.Diet_Plan_id;
                            Start_Date = data.Start_Date;
                            End_Date = data.End_Date;
                            Deleted = data.Deleted;
                            Acive = data.Active;
                            Diet_Name = data.Diet_Name;
                            Diet_Description = data.Diet_Description;
                            Created_by = data.Created_by;
                            Created_dt = data.Created_dt;
                            Updated_by = data.Updated_by;
                            Updated_dt = data.Updated_dt;
                            Patient_Diet_PlanMeals = childdatapatient.FetchChild(Id);

                        }

                    }
                }

                
                }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }

        }

       


        [Insert]
        private void Insert([Inject] IPatient_Diet_PlanDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Patient_Diet_PlanDto
                    {
                        Patient_id = Patient_id,
                        Provider_id = Provider_id,
                        Diet_Plan_id = Diet_Plan_id,
                        Start_Date = Start_Date,
                        End_Date = End_Date,
                        Deleted = Deleted,
                        Active = Acive,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                    };
                    dal.Insert(item);
                    Patient_id = item.Patient_id;
                    Provider_id = item.Provider_id;
                    Diet_Plan_id = item.Diet_Plan_id;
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
        private void Update([Inject] IPatient_Diet_PlanDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Patient_Diet_PlanDto
                    {
                        Id = Id,
                        Patient_id = Patient_id,
                        Provider_id = Provider_id,
                        Diet_Plan_id = Diet_Plan_id,
                        Start_Date = Start_Date,
                        End_Date = End_Date,
                        Deleted = Deleted,
                        Active = Acive,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,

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
        private void DeleteSelf([Inject] IPatient_Diet_PlanDal dal)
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
        private void Delete(int id,[Inject] IPatient_Diet_PlanDal dal)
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