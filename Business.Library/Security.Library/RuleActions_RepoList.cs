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
    public class RuleActions_RepoList : ReadOnlyListBase<RuleActions_RepoList, RuleActions_RepoInfo>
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

        private static List<RuleActions_RepoDto> l;

        public class Factory
        {
            private IDataPortal<RuleActions_RepoList> _dataPortal;

            public Factory(IDataPortal<RuleActions_RepoList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<RuleActions_RepoList> GetRuleActions_RepoListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public RuleActions_RepoList GetRuleActions_RepoList()
            {
                return _dataPortal.Fetch();
            }

            public List<RuleActions_RepoDto> GetRuleActions_RepoList(int Category_id)
            {
                _dataPortal.Fetch(Category_id,0);
                return l;
            }

            public RuleActions_RepoList GetRuleActions_RepoList(string userName, string RoleName, string UserToken)
            {
                return _dataPortal.Fetch(userName, RoleName, UserToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IRuleActions_RepoDal dal,
             [Inject] IChildDataPortal<RuleActions_RepoInfo> childDataPortal)
        {
            Fetch(0, 0, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(int Category_id, int Action_Taker_id, 
            [Inject] IRuleActions_RepoDal dal, [Inject] IChildDataPortal<RuleActions_RepoInfo> childDataPortal)
        {
            using (LoadListMode)
            {
                List<RuleActions_RepoDto> list = null;

                foreach (var item in list)
                    Add(childDataPortal.FetchChild(item));
            }
        }

        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Useradmin_Id, [Inject] IUserDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.RuleActions_RepoDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Useradmin_Id >= 1)
        //            list = dal.FetchForUserAdmin(Useradmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<RuleActions_RepoInfo>(item));
        //    }
        //}
    }
}