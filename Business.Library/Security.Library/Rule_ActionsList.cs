using System;
using System.Linq;
using Csla;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csla.Server;
using Rule.Dal;
using Rule.DalEfCore;

namespace Rule.Library
{
    [Serializable()]
    public class Rule_ActionsList : ReadOnlyListBase<Rule_ActionsList, Rule_ActionsInfo>
    {
        public void RemoveChild(int id )
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Id == id).FirstOrDefault();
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

        private static List<Rule_ActionsDto> l;

        public class Factory
        {
            private IDataPortal<Rule_ActionsList> _dataPortal;

            public Factory(IDataPortal<Rule_ActionsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Rule_ActionsList> GetRule_ActionsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Rule_ActionsList GetRule_ActionsList()
            {
                return _dataPortal.Fetch();
            }

            public List<Rule_ActionsDto> GetRule_ActionsList(int Rule_id)
            {
                _dataPortal.Fetch(Rule_id,0);
                return l;
            }

            public Rule_ActionsList GetRule_ActionsList(string userName, string RoleName, string UserToken)
            {
                return _dataPortal.Fetch(userName, RoleName, UserToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IRule_ActionsDal dal,
             [Inject] IChildDataPortal<Rule_ActionsInfo> childDataPortal)
        {
            Fetch(0, 0, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(int Rule_id, int Action_Taker_id, 
            [Inject] IRule_ActionsDal dal, [Inject] IChildDataPortal<Rule_ActionsInfo> childDataPortal)
        {
            using (LoadListMode)
            {
                List<Rule_ActionsDto> list = null;
                if (Rule_id >= 1 && Action_Taker_id >= 1)
                {
                    list = dal.FetchForCareTeam(Rule_id, Action_Taker_id);
                   
                }
                else if (Rule_id >= 1 && Action_Taker_id == 0)
                {
                    list = dal.FetchForRule(Rule_id);
                    l = list;
                }
                else if (Rule_id == 0 && Action_Taker_id >= 1)
                {
                    list = dal.FetchForCareTeam(Action_Taker_id);
                    
                }
                else
                    list = dal.Fetch();

                foreach (var item in list)
                    Add(childDataPortal.FetchChild(item));
            }
        }

        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Useradmin_Id, [Inject] IUserDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Rule_ActionsDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Useradmin_Id >= 1)
        //            list = dal.FetchForUserAdmin(Useradmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Rule_ActionsInfo>(item));
        //    }
        //}
    }
}