using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IDayDal
    {
        List<DayDto> Fetch();
        DayDto Fetch(int id);
        List<DayDto> FetchForName(string Name);
        bool Exists(int id);

        void Insert(DayDto item);
        void Update(DayDto item);
        void Delete(int id);
    }
}