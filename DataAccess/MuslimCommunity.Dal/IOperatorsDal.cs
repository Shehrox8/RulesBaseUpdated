using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IOperatorsDal
    {
        List<OperatorsDto> Fetch();

        List<OperatorsDto> FetchForDataType(string dataType);

        OperatorsDto Fetch(int id);

        bool Exists(int id);

        void Insert(OperatorsDto item);
        void Update(OperatorsDto item);
        void Delete(int id);
    }
}