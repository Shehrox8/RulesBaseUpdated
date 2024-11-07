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
    public class Diet_Plan_TimingEdit : CslaBaseTypes.BusinessBase<Diet_Plan_TimingEdit>
    {
        public static readonly PropertyInfo<byte[]> Diet_Plan_TimingStampProperty =
          RegisterProperty<byte[]>(nameof(Diet_Plan_TimingStamp));
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public byte[] Diet_Plan_TimingStamp
        {
            get { return GetProperty(Diet_Plan_TimingStampProperty); }
            set { SetProperty(Diet_Plan_TimingStampProperty, value); }
        }

        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
        [Display(Name = " Id")]
        public int Id
        {
            get { return GetProperty(IdProperty); }
            private set { SetProperty(IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Diet_Plan_IdProperty =
  RegisterProperty<int>(nameof(Diet_Plan_Id));
        [Display(Name = "Diet Plan")]
        [Required]
        public int Diet_Plan_Id
        {
            get { return GetProperty(Diet_Plan_IdProperty); }
            set { SetProperty(Diet_Plan_IdProperty, value); }
        }

        public static readonly PropertyInfo<int> Timing_IdProperty =
RegisterProperty<int>(nameof(Timing_Id));
        [Display(Name = "Timing")]
        [Required]
        public int Timing_Id
        {
            get { return GetProperty(Timing_IdProperty); }
            set { SetProperty(Timing_IdProperty, value); }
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
            private IDataPortal<Diet_Plan_TimingEdit> _dataPortal;

            public Factory(IDataPortal<Diet_Plan_TimingEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Diet_Plan_TimingEdit> NewDiet_Plan_TimingAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Diet_Plan_TimingEdit> GetDiet_Plan_TimingAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Diet_Plan_TimingEdit NewDiet_Plan_Timing()
            {
                return _dataPortal.Create();
            }

            public Diet_Plan_TimingEdit GetDiet_Plan_Timing(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteDiet_Plan_TimingAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Diet_Plan_Timing.CommonDiet_Plan_Timing.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Diet_Plan_Timing.CommonDiet_Plan_Timing.IsInRole(
                   Csla.Diet_Plan_Timing.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Diet_Plan_TimingManager"));
              BusinessRules.AddRule(new Csla.Diet_Plan_Timing.CommonDiet_Plan_Timing.IsInRole(
                 Csla.Diet_Plan_Timing.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Diet_Plan_TimingManager));
               BusinessRules.AddRule(new Csla.Diet_Plan_Timing.CommonDiet_Plan_Timing.IsInRole(
                 Csla.Diet_Plan_Timing.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Diet_Plan_TimingManager));
               BusinessRules.AddRule(new Csla.Diet_Plan_Timing.CommonDiet_Plan_Timing.IsInRole(
                 Csla.Diet_Plan_Timing.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.Diet_Plan_TimingManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Diet_Plan_TimingEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Diet_Plan_TimingEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationDiet_Plan_Timing([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Diet_Plan_TimingEdit>("Diet_Plan_Timing");
            /*Csla.Diet_Plan_Timing.BusinessRules.AddRule(
              typeof(Diet_Plan_TimingEdit), 
              new Csla.Diet_Plan_Timing.CommonDiet_Plan_Timing.IsInRole(
                Csla.Diet_Plan_Timing.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Diet_Plan_Timing.BusinessRules.AddRule(typeof(Diet_Plan_TimingEdit), 
              new Csla.Diet_Plan_Timing.CommonDiet_Plan_Timing.IsInRole(Csla.Diet_Plan_Timing.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Diet_Plan_Timing.BusinessRules.AddRule(typeof(Diet_Plan_TimingEdit), 
              new Csla.Diet_Plan_Timing.CommonDiet_Plan_Timing.IsInRole(Csla.Diet_Plan_Timing.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Diet_Plan_TimingResources)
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
                var target = (Diet_Plan_TimingEdit)context.Target;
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
                var target = (Diet_Plan_TimingEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Diet_Plan_TimingEdit> NewDiet_Plan_TimingAsync()
         {
           return await DataPortal.CreateAsync<Diet_Plan_TimingEdit>();
         }

         public async static Task<Diet_Plan_TimingEdit> GetDiet_Plan_TimingAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Diet_Plan_TimingEdit>(P_Id);
         }

         public static Diet_Plan_TimingEdit NewDiet_Plan_Timing()
         {
           return DataPortal.Create<Diet_Plan_TimingEdit>();
         }

         public static Diet_Plan_TimingEdit GetDiet_Plan_Timing(int p_Id)
         {
           return DataPortal.Fetch<Diet_Plan_TimingEdit>(p_Id);
         }

         public static async Task<POJO> DeleteDiet_Plan_TimingAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Diet_Plan_TimingEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Diet_Plan_TimingExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Diet_Plan_TimingExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Diet_Plan_Timing_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Diet_Plan_TimingResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Diet_Id,int p_Time_Id ,[Inject] IDiet_Plan_TimingDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                var data = dal.FetchForDietPlanTime(p_Diet_Id, p_Time_Id);
                if(data != null)
                {
                    using (BypassPropertyChecks)
                    {
                        Id = data.Id;
                        Diet_Plan_Id = data.Diet_Plan_Id;
                        Timing_Id = data.Timing_Id;
                        Created_by = data.Created_by;
                        Created_dt = data.Created_dt;
                        Updated_by = data.Updated_by;
                        Updated_dt = data.Updated_dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IDiet_Plan_TimingDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Diet_Plan_TimingDto
                    {
                        Id = Id,
                        Diet_Plan_Id = Diet_Plan_Id,
                        Timing_Id = Timing_Id,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                    };
                    dal.Insert(item);
                    Id = item.Id;
                    //Diet_Plan_TimingStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(this);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Inserting: " + ex.Message);
            }
        }

        [Update]
        private void Update([Inject] IDiet_Plan_TimingDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Diet_Plan_TimingDto
                    {
                        Id = Id,
                        Diet_Plan_Id = Diet_Plan_Id,
                        Timing_Id = Timing_Id,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,

                        // LastChanged = this.Diet_Plan_TimingStamp
                    };
                    dal.Update(item);
                    //  Diet_Plan_TimingStamp = item.LastChanged;
                }
                FieldManager.UpdateChildren(Id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Updating: " + ex.Message);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IDiet_Plan_TimingDal dal)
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
        private void Delete(int p_Id, [Inject] IDiet_Plan_TimingDal dal)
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