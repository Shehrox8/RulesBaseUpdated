using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface INutrition_FactsDal
    {
        List<Nutrition_FactsDto> Fetch();
        Nutrition_FactsDto Fetch(int id);
        List<Nutrition_FactsDto> FetchForFood(int Food_id);
        bool Exists(int id);

        void Insert(Nutrition_FactsDto item);
        void Update(Nutrition_FactsDto item);
        void Delete(int id);
    }
}