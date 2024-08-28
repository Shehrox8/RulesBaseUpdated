using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IFieldsDal
    {
        List<FieldsDto> Fetch();
        FieldsDto Fetch(int id);

        List<FieldsDto> FetchForTableName(string Table_Name);

        bool Exists(int id);

        void Insert(FieldsDto item);
        void Update(FieldsDto item);
        void Delete(int id);
    }
}