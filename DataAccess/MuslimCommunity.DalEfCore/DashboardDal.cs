using System.Linq;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class DashboardDal : IDashboardDal
  {
    private readonly SecurityDBContext db;

    public DashboardDal(SecurityDBContext context)
    {
      db = context;
        }
      /*  public DashboardDto Fetch()
        {
            return null;
        }*/

             public DashboardDto Fetch()
              {
                var result = new DashboardDto();
                result.MasjidCount = db.Users.Count();
            result.OpenMasjidCount = db.Users.Count();//.Where(r => r.Active == 1).Count();
                result.CommunityEventCount = db.UserRoles.Count();
                return result;
              }
        }
}
