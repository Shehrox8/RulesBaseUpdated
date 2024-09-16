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
    public class Meal_FoodItemsList : ReadOnlyListBase<Meal_FoodItemsList, Meal_FoodItemsInfo>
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
        private static List<Meal_FoodItemsDto> l;
        public class Factory
        {
            private IDataPortal<Meal_FoodItemsList> _dataPortal;

            public Factory(IDataPortal<Meal_FoodItemsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Meal_FoodItemsList> GetMeal_FoodItemsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Meal_FoodItemsList GetMeal_FoodItemsList()
            {
                return _dataPortal.Fetch();
            }

            public List<Meal_FoodItemsDto> GetMeal_FoodItemsList(int Meal_Id)
            {
                _dataPortal.Fetch(Meal_Id, 0);
                return l;
            }
        }

        [Fetch]
        private void Fetch([Inject] IMeal_FoodItemsDal dal,
             [Inject] IChildDataPortal<Meal_FoodItemsInfo> childDataPortal)
        {
            Fetch(0,0, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(int Meal_Id, int Food_Item, [Inject] IMeal_FoodItemsDal dal,
                   [Inject] IChildDataPortal<Meal_FoodItemsInfo> childDataPortal)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Meal_FoodItemsDto> list = null;
                if (Meal_Id >= 1) { 

                    list = dal.FetchForMeal(Meal_Id);
                    l = list;
                }
                else if (Food_Item >= 1)
                    list = dal.FetchForFood(Food_Item);
                else
                    list = dal.Fetch();



                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));

                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));

            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Meal_FoodItemsadmin_Id, [Inject] IMeal_FoodItemsDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Meal_FoodItemsDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Meal_FoodItemsadmin_Id >= 1)
        //            list = dal.FetchForMeal_FoodItemsAdmin(Meal_FoodItemsadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Meal_FoodItemsInfo>(item));
        //    }
        //}
    }
}