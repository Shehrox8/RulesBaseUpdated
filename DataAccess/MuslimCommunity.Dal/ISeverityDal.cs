using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface ISeverityDal
    {
        List<SeverityDto> Fetch();
        List<SeverityDto> FetchActive();
        SeverityDto Fetch(int id);
        List<SeverityDto> FetchForName(string Name);
        bool Exists(int id);

        void Insert(SeverityDto item);
        void Update(SeverityDto item);
        void Delete(int id);
    }
}