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
    public class OperatorsEdit : CslaBaseTypes.BusinessBase<OperatorsEdit>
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

        public static readonly PropertyInfo<string?> Field_Data_TypeProperty =
  RegisterProperty<string?>(nameof(Field_Data_Type));
        [Display(Name = "Field Data Type")]
        [Required]
        public string? Field_Data_Type
        {
            get { return GetProperty(Field_Data_TypeProperty); }
            set { SetProperty(Field_Data_TypeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Operator_User_Friendly_NameProperty =
          RegisterProperty<string?>(nameof(Operator_User_Friendly_Name));
        [Display(Name = "User Friendly Name")]
        [Required]
        public string? Operator_User_Friendly_Name
        {
            get { return GetProperty(Operator_User_Friendly_NameProperty); }
            set { SetProperty(Operator_User_Friendly_NameProperty, value); }
        }

        public static readonly PropertyInfo<string?> OperatorProperty =
  RegisterProperty<string?>(nameof(Operator));
        [Display(Name = "Operator")]
        [Required]
        public string? Operator
        {
            get { return GetProperty(OperatorProperty); }
            set { SetProperty(OperatorProperty, value); }
        }

        public static readonly PropertyInfo<string?> FormatProperty =
  RegisterProperty<string?>(nameof(Format));
        [Display(Name = "Format")]
        [Required]
        public string? Format
        {
            get { return GetProperty(FormatProperty); }
            set { SetProperty(FormatProperty, value); }
        }

        public static readonly PropertyInfo<string?> Like_OperatorProperty =
RegisterProperty<string?>(nameof(Like_Operator));
        [Display(Name = "Like Operator")]
    
        public string? Like_Operator
        {
            get { return GetProperty(Like_OperatorProperty); }
            set { SetProperty(Like_OperatorProperty, value); }
        }

        public static readonly PropertyInfo<string?> EnclosureProperty =
RegisterProperty<string?>(nameof(Enclosure));
        [Display(Name = "Enclosure")]
      
        public string? Enclosure
        {
            get { return GetProperty(EnclosureProperty); }
            set { SetProperty(EnclosureProperty, value); }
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
        //    return Id + ": " + Operator_User_Friendly_Name;
        //}

        public class Factory
        {
            private IDataPortal<OperatorsEdit> _dataPortal;

            public Factory(IDataPortal<OperatorsEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<OperatorsEdit> NewOperatorsAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<OperatorsEdit> GetOperatorsAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public OperatorsEdit NewOperators()
            {
                return _dataPortal.Create();
            }

            public OperatorsEdit GetOperators(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteOperatorsAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Operators.CommonOperators.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Operators.CommonOperators.IsInRole(
                   Csla.Operators.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "OperatorsManager"));
              BusinessRules.AddRule(new Csla.Operators.CommonOperators.IsInRole(
                 Csla.Operators.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.OperatorsManager));
               BusinessRules.AddRule(new Csla.Operators.CommonOperators.IsInRole(
                 Csla.Operators.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.OperatorsManager));
               BusinessRules.AddRule(new Csla.Operators.CommonOperators.IsInRole(
                 Csla.Operators.AuthorizationActions.WriteProperty, Operator_User_Friendly_NameProperty, Security.Roles.OperatorsManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<OperatorsEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<OperatorsEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationOperators([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<OperatorsEdit>("Operators");
            /*Csla.Operators.BusinessRules.AddRule(
              typeof(OperatorsEdit), 
              new Csla.Operators.CommonOperators.IsInRole(
                Csla.Operators.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Operators.BusinessRules.AddRule(typeof(OperatorsEdit), 
              new Csla.Operators.CommonOperators.IsInRole(Csla.Operators.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Operators.BusinessRules.AddRule(typeof(OperatorsEdit), 
              new Csla.Operators.CommonOperators.IsInRole(Csla.Operators.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is OperatorsResources)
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
                var target = (OperatorsEdit)context.Target;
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
                var target = (OperatorsEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<OperatorsEdit> NewOperatorsAsync()
         {
           return await DataPortal.CreateAsync<OperatorsEdit>();
         }

         public async static Task<OperatorsEdit> GetOperatorsAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<OperatorsEdit>(P_Id);
         }

         public static OperatorsEdit NewOperators()
         {
           return DataPortal.Create<OperatorsEdit>();
         }

         public static OperatorsEdit GetOperators(int p_Id)
         {
           return DataPortal.Fetch<OperatorsEdit>(p_Id);
         }

         public static async Task<POJO> DeleteOperatorsAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<OperatorsEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<OperatorsExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.OperatorsExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Operators_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<OperatorsResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IOperatorsDal dal,[Inject] IChildDataPortal<Rule_ActionsList> childData)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Field_Data_Type = data.Field_Data_Type;
                    Operator_User_Friendly_Name = data.Operator_User_Friendly_Name;
                    Operator = data.Operator;
                    Format = data.Format;
                    Like_Operator = data.Like_Operator;
                    Enclosure = data.Enclosure;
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
        private void Insert([Inject] IOperatorsDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new OperatorsDto
                    {
                        Id = Id,
                        Field_Data_Type = Field_Data_Type,
                        Operator_User_Friendly_Name = Operator_User_Friendly_Name,
                        Operator= Operator,
                        Format = Format,
                        Like_Operator= Like_Operator,
                        Enclosure = Enclosure,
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
        private void Update([Inject] IOperatorsDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new OperatorsDto
                    {
                        Id= Id,
                        Field_Data_Type = Field_Data_Type,
                        Operator_User_Friendly_Name = Operator_User_Friendly_Name,
                        Operator = Operator,
                        Format = Format,
                        Like_Operator = Like_Operator,
                        Enclosure= Enclosure,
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
        private void DeleteSelf([Inject] IOperatorsDal dal)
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
        private void Delete(int p_Id, [Inject] IOperatorsDal dal)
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