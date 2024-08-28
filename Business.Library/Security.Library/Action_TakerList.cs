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
    public class Action_TakerList : ReadOnlyListBase<Action_TakerList, Action_TakerInfo>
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
            private IDataPortal<Action_TakerList> _dataPortal;

            public Factory(IDataPortal<Action_TakerList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Action_TakerList> GetAction_TakerListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Action_TakerList GetAction_TakerList()
            {
                return _dataPortal.Fetch();
            }

            public Action_TakerList GetAction_TakerList(string Action_TakerName, string RoleName, string Action_TakerToken)
            {
                return _dataPortal.Fetch(Action_TakerName, RoleName, Action_TakerToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IAction_TakerDal dal,
             [Inject] IChildDataPortal<Action_TakerInfo> childDataPortal)
        {
            Fetch(null, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] IAction_TakerDal dal,
            [Inject] IChildDataPortal<Action_TakerInfo> childDataPortal)
        {
            using (LoadListMode)
            {
                List<Action_TakerDto> list = null;
                //    if (name == null)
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
        //private void Fetch(int orgadmin_Id, int Action_Takeradmin_Id, [Inject] IAction_TakerDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Action_TakerDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Action_Takeradmin_Id >= 1)
        //            list = dal.FetchForAction_TakerAdmin(Action_Takeradmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Action_TakerInfo>(item));
        //    }
        //}
    }
}