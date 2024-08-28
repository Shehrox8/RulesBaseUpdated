using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IRuleActions_RepoDal
    {
        List<RuleActions_RepoDto> Fetch();
        RuleActions_RepoDto Fetch(int id);


        bool Exists(int id);

        void Insert(RuleActions_RepoDto item);
        void Update(RuleActions_RepoDto item);
        void Delete(int id);
    }
}