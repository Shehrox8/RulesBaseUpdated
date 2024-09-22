using System;
using System.Linq;
using Csla;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csla.Server;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Diet_Plan_MealsList : ReadOnlyListBase<Diet_Plan_MealsList, Diet_Plan_MealsInfo>
    {
        public void RemoveChild(int Id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Diet_Plan_id == Id).FirstOrDefault();
                if (item != null)
                {
                    var index = IndexOf(item);
                    Remove(item);
                }
            }
            finally
            {
                IsReadOnly = iro;
            }
        }
       // private static List<Diet_Plan_MealsDto> l;

        public class Factory
        {
            private IDataPortal<Diet_Plan_MealsList> _dataPortal;

            public Factory(IDataPortal<Diet_Plan_MealsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Diet_Plan_MealsList> GetDiet_Plan_MealsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Diet_Plan_MealsList GetDiet_Plan_MealsList()
            {
                return _dataPortal.Fetch();
            }

            public Diet_Plan_MealsList GetDiet_Plan_MealsList(string Diet_Plan_MealsName, string RoleName, string Diet_Plan_MealsToken)
            {
                return _dataPortal.Fetch(Diet_Plan_MealsName, RoleName, Diet_Plan_MealsToken);
            }

            //public List<Diet_Plan_MealsDto> GetDiet_Plan_MealsListForPatient(int Diet_PlanId)
            //{
            //    _dataPortal.Fetch(Diet_PlanId, 0,0,0);
            //    return l;

            //}
        }
        [Fetch]
        private void Fetch([Inject] IDiet_Plan_MealsDal dal,
            [Inject] IChildDataPortal<Diet_Plan_MealsInfo> childDataPortal)
        {
            Fetch(0,0,0,0,dal, childDataPortal);
        }
        [Fetch]
        private void Fetch(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id,
            [Inject] IDiet_Plan_MealsDal dal, [Inject] IChildDataPortal<Diet_Plan_MealsInfo> childDataPortal)
        {
            using (LoadListMode)
            {
                List<Diet_Plan_MealsDto> list = null;
                if (Diet_Plan_id >= 1 && Meal_id == 0 && Time_id == 0 && Day_id == 0)
                {
                    list = dal.FetchForDiet(Diet_Plan_id);
                    //l = list;
                }
                else if (Diet_Plan_id == 0 && Meal_id >= 1 && Time_id == 0 && Day_id == 0)
                {
                    list = dal.FetchForMeal(Meal_id);

                }
                else if (Diet_Plan_id == 0 && Meal_id == 0 && Time_id >= 1 && Day_id == 0)
                {
                    list = dal.FetchForTime(Time_id);
                }
                else if (Diet_Plan_id == 0 && Meal_id == 0 && Time_id == 0 && Day_id >= 1)
                {
                    list = dal.FetchForDay(Day_id);

                }
                else if (Diet_Plan_id >= 1 && Meal_id >= 1 && Time_id >= 1 && Day_id >= 1)
                {
                    list = dal.FetchForDietPlanMeals(Diet_Plan_id, Meal_id, Time_id, Day_id);

                }
                else
                    list = dal.Fetch();

                foreach (var item in list)
                    Add(childDataPortal.FetchChild(item));
            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Diet_Plan_Mealsadmin_Id, [Inject] IDiet_Plan_MealsDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Diet_Plan_MealsDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Diet_Plan_Mealsadmin_Id >= 1)
        //            list = dal.FetchForDiet_Plan_MealsAdmin(Diet_Plan_Mealsadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Diet_Plan_MealsInfo>(item));
        //    }
        //}
    }
}