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
    public class MealsList : ReadOnlyListBase<MealsList, MealsInfo>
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
            private IDataPortal<MealsList> _dataPortal;

            public Factory(IDataPortal<MealsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<MealsList> GetMealsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public MealsList GetMealsList()
            {
                return _dataPortal.Fetch();
            }

            public MealsList GetMealsList(string MealsName, string RoleName, string MealsToken)
            {
                return _dataPortal.Fetch(MealsName, RoleName, MealsToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IMealsDal dal,
             [Inject] IChildDataPortal<MealsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] IMealsDal dal,
                   [Inject] IChildDataPortal<MealsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<MealsDto> list = null;
                //    if (Name == null)
                if (string.IsNullOrEmpty(Name))
                    list = dal.Fetch();
                else

                    list = dal.FetchForName(Name);


                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));

            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Mealsadmin_Id, [Inject] IMealsDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.MealsDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Mealsadmin_Id >= 1)
        //            list = dal.FetchForMealsAdmin(Mealsadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<MealsInfo>(item));
        //    }
        //}
    }
}