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
    public class Rule_AlertList : ReadOnlyListBase<Rule_AlertList, Rule_AlertInfo>
    {
        public void RemoveChild(int id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Id == id ).FirstOrDefault();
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
            private IDataPortal<Rule_AlertList> _dataPortal;

            public Factory(IDataPortal<Rule_AlertList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Rule_AlertList> GetRule_AlertListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Rule_AlertList GetRule_AlertList()
            {
                return _dataPortal.Fetch();
            }

        
        }

        [Fetch]
        private void Fetch([Inject] IRule_AlertDal dal,
             [Inject] IChildDataPortal<Rule_AlertInfo> childDataPortal, 
             [Inject] IDataPortal<Rule_Alert_ActionsList> childDataPortalActions)
        {
            Fetch(0, 0, dal, childDataPortal, childDataPortalActions);
        }

        [Fetch]
        private void Fetch(int Rule_id,  int receiver_Id, [Inject] IRule_AlertDal dal,
            [Inject] IChildDataPortal<Rule_AlertInfo> childDataPortal,
            [Inject] IDataPortal<Rule_Alert_ActionsList> childDataPortalActions)
        {

            using (LoadListMode)
            {
                List<Rule_AlertDto> list = null;
                //    if (Name == null)
                if (Rule_id != 0 &&  receiver_Id == 0) 
                    list = dal.FetchForRule(Rule_id);

                else if (Rule_id == 0 && receiver_Id != 0)
                    list = dal.FetchForCareTeam(receiver_Id);


                else if (Rule_id != 0 && receiver_Id != 0)
                    list = dal.FetchForCareTeamRuleId(Rule_id,  receiver_Id);

                else
                    list = dal.Fetch();


                foreach (var item in list)
                {
                    Rule_Alert_ActionsList.Factory o = new Rule_Alert_ActionsList.Factory(childDataPortalActions);

                    List<Rule_Alert_ActionsDto> list2 = o.GetRule_Alert_ActionsListForRuleId(item.Id);
                    item.Rule_Alert_Actions = list2;
                    Add(childDataPortal.FetchChild(item));
                }
                
            }
        }

    }
}