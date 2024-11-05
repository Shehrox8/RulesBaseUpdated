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
    public class Day_TimeEdit : CslaBaseTypes.BusinessBase<Day_TimeEdit>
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

        public static readonly PropertyInfo<int> Time_idProperty = RegisterProperty<int>(c => c.Time_id);
        [Display(Name = " Time_id")]
        public int Time_id
        {
            get { return GetProperty(Time_idProperty); }
            private set { SetProperty(Time_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Day_idProperty = RegisterProperty<int>(c => c.Day_id);
        [Display(Name = " Day_id")]
        public int Day_id
        {
            get { return GetProperty(Day_idProperty); }
            set { SetProperty(Day_idProperty, value); }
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
        //    return Id + ": " + Table_User_Friendly_Name;
        //}

        public class Factory
        {
            private IDataPortal<Day_TimeEdit> _dataPortal;

            public Factory(IDataPortal<Day_TimeEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Day_TimeEdit> NewDay_TimeAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Day_TimeEdit> GetDay_TimeAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Day_TimeEdit NewDay_Time()
            {
                return _dataPortal.Create();
            }

            public Day_TimeEdit GetDay_Time(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteDay_TimeAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Day_Time.CommonDay_Time.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Day_Time.CommonDay_Time.IsInRole(
                   Csla.Day_Time.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Day_TimeManager"));
              BusinessRules.AddRule(new Csla.Day_Time.CommonDay_Time.IsInRole(
                 Csla.Day_Time.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Day_TimeManager));
               BusinessRules.AddRule(new Csla.Day_Time.CommonDay_Time.IsInRole(
                 Csla.Day_Time.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Day_TimeManager));
               BusinessRules.AddRule(new Csla.Day_Time.CommonDay_Time.IsInRole(
                 Csla.Day_Time.AuthorizationActions.WriteProperty, Table_User_Friendly_NameProperty, Security.Roles.Day_TimeManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Day_TimeEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Day_TimeEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationDay_Time([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Day_TimeEdit>("Day_Time");
            /*Csla.Day_Time.BusinessRules.AddRule(
              typeof(Day_TimeEdit), 
              new Csla.Day_Time.CommonDay_Time.IsInRole(
                Csla.Day_Time.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Day_Time.BusinessRules.AddRule(typeof(Day_TimeEdit), 
              new Csla.Day_Time.CommonDay_Time.IsInRole(Csla.Day_Time.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Day_Time.BusinessRules.AddRule(typeof(Day_TimeEdit), 
              new Csla.Day_Time.CommonDay_Time.IsInRole(Csla.Day_Time.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Day_TimeResources)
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
                var target = (Day_TimeEdit)context.Target;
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
                var target = (Day_TimeEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Day_TimeEdit> NewDay_TimeAsync()
         {
           return await DataPortal.CreateAsync<Day_TimeEdit>();
         }

         public async static Task<Day_TimeEdit> GetDay_TimeAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Day_TimeEdit>(P_Id);
         }

         public static Day_TimeEdit NewDay_Time()
         {
           return DataPortal.Create<Day_TimeEdit>();
         }

         public static Day_TimeEdit GetDay_Time(int p_Id)
         {
           return DataPortal.Fetch<Day_TimeEdit>(p_Id);
         }

         public static async Task<POJO> DeleteDay_TimeAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Day_TimeEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Day_TimeExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Day_TimeExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Day_Time_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Day_TimeResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int Time_id, int Day_id, int Action_Taker_id, [Inject] IDay_TimeDal dal)
        {
            try
            {
                var data = dal.Fetch(Time_id, Day_id);
                using (BypassPropertyChecks)
                {
                    Time_id = data.Time_id;
                    Day_id = data.Day_id;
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
        private void Insert([Inject] IDay_TimeDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Day_Meal_TimeDto
                    {
                        Time_id = Time_id,
                        Day_id = Day_id,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                    };
                    dal.Insert(item);
                    Time_id = item.Time_id;
                    Day_id = item.Day_id;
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
        private void Update([Inject] IDay_TimeDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Day_Meal_TimeDto
                    {
                        Time_id = Time_id,
                        Day_id = Day_id,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,

                        // LastChanged = this.TimeStamp
                    };
                    dal.Update(item);
                    //  TimeStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(Time_id, Day_id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IDay_TimeDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    //  Resources.Clear();
                    FieldManager.UpdateChildren(this);
                    Delete(Time_id, Day_id, dal);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }

        [Delete]
        private void Delete(int Time_id, int Day_id, [Inject] IDay_TimeDal dal)
        {
            try
            {
                dal.Delete(Time_id, Day_id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Deleting: " + ex.Message);
            }
        }
    }
}