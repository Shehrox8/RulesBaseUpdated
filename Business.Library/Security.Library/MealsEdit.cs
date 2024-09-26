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
using Rule.DalEfCore.Configuration;

namespace Rule.Library
{
    [Serializable()]
    public class MealsEdit : CslaBaseTypes.BusinessBase<MealsEdit>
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

        public static readonly PropertyInfo<string?> NameProperty =
  RegisterProperty<string?>(nameof(Name));
        [Display(Name = "Name")]
        [Required]
        public string? Name
        {
            get { return GetProperty(NameProperty); }
            set { SetProperty(NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
RegisterProperty<string?>(nameof(Description));
        [Display(Name = "Description")]
        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            set { SetProperty(DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<double?> CaloriesProperty =
RegisterProperty<double?>(nameof(Calories));
        [Display(Name = "Calories")]
        public double? Calories
        {
            get { return GetProperty(CaloriesProperty); }
            set { SetProperty(CaloriesProperty, value); }
        }

        public static readonly PropertyInfo<bool> ActiveProperty =
RegisterProperty<bool>(nameof(Active));
        [Display(Name = "Active")]
        public bool Active
        {
            get { return GetProperty(ActiveProperty); }
            set { SetProperty(ActiveProperty, value); }
        }

        public static readonly PropertyInfo<int> Catagory_idProperty =
RegisterProperty<int>(nameof(Catagory_id));
        [Display(Name = "Catagory_id")]
        public int Catagory_id
        {
            get { return GetProperty(Catagory_idProperty); }
            set { SetProperty(Catagory_idProperty, value); }
        }

        public static readonly PropertyInfo<bool> DeletedProperty =
RegisterProperty<bool>(nameof(Deleted));
        [Display(Name = "Deleted")]
        public bool Deleted
        {
            get { return GetProperty(DeletedProperty); }
            set { SetProperty(DeletedProperty, value); }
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

        public static readonly PropertyInfo<Meal_FoodItem> Food_ItemProperty =
RegisterProperty<Meal_FoodItem>(nameof(Food_Item));
        [Display(Name = "Food_Item")]
        public Meal_FoodItem Food_Item
        {
            get { return GetProperty(Food_ItemProperty); }
            set { SetProperty(Food_ItemProperty, value); }
        }

        //public override string ToString()
        //{
        //    return Id + ": " + Description;
        //}
        
        public class Factory
        {
            private IDataPortal<MealsEdit> _dataPortal;

            public Factory(IDataPortal<MealsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<MealsEdit> NewMealsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<MealsEdit> GetMealsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public MealsEdit NewMeals()
            {
                return _dataPortal.Create();
            }

            public MealsEdit GetMeals(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteMealsAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Meals.CommonMeals.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Meals.CommonMeals.IsInRole(
                   Csla.Meals.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "MealsManager"));
              BusinessRules.AddRule(new Csla.Meals.CommonMeals.IsInRole(
                 Csla.Meals.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.MealsManager));
               BusinessRules.AddRule(new Csla.Meals.CommonMeals.IsInRole(
                 Csla.Meals.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.MealsManager));
               BusinessRules.AddRule(new Csla.Meals.CommonMeals.IsInRole(
                 Csla.Meals.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.MealsManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<MealsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<MealsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationMeals([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<MealsEdit>("Meals");
            /*Csla.Meals.BusinessRules.AddRule(
              typeof(MealsEdit), 
              new Csla.Meals.CommonMeals.IsInRole(
                Csla.Meals.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Meals.BusinessRules.AddRule(typeof(MealsEdit), 
              new Csla.Meals.CommonMeals.IsInRole(Csla.Meals.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Meals.BusinessRules.AddRule(typeof(MealsEdit), 
              new Csla.Meals.CommonMeals.IsInRole(Csla.Meals.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is MealsResources)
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
                var target = (MealsEdit)context.Target;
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
                var target = (MealsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<MealsEdit> NewMealsAsync()
         {
           return await DataPortal.CreateAsync<MealsEdit>();
         }

         public async static Task<MealsEdit> GetMealsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<MealsEdit>(P_Id);
         }

         public static MealsEdit NewMeals()
         {
           return DataPortal.Create<MealsEdit>();
         }

         public static MealsEdit GetMeals(int p_Id)
         {
           return DataPortal.Fetch<MealsEdit>(p_Id);
         }

         public static async Task<POJO> DeleteMealsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<MealsEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<MealsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.MealsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Meals_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<MealsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IMealsDal dal,[Inject] IChildDataPortal<Meal_FoodItem> childData
            )
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Name = data.Name;
                    Description = data.Description;
                    Calories = data.Calories;
                    Active = data.Active;
                    Catagory_id = data.Catagory_id;
                    Deleted = data.Deleted;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Food_Item = childData.FetchChild(p_Id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IMealsDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {

                    var item = new MealsDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        Calories = Calories,
                        Active = Active,
                        Catagory_id = Catagory_id,
                        Deleted = Deleted,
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
        private void Update([Inject] IMealsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new MealsDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        Calories = Calories,
                        Active = Active,
                        Catagory_id = Catagory_id,
                        Deleted = Deleted,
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
        private void DeleteSelf([Inject] IMealsDal dal)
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
        private void Delete(int p_Id, [Inject] IMealsDal dal)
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