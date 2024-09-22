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
    public class RulesEdit : CslaBaseTypes.BusinessBase<RulesEdit>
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

        public static readonly PropertyInfo<string?> TitleProperty =
  RegisterProperty<string?>(nameof(Title));
        [Display(Name = "Title")]
        [Required]
        public string? Title
        {
            get { return GetProperty(TitleProperty); }
            set { SetProperty(TitleProperty, value); }
        }

        public static readonly PropertyInfo<string?> DescriptionProperty =
          RegisterProperty<string?>(nameof(Description));
        [Display(Name = "Description")]

        [StringLength(500)]

        public string? Description
        {
            get { return GetProperty(DescriptionProperty); }
            set { SetProperty(DescriptionProperty, value); }
        }

        public static readonly PropertyInfo<string?> Module_nameProperty =
          RegisterProperty<string?>(nameof(Module_name));
        [Display(Name = "Module Name")]
        public string? Module_name
        {
            get { return GetProperty(Module_nameProperty); }
            set { SetProperty(Module_nameProperty, value); }
        }

        public static readonly PropertyInfo<string?> SeverityProperty =
RegisterProperty<string?>(nameof(Severity));
        [Display(Name = "Severity")]
        public string? Severity
        {
            get { return GetProperty(SeverityProperty); }
            set { SetProperty(SeverityProperty, value); }
        }
        public static readonly PropertyInfo<int?> Severity_IdProperty =
RegisterProperty<int?>(nameof(Severity_Id));
        [Display(Name = "Severity Id")]
        public int? Severity_Id
        {
            get { return GetProperty(Severity_IdProperty); }
            set { SetProperty(Severity_IdProperty, value); }
        }
        public static readonly PropertyInfo<string?> OperatorProperty =
          RegisterProperty<string?>(nameof(Operator));
        [Display(Name = "Operator")]
        public string? Operator
        {
            get { return GetProperty(OperatorProperty); }
            set { SetProperty(OperatorProperty, value); }
        }

        public static readonly PropertyInfo<string?> Compare_value_typeProperty =
         RegisterProperty<string?>(nameof(Compare_value_type));
        [Display(Name = "Compare Value Type")]
        public string? Compare_value_type
        {
            get { return GetProperty(Compare_value_typeProperty); }
            set { SetProperty(Compare_value_typeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Compare_valueProperty =
        RegisterProperty<string?>(nameof(Compare_value));
        [Display(Name = "Compare Value")]
        public string? Compare_value
        {
            get { return GetProperty(Compare_valueProperty); }
            set { SetProperty(Compare_valueProperty, value); }
        }

        public static readonly PropertyInfo<string?> Target_user_typeProperty =
       RegisterProperty<string?>(nameof(Target_user_type));
        [Display(Name = "Target User Type")]
        public string? Target_user_type
        {
            get { return GetProperty(Target_user_typeProperty); }
            set { SetProperty(Target_user_typeProperty, value); }
        }

        public static readonly PropertyInfo<string?> Field_nameProperty =
   RegisterProperty<string?>(nameof(Field_name));
        [Display(Name = "Field Name")]
        public string? Field_name
        {
            get { return GetProperty(Field_nameProperty); }
            set { SetProperty(Field_nameProperty, value); }
        }

        public static readonly PropertyInfo<string?> Where_ClauseProperty =
RegisterProperty<string?>(nameof(Where_Clause));
        [Display(Name = "Where Clause")]
        public string? Where_Clause
        {
            get { return GetProperty(Where_ClauseProperty); }
            set { SetProperty(Where_ClauseProperty, value); }
        }

        public static readonly PropertyInfo<string?> Join_ClauseProperty =
RegisterProperty<string?>(nameof(Join_Clause));
        [Display(Name = "Join Clause")]
        public string? Join_Clause
        {
            get { return GetProperty(Join_ClauseProperty); }
            set { SetProperty(Join_ClauseProperty, value); }
        }
        public static readonly PropertyInfo<string?> From_ClauseProperty =
RegisterProperty<string?>(nameof(From_Clause));
        [Display(Name = "From Clause")]
        public string? From_Clause
        {
            get { return GetProperty(From_ClauseProperty); }
            set { SetProperty(From_ClauseProperty, value); }
        }
        public static readonly PropertyInfo<string?> Select_ClauseProperty =
RegisterProperty<string?>(nameof(Select_Clause));
        [Display(Name = "Select Clause")]
        public string? Select_Clause
        {
            get { return GetProperty(Select_ClauseProperty); }
            set { SetProperty(Select_ClauseProperty, value); }
        }
        public static readonly PropertyInfo<int> SmsProperty =
RegisterProperty<int>(nameof(Sms));
        [Display(Name = "Sms")]
        public int Sms
        {
            get { return GetProperty(SmsProperty); }
            set { SetProperty(SmsProperty, value); }
        }

        public static readonly PropertyInfo<int> EmailProperty =
RegisterProperty<int>(nameof(Email));
        [Display(Name = "Email")]
        public int Email
        {
            get { return GetProperty(EmailProperty); }
            set { SetProperty(EmailProperty, value); }
        }

        public static readonly PropertyInfo<int> ActiveProperty = RegisterProperty<int>(c => c.Active);
        [Display(Name = " Active")]
        public int Active
        {
            get { return GetProperty(ActiveProperty); }
            private set { SetProperty(ActiveProperty, value); }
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

        //        public static readonly PropertyInfo<Rule_Actions> NotesProperty =
        //RegisterProperty<Rule_Actions>(nameof(Notes));
        //        [Display(Name = "Notes")]
        //        public Rule_Actions Notes
        //        {
        //            get { return GetProperty(NotesProperty); }
        //            set { SetProperty(Updated_dtProperty, value); }
        //        }

        //public override string ToString()
        //{
        //    return Id + ": " + Description;
        //}

        public class Factory
        {
            private IDataPortal<RulesEdit> _dataPortal;

            public Factory(IDataPortal<RulesEdit> dataPortal)
            {
                _dataPortal = dataPortal;
            }
            public async Task<RulesEdit> NewRulesAsync()
            {
                return await _dataPortal.CreateAsync();
            }

            public async Task<RulesEdit> GetRulesAsync(int P_Id)
            {
                return await _dataPortal.FetchAsync(P_Id);
            }

            public RulesEdit NewRules()
            {
                return _dataPortal.Create();
            }

            public RulesEdit GetRules(int p_Id)
            {
                return _dataPortal.Fetch(p_Id);
            }

            public async Task<POJO> DeleteRulesAsync(int p_Id)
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
            //BusinessRules.AddRule(new Csla.Rules.CommonRules.Required(NameProperty));
            /*   BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = StartedProperty, 
                   AffectedProperties = { EndedProperty } });
               BusinessRules.AddRule(
                 new StartDateGTEndDate { 
                   PrimaryProperty = EndedProperty, 
                   AffectedProperties = { StartedProperty } });

                BusinessRules.AddRule(
                 new Csla.Rules.CommonRules.IsInRole(
                   Csla.Rules.AuthorizationActions.WriteProperty, 
                   NameProperty, 
                   "RulesManager"));
              BusinessRules.AddRule(new Csla.Rules.CommonRules.IsInRole(
                 Csla.Rules.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.RulesManager));
               BusinessRules.AddRule(new Csla.Rules.CommonRules.IsInRole(
                 Csla.Rules.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.RulesManager));
               BusinessRules.AddRule(new Csla.Rules.CommonRules.IsInRole(
                 Csla.Rules.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.RulesManager));
               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
            */

        }
        protected static IDataPortal<RulesEdit> GetDataPortal([Inject] ApplicationContext appContext)
        {
            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
            var portal = portalFactory.GetPortal<RulesEdit>();
            return portal;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [ObjectAuthorizationRules]
        public static void AddObjectAuthorizationRules([Inject] AddObjectAuthorizationRulesContext authContext)
        {
            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
            //objTableRights.ApplyAuth<RulesEdit>("Rules");
            /*Csla.Rules.BusinessRules.AddRule(
              typeof(RulesEdit), 
              new Csla.Rules.CommonRules.IsInRole(
                Csla.Rules.AuthorizationActions.CreateObject, 
                "ProjectManager"));
            Csla.Rules.BusinessRules.AddRule(typeof(RulesEdit), 
              new Csla.Rules.CommonRules.IsInRole(Csla.Rules.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
            Csla.Rules.BusinessRules.AddRule(typeof(RulesEdit), 
              new Csla.Rules.CommonRules.IsInRole(Csla.Rules.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
          */
        }

        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
        {
            /* if (e.ChildObject is RulesResources)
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
                var target = (RulesEdit)context.Target;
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
                var target = (RulesEdit)context.Target;

                //var started = target.ReadProperty(StartedProperty);
                //var ended = target.ReadProperty(EndedProperty);
                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
                //  context.AddErrorResult("Start date can't be after end date");
            }
        }

        /* public async static Task<RulesEdit> NewRulesAsync()
         {
           return await DataPortal.CreateAsync<RulesEdit>();
         }

         public async static Task<RulesEdit> GetRulesAsync(int P_Id)
         {
           return await DataPortal.FetchAsync<RulesEdit>(P_Id);
         }

         public static RulesEdit NewRules()
         {
           return DataPortal.Create<RulesEdit>();
         }

         public static RulesEdit GetRules(int p_Id)
         {
           return DataPortal.Fetch<RulesEdit>(p_Id);
         }

         public static async Task<POJO> DeleteRulesAsync(int p_Id)
             {
                 POJO model = new POJO();
                 try
                 {
                     await DataPortal.DeleteAsync<RulesEdit>(p_Id);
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
           var cmd = await DataPortal.CreateAsync<RulesExistsCommand>(id);
           cmd = await DataPortal.ExecuteAsync(cmd);
           return cmd.RulesExists;
         }*/

        [Create]
        [RunLocal]
        private void Create()
        {
            try
            {

                //     Rules_Id = null;
                //     Facility_Id = null;
                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<RulesResources>());
                BusinessRules.CheckRules();
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creating: " + ex.Message);
            }
        }

        [Fetch]
        private void Fetch(int p_Id, [Inject] IRulesDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
        {
            try
            {
                var data = dal.Fetch(p_Id);
                using (BypassPropertyChecks)
                {
                    Id = data.Id;
                    Title = data.Title;
                    Description = data.Description;
                    //Module_name = data.Module_name;
                    //Operator = data.Operator;
                    //Compare_value_type = data.Compare_value_type;
                    //Compare_value = data.Compare_value;
                    //Target_user_type = data.Target_user_type;
                    //Field_name = data.Field_name;
                    Where_Clause = data.Where_Clause;
                    Sms = data.Sms;
                    Email = data.Email;
                    Active = data.Active;
                    Created_by = data.Created_by;
                    Created_dt = data.Created_dt;
                    Updated_by = data.Updated_by;
                    Updated_dt = data.Updated_dt;
                    Select_Clause = data.Select_Clause;
                    Join_Clause = data.Join_Clause;
                    From_Clause = data.From_Clause;
                    Severity = data.Severity;
                    Severity_Id = data.Severity_Id;
                    //  Notes = childData.FetchChild(Id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Fetching: " + ex.Message);
            }
        }

        [Insert]
        private void Insert([Inject] IRulesDal dal)
        {
            try
            {

                using (BypassPropertyChecks)
                {
                    var item = new RulesDto
                    {
                        Id = Id,
                        Title = Title,
                        Description = Description,
                        //Module_name = Module_name,
                        //Operator = Operator,
                        //Compare_value_type = Compare_value_type,
                        //Compare_value = Compare_value,
                        //Target_user_type = Target_user_type,
                        //Field_name = Field_name,
                        Where_Clause = Where_Clause,
                        Sms = Sms,
                        Email = Email,
                        Active = Active,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Select_Clause = Select_Clause,
                        Join_Clause = Join_Clause,
                        From_Clause = From_Clause,
                        Severity = Severity,
                        Severity_Id=Severity_Id,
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
        private void Update([Inject] IRulesDal dal)
        {
            try
            {
                using (BypassPropertyChecks)
                {
                    var item = new RulesDto
                    {
                        Id = Id,
                        Title = Title,
                        Description = Description,
                        //Module_name = Module_name,
                        //Compare_value_type = Compare_value_type,
                        //Compare_value = Compare_value,
                        //Id = Id,
                        //Operator = Operator,
                        //Target_user_type = Target_user_type,
                        //Field_name = Field_name,
                        Where_Clause = Where_Clause,
                        Sms = Sms,
                        Email = Email,
                        Active = Active,
                        Created_by = Created_by,
                        Created_dt = Created_dt,
                        Updated_by = Updated_by,
                        Updated_dt = Updated_dt,
                        Select_Clause = Select_Clause,
                        Join_Clause = Join_Clause,
                        From_Clause = From_Clause,
                        Severity = Severity,
                        Severity_Id = Severity_Id,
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
        private void DeleteSelf([Inject] IRulesDal dal)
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
        private void Delete(int p_Id, [Inject] IRulesDal dal)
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