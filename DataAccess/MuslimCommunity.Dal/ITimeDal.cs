using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface ITimeDal
    {
        List<TimeDto> Fetch();
        TimeDto Fetch(int id);
        List<TimeDto> FetchForName(string Name);
        bool Exists(int id);

        void Insert(TimeDto item);
        void Update(TimeDto item);
        void Delete(int id);
    }
}