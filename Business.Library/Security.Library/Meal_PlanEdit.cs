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
    public class Meal_PlanEdit : CslaBaseTypes.BusinessBase<Meal_PlanEdit>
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

        public static readonly PropertyInfo<int> Item_idProperty =
RegisterProperty<int>(nameof(Item_id));
        [Display(Name = "Item_id")]
        public int Item_id
        {
            get { return GetProperty(Item_idProperty); }
            set { SetProperty(Item_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Time_idProperty =
RegisterProperty<int>(nameof(Time_id));
        [Display(Name = "Time_id")]
        public int Time_id
        {
            get { return GetProperty(Time_idProperty); }
            set { SetProperty(Time_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Day_idProperty =
RegisterProperty<int>(nameof(Day_id));
        [Display(Name = "Day_id")]
        public int Day_id
        {
            get { return GetProperty(Day_idProperty); }
            set { SetProperty(Day_idProperty, value); }
        }

        public static readonly PropertyInfo<int> Diet_Plan_idProperty =
RegisterProperty<int>(nameof(Diet_Plan_id));
        [Display(Name = "Diet_Plan_id")]
        public int Diet_Plan_id
        {
            get { return GetProperty(Diet_Plan_idProperty); }
            set { SetProperty(Diet_Plan_idProperty, value); }
        }

        public static readonly PropertyInfo<int> QuantityProperty =
RegisterProperty<int>(nameof(Quantity));
        [Display(Name = "Quantity")]
        public int Quantity
        {
            get { return GetProperty(QuantityProperty); }
            set { SetProperty(QuantityProperty, value); }
        }

        public static readonly PropertyInfo<int> UnitProperty =
RegisterProperty<int>(nameof(Unit));
        [Display(Name = "Unit")]
        public int Unit
        {
            get { return GetProperty(UnitProperty); }
            set { SetProperty(UnitProperty, value); }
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
            private IDataPortal<Meal_PlanEdit> _dataPortal;

            public Factory(IDataPortal<Meal_PlanEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Meal_PlanEdit> NewMeal_PlanAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Meal_PlanEdit> GetMeal_PlanAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Meal_PlanEdit NewMeal_Plan()
            {
                return _dataPortal.Create();
            }

            public Meal_PlanEdit GetMeal_Plan(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteMeal_PlanAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Meal_Plan.CommonMeal_Plan.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Meal_Plan.CommonMeal_Plan.IsInRole(
                   Csla.Meal_Plan.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Meal_PlanManager"));
              BusinessRules.AddRule(new Csla.Meal_Plan.CommonMeal_Plan.IsInRole(
                 Csla.Meal_Plan.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Meal_PlanManager));
               BusinessRules.AddRule(new Csla.Meal_Plan.CommonMeal_Plan.IsInRole(
                 Csla.Meal_Plan.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Meal_PlanManager));
               BusinessRules.AddRule(new Csla.Meal_Plan.CommonMeal_Plan.IsInRole(
                 Csla.Meal_Plan.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.Meal_PlanManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Meal_PlanEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Meal_PlanEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationMeal_Plan([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Meal_PlanEdit>("Meal_Plan");
            /*Csla.Meal_Plan.BusinessRules.AddRule(
              typeof(Meal_PlanEdit), 
              new Csla.Meal_Plan.CommonMeal_Plan.IsInRole(
                Csla.Meal_Plan.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Meal_Plan.BusinessRules.AddRule(typeof(Meal_PlanEdit), 
              new Csla.Meal_Plan.CommonMeal_Plan.IsInRole(Csla.Meal_Plan.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Meal_Plan.BusinessRules.AddRule(typeof(Meal_PlanEdit), 
              new Csla.Meal_Plan.CommonMeal_Plan.IsInRole(Csla.Meal_Plan.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Meal_PlanResources)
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
                var target = (Meal_PlanEdit)context.Target;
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
                var target = (Meal_PlanEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Meal_PlanEdit> NewMeal_PlanAsync()
         {
           return await DataPortal.CreateAsync<Meal_PlanEdit>();
         }

         public async static Task<Meal_PlanEdit> GetMeal_PlanAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Meal_PlanEdit>(P_Id);
         }

         public static Meal_PlanEdit NewMeal_Plan()
         {
           return DataPortal.Create<Meal_PlanEdit>();
         }

         public static Meal_PlanEdit GetMeal_Plan(int p_Id)
         {
           return DataPortal.Fetch<Meal_PlanEdit>(p_Id);
         }

         public static async Task<POJO> DeleteMeal_PlanAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Meal_PlanEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Meal_PlanExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Meal_PlanExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Meal_Plan_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Meal_PlanResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IMeal_PlanDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Item_id = data.Item_id;
                    Time_id = data.Time_id;
                    Day_id = data.Day_id;
                    Diet_Plan_id = data.Diet_Plan_id;
                    Quantity = data.Quantity;
                    Unit = data.Unit;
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
        private void Insert([Inject] IMeal_PlanDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Meal_PlanDto
                    {
                        Id = Id,
                        Item_id = Item_id,
                        Time_id = Time_id,
                        Day_id = Day_id,
                        Diet_Plan_id = Diet_Plan_id,
                        Quantity = Quantity,
                        Unit = Unit,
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
        private void Update([Inject] IMeal_PlanDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Meal_PlanDto
                    {
                        Id = Id,
                        Item_id = Item_id,
                        Time_id=Time_id,
                        Day_id = Day_id,
                        Diet_Plan_id = Diet_Plan_id,
                        Quantity = Quantity,
                        Unit= Unit,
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
        private void DeleteSelf([Inject] IMeal_PlanDal dal)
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
        private void Delete(int p_Id, [Inject] IMeal_PlanDal dal)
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