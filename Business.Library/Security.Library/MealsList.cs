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
             [Inject] IChildDataPortal<MealsInfo> childDataPortal)
        {
            Fetch(null, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] IMealsDal dal,
                   [Inject] IChildDataPortal<MealsInfo> childDataPortal)
        {

            using (LoadListMode)
            {
                List<MealsDto> list = null;
                //    if (Name == null)
                if (!string.IsNullOrEmpty(Name))
                    list = dal.FetchForName(Name);
                else
                    list = dal.Fetch();



                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }

            }
        }

        [Fetch]
        private void Fetch(int TimeId, [Inject] IMealsDal dal,
           [Inject] IChildDataPortal<MealsInfo> childDataPortal)
        {

            using (LoadListMode)
            {
                List<MealsDto> list = null;
                //    if (Name == null)
                if (TimeId > 0)
                    list = dal.FetchForTimeId(TimeId);
                else
                    list = dal.Fetch();



                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }

            }
        }

    }
}