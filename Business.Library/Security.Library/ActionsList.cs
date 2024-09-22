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
    public class ActionsList : ReadOnlyListBase<ActionsList, ActionsInfo>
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

        private static List<ActionsDto> l;

        public class Factory
        {
            private IDataPortal<ActionsList> _dataPortal;

            public Factory(IDataPortal<ActionsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<ActionsList> GetActionsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public ActionsList GetActionsList()
            {
                return _dataPortal.Fetch();
            }

            public List<ActionsDto> GetActionsList(int Category_id)
            {
                _dataPortal.Fetch(Category_id,0);
                return l;
            }

            public ActionsList GetActionsList(string userName, string RoleName, string UserToken)
            {
                return _dataPortal.Fetch(userName, RoleName, UserToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IActionsDal dal,
             [Inject] IChildDataPortal<ActionsInfo> childDataPortal)
        {
            Fetch(0, null, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(int Category_id, string Action_Taker_name, 
            [Inject] IActionsDal dal, [Inject] IChildDataPortal<ActionsInfo> childDataPortal)
        {
            using (LoadListMode)
            {
                List<ActionsDto> list = null;
                if (Category_id >= 1 && Action_Taker_name == null)
                {
                    list = dal.FetchForCategory(Category_id);
                    l = list;
                }
                else if(Action_Taker_name != null && Category_id == 0)
                {
                    list = dal.FetchForActionTaker(Action_Taker_name);
                }
                else if (Action_Taker_name != null && Category_id != 0)
                {
                    list = dal.FetchForActionTakerAndCategory(Action_Taker_name,Category_id);
                }
                else
                    list = dal.Fetch();

                foreach (var item in list)
                    Add(childDataPortal.FetchChild(item));
            }
        }

    }
}