using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IRulesDal
    {
        List<RulesDto> Fetch();
        RulesDto Fetch(int id);

        //List<RulesDto> FetchForModule_name(string Module_name);
       
        bool Exists(int id);

        void Insert(RulesDto item);
        void Update(RulesDto item);
        void Delete(int id);
    }
}