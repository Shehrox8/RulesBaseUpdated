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
    public class Day_TimeList : ReadOnlyListBase<Day_TimeList, Day_TimeInfo>
    {
        public void RemoveChild(int Time_id, int Day_id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Time_id == Time_id && r.Day_id == Day_id).FirstOrDefault();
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
            private IDataPortal<Day_TimeList> _dataPortal;

            public Factory(IDataPortal<Day_TimeList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Day_TimeList> GetDay_TimeListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Day_TimeList GetDay_TimeList()
            {
                return _dataPortal.Fetch();
            }

            public Day_TimeList GetDay_TimeList(string Day_TimeName, string RoleName, string Day_TimeToken)
            {
                return _dataPortal.Fetch(Day_TimeName, RoleName, Day_TimeToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IDay_TimeDal dal,
             [Inject] IChildDataPortal<Day_TimeInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(0, 0, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(int Time_id, int Day_id, [Inject] IDay_TimeDal dal,
            [Inject] IChildDataPortal<Day_TimeInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Day_Meal_TimeDto> list = null;
                //    if (Name == null)
                if (Time_id != 0 && Day_id == 0) 
                    list = dal.FetchForTime(Time_id);

                else if (Time_id == 0 && Day_id != 0)
                    list = dal.FetchForDay(Day_id);

                else if (Time_id != 0 && Day_id != 0)
                    list = dal.FetchForDayTime(Time_id, Day_id);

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
        //private void Fetch(int orgadmin_Id, int Day_Timeadmin_Id, [Inject] IDay_TimeDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Day_Meal_TimeDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Day_Timeadmin_Id >= 1)
        //            list = dal.FetchForDay_TimeAdmin(Day_Timeadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Day_TimeInfo>(item));
        //    }
        //}
    }
}