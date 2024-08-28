using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IRule_Alert_ActionsDal
    {
        List<Rule_Alert_ActionsDto> Fetch();
        Rule_Alert_ActionsDto Fetch(int id);

        List<Rule_Alert_ActionsDto> FetchForRuleAlert(int RuleAlert_id);
        List<Rule_Alert_ActionsDto> FetchForAction(int Action_id);
        List<Rule_Alert_ActionsDto> FetchForRuleAlertAction(int RuleAlert_id, int Action_id);

        bool Exists(int RuleAlert_id, int Action_id);

        void Insert(Rule_Alert_ActionsDto item);
        void Update(Rule_Alert_ActionsDto item);
        void Delete(int Id);
    }
}