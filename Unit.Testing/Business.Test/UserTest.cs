using Csla;
using Academic.Library.Security;
using Academic.Dal;
using Academic.Dal.Security;
using Microsoft.EntityFrameworkCore;
using Academic.DalEfCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Csla.Rules.CommonRules;


namespace BOTest
{

    public class UserTestData : UserDto
{

       /* public UserDto GetUser() { 
            
            UserDto u= new UserDto(); 
            u.First_Name = "Test First";
            u.Last_Name = "Test Last";
            u.Email = "email1";

            return u;
        
        }
    public IEnumerator<UserDto[]> GetEnumerator()
    {
        yield return new UserDto[] {"","" };
        yield return new object[] { -4, -6, -10 };
        yield return new object[] { -2, 2, 0 };
        yield return new object[] { int.MinValue, -1, int.MaxValue };
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();*/
}
    public class UserTest : IClassFixture<ContainerFixture>//:   IClassFixture
                                                           //  <IDataPortal<UserEdit>>
    {

        private ServiceProvider _serviceProvider;

        public UserTest(ContainerFixture fixture)
        {
            _serviceProvider = fixture.ServiceProvider;
        }

        // private IDataPortal<UserEdit> _dataPortalEdit;
        //    private IDataPortal<UserList> _dataPortalList;

        /*   public UserTest(IDataPortal<UserEdit> dataPortalEdit//,
        //       IDataPortal<UserList> dataPortalList
              ) {
              _dataPortalEdit = dataPortalEdit;
        //      _dataPortalList = dataPortalList;


          }*/



        [Fact]

        public async void AddUser()
        {
            var _dataPortalEdit1 = _serviceProvider.GetService<UserEdit>();
            var _dataPortalEdit = _serviceProvider.GetService<IDataPortal<UserEdit>>();

            


            using (var context = new AcademicDBContext(DbOptionsFactory.DbContextOptions))
            {

              var data = await _dataPortalEdit.CreateAsync();

               data.First_Name = "Test First";
               data.Last_Name = "Test Last";
                data.Email = "email1";
                data.Password = "test";
                data.UserName = "test";

          
                // access db here
                var result = await data.SaveAsync();


                Assert.NotNull(result);

                Assert.Equal("Test First", result.First_Name);
            }


        }


        [Fact]

        public async void ViewUser()
        {

        }
        }
    }