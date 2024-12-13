using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Rule.Blazor.Data
{


    public enum SubViewAdminDashboard
    {

        Rules = 0,
        ActionTakrs = 1,
        Category = 2,
        Setup = 3,

    }
    public enum SubViewDietPlanDashboard
    {

        FoodItems = 0,
        Meals = 1,
        DietPlan = 2,
        Setup = 3,

    }
    public enum SubViewDietPlanConfig
    {

        DietPlan = 0,
        Meals = 1,
        FoodItems = 2,
        Timing = 3,

    }
    public enum SubViewDietPlan
    {

        Basic = 0,
        Config = 1,
        Patient = 2,
        DietPlan = 3,

    }
    public enum SubViewFoodItemForm
    {
        Information = 0,
        Nutrations = 1
    }
    public enum SubViewMealsForm
    {
        Information = 0,
        MealFootItems = 1
    }
    public enum SubViewRuleForm
    {
        Information = 0,
        RuleActions = 1
    }

    public enum SubViewNav
    {
        Rule = 0,
        Work = 1,
        Diet = 2
    }
    public enum SubViewRuleEngin
    {
        Rule = 0,
        ActionTacker = 1,
        Category = 2,
        Setup = 3
    }

}
