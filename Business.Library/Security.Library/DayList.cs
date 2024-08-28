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
    public class DayList : ReadOnlyListBase<DayList, DayInfo>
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
            private IDataPortal<DayList> _dataPortal;

            public Factory(IDataPortal<DayList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<DayList> GetDayListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public DayList GetDayList()
            {
                return _dataPortal.Fetch();
            }

            public DayList GetDayList(string DayName, string RoleName, string DayToken)
            {
                return _dataPortal.Fetch(DayName, RoleName, DayToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IDayDal dal,
             [Inject] IChildDataPortal<DayInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] IDayDal dal,
                   [Inject] IChildDataPortal<DayInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<DayDto> list = null;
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
        //private void Fetch(int orgadmin_Id, int Dayadmin_Id, [Inject] IDayDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.DayDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Dayadmin_Id >= 1)
        //            list = dal.FetchForDayAdmin(Dayadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<DayInfo>(item));
        //    }
        //}
    }
}