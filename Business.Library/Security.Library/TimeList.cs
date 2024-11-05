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
    public class TimeList : ReadOnlyListBase<TimeList, TimeInfo>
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
            private IDataPortal<TimeList> _dataPortal;

            public Factory(IDataPortal<TimeList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<TimeList> GetTimeListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public TimeList GetTimeList()
            {
                return _dataPortal.Fetch();
            }

            public TimeList GetTimeList(string TimeName, string RoleName, string TimeToken)
            {
                return _dataPortal.Fetch(TimeName, RoleName, TimeToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] ITimeDal dal,
             [Inject] IChildDataPortal<TimeInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] ITimeDal dal,
                   [Inject] IChildDataPortal<TimeInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Meal_TimeDto> list = null;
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
        //private void Fetch(int orgadmin_Id, int Timeadmin_Id, [Inject] ITimeDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Meal_TimeDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Timeadmin_Id >= 1)
        //            list = dal.FetchForTimeAdmin(Timeadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<TimeInfo>(item));
        //    }
        //}
    }
}