using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IUnitsDal
    {
        List<UnitsDto> Fetch();
        List<UnitsDto> FetchActive();
        UnitsDto Fetch(int id);
        List<UnitsDto> FetchForName(string Name);
        bool Exists(int id);

        void Insert(UnitsDto item);
        void Update(UnitsDto item);
        void Delete(int id);
    }
}