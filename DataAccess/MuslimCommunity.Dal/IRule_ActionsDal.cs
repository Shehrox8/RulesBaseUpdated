using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IRule_ActionsDal
    {
        List<Rule_ActionsDto> Fetch();
        Rule_ActionsDto Fetch(int id);

        List<Rule_ActionsDto> FetchForRule(int Rule_id);
        List<Rule_ActionsDto> FetchForCareTeam(int Action_Taker_id);
        List<Rule_ActionsDto> FetchForCareTeam(int Rule_id, int Action_Taker_id);

        bool Exists(int id);

        void Insert(Rule_ActionsDto item);
        void Update(Rule_ActionsDto item);
        void Delete(int id);
    }
}