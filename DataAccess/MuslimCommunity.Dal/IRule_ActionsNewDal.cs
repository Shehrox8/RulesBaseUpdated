using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IRule_ActionsNewDal
    {
        List<Rule_ActionsNewDto> Fetch();
        List<Rule_ActionsNewDto> FetchForRule(int Rule_id);
        List<Rule_ActionsNewDto> FetchForActions(int Actions_id);
        List<Rule_ActionsNewDto> FetchForActionTaker(int Action_Taker_id);
        List<Rule_ActionsNewDto> FetchForRuleActionTaker(int Rule_id, int Actions_id, int Action_Taker_id);
        List<Rule_ActionsNewDto> FetchForRuleandActionTaker(int Rule_id, int Action_Taker_id);
        Rule_ActionsNewDto Fetch(int Rule_id, int Actions_id, int Action_Taker_id);


        bool Exists(int Rule_id, int Actions_id, int Action_Taker_id);

        void Insert(Rule_ActionsNewDto item);
        void Update(Rule_ActionsNewDto item);
        void Delete(int Rule_id, int Actions_id, int Action_Taker_id);
    }
}