using Microsoft.Extensions.DependencyInjection;
using Rule.DalEfCore;
using System.Net;



using Rule.Dal;


namespace Rule.DalEfCore.Configuration
{
    /// <summary>
    /// Configuration extension methods
    /// </summary>
    public static class ConfigurationExtensions
    {
        /// <summary>
        /// Add the services for Rule.Dal that
        /// use Entity Framework
        /// </summary>
        /// <param name="services"></param>
        public static void AddSecurityDalEfCore(this IServiceCollection services)
        {
            services.AddTransient<SecurityDBContext>();

            services.AddTransient<IDashboardDal, DashboardDal>();


            services.AddTransient<IRulesDal, RulesDal>();
            services.AddTransient<IRule_ActionsDal, Rule_ActionsDal>();
            services.AddTransient<IAction_TakerDal, Action_TakerDal>();
            services.AddTransient<IModulesDal, ModulesDal>();
            services.AddTransient<IFieldsDal, FieldsDal>();
            services.AddTransient<IOperatorsDal, OperatorsDal>();
            services.AddTransient<IActionsDal, ActionsDal>();
            services.AddTransient<IRuleActions_RepoDal, RuleActions_RepoDal>();
            services.AddTransient<IRuleActions_CategoryDal, RuleActions_CategoryDal>();
            services.AddTransient<IRule_ActionsNewDal, Rule_ActionsNewDal>();
            services.AddTransient<IRule_AlertDal, Rule_AlertDal>();
            services.AddTransient<IRule_Alert_ActionsDal, Rule_Alert_ActionsDal>();
            services.AddTransient<IDiet_PlanDal, Diet_PlanDal>();
            services.AddTransient<IDiet_Plan_MealsDal, Diet_Plan_MealsDal>();
            services.AddTransient<IFood_ItemDal, Food_ItemDal>();
            services.AddTransient<ITimeDal, TimeDal>();
            services.AddTransient<IDayDal, DayDal>();
            services.AddTransient<IDay_TimeDal, Day_TimeDal>();
            services.AddTransient<IMealsDal, MealsDal>();
            services.AddTransient<IMeal_FoodItemsDal, Meal_FoodItemsDal>();
            //services.AddTransient<INutrition_FactsDal, Nutrition_FactsDal>();
            services.AddTransient<IPatient_Diet_PlanDal, Patient_Diet_PlanDal>();
            services.AddTransient<IPatient_Diet_Plan_MealsDal, Patient_Diet_Plan_MealsDal>();
            services.AddTransient<IPatient_Diet_Plan_NotesDal, Patient_Diet_Plan_NotesDal>();
            services.AddTransient<ISeverityDal, SeverityDal>();
            services.AddTransient<IUnitsDal, UnitsDal>();
            services.AddTransient<IDiet_Plan_TimingDal, Diet_Plan_TimingDal>();





        }
    }
}
