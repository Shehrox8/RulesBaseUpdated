using System;
using System.Linq;
using Csla;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csla.Server;
using Rule.Dal;
using Microsoft.IdentityModel.Tokens;

namespace Rule.Library
{
    [Serializable()]
    public class Diet_Plan_TimingList : ReadOnlyListBase<Diet_Plan_TimingList, Diet_Plan_TimingInfo>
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
            private IDataPortal<Diet_Plan_TimingList> _dataPortal;

            public Factory(IDataPortal<Diet_Plan_TimingList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Diet_Plan_TimingList> GetDiet_Plan_TimingListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Diet_Plan_TimingList GetDiet_Plan_TimingList()
            {
                return _dataPortal.Fetch();
            }

            public Diet_Plan_TimingList GetDiet_Plan_TimingList(string Diet_Plan_TimingName, string RoleName, string Diet_Plan_TimingToken)
            {
                return _dataPortal.Fetch(Diet_Plan_TimingName, RoleName, Diet_Plan_TimingToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IDiet_Plan_TimingDal dal,
             [Inject] IChildDataPortal<Diet_Plan_TimingInfo> childDataPortal)
        {
            Fetch(0, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(int deitPlanId, [Inject] IDiet_Plan_TimingDal dal,
                   [Inject] IChildDataPortal<Diet_Plan_TimingInfo> childDataPortal)
        {

            using (LoadListMode)
            {
                //if (dal == null)
                //    throw new NullReferenceException("IDiet_Plan_TimingDal is null");
                //if (childDataPortal == null)
                //    throw new NullReferenceException("IChildDataPortal<Diet_Plan_TimingInfo> is null");

                List<Diet_Plan_TimingDto> list = null;
                //    if (Name == null)
                if (deitPlanId != 0)
                {
                    list = dal.FetchForDietPlanId(deitPlanId);
                }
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