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
    public class Meal_PlanList : ReadOnlyListBase<Meal_PlanList, Meal_PlanInfo>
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

        public class Factory
        {
            private IDataPortal<Meal_PlanList> _dataPortal;

            public Factory(IDataPortal<Meal_PlanList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Meal_PlanList> GetMeal_PlanListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Meal_PlanList GetMeal_PlanList()
            {
                return _dataPortal.Fetch();
            }

            public Meal_PlanList GetMeal_PlanList(string Meal_PlanName, string RoleName, string Meal_PlanToken)
            {
                return _dataPortal.Fetch(Meal_PlanName, RoleName, Meal_PlanToken);
            }
        }

        [Fetch]
        private void Fetch(int Time_id, int Diet_Plan_id, int Item_id,
            [Inject] IMeal_PlanDal dal, [Inject] IChildDataPortal<Meal_PlanInfo> childDataPortal)
        {
            using (LoadListMode)
            {
                List<Meal_PlanDto> list = null;
                if (Item_id >= 1 && Time_id == 0 && Diet_Plan_id == 0)
                {
                    list = dal.FetchForItem(Item_id);
                }
                else if (Time_id >= 1 && Diet_Plan_id >= 1)
                {
                    list = dal.FetchForMeal(Time_id, Diet_Plan_id);

                }
                else if (Time_id >= 1 && Diet_Plan_id == 0)
                {
                    list = dal.FetchForTime(Time_id);
                }
                else if (Time_id == 0 && Diet_Plan_id >= 1)
                {
                    list = dal.FetchForDiet_Plan(Diet_Plan_id);

                }
                else
                    list = dal.Fetch();

                foreach (var item in list)
                    Add(childDataPortal.FetchChild(item));
            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Meal_Planadmin_Id, [Inject] IMeal_PlanDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Meal_PlanDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Meal_Planadmin_Id >= 1)
        //            list = dal.FetchForMeal_PlanAdmin(Meal_Planadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Meal_PlanInfo>(item));
        //    }
        //}
    }
}