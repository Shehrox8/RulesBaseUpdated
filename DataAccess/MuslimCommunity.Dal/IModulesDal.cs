using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IModulesDal
    {
        List<ModulesDto> Fetch();
        ModulesDto Fetch(int id);

        List<ModulesDto> FetchForName(string Table_Name);

        bool Exists(int id);

        void Insert(ModulesDto item);
        void Update(ModulesDto item);
        void Delete(int id);
    }
}