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
    public class FieldsEdit : CslaBaseTypes.BusinessBase<FieldsEdit>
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

        public static readonly PropertyInfo<string?> Table_NameProperty =
  RegisterProperty<string?>(nameof(Table_Name));
        [Display(Name = "Table Name")]
        [Required]
        public string? Table_Name
        {
            get { return GetProperty(Table_NameProperty); }
            set { SetProperty(Table_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Field_NameProperty =
  RegisterProperty<string?>(nameof(Field_Name));
        [Display(Name = "Field Name")]
        [Required]
        public string? Field_Name
        {
            get { return GetProperty(Field_NameProperty); }
            set { SetProperty(Field_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Field_Data_TypeProperty =
  RegisterProperty<string?>(nameof(Field_Data_Type));
        [Display(Name = "Field Data Type")]
        [Required]
        public string? Field_Data_Type
        {
            get { return GetProperty(Field_Data_TypeProperty); }
            set { SetProperty(Field_Data_TypeProperty, value); }
        }

        public static readonly PropertyInfo<int> Field_LengthProperty =
RegisterProperty<int>(nameof(Field_Length));
        [Display(Name = "Field Length")]
        [Required]
        public int Field_Length
        {
            get { return GetProperty(Field_LengthProperty); }
            set { SetProperty(Field_LengthProperty, value); }
        }

        public static readonly PropertyInfo<string?> Field_User_Friendly_NameProperty =
          RegisterProperty<string?>(nameof(Field_User_Friendly_Name));
        [Display(Name = "Field User Friendly Name")]
        [Required]
        public string? Field_User_Friendly_Name
        {
            get { return GetProperty(Field_User_Friendly_NameProperty); }
            set { SetProperty(Field_User_Friendly_NameProperty, value); }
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
        public static readonly PropertyInfo<string?> Database_NameProperty =
RegisterProperty<string?>(nameof(Database_Name));
        [Display(Name = "Database Name")]
        [Required]
        public string? Database_Name
        {
            get { return GetProperty(Database_NameProperty); }
            set { SetProperty(Database_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Schema_NameProperty =
  RegisterProperty<string?>(nameof(Schema_Name));
        [Display(Name = "Schema Name")]
        [Required]
        public string? Schema_Name
        {
            get { return GetProperty(Schema_NameProperty); }
            set { SetProperty(Schema_NameProperty, value); }
        }

        //public override string ToString()
        //{
        //    return Id + ": " + Field_User_Friendly_Name;
        //}

        public class Factory
        {
            private IDataPortal<FieldsEdit> _dataPortal;

            public Factory(IDataPortal<FieldsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<FieldsEdit> NewFieldsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<FieldsEdit> GetFieldsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public FieldsEdit NewFields()
            {
                return _dataPortal.Create();
            }

            public FieldsEdit GetFields(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteFieldsAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Fields.CommonFields.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Fields.CommonFields.IsInRole(
                   Csla.Fields.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "FieldsManager"));
              BusinessRules.AddRule(new Csla.Fields.CommonFields.IsInRole(
                 Csla.Fields.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.FieldsManager));
               BusinessRules.AddRule(new Csla.Fields.CommonFields.IsInRole(
                 Csla.Fields.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.FieldsManager));
               BusinessRules.AddRule(new Csla.Fields.CommonFields.IsInRole(
                 Csla.Fields.AuthorizationActions.WriteProperty, Field_User_Friendly_NameProperty, Security.Roles.FieldsManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<FieldsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<FieldsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationFields([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<FieldsEdit>("Fields");
            /*Csla.Fields.BusinessRules.AddRule(
              typeof(FieldsEdit), 
              new Csla.Fields.CommonFields.IsInRole(
                Csla.Fields.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Fields.BusinessRules.AddRule(typeof(FieldsEdit), 
              new Csla.Fields.CommonFields.IsInRole(Csla.Fields.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Fields.BusinessRules.AddRule(typeof(FieldsEdit), 
              new Csla.Fields.CommonFields.IsInRole(Csla.Fields.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is FieldsResources)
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
                var target = (FieldsEdit)context.Target;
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
                var target = (FieldsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<FieldsEdit> NewFieldsAsync()
         {
           return await DataPortal.CreateAsync<FieldsEdit>();
         }

         public async static Task<FieldsEdit> GetFieldsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<FieldsEdit>(P_Id);
         }

         public static FieldsEdit NewFields()
         {
           return DataPortal.Create<FieldsEdit>();
         }

         public static FieldsEdit GetFields(int p_Id)
         {
           return DataPortal.Fetch<FieldsEdit>(p_Id);
         }

         public static async Task<POJO> DeleteFieldsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<FieldsEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<FieldsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.FieldsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Fields_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<FieldsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IFieldsDal dal,[Inject] IChildDataPortal<Rule_ActionsList> childData)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Table_Name = data.Table_Name;
                    Field_Name = data.Field_Name;
                    Field_Data_Type = data.Field_Data_Type;
                    Field_Length = data.Field_Length;
                    Field_User_Friendly_Name = data.Field_User_Friendly_Name;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Database_Name = data.Database_Name;
                    Schema_Name = data.Schema_Name;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IFieldsDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new FieldsDto
                    {
                        Id = Id,
                        Table_Name= Table_Name,
                        Field_Name = Field_Name,
                        Field_Data_Type = Field_Data_Type,
                        Field_Length = Field_Length,
                        Field_User_Friendly_Name = Field_User_Friendly_Name,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Schema_Name= Schema_Name,
                        Database_Name= Database_Name,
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
        private void Update([Inject] IFieldsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new FieldsDto
                    {
                        Id= Id,
                        Table_Name = Table_Name,
                        Field_Name = Field_Name,
                        Field_Data_Type = Field_Data_Type,
                        Field_Length = Field_Length,
                        Field_User_Friendly_Name = Field_User_Friendly_Name,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Schema_Name = Schema_Name,
                        Database_Name = Database_Name,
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
        private void DeleteSelf([Inject] IFieldsDal dal)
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
        private void Delete(int p_Id, [Inject] IFieldsDal dal)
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