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
    public class Food_ItemEdit : CslaBaseTypes.BusinessBase<Food_ItemEdit>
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

        public static readonly PropertyInfo<int?> Standard_QuantityProperty =
RegisterProperty<int?>(nameof(Standard_Quantity));
        [Display(Name = "Standard_Quantity")]
        public int? Standard_Quantity
        {
            get { return GetProperty(Standard_QuantityProperty); }
            set { SetProperty(Standard_QuantityProperty, value); }
        }

        public static readonly PropertyInfo<string?> Standard_UnitProperty =
RegisterProperty<string?>(nameof(Standard_Unit));
        [Display(Name = "Standard_Unit")]
        public string? Standard_Unit
        {
            get { return GetProperty(Standard_UnitProperty); }
            set { SetProperty(Standard_UnitProperty, value); }
        }

        public static readonly PropertyInfo<int?> Standard_Unit_IdProperty =
RegisterProperty<int?>(nameof(Standard_Unit_Id));
        [Display(Name = "Standard_Unit_Id")]
        public int? Standard_Unit_Id
        {
            get { return GetProperty(Standard_Unit_IdProperty); }
            set { SetProperty(Standard_Unit_IdProperty, value); }
        }
        public static readonly PropertyInfo<int?> User_Friendly_QuantityProperty =
RegisterProperty<int?>(nameof(User_Friendly_Quantity));
        [Display(Name = "User_Friendly_Quantity")]
        public int? User_Friendly_Quantity
        {
            get { return GetProperty(User_Friendly_QuantityProperty); }
            set { SetProperty(User_Friendly_QuantityProperty, value); }
        }

        public static readonly PropertyInfo<string?> User_Friendly_UnitProperty =
RegisterProperty<string?>(nameof(User_Friendly_Unit));
        [Display(Name = "User_Friendly_Unit")]
        public string? User_Friendly_Unit
        {
            get { return GetProperty(User_Friendly_UnitProperty); }
            set { SetProperty(User_Friendly_UnitProperty, value); }
        }

        public static readonly PropertyInfo<bool?> ActiveProperty =
RegisterProperty<bool?>(nameof(Active));
        [Display(Name = "Active")]
        public bool? Active
        {
            get { return GetProperty(ActiveProperty); }
            set { SetProperty(ActiveProperty, value); }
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

        public static readonly PropertyInfo<NutritionFacts> NutritionFactsProperty =
RegisterProperty<NutritionFacts>(nameof(NutritionFacts));
        public NutritionFacts NutritionFacts
        {
            get { return GetProperty(NutritionFactsProperty); }
            private set { LoadProperty(NutritionFactsProperty, value); }
        }



        public class Factory
        {
            private IDataPortal<Food_ItemEdit> _dataPortal;

            public Factory(IDataPortal<Food_ItemEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<Food_ItemEdit> NewFood_ItemAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<Food_ItemEdit> GetFood_ItemAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public Food_ItemEdit NewFood_Item()
            {
                return _dataPortal.Create();
            }

            public Food_ItemEdit GetFood_Item(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteFood_ItemAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Food_Item.CommonFood_Item.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Food_Item.CommonFood_Item.IsInRole(
                   Csla.Food_Item.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "Food_ItemManager"));
              BusinessRules.AddRule(new Csla.Food_Item.CommonFood_Item.IsInRole(
                 Csla.Food_Item.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Food_ItemManager));
               BusinessRules.AddRule(new Csla.Food_Item.CommonFood_Item.IsInRole(
                 Csla.Food_Item.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Food_ItemManager));
               BusinessRules.AddRule(new Csla.Food_Item.CommonFood_Item.IsInRole(
                 Csla.Food_Item.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.Food_ItemManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<Food_ItemEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<Food_ItemEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationFood_Item([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<Food_ItemEdit>("Food_Item");
            /*Csla.Food_Item.BusinessRules.AddRule(
              typeof(Food_ItemEdit), 
              new Csla.Food_Item.CommonFood_Item.IsInRole(
                Csla.Food_Item.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Food_Item.BusinessRules.AddRule(typeof(Food_ItemEdit), 
              new Csla.Food_Item.CommonFood_Item.IsInRole(Csla.Food_Item.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Food_Item.BusinessRules.AddRule(typeof(Food_ItemEdit), 
              new Csla.Food_Item.CommonFood_Item.IsInRole(Csla.Food_Item.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is Food_ItemResources)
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
                var target = (Food_ItemEdit)context.Target;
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
                var target = (Food_ItemEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<Food_ItemEdit> NewFood_ItemAsync()
         {
           return await DataPortal.CreateAsync<Food_ItemEdit>();
         }

         public async static Task<Food_ItemEdit> GetFood_ItemAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<Food_ItemEdit>(P_Id);
         }

         public static Food_ItemEdit NewFood_Item()
         {
           return DataPortal.Create<Food_ItemEdit>();
         }

         public static Food_ItemEdit GetFood_Item(int p_Id)
         {
           return DataPortal.Fetch<Food_ItemEdit>(p_Id);
         }

         public static async Task<POJO> DeleteFood_ItemAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<Food_ItemEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<Food_ItemExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.Food_ItemExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Food_Item_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Food_ItemResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IFood_ItemDal dal,
            [Inject] IChildDataPortal<NutritionFacts> childDataPortal)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Name = data.Name;
                    Description = data.Description;
                    Standard_Quantity = data.Standard_Quantity;
                    Standard_Unit = data.Standard_Unit;
                    User_Friendly_Quantity = data.User_Friendly_Quantity;
                    User_Friendly_Unit = data.User_Friendly_Unit;
                    Active = data.Active;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Standard_Unit_Id = data.Standard_Unit_Id;
                    NutritionFacts = childDataPortal.FetchChild(Id);
                    
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IFood_ItemDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new Food_ItemDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        Standard_Quantity = Standard_Quantity,
                        Standard_Unit = Standard_Unit,
                        User_Friendly_Quantity = User_Friendly_Quantity,
                        User_Friendly_Unit = User_Friendly_Unit,
                        Active = Active,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Standard_Unit_Id= Standard_Unit_Id,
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
        private void Update([Inject] IFood_ItemDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new Food_ItemDto
                    {
                        Id = Id,
                        Name = Name,
                        Description = Description,
                        Standard_Quantity = Standard_Quantity,
                        Standard_Unit = Standard_Unit,
                        User_Friendly_Quantity = User_Friendly_Quantity,
                        User_Friendly_Unit = User_Friendly_Unit,
                        Active = Active,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Standard_Unit_Id = Standard_Unit_Id,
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
        private void DeleteSelf([Inject] IFood_ItemDal dal)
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
        private void Delete(int p_Id, [Inject] IFood_ItemDal dal)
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