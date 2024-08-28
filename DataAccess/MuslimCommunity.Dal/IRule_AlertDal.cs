using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IRule_AlertDal
    {
        List<Rule_AlertDto> Fetch();
        Rule_AlertDto Fetch(int id);

        List<Rule_AlertDto> FetchForRule(int Rule_id);
        List<Rule_AlertDto> FetchForCareTeam(int Receiver_id);
        List<Rule_AlertDto> FetchForCareTeamRuleId(int Rule_id, int Receiver_id);

        bool Exists(int id);

        void Insert(Rule_AlertDto item);
        void Update(Rule_AlertDto item);
        void Delete(int id);
    }
}