using Microsoft.Extensions.DependencyInjection;
using Rule.DalEfCore;
using System.Net;



using Rule.Dal;


namespace Rule.DalEfCore.Configuration
{
    /// <summary>
    /// Configuration extension methods
    /// </summary>
    public static class ConfigurationExtensions
    {
        /// <summary>
        /// Add the services for Rule.Dal that
        /// use Entity Framework
        /// </summary>
        /// <param name="services"></param>
        public static void AddSecurityDalEfCore(this IServiceCollection services)
        {
            services.AddTransient<SecurityDBContext>();

            services.AddTransient<IDashboardDal, DashboardDal>();


            services.AddTransient<IRulesDal, RulesDal>();
            services.AddTransient<IRule_ActionsDal, Rule_ActionsDal>();
            services.AddTransient<IAction_TakerDal, Action_TakerDal>();
            services.AddTransient<IModulesDal, ModulesDal>();
            services.AddTransient<IFieldsDal, FieldsDal>();
            services.AddTransient<IOperatorsDal, OperatorsDal>();
            services.AddTransient<IActionsDal, ActionsDal>();
            services.AddTransient<IRuleActions_RepoDal, RuleActions_RepoDal>();
            services.AddTransient<IRuleActions_CategoryDal, RuleActions_CategoryDal>();
            services.AddTransient<IRule_ActionsNewDal, Rule_ActionsNewDal>();
            services.AddTransient<IRule_AlertDal, Rule_AlertDal>();
            services.AddTransient<IRule_Alert_ActionsDal, Rule_Alert_ActionsDal>();
            services.AddTransient<IDiet_PlanDal, Diet_PlanDal>();
            services.AddTransient<IDiet_Plan_MealsDal, Diet_Plan_MealsDal>();
            services.AddTransient<IFood_ItemDal, Food_ItemDal>();
            services.AddTransient<ITimeDal, TimeDal>();
            services.AddTransient<IDayDal, DayDal>();
            services.AddTransient<IDay_TimeDal, Day_TimeDal>();
            services.AddTransient<IMealsDal, MealsDal>();
            services.AddTransient<IMeal_FoodItemsDal, Meal_FoodItemsDal>();
            services.AddTransient<INutrition_FactsDal, Nutrition_FactsDal>();
            services.AddTransient<IPatient_Diet_PlanDal, Patient_Diet_PlanDal>();
            services.AddTransient<IPatient_Diet_Plan_MealsDal, Patient_Diet_Plan_MealsDal>();
            services.AddTransient<IPatient_Diet_Plan_NotesDal, Patient_Diet_Plan_NotesDal>();
            services.AddTransient<ISeverityDal, SeverityDal>();



            /*
                        services.AddTransient<IMasjidDal, MasjidDal>();
                        services.AddTransient<IMasjidAdminTokenDal, MasjidAdminTokenDal>();

                        services.AddTransient<IMasjidPrayerTimesDal, MasjidPrayerTimesDal>();
                        services.AddTransient<IMasjidIqamaTimeDal, MasjidIqamaTimeDal>();
                        services.AddTransient<IYearlyIqamaTimeDal, YearlyIqamaTimeDal>();
                        services.AddTransient<IRamadanTimesDal, RamadanTimesDal>();
                        services.AddTransient<IEidTimingsDal, EidTimingsDal>();




                        services.AddTransient<ICommunityEventDal, CommunityEventDal>();


                        services.AddTransient<IOrganizationDal, OrganizationDal>();
                        services.AddTransient<IOrgAdminTokenDal, OrgAdminTokenDal>();


                        services.AddTransient<IAssignmentOrgAdminsDal, AssignmentOrgAdminsDal>();
                        services.AddTransient<IAssignmentMasjidAdminsDal, AssignmentMasjidAdminsDal>();
                        services.AddTransient<IEndUserEventsDal, EndUserEventsDal>();
                        services.AddTransient<IEndUserMasjidsDal, EndUserMasjidsDal>();

                        services.AddTransient<IPatientDal, PatientDal>();

                        services.AddTransient<Chat_User_StatusDal>();
                        services.AddTransient<Chat_ListDal>();



                        services.AddTransient<IRSSFeedDal, RSSFeedDal>();
                        services.AddTransient<IAccommodationTypeDal, AccommodationTypeDal>();
                        services.AddTransient<IAccommodationAgreementDal, AccommodationAgreementDal>();
                        services.AddTransient<IAccommodationAmenitiesDal, AccommodationAmenitiesDal>();
                        services.AddTransient<IAccommodationPostingDal, AccommodationPostingDal>();
                        services.AddTransient<IAccommodationPostingAmenitiesDal, AccommodationPostingAmenitiesDal>();
                        services.AddTransient<IRssFeedChangeHistoryDal, RssFeedChangeHistoryDal>();
                        services.AddTransient<IJummaTimingsDal, JummaTimingsDal>();
                        services.AddTransient<IPostingImagesDal, PostingImagesDal>();
                        services.AddTransient<IEventImagesDal, EventImagesDal>();

                        services.AddTransient<IEndUserEventsFavDal, EndUserEventsFavDal>();
                        services.AddTransient<IEndUserEventSpeakersDal, EndUserEventSpeakersDal>();
                        services.AddTransient<IStudentDal, StudentDal>();
                        services.AddTransient<IGradeDal, GradeDal>();
                        services.AddTransient<ITermDal, TermDal>();
                        services.AddTransient<IParentTypeDal, ParentTypeDal>();
                        services.AddTransient<IEmployeeDal, EmployeeDal>();
                        services.AddTransient<IEmployeeTypeDal, EmployeeTypeDal>();
                        services.AddTransient<IAdmissionDal, AdmissionDal>();
                        services.AddTransient<ITeacherDal, TeacherDal>();
                        services.AddTransient<IFamilyDal, FamilyDal>();
                        services.AddTransient<IFamilyRelationDal, FamilyRelationDal>();
                        services.AddTransient<ISchoolDal, SchoolDal>();
                        //services.AddTransient<IGenerateCodeMasjidDal, GenerateCodeMasjidDal>();
                        //services.AddTransient<IGenerateCodeOrgDal, GenerateCodeOrgDal>();
                        //services.AddTransient<IMasjidAdminPendingDal, MasjidAdminPendingDal>();
                        //services.AddTransient<IMasjidSuperAdminDal, MasjidSuperAdminDal>();

                        services.AddTransient<ICoursesDal, CoursesDal>();
                        services.AddTransient<ICourseTypeDal, CourseTypeDal>();
                        services.AddTransient<ICourseCatogaryDal, CourseCatogaryDal>();


                        services.AddTransient<IAssignmentStudentCoursesDal, AssignmentStudentCoursesDal>();
                        services.AddTransient<IExamDal, ExamDal>();
                        services.AddTransient<IExamTypeDal, ExamTypeDal>();



                        services.AddTransient<ISectionDal, SectionDal>();
                        services.AddTransient<IRoomDal, RoomDal>();
                        services.AddTransient<ITimeSlotDal, TimeSlotDal>();
                        services.AddTransient<ICurrentTermDal, CurrentTermDal>();
                        services.AddTransient<ITermSectionCourseDal, TermSectionCourseDal>();
                        services.AddTransient<ITscStudentDal, TscStudentDal>();
                        services.AddTransient<ITscTeacherDal, TscTeacherDal>();
                        services.AddTransient<ITscTeacherDal, TscTeacherDal>();
                        services.AddTransient<IAttandenceDal, AttandenceDal>();

                        services.AddTransient<IEndUserPostingsDal, EndUserPostingsDal>();
                        services.AddTransient<IEndUserReminderDal, EndUserReminderDal>();


                        services.AddTransient<IChat_SubjectDal, Chat_SubjectDal>();
                        services.AddTransient<IChat_User_MessageDal, Chat_User_MessageDal>();
                        services.AddTransient<IChat_UserDal, Chat_UserDal>();
                        //services.AddTransient<ClsAzanApi, ClsAzanApi>();

                        // services.AddTransient<ICredentials>();


                        //Score Related
                        services.AddTransient<IScore_CategoryDal, Score_CategoryDal>();
                        services.AddTransient<IScore_Term_Course_Cat_AssessDal, Score_Term_Course_Cat_AssessDal>();
                        services.AddTransient<IScore_Term_Course_Cat_AssTypeDal, Score_Term_Course_Cat_AssTypeDal>();
                        services.AddTransient<IScore_UnitDal, Score_UnitDal>();
                        //end of Score Related


                        //Chat Firebase Start
                        services.AddTransient<IChat_User_StatusDal, Chat_User_StatusDal>();
                        services.AddTransient<IChat_ListDal, Chat_ListDal>();
                        services.AddTransient<IChat_MessageDal, Chat_MessageDal>();
                        //Chat Firebase End


                        //Job start
                        services.AddTransient<IJob_PostingDal, Job_PostingDal>();
                        services.AddTransient<IJob_ApplicationDal, Job_ApplicationDal>();
                        //Job End


                        */































        }
    }
}
