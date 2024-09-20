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
    public class Patient_Diet_Plan_MealsList : ReadOnlyListBase<Patient_Diet_Plan_MealsList, Patient_Diet_Plan_MealsInfo>
    {
        public void RemoveChild(int Id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Id == Id).FirstOrDefault();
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
        private static List<Patient_Diet_Plan_MealsDto> l;

        public class Factory
        {
            private IDataPortal<Patient_Diet_Plan_MealsList> _dataPortal;

            public Factory(IDataPortal<Patient_Diet_Plan_MealsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Patient_Diet_Plan_MealsList> GetPatient_Diet_Plan_MealsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Patient_Diet_Plan_MealsList GetPatient_Diet_Plan_MealsList()
            {
                return _dataPortal.Fetch();
            }

            public Patient_Diet_Plan_MealsList GetPatient_Diet_Plan_MealsList(string Patient_Diet_Plan_MealsName, string RoleName, string Patient_Diet_Plan_MealsToken)
            {
                return _dataPortal.Fetch(Patient_Diet_Plan_MealsName, RoleName, Patient_Diet_Plan_MealsToken);
            }

            public List<Patient_Diet_Plan_MealsDto> GetPatient_Diet_Plan_MealsListForPatient(int Patient_Diet_Plan_Id)
            {
                _dataPortal.Fetch(0, 0, Patient_Diet_Plan_Id, 0,0);
                return l;
            }
        }

        [Fetch]
        private void Fetch([Inject] IPatient_Diet_Plan_MealsDal dal,
             [Inject] IChildDataPortal<Patient_Diet_Plan_MealsInfo> childDataPortal, [Inject] IDataPortal<Meal_FoodItemsList> childDataFoodItems)
        {
            Fetch(0,0,0,0,0, dal, childDataPortal, childDataFoodItems);
        }





        [Fetch]
        private void Fetch(int Meal_Id, int FoodItem_Id,int Patient_Diet_Plan_Id, int Day_Id, int Time_Id,
            [Inject] IPatient_Diet_Plan_MealsDal dal, [Inject] IChildDataPortal<Patient_Diet_Plan_MealsInfo> childDataPortal,
            [Inject] IDataPortal<Meal_FoodItemsList> childDataFoodItems)
        {
            using (LoadListMode)
            {
                List<Dal.Patient_Diet_Plan_MealsDto> list = null;
                if (Meal_Id >= 1)
                    list = dal.FetchForMeal(Meal_Id);
                else if (FoodItem_Id >= 1)
                    list = dal.FetchForFood(FoodItem_Id);
                else if (Patient_Diet_Plan_Id >= 0)
                {
                    list = dal.FetchForDietPlan(Patient_Diet_Plan_Id);
                    l = list;
                }
                else if (Day_Id >= 0)
                    list = dal.FetchForDay(Day_Id);
                else if (Time_Id >= 0)
                    list = dal.FetchForTime(Time_Id);
                else
                    list = dal.Fetch();
                foreach (var item in list)
                {
                    //Meal_FoodItemsList.Factory o = new Meal_FoodItemsList.Factory(childDataFoodItems);
                    //List<Meal_FoodItemsDto> list2 = o.GetMeal_FoodItemsList(item.Meal_id);
                    //item.Food_Items = list2;
                    Add(childDataPortal.FetchChild(item));
                }
                   
            }
        }
    }
}