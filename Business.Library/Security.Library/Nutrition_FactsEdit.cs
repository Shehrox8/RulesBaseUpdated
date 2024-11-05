//using System;
//using System.Linq;
//using System.ComponentModel.DataAnnotations;
//using Csla;
//using System.ComponentModel;
//using System.Threading.Tasks;
//using Security.BusinessLibrary.CslaBaseTypes;
//using Newtonsoft.Json;

//using Rule.Dal;
//using Csla.DataPortalClient;

//using Csla.Rules;
//using Utility.Library;
//using Rule.DalEfCore;

//namespace Rule.Library
//{
//    [Serializable()]
//    public class Nutrition_FactsEdit : CslaBaseTypes.BusinessBase<Nutrition_FactsEdit>
//    {
//        public static readonly PropertyInfo<byte[]> Nutrition_FactsStampProperty =
//          RegisterProperty<byte[]>(nameof(Nutrition_FactsStamp));
//        [Browsable(false)]
//        [EditorBrowsable(EditorBrowsableState.Never)]
//        public byte[] Nutrition_FactsStamp
//        {
//            get { return GetProperty(Nutrition_FactsStampProperty); }
//            set { SetProperty(Nutrition_FactsStampProperty, value); }
//        }

//        public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
//        [Display(Name = " Id")]
//        public int Id
//        {
//            get { return GetProperty(IdProperty); }
//            private set { SetProperty(IdProperty, value); }
//        }

//        public static readonly PropertyInfo<int> Food_idProperty = RegisterProperty<int>(c => c.Food_id);
//        [Display(Name = "Food id")]
//        public int Food_id
//        {
//            get { return GetProperty(Food_idProperty); }
//            set { SetProperty(Food_idProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Food_NameProperty = RegisterProperty<string?>(c => c.Food_Name);
//        [Display(Name = "Food Name")]
//        public string? Food_Name
//        {
//            get { return GetProperty(Food_NameProperty); }
//            set { SetProperty(Food_NameProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> CarbsProperty =
//RegisterProperty<string?>(nameof(Carbs));
//        [Display(Name = "Carbs")]
//        public string? Carbs
//        {
//            get { return GetProperty(CarbsProperty); }
//            set { SetProperty(CarbsProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> CalciumProperty =
//RegisterProperty<string?>(nameof(Calcium));
//        [Display(Name = "Calcium")]
//        public string? Calcium
//        {
//            get { return GetProperty(CalciumProperty); }
//            set { SetProperty(CalciumProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> CholesterolProperty =
//RegisterProperty<string?>(nameof(Cholesterol));
//        [Display(Name = "Cholesterol")]
//        public string? Cholesterol
//        {
//            get { return GetProperty(CholesterolProperty); }
//            set { SetProperty(CholesterolProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Dietary_FiberProperty =
//RegisterProperty<string?>(nameof(Dietary_Fiber));
//        [Display(Name = "Dietary Fiber")]
//        public string? Dietary_Fiber
//        {
//            get { return GetProperty(Dietary_FiberProperty); }
//            set { SetProperty(Dietary_FiberProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Saturated_FatProperty =
//RegisterProperty<string?>(nameof(Saturated_Fat));
//        [Display(Name = "Saturated Fat")]
//        public string? Saturated_Fat
//        {
//            get { return GetProperty(Saturated_FatProperty); }
//            set { SetProperty(Saturated_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Polyunsaturated_FatProperty =
//RegisterProperty<string?>(nameof(Polyunsaturated_Fat));
//        [Display(Name = "Polyunsaturated Fat")]
//        public string? Polyunsaturated_Fat
//        {
//            get { return GetProperty(Polyunsaturated_FatProperty); }
//            set { SetProperty(Polyunsaturated_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Monounsaturated_FatProperty =
//RegisterProperty<string?>(nameof(Monounsaturated_Fat));
//        [Display(Name = "Monounsaturated Fat")]
//        public string? Monounsaturated_Fat
//        {
//            get { return GetProperty(Monounsaturated_FatProperty); }
//            set { SetProperty(Monounsaturated_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Trans_FatProperty =
//RegisterProperty<string?>(nameof(Trans_Fat));
//        [Display(Name = "Trans Fat")]
//        public string? Trans_Fat
//        {
//            get { return GetProperty(Trans_FatProperty); }
//            set { SetProperty(Trans_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Total_FatProperty =
//RegisterProperty<string?>(nameof(Total_Fat));
//        [Display(Name = "Total Fat")]
//        public string? Total_Fat
//        {
//            get { return GetProperty(Total_FatProperty); }
//            set { SetProperty(Total_FatProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> IronProperty =
//RegisterProperty<string?>(nameof(Iron));
//        [Display(Name = "Iron")]
//        public string? Iron
//        {
//            get { return GetProperty(IronProperty); }
//            set { SetProperty(IronProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> PotassiumProperty =
//RegisterProperty<string?>(nameof(Potassium));
//        [Display(Name = "Potassium")]
//        public string? Potassium
//        {
//            get { return GetProperty(PotassiumProperty); }
//            set { SetProperty(PotassiumProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> ProteinProperty =
//RegisterProperty<string?>(nameof(Protein));
//        [Display(Name = "Protein")]
//        public string? Protein
//        {
//            get { return GetProperty(ProteinProperty); }
//            set { SetProperty(ProteinProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> SugarsProperty =
//RegisterProperty<string?>(nameof(Sugars));
//        [Display(Name = "Sugars")]
//        public string? Sugars
//        {
//            get { return GetProperty(SugarsProperty); }
//            set { SetProperty(SugarsProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> SodiumProperty =
//RegisterProperty<string?>(nameof(Sodium));
//        [Display(Name = "Sodium")]
//        public string? Sodium
//        {
//            get { return GetProperty(SodiumProperty); }
//            set { SetProperty(SodiumProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> VitaminAProperty =
//RegisterProperty<string?>(nameof(VitaminA));
//        [Display(Name = "VitaminA")]
//        public string? VitaminA
//        {
//            get { return GetProperty(VitaminAProperty); }
//            set { SetProperty(VitaminAProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> VitaminCProperty =
//RegisterProperty<string?>(nameof(VitaminC));
//        [Display(Name = "VitaminC")]
//        public string? VitaminC
//        {
//            get { return GetProperty(VitaminCProperty); }
//            set { SetProperty(VitaminCProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> CaloriesProperty =
//RegisterProperty<string?>(nameof(Calories));
//        [Display(Name = "Calories")]
//        public string? Calories
//        {
//            get { return GetProperty(CaloriesProperty); }
//            set { SetProperty(CaloriesProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Created_byProperty =
//  RegisterProperty<string?>(nameof(Created_by));
//        [Display(Name = "Created_by")]
//        public string? Created_by
//        {
//            get { return GetProperty(Created_byProperty); }
//            set { SetProperty(Created_byProperty, value); }
//        }

//        public static readonly PropertyInfo<DateTime?> Created_dtProperty =
//RegisterProperty<DateTime?>(nameof(Created_dt));
//        [Display(Name = "Created_dt")]
//        public DateTime? Created_dt
//        {
//            get { return GetProperty(Created_dtProperty); }
//            set { SetProperty(Created_dtProperty, value); }
//        }

//        public static readonly PropertyInfo<string?> Updated_byProperty =
//RegisterProperty<string?>(nameof(Updated_by));
//        [Display(Name = "Updated_by")]
//        public string? Updated_by
//        {
//            get { return GetProperty(Updated_byProperty); }
//            set { SetProperty(Updated_byProperty, value); }
//        }

//        public static readonly PropertyInfo<DateTime?> Updated_dtProperty =
//RegisterProperty<DateTime?>(nameof(Updated_dt));
//        [Display(Name = "Updated_dt")]
//        public DateTime? Updated_dt
//        {
//            get { return GetProperty(Updated_dtProperty); }
//            set { SetProperty(Updated_dtProperty, value); }
//        }


//        //public override string ToString()
//        //{
//        //    return Id + ": " + Description;
//        //}

//        public class Factory
//        {
//            private IDataPortal<Nutrition_FactsEdit> _dataPortal;

//            public Factory(IDataPortal<Nutrition_FactsEdit> dataPortal)
//            {
//                _dataPortal = dataPortal;
//            }
//            public async Task<Nutrition_FactsEdit> NewNutrition_FactsAsync()
//            {
//                return await _dataPortal.CreateAsync();
//            }

//            public async Task<Nutrition_FactsEdit> GetNutrition_FactsAsync(int P_Id)
//            {
//                return await _dataPortal.FetchAsync(P_Id);
//            }

//            public async Task<Nutrition_FactsEdit> GetNutrition_FactsFoodAsync(int food_Id)
//            {
//                return await _dataPortal.FetchAsync(food_Id);
//            }

//            public Nutrition_FactsEdit NewNutrition_Facts()
//            {
//                return _dataPortal.Create();
//            }

//            public Nutrition_FactsEdit GetNutrition_Facts(int p_Id)
//            {
//                return _dataPortal.Fetch(p_Id);
//            }

//            public async Task<POJO> DeleteNutrition_FactsAsync(int p_Id)
//            {
//                POJO model = new POJO();
//                try
//                {
//                    await _dataPortal.DeleteAsync(p_Id);
//                    model.Flag = true;
//                    model.Message = "Has been Deleted.";
//                }
//                catch (Exception ex)
//                {
//                    model.Flag = false;
//                    model.Message = ex.ToString();
//                }
//                return model;
//            }
//        }

//        protected override void AddBusinessRules()
//        {
//            base.AddBusinessRules();
//            //BusinessRules.AddRule(new Csla.Nutrition_Facts.CommonNutrition_Facts.Required(NameProperty));
//            /*   BusinessRules.AddRule(
//                 new StartDateGTEndDate { 
//                   PrimaryProperty = StartedProperty, 
//                   AffectedProperties = { EndedProperty } });
//               BusinessRules.AddRule(
//                 new StartDateGTEndDate { 
//                   PrimaryProperty = EndedProperty, 
//                   AffectedProperties = { StartedProperty } });

//                BusinessRules.AddRule(
//                 new Csla.Nutrition_Facts.CommonNutrition_Facts.IsInRole(
//                   Csla.Nutrition_Facts.AuthorizationActions.WriteProperty, 
//                   NameProperty, 
//                   "Nutrition_FactsManager"));
//              BusinessRules.AddRule(new Csla.Nutrition_Facts.CommonNutrition_Facts.IsInRole(
//                 Csla.Nutrition_Facts.AuthorizationActions.WriteProperty, StartedProperty, Security.Roles.Nutrition_FactsManager));
//               BusinessRules.AddRule(new Csla.Nutrition_Facts.CommonNutrition_Facts.IsInRole(
//                 Csla.Nutrition_Facts.AuthorizationActions.WriteProperty, EndedProperty, Security.Roles.Nutrition_FactsManager));
//               BusinessRules.AddRule(new Csla.Nutrition_Facts.CommonNutrition_Facts.IsInRole(
//                 Csla.Nutrition_Facts.AuthorizationActions.WriteProperty, DescriptionProperty, Security.Roles.Nutrition_FactsManager));
//               BusinessRules.AddRule(new NoDuplicateResource { PrimaryProperty = ResourcesProperty });
//            */

//        }
//        protected static IDataPortal<Nutrition_FactsEdit> GetDataPortal([Inject] ApplicationContext appContext)
//        {
//            var portalFactory = appContext.CreateInstanceDI<DataPortalFactory>();
//            var portal = portalFactory.GetPortal<Nutrition_FactsEdit>();
//            return portal;
//        }

//        [EditorBrowsable(EditorBrowsableState.Never)]
//        [ObjectAuthorizationRules]
//        public static void AddObjectAuthorizationNutrition_Facts([Inject] AddObjectAuthorizationRulesContext authContext)
//        {
//            //var TableRightsPortal = authContext.DataPortalFactory.GetPortal<TableRightsList>();

//            //TableRightsList.Factory objTableRights = new TableRightsList.Factory(TableRightsPortal);
//            //objTableRights.ApplyAuth<Nutrition_FactsEdit>("Nutrition_Facts");
//            /*Csla.Nutrition_Facts.BusinessRules.AddRule(
//              typeof(Nutrition_FactsEdit), 
//              new Csla.Nutrition_Facts.CommonNutrition_Facts.IsInRole(
//                Csla.Nutrition_Facts.AuthorizationActions.CreateObject, 
//                "ProjectManager"));
//            Csla.Nutrition_Facts.BusinessRules.AddRule(typeof(Nutrition_FactsEdit), 
//              new Csla.Nutrition_Facts.CommonNutrition_Facts.IsInRole(Csla.Nutrition_Facts.AuthorizationActions.EditObject, Security.Roles.ProjectManager));
//            Csla.Nutrition_Facts.BusinessRules.AddRule(typeof(Nutrition_FactsEdit), 
//              new Csla.Nutrition_Facts.CommonNutrition_Facts.IsInRole(Csla.Nutrition_Facts.AuthorizationActions.DeleteObject, Security.Roles.ProjectManager, Security.Roles.Administrator));
//          */
//        }

//        protected override void OnChildChanged(Csla.Core.ChildChangedEventArgs e)
//        {
//            /* if (e.ChildObject is Nutrition_FactsResources)
//             {
//               BusinessRules.CheckRules(ResourcesProperty);
//               OnPropertyChanged(ResourcesProperty);
//             }*/
//            base.OnChildChanged(e);
//        }

//        private class NoDuplicateResource : BusinessRule
//        {
//            protected override void Execute(IRuleContext context)
//            {
//                var target = (Nutrition_FactsEdit)context.Target;
//                /*foreach (var item in target.Resources)
//                {
//                  var count = target.Resources.Count(r => r.ResourceId == item.ResourceId);
//                  if (count > 1)
//                  {
//                    context.AddErrorResult("Duplicate resources not allowed");
//                    return;
//                  }
//                }*/
//            }
//        }

//        private class StartDateGTEndDate : BusinessRule
//        {
//            protected override void Execute(IRuleContext context)
//            {
//                var target = (Nutrition_FactsEdit)context.Target;

//                //var started = target.ReadProperty(StartedProperty);
//                //var ended = target.ReadProperty(EndedProperty);
//                //if (started.HasValue && ended.HasValue && started > ended || !started.HasValue && ended.HasValue)
//                //  context.AddErrorResult("Start date can't be after end date");
//            }
//        }

//        /* public async static Task<Nutrition_FactsEdit> NewNutrition_FactsAsync()
//         {
//           return await DataPortal.CreateAsync<Nutrition_FactsEdit>();
//         }

//         public async static Task<Nutrition_FactsEdit> GetNutrition_FactsAsync(int P_Id)
//         {
//           return await DataPortal.FetchAsync<Nutrition_FactsEdit>(P_Id);
//         }

//         public static Nutrition_FactsEdit NewNutrition_Facts()
//         {
//           return DataPortal.Create<Nutrition_FactsEdit>();
//         }

//         public static Nutrition_FactsEdit GetNutrition_Facts(int p_Id)
//         {
//           return DataPortal.Fetch<Nutrition_FactsEdit>(p_Id);
//         }

//         public static async Task<POJO> DeleteNutrition_FactsAsync(int p_Id)
//             {
//                 POJO model = new POJO();
//                 try
//                 {
//                     await DataPortal.DeleteAsync<Nutrition_FactsEdit>(p_Id);
//                     model.Flag = true;
//                     model.Message = "Has been Deleted.";
//                 }
//                 catch (Exception ex)
//                 {
//                     model.Flag = false;
//                     model.Message = ex.ToString();
//                 }
//                 return model;
//             }

//         public static async Task<bool> ExistsAsync(int id)
//         {
//           var cmd = await DataPortal.CreateAsync<Nutrition_FactsExistsCommand>(id);
//           cmd = await DataPortal.ExecuteAsync(cmd);
//           return cmd.Nutrition_FactsExists;
//         }*/

//        [Create]
//        [RunLocal]
//        private void Create()
//        {
//            try
//            {

//                //     Nutrition_Facts_Id = null;
//                //     Facility_Id = null;
//                //  LoadProperty(ResourcesProperty, DataPortal.CreateChild<Nutrition_FactsResources>());
//                BusinessRules.CheckRules();
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error Creating: " + ex.Message);
//            }
//        }

//        [Fetch]
//        private void Fetch(int p_Id, [Inject] INutrition_FactsDal dal/*,[Inject] IChildDataPortal<Rule_Actions> childData*/)
//        {
//            try
//            {
//                var data = dal.Fetch(p_Id);
//                using (BypassPropertyChecks)
//                {
//                    Id = data.Id;
//                    Food_id = data.Food_id;
//                    Carbs = data.Carbs;
//                    Calcium = data.Calcium;
//                    Cholesterol = data.Cholesterol;
//                    Dietary_Fiber = data.Dietary_Fiber;
//                    Saturated_Fat = data.Saturated_Fat;
//                    Polyunsaturated_Fat = data.Polyunsaturated_Fat;
//                    Monounsaturated_Fat = data.Monounsaturated_Fat;
//                    Trans_Fat = data.Trans_Fat;
//                    Total_Fat = data.Total_Fat;
//                    Iron = data.Iron;
//                    Potassium = data.Potassium;
//                    Protein = data.Protein;
//                    Sugars = data.Sugars;
//                    Sodium = data.Sodium;
//                    VitaminA = data.VitaminA;
//                    VitaminC = data.VitaminC;
//                    Calories = data.Calories;
//                    Created_by = data.Created_by;
//                    Created_dt = data.Created_dt;
//                    Updated_by = data.Updated_by;
//                    Updated_dt = data.Updated_dt;
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error Fetching: " + ex.Message);
//            }
//        }


//        [FetchChild]
//        private void Fetch(Nutrition_FactsDto data)
//        {
//            using (BypassPropertyChecks)
//            {
//                Id = data.Id;
//                Food_id = data.Food_id;
//                Carbs = data.Carbs;
//                Calcium = data.Calcium;
//                Cholesterol = data.Cholesterol;
//                Dietary_Fiber = data.Dietary_Fiber;
//                Saturated_Fat = data.Saturated_Fat;
//                Polyunsaturated_Fat = data.Polyunsaturated_Fat;
//                Monounsaturated_Fat = data.Monounsaturated_Fat;
//                Trans_Fat = data.Trans_Fat;
//                Total_Fat = data.Total_Fat;
//                Iron = data.Iron;
//                Potassium = data.Potassium;
//                Protein = data.Protein;
//                Sugars = data.Sugars;
//                Sodium = data.Sodium;
//                VitaminA = data.VitaminA;
//                VitaminC = data.VitaminC;
//                Calories = data.Calories;
//                Created_by = data.Created_by;
//                Created_dt = data.Created_dt;
//                Updated_by = data.Updated_by;
//                Updated_dt = data.Updated_dt;
//            }
//        }
//        [Insert]
//        private void Insert([Inject] INutrition_FactsDal dal)
//        {
//            try
//            {

//                using (BypassPropertyChecks)
//                {
//                    var item = new Nutrition_FactsDto
//                    {
//                        Id = Id,
//                        Food_id = Food_id,
//                        Carbs = Carbs,
//                        Calcium = Calcium,
//                        Cholesterol = Cholesterol,
//                        Dietary_Fiber = Dietary_Fiber,
//                        Saturated_Fat = Saturated_Fat,
//                        Polyunsaturated_Fat = Polyunsaturated_Fat,
//                        Monounsaturated_Fat = Monounsaturated_Fat,
//                        Trans_Fat = Trans_Fat,
//                        Total_Fat = Total_Fat,
//                        Iron = Iron,
//                        Potassium = Potassium,
//                        Protein = Protein,
//                        Sugars = Sugars,
//                        Sodium = Sodium,
//                        VitaminA = VitaminA,
//                        VitaminC = VitaminC,
//                        Calories = Calories,
//                        Created_by = Created_by,
//                        Created_dt = Created_dt,
//                        Updated_by = Updated_by,
//                        Updated_dt = Updated_dt,
//                    };
//                    dal.Insert(item);
//                    Id = item.Id;
//                    //Nutrition_FactsStamp = item.LastChanged;
//                }
//                FieldManager.UpdateChildren(this);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error Inserting: " + ex.Message);
//            }
//        }

//        [Update]
//        private void Update([Inject] INutrition_FactsDal dal)
//        {
//            try
//            {
//                using (BypassPropertyChecks)
//                {
//                    var item = new Nutrition_FactsDto
//                    {
//                        Id = Id,
//                        Food_id = Food_id,
//                        Carbs = Carbs,
//                        Calcium = Calcium,
//                        Cholesterol = Cholesterol,
//                        Dietary_Fiber = Dietary_Fiber,
//                        Saturated_Fat = Saturated_Fat,
//                        Polyunsaturated_Fat = Polyunsaturated_Fat,
//                        Monounsaturated_Fat = Monounsaturated_Fat,
//                        Trans_Fat = Trans_Fat,
//                        Total_Fat = Total_Fat,
//                        Iron = Iron,
//                        Potassium = Potassium,
//                        Protein = Protein,
//                        Sugars = Sugars,
//                        Sodium = Sodium,
//                        VitaminA = VitaminA,
//                        VitaminC = VitaminC,
//                        Calories = Calories,
//                        Created_by = Created_by,
//                        Created_dt = Created_dt,
//                        Updated_by = Updated_by,
//                        Updated_dt = Updated_dt,

//                        // LastChanged = this.Nutrition_FactsStamp
//                    };
//                    dal.Update(item);
//                    //  Nutrition_FactsStamp = item.LastChanged;
//                }
//                FieldManager.UpdateChildren(Id);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error Updating: " + ex.Message);
//            }
//        }

//        [DeleteSelf]
//        private void DeleteSelf([Inject] INutrition_FactsDal dal)
//        {
//            try
//            {
//                using (BypassPropertyChecks)
//                {
//                    //  Resources.Clear();
//                    FieldManager.UpdateChildren(this);
//                    Delete(Id, dal);
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error Deleting: " + ex.Message);
//            }
//        }

//        [Delete]
//        private void Delete(int p_Id, [Inject] INutrition_FactsDal dal)
//        {
//            try
//            {
//                dal.Delete(p_Id);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error Deleting: " + ex.Message);
//            }
//        }
//    }
//}