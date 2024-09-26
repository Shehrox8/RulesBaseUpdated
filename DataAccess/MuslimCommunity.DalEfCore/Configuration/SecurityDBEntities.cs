using Csla;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.VisualBasic;
using Rule.DalEfCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Reflection.Metadata;
using System.Threading;
using System.Threading.Tasks;


namespace Rule.DalEfCore.Configuration
{
    public class SecurityDBContext : DbContext
    {
        public SecurityDBContext(DbContextOptions<SecurityDBContext> options)
            : base(options)
        {
        }

        // public DbSet<Project> Projects { get; set; }
        //public DbSet<Resource> Resources { get; set; }
        public DbSet<Role> Roles { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<UserRoles> UserRoles { get; set; }
        public DbSet<CodeBook> CodeBook { get; set; }

        public DbSet<TableRights> TableRights { get; set; }
        public DbSet<TableList> TableList { get; set; }

        public DbSet<Ticket> Ticket { get; set; }
        public DbSet<Control> Control { get; set; }

        public DbSet<vu_user_Tablerights> vu_user_Tablerights { get; set; }
        public DbSet<TicketDocuments> TicketDocuments { get; set; }
        public DbSet<TicketNotes> TicketNotes { get; set; }
        public DbSet<Rules> Rules { get; set; }
        public DbSet<Rule_Actions> Rule_Actions { get; set; }
        public DbSet<Action_Taker> Action_Taker { get; set; }
        public DbSet<Modules> Modules { get; set; }
        public DbSet<Fields> Fields { get; set; }
        public DbSet<Operators> Operators { get; set; }
        public DbSet<Actions> Actions { get; set; }
        public DbSet<RuleActions_Repo> RuleActions_Repo { get; set; }
        public DbSet<RuleActions_Category> RuleActions_Category { get; set; }
        public DbSet<Rule_ActionsNew> Rule_ActionsNew { get; set; }
        public DbSet<Rule_Alert> Rule_Alert { get; set; }
        public DbSet<Rule_Alert_Actions> Rule_Alert_Actions { get; set; }
        public DbSet<Diet_Plan> Diet_Plan { get; set; }
        public DbSet<Diet_Plan_Meals> Diet_Plan_Meals { get; set; }
        public DbSet<Food_Item> Food_Item { get; set; }
        public DbSet<Time> Time { get; set; }
        public DbSet<Day> Day { get; set; }
        public DbSet<Day_Time> Day_Time { get; set; }
        public DbSet<Meals> Meals { get; set; }
        public DbSet<Meal_FoodItems> Meal_FoodItems { get; set; }
        public DbSet<Nutrition_Facts> Nutrition_Facts { get; set; }
        public DbSet<Patient_Diet_Plan> Patient_Diet_Plan { get; set; }
        public DbSet<Patient_Diet_Plan_Meals> Patient_Diet_Plan_Meals { get; set; }
        public DbSet<Patient_Diet_Plan_Notes> Patient_Diet_Plan_Notes { get; set; }
        public DbSet<Severity> Severity { get; set; }

        /* public DbSet<Organization> Organization { get; set; }
         public DbSet<OrgAdminToken> OrgAdminToken { get; set; }
         public DbSet<MasjidAdminToken> MasjidAdminToken { get; set; }
         public DbSet<Template> Template { get; set; }

         public DbSet<Template_Category> Template_Category { get; set; }
         public DbSet<template_domain> template_domain { get; set; }

         public DbSet<Patient> Patient { get; set; }


         public DbSet<Masjid> Masjid { get; set; }
         public DbSet<MasjidPrayerTimes> MasjidPrayerTimes { get; set; }

         public DbSet<YearlyIqamaTime> YearlyIqamaTime { get; set; }

         public DbSet<RamadanTimes> RamadanTimes { get; set; }

         public DbSet<CommunityEvent> CommunityEvent { get; set; }
         public DbSet<EndUserReminder> EndUserReminder { get; set; }
         public DbSet<MasjidIqamaTime> MasjidIqamaTime { get; set; }
      

        public DbSet<OrgAdmins> OrgAdmins { get; set; }
        public DbSet<MasjidAdmins> MasjidAdmins { get; set; }

        public DbSet<EndUserEvents> EndUserEvents { get; set; }
        public DbSet<EndUserMasjids> EndUserMasjids { get; set; }
        public DbSet<RSSFeed> RSSFeed { get; set; }
        public DbSet<AccommodationType> AccommodationType { get; set; }
        public DbSet<AccommodationAmenities> AccommodationAmenities { get; set; }
        public DbSet<AccommodationAgreement> AccommodationAgreement { get; set; }
        public DbSet<AccommodationPosting> AccommodationPosting { get; set; }
        public DbSet<AccommodationPostingAmenities> AccommodationPostingAmenities { get; set; }
        public DbSet<EidTimings> EidTimings { get; set; }
        public DbSet<RssFeedChangeHistory> RssFeedChangeHistory { get; set; }
        public DbSet<JummaTimings> JummaTimings { get; set; }
        public DbSet<PostingImages> PostingImages { get; set; }
        public DbSet<EventImages> EventImages { get; set; }

        public DbSet<EndUserEventsFav> EndUserEventsFav { get; set; }
        public DbSet<EndUserEventSpeakers> EndUserEventSpeakers { get; set; }
        public DbSet<EndUserPostings> EndUserPostings { get; set; }

        public DbSet<Student> Student { get; set; }
        public DbSet<Grade> Grade { get; set; }
        public DbSet<Term> Term { get; set; }
        public DbSet<parent> parent { get; set; }
        public DbSet<ParentType> ParentType { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<EmployeeType> EmployeeType { get; set; }
        public DbSet<Admission> Admission { get; set; }
        public DbSet<Teacher> Teacher { get; set; }
        public DbSet<Family> Family { get; set; }
        public DbSet<FamilyRelation> FamilyRelation { get; set; }
        public DbSet<School> School { get; set; }
        //public DbSet<GenerateCodeMasjid> GenerateCodeMasjid { get; set; }
        //public DbSet<GenerateCodeOrg> GenerateCodeOrg { get; set; }
        //public DbSet<MasjidAdminPending> MasjidAdminPending { get; set; }
        //public DbSet<MasjidSuperAdmin> MasjidSuperAdmin { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<StudentCourses> StudentCourses { get; set; }
        public DbSet<CourseType> CourseType { get; set; }
        public DbSet<CourseCatogary> CourseCatogary { get; set; }
        public DbSet<Exam> Exam { get; set; }
        public DbSet<ExamType> ExamType { get; set; }
       
        public DbSet<Section> Section { get; set; }
        public DbSet<Score_Category> Score_Category { get; set; }
        public DbSet<Score_Unit> Score_Unit { get; set; }
        public DbSet<Score_Term_Course_Cat_AssType> Score_Term_Course_Cat_AssType { get; set; }
        public DbSet<Score_Term_Course_Cat_Assess> Score_Term_Course_Cat_Assess { get; set; }



        public DbSet<Room> Room { get; set; }
        public DbSet<TimeSlot> TimeSlot { get; set; }
        public DbSet<CurrentTerm> CurrentTerm { get; set; }
        public DbSet<TermSectionCourse> TermSectionCourse { get; set; }
        public DbSet<TscStudent> TscStudent { get; set; }
        public DbSet<TscTeacher> TscTeacher { get; set; }
        public DbSet<Attandence> Attandence { get; set; }
        
        public DbSet<vu_iqamatime_rss> vu_iqamatime_rss { get; set; }
        public DbSet<Vu_YearlyIqamaTime> Vu_YearlyIqamaTime { get; set; }




   






        //Chat

        public DbSet<Chat_Subject> Chat_Subject { get; set; }
        public DbSet<Chat_User_Message> Chat_User_Message { get; set; }
        public DbSet<Chat_User> Chat_User { get; set; }


        //End of Chat


        //Job 
        public DbSet<JobPosting> JobPosting { get; set; }
        public DbSet<JobApplication> JobApplication { get; set; }

        //End of Job


        */

        //public DbSet<Ticket> Ticket { get; set; }





























        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(GlobalVariable.Default_Schema);
            modelBuilder.Entity<User>().Property(c => c.AptNo)
    .UseCollation("SQL_Latin1_General_CP1_CI_AS");


            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


            modelBuilder.Entity<UserRoles>()
           .HasKey(o => new { o.User_Id, o.Role_Id })
           .HasName("PK_UserRoles");

            modelBuilder.Entity<TableRights>()
      .HasKey(o => new { o.Table_name, o.Role_Name })
      .HasName("PK_TableRights");

            modelBuilder.Entity<vu_user_Tablerights>()
    .HasKey(o => new { o.Table_Name, o.User_Name, o.Role_Name })
    .HasName("PK_Vu_Users_TableRights");

            modelBuilder.Entity<Rule_ActionsNew>()
   .HasKey(o => new { o.Rule_id, o.Actions_id, o.ActionTaker_id })
   .HasName("PK_Rule_ActionsNew");

            modelBuilder.Entity<Diet_Plan_Meals>()
  .HasKey(o => new { o.Diet_Plan_id, o.Meal_id, o.Time_id,o.Day_id })
  .HasName("PK_Diet_Plan_Meals");
            /*  modelBuilder.Entity<OrgAdmins>()
                .HasKey(o => new { o.Org_Id, o.User_Id })
                .HasName("Pk_OrgAdmins");

              modelBuilder.Entity<OrgAdminToken>()
                .HasKey(o => new { o.Org_Id, o.AdminToken })
                .HasName("Pk_OrgAdminToken");

              modelBuilder.Entity<MasjidAdminToken>()
             .HasKey(o => new { o.Masjid_Id, o.AdminToken })
             .HasName("Pk_MasjidAdminToken");

              modelBuilder.Entity<MasjidAdmins>()
              .HasKey(o => new { o.Masjid_Id, o.User_Id })
              .HasName("Pk_MasjidAdmins");




              modelBuilder.Entity<EndUserEvents>()
              .HasKey(o => new { o.User_Id, o.Event_Id })
              .HasName("PK_UserEvents");



              modelBuilder.Entity<EndUserEventsFav>()
             .HasKey(o => new { o.User_Id, o.Event_Id })
             .HasName("PK_UserEventsFav");

              modelBuilder.Entity<EndUserPostings>()
             .HasKey(o => new { o.UserId, o.PostingId })
             .HasName("PK_UserPostings");


              modelBuilder.Entity<EndUserMasjids>()
              .HasKey(o => new { o.UserId, o.MasjidId })
              .HasName("PK_UserMasjids");


              modelBuilder.Entity<AccommodationPostingAmenities>()
         .HasKey(o => new { o.Posting_Id, o.Amenities_Id })
         .HasName("PK_AccommodationPostingAmenities");





              modelBuilder.Entity<StudentCourses>()
             .HasKey(o => new { o.Student_id, o.Course_id })
             .HasName("PK_StudentCourses");


              modelBuilder.Entity<TscStudent>()
         .HasKey(o => new { o.Student_id, o.Tsc_Id })
         .HasName("PK_TermCourseSection");

              modelBuilder.Entity<TscTeacher>()
         .HasKey(o => new { o.Teacher_Id, o.Tsc_Id })
         .HasName("PK_TermCourseSection");



              modelBuilder.Entity<Chat_User>()
        .HasKey(o => new { o.Chat_Message_Id, o.Message_Receiver_Id })
        .HasName("PK_ChatUser");

              modelBuilder.Entity<Score_Term_Course_Cat_AssType>()
       .HasKey(o => new { o.Term_Id, o.Course_Id, o.Section_Id, o.Category_Id })
       .HasName("PK_Score_Term_Course_Cat_AssType");

              modelBuilder.Entity<Score_Term_Course_Cat_Assess>()
       .HasKey(o => new { o.Term_Id, o.Course_Id, o.Section_Id, o.Category_Id, o.Unit_Id, o.Student_Id })
       .HasName("PK_Score_Term_Course_Cat_Assess");

              modelBuilder
          .Entity<vu_iqamatime_rss>()
          .ToView(nameof(vu_iqamatime_rss))
          .HasKey(t => t.MasjidId);

              modelBuilder
     .Entity<Vu_YearlyIqamaTime>()
     .ToView(nameof(Vu_YearlyIqamaTime))
     .HasKey(t => t.MasjidId);*/





        }



        //  protected override void OnConfiguring(DbContextOptionsBuilder options)
        //  => options.UseSqlServer("Data Source=(DESKTOP-VQSI0MB\\MSSQLSERVER01)\\MSSQLLocalDB;AttachDbFilename=D:\\applictions\\WebDesigner\\csla-5.3.2\\Samples\\TableRightsTracker\\TableRightsTracker.AppServerCore\\PTracker.mdf;Integrated Security=True;Connect Timeout=30");

        // protected override void OnConfiguring(DbContextOptionsBuilder options)
        //      => options.UseSqlServer("Data Source =DESKTOP-VQSI0MB\\MSSQLSERVER01; Initial Catalog =SecurityDB; Integrated Security = FALSE; User ID =test; password=test");


        // protected override void OnConfiguring(DbContextOptionsBuilder options)
        //    => options.UseSqlServer("workstation id=DESKTOP-VQSI0MB\\MSSQLSERVER01;packet size=4096;user id=sparacha_SQLLogin_1;pwd=ogtq8vxvm7;data source=DESKTOP-VQSI0MB\\MSSQLSERVER01;persist security info=False;initial catalog=SecurityDB");

        // protected override void OnConfiguring(DbContextOptionsBuilder options)
        // => options.UseSqlServer("workstation id=SecurityDB.mssql.somee.com;packet size=4096;user id=sparacha_SQLLogin_1;pwd=ogtq8vxvm7;data source=SecurityDB.mssql.somee.com;persist security info=False;initial catalog=SecurityDB");

        /************************Database as local*********************************/
            //protected override void OnConfiguring(DbContextOptionsBuilder options)
            //  => options.UseMySQL("server=localhost;database=7997_Securitydb;user=root;password=Test*1234");
            //  protected override void OnConfiguring(DbContextOptionsBuilder options)
            //   => options.UseMySQL("server=communitysite.ddns.net;database=7997_Securitydb;user=root;password=Test*1234");


            //    protected override void OnConfiguring(DbContextOptionsBuilder options)
            //    => options.UseMySQL("server=mysql8.websitelive.net;database=7997_Securitydb;user=7997_communityMySQL;password=Test*1234567");


        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            OnBeforeSaving();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override async Task<int> SaveChangesAsync(
           bool acceptAllChangesOnSuccess,
           CancellationToken cancellationToken = default
        )
        {
            OnBeforeSaving();
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess,
                          cancellationToken);
        }

        private void OnBeforeSaving()
        {
            var entries = ChangeTracker.Entries();
            var utcNow = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                // for entities that inherit from BaseEntity,
                // set UpdatedOn / CreatedOn appropriately
                if (entry.Entity is BaseEntity trackable)
                {
                    switch (entry.State)
                    {
                        case EntityState.Modified:
                            // set the updated date to "now"
                            trackable.Modified_Dt = utcNow;
                            trackable.Modified_By = GlobalVariable.UserName;
                            // mark property as "don't touch"
                            // we don't want to update on a Modify operation
                            entry.Property("Entry_Dt").IsModified = false;
                            break;

                        case EntityState.Added:
                            // set both updated and created date to "now"
                            trackable.Entry_Dt = utcNow;
                            trackable.Modified_Dt = utcNow;
                            trackable.Entered_By = GlobalVariable.UserName;
                            trackable.Modified_By = GlobalVariable.UserName;
                            break;
                    }
                }
            }
        }










    }




    public class BaseEntity
    {
        public DateTime? Entry_Dt { get; set; }
        public DateTime? Modified_Dt { get; set; }

        public string? Entered_By { get; set; }

        public string? Modified_By { get; set; }
    }

    public class User : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterUserName { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }

        public int? Default_Role_Id { get; set; }
        public string? Invitation_Code { get; set; }
        //public int? org_id { get; set; }
        //public int? masjid_id { get; set; }
        public string? First_Name { get; set; }
        public string? Middle_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Phone { get; set; }
        public string? Street_No { get; set; }
        public string? StreetName { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public string? DOB { get; set; }
        public string? HomePhone { get; set; }
        public string? WorkPhone { get; set; }
        public string? StreetAddress { get; set; }
        public string? AptNo { get; set; }
        public string? FacebookProfile { get; set; }
        public string? About { get; set; }
        public int IsForwardAllowed { get; set; }
        public int GroupRequest { get; set; }
        public int AllowGroupJoin { get; set; }

        public string? UserToken { get; set; }
        public string? Public_Name { get; set; }

        public int? Active { get; set; }
        public string? ImageLink { get; set; }
        public string? Default_Schema { get; set; }
    }


    public class Role : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Role_Name { get; set; }

        public string Role_Type { get; set; }
        public string Default_Schema { get; set; }
        // [Timestamp]
        //public byte[] LastChanged { get; set; }
    }


    public class UserRoles : BaseEntity
    {

        public int User_Id { get; set; }

        public int Role_Id { get; set; }



        //  [Timestamp]
        // public byte[] LastChanged { get; set; }
    }


    public class CodeBook : BaseEntity
    {

        [Key]
        public int Id { get; set; }
        public string? Code_Name { get; set; }
        public string? Code_Value { get; set; }
        public string? Display_Value { get; set; }
        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
        public string? Table_Name { get; set; }
        public int? Code_IntValue { get; set; }
        public string? Default_Schema { get; set; }
        public string? DisplayWhen { get; set; }

    }

    public class TableRights : BaseEntity
    {
        public string Table_name { get; set; }
        public string Role_Name { get; set; }
        public int CanView { get; set; }
        public int CanDelete { get; set; }
        public int CanEdit { get; set; }
        public int CanAdd { get; set; }
        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
        public string? Default_Schema { get; set; }



    }
    public class TableList : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public string Description { get; set; }

        public string Table_name { get; set; }

        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
    }

    public class Ticket : BaseEntity
    {
        [Key]

        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Module_Name { get; set; }
        public string SubModule_Name { get; set; }
        public string? Type { get; set; }
        public string? Priority { get; set; }
        public string? Assigned_To { get; set; }
        public string? Developer_Remarks { get; set; }
        public DateTime? Report_Dt { get; set; }
        public DateTime? Due_Dt { get; set; }
        public DateTime? Completion_Dt { get; set; }
        public DateTime? Entry_Dt { get; set; }
        public DateTime? Modified_Dt { get; set; }
        public string Entered_By { get; set; }
        public string Modified_By { get; set; }
        public string? Default_Schema { get; set; }
        public string? Status { get; set; }
    }
    public class Control : BaseEntity
    {
        [Key]

        public string control_id { get; set; }
        public string control_data { get; set; }
        public string control_desc { get; set; }

        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
    }

    public class vu_user_Tablerights
    {
        public string Table_Name { get; set; }
        public string Role_Name { get; set; }
        public string User_Name { get; set; }
        public string Role_Type { get; set; }
        public int CanView { get; set; }
        public int CanAdd { get; set; }
        public int CanEdit { get; set; }
        public int CanDelete { get; set; }
    }
    public class TicketDocuments:BaseEntity
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string DocumentLink { get; set; }
    }
    public class TicketNotes:BaseEntity
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string Notes { get; set; }
    }

    public class Rules
    {
        [Key]
        public int Id { get; set; }
        //public List<Rule_ActionsDto>? Notes { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        //public string? Module_name { get; set; }
        //public string? Operator { get; set; }
        //public string? Compare_value_type { get; set; }
        //public string? Compare_value { get; set; }
        //public string? Target_user_type { get; set; }
        //public string? Field_name { get; set; }
        public string? Where_Clause { get; set; }
        public string? Select_Clause { get; set; }
        public string? From_Clause { get; set; }
        public string? Join_Clause { get; set; }
        public string? Severity { get; set; }
        public int? Severity_Id { get; set; }
        public int Sms { get; set; }
        public int Email { get; set; }
        public int Active { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Rule_Actions
    {
        [Key]
        public int Id { get; set; }
        public string? Note { get; set; }
        public int Rule_id { get; set; }
        public int ActionTaker_id { get; set; }
        public int Sequence_no { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Action_Taker
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Receiver_Type { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Modules
    {
        [Key]
        public int Id { get; set; }
        public string? Database_Name { get; set; }
        public string? Schema_Name { get; set; }
        public string? Table_Name { get; set; }
        public string? Table_User_Friendly_Name { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Fields
    {
        [Key]
        public int Id { get; set; }
        public string? Table_Name { get; set; }
        public string? Field_Name { get; set; }
        public string? Field_Data_Type { get; set; }
        public int Field_Length { get; set; }
        public string? Field_User_Friendly_Name { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public string? Database_Name { get; set; }
        public string? Schema_Name { get; set; }
    }

    public class Operators
    {
        [Key]
        public int Id { get; set; }
        public string? Field_Data_Type { get; set; }
        public string? Operator_User_Friendly_Name { get; set; }
        public string? Operator { get; set; }
        public string? Format { get; set; }
        public string? Like_Operator { get; set; }
        public string? Enclosure { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Actions
    {
        [Key]
        public int Id { get; set; }
        public string? Note { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? Action_For { get; set; }
        public int? Active { get; set; }
        public int Category_id { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class RuleActions_Repo
    {
        [Key]
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int Category_id { get; set; }
        public int Active { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Rule_ActionsNew
    {
        public int Rule_id { get; set; }
        public int Actions_id { get; set; }
        public int ActionTaker_id { get; set; }
        public string? Actions_Note { get; set; }
        public int Sequence_no { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public string? Severity { get; set; }
        public int? Severity_Id { get; set; }
    }
    public class RuleActions_Category
    {
        [Key]
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? Type { get; set; }
        public int? Parent_Cat { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public int Show_In_Menu { get; set; }
    }

    public class Rule_Alert
    {
        [Key]
        public int Id { get; set; }
        public int Receiver_id { get; set; }
        public string? Receiver_Type { get; set; }
        public int Rule_id { get; set; }
        public string? Severity { get; set; }
        public int Active { get; set; }
        public int Deleted { get; set; }
        public bool Read_Receipt { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public int Action_About { get; set; }
        public bool? Done { get; set; }
        public string? UserName { get; set; }
    }

    public class Rule_Alert_Actions
    {
        [Key]
        public int Id { get; set; }
        public int RuleAlert_id { get; set; }
        public int Action_id { get; set; }
        public string? Text { get; set; }
        public int Sequence_no { get; set; }
        public string? Severity { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public bool? IsDone { get; set; }
    }

    public class Diet_Plan
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public bool Active { get; set; }
        public string? Description { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Diet_Plan_Meals
    {
        public int Diet_Plan_id { get; set; }
        public int Meal_id { get; set; }
        public int Time_id { get; set; }
        public int Day_id { get; set; }
        public int Sequence_no { get; set; }
        public double? Calories { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Food_Item
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Standard_Quantity { get; set; }
        public string? Standard_Unit { get; set; }
        public int? User_Friendly_Quantity { get; set; }
        public string? User_Friendly_Unit { get; set; }
        public bool? Active { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Time
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Day
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Day_Time
    {
        [Key]
        public int Time_id { get; set; }
        public int Day_id { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }


    }

    public class Meals
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double? Calories { get; set; }
        public bool Active { get; set; }
        public int Catagory_id { get; set; }
        public bool Deleted { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }


    }

    public class Meal_FoodItems
    {
        [Key]
        public int Id { get; set; }
        public int Meal_id { get; set; }
        public int FoodItem_id { get; set; }
        public double? Serving_Size { get; set; }
        public string? Serving_Unit { get; set; }
        public int Sequence_no { get; set; }
        public double? Calories { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }


    }

    public class Nutrition_Facts
    {
        [Key]
        public int Id { get; set; }
        public int Food_id { get; set; }
        public string? Carbs { get; set; }
        public string? Calcium { get; set; }
        public string? Cholesterol { get; set; }
        public string? Dietary_Fiber { get; set; }
        public string? Saturated_Fat { get; set; }
        public string? Polyunsaturated_Fat { get; set; }
        public string? Monounsaturated_Fat { get; set; }
        public string? Trans_Fat { get; set; }
        public string? Total_Fat { get; set; }
        public string? Iron { get; set; }
        public string? Potassium { get; set; }
        public string? Protein { get; set; }
        public string? Sugars { get; set; }
        public string? Sodium { get; set; }
        public string? VitaminA { get; set; }
        public string? VitaminC { get; set; }
        public string? Calories { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }


    }

    public class Patient_Diet_Plan
    {
        [Key]
        public int Id { get; set; }
        public int Patient_id { get; set; }
        public int Provider_id { get; set; }
        public int Diet_Plan_id { get; set; }
        public DateTime? Start_Date { get; set; }
        public DateTime? End_Date { get; set; }
        public bool Deleted { get; set; }
        public bool Active { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Patient_Diet_Plan_Notes
    {
        [Key]
        public int Id { get; set; }
        public int Patient_Diet_Plan_Id { get; set; }
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }

        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }
    public class Patient_Diet_Plan_Meals
    {
        [Key]
        public int Id { get; set; }
        public int Meal_id { get; set; }
        public int Food_Item_id { get; set; }
        public int Patient_Diet_Plan_id { get; set; }
        public int Day_id { get; set; }
        public double? Serving_Size { get; set; }
        public string? Serving_Unit { get; set; }
        public int? Time_Id { get; set; }
        public int? Sequence_No { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }


    }

    public class Severity 
    {
        [Key]
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }
    /*  public class Organization : BaseEntity
      {
          [Key]
          public int Id { get; set; }
          public string Name { get; set; }
          public string Description { get; set; }
          public string OrgType { get; set; }
          public int? ParentId { get; set; }
          public string? AddressLine1 { get; set; }
          public string? AddressLine2 { get; set; }
          public string? City { get; set; }
          public string? State { get; set; }
          public string? PostalCode { get; set; }
          public string? Country { get; set; }
          public string? Phone1 { get; set; }
          public string? Phone1Type { get; set; }
          public string? Phone2 { get; set; }
          public string? Phone2Type { get; set; }
          public string? CustomerServicePhone { get; set; }
          public string? Fax { get; set; }
          public string? Email { get; set; }
          public string? PAddressLine1 { get; set; }
          public string? PAddressLine2 { get; set; }
          public string? PCity { get; set; }
          public string? PState { get; set; }
          public string? PPostalCode { get; set; }
          public string? PCountry { get; set; }
          public string? PPhone1 { get; set; }
          public string? PPhone1Type { get; set; }
          public string? PPhone2 { get; set; }
          public string? PPhone2Type { get; set; }
          public string? PFax { get; set; }
          public string? PEmail { get; set; }
          public string? TaxId { get; set; }
          public string? LunchStartTime { get; set; }
          public string? LunchEndTime { get; set; }
          public string? Notes { get; set; }
          public string Entered_By { get; set; }
          public string Modified_By { get; set; }
          public int? Active { get; set; }
          public int? user_Id { get; set; }
          //  public List<OrgAdmins> OrgAdmins { get; } = new List<OrgAdmins>();

          // public virtual Organization Parent { get; set; }
          //   public virtual ICollection<Organization> Children { get; set; }

      }

        public class Masjid : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int Org_Id { get; set; }
            public string? AddressLine1 { get; set; }
            public string? AddressLine2 { get; set; }
            public int? capacity { get; set; }
            public string? City { get; set; }
            public string? Country { get; set; }
            public DateTime? daylightSaving_EndDate { get; set; }
            public DateTime? daylightSaving_startDate { get; set; }
            public string? Description { get; set; }
            public string? Email { get; set; }

            public string? Fax { get; set; }
            public double? Latitude { get; set; }
            public string? Location { get; set; }
            public double? Longitude { get; set; }

            public string? Name { get; set; }
            public string? Phone1 { get; set; }
            public string? Phone1Type { get; set; }
            public string? Phone2 { get; set; }
            public string? Phone2Type { get; set; }
            public string? PostalCode { get; set; }
            public string? State { get; set; }
            public string? LinkdIn { get; set; }
            public string? Twitter { get; set; }


            public string? Fajr { get; set; }
            public string? Duhr { get; set; }
            public string? Asr { get; set; }
            public string? Maghrib { get; set; }
            public string? Isha { get; set; }
            public string? OrgName { get; set; }
            public string? url { get; set; }
            public int? user_Id { get; set; }
            //public string FirstJuma { get; set; }
            //public string SecondJuma { get; set; }
            //public string ThirdJuma { get; set; }
        }

        public class MasjidAdminToken : BaseEntity
        {
            public int Masjid_Id { get; set; }
            public string AdminToken { get; set; }
            public int? IsSuperAdmin { get; set; }

        }


        public class MasjidPrayerTimes : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string asr { get; set; }
            public string asr2 { get; set; }
            public string duhr { get; set; }

            public string fajr { get; set; }
            public string FullName { get; set; }

            public int intday { get; set; }
            public int intmonth { get; set; }
            public string isha { get; set; }
            public string maghrib { get; set; }
            public int? MasjidId { get; set; }

            public string shuruq { get; set; }

        }

        public class YearlyIqamaTime : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public DateTime? EffectiveDate { get; set; }
            public DateTime? EndDate { get; set; }

            public int? Year { get; set; }
            public int? Month { get; set; }
            public int? Day { get; set; }
            public string MonthName { get; set; }
            public string Fajr_Iqama { get; set; }
            public string Duhr_Iqama { get; set; }
            public string Asr_Iqama { get; set; }
            public string Maghrib_Iqama { get; set; }
            public string Isha_Iqama { get; set; }
            //public string FirstJuma_Iqama { get; set; }
            //public DateTime? FirstJuma_LectureTime { get; set; }
            //public DateTime? FirstJuma_KhutbaTime { get; set; }
            //public string SecondJuma_Iqama { get; set; }
            //public DateTime? SecondJuma_LectureTime { get; set; }
            //public DateTime? SecondJuma_KhutbaTime { get; set; }
            //public string ThirdJuma_Iqama { get; set; }
            //public DateTime? ThirdJuma_LectureTime { get; set; }
            //public DateTime? ThirdJuma_KhutbaTime { get; set; }
            public int? MasjidId { get; set; }
            //public string Entered_By { get; set; }
            //public string Modified_By { get; set; }
            public string DateRange { get; set; }
        }

        public class RamadanTimes : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            // public DateTime? EffectiveDate { get; set; }
            public int? SNo { get; set; }
            public int? MasjidId { get; set; }
            //public string MonthName { get; set; }
            public DateTime? StartDate { get; set; }
            public int? Format { get; set; }
            public DateTime? EndDate { get; set; }
            //public DateTime? Second_Taraveeh_StartDate { get; set; }
            //public int? Second_Taraveeh_Format { get; set; }
            //public DateTime? Second_Taraveeh_KhatamDate { get; set; }
            //public DateTime? Third_Taraveeh_StartDate { get; set; }
            //public int? Third_Taraveeh_Format { get; set; }
            //public DateTime? Third_Taraveeh_KhatamDate { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }

        public class EidTimings : BaseEntity
        {
            public int Id { get; set; }
            public int? SNo { get; set; }
            // public int? Salah_Counter { get; set; }
            public int? MasjidId { get; set; }
            //  public string Salah_Type { get; set; }
            public string? Takbeerat_Time { get; set; }

            public string? Lecture_Time { get; set; }

            public string? Salah_Time { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }
        public class JummaTimings : BaseEntity
        {
            public int Id { get; set; }
            public DateTime? EffectiveDate { get; set; }
            public int? Counter { get; set; }
            public int? MasjidId { get; set; }
            // public string Salah_Type { get; set; }
            public string Khutba_Time { get; set; }

            public string Lecture_Time { get; set; }

            public string Iqama_Time { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }



        }

        public class RssFeedChangeHistory : BaseEntity
        {
            public int Id { get; set; }
            public int RssFeedId { get; set; }
            public string ModuleName { get; set; }
            public string FieldName { get; set; }
            public string OldValue { get; set; }
            public string NewValue { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }



        public class CommunityEvent : BaseEntity
        {
            [Key]
            public int Id { get; set; }

            // public int Org_Id { get; set; }
            public int MasjidId { get; set; }
            public string Description { get; set; }
            public DateTime? EndDate { get; set; }
            public string EndTime { get; set; }
            //public string Entered_By { get; set; }
            //public string Modified_By { get; set; }
            public string? FullName { get; set; }

            public int intPublic { get; set; }
            public string Location { get; set; }

            public string Name { get; set; }
            //public string Photo { get; set; }
            public DateTime? StartDate { get; set; }
            public string StartTime { get; set; }
            public string? EDocLink { get; set; }
            public string? HostName { get; set; }
            public int? userid { get; set; }
            // public string? MasjidName { get; set; }





            public int? IsRecursive { get; set; }
            public string? RepeatitionIntervalType { get; set; }
            public string? RepeatitionDayOfWeek { get; set; }
            public int? RepeatitionDateOfMonth { get; set; }

            public int? RecursiveIntervalDays { get; set; }
            public int? RecursiveIntervalWeeks { get; set; }
            public int? RecursiveIntervalMonths { get; set; }
            public int? NotifyBeforeNumberofDays1 { get; set; }
            public int? NotifyBeforeNumberofDays2 { get; set; }
            public int? NotifyBeforeNumberofDays3 { get; set; }
            public int? NotifyBeforeNumberofDays4 { get; set; }
            public int? NotifyBeforeNumberofDays5 { get; set; }
            public int? NotifyBeforeNumberofDays6 { get; set; }
            public int? NotifyBeforeNumberofDays7 { get; set; }
            public int? NotifyBeforeNumberMinutes1 { get; set; }
            public int? NotifyBeforeNumberMinutes2 { get; set; }
            public int? NotifyBeforeNumberMinutes3 { get; set; }
            public string? RecurrenceException { get; set; }
            public string? Proirity { get; set; }

        }

        public class EndUserReminder : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int User_Id { get; set; }
            public int NotifyBeforeNumberofDays1 { get; set; }
            public int NotifyBeforeNumberofDays2 { get; set; }
            public int NotifyBeforeNumberofDays3 { get; set; }
            public int NotifyBeforeNumberofDays4 { get; set; }
            public int NotifyBeforeNumberofDays5 { get; set; }
            public int NotifyBeforeNumberofDays6 { get; set; }
            public int NotifyBeforeNumberofDays7 { get; set; }
            public int NotifyBeforeNumberMinutes1 { get; set; }
            public int NotifyBeforeNumberMinutes2 { get; set; }
            public int NotifyBeforeNumberMinutes3 { get; set; }
            public string Proirity { get; set; }
            //public DateTime? Entry_Dt { get; set; }
            //public DateTime? Modified_Dt { get; set; }
            //public string Entered_By { get; set; }
            //public string Modified_By { get; set; }
        }
        public class MasjidIqamaTime : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string AmPm { get; set; }
            public DateTime? EndDate { get; set; }

            public int MasjidId { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public int SalatHour { get; set; }
            public int SalatMinute { get; set; }
            public string SalatName { get; set; }
            public DateTime? StartDate { get; set; }
        }











        public class EndUserEvents : BaseEntity
        {

            public int User_Id { get; set; }
            public int Event_Id { get; set; }
            public string Status { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            //public string ImageLink { get; set; }
            //  public DateTime Assigned { get; set; }
            //    public int RoleId { get; set; }
            //  [Timestamp]
            // public byte[] LastChanged { get; set; }


            public int UserReminder_Id { get; set; }
            public int NotifyBeforeNumberofDays1 { get; set; }
            public int NotifyBeforeNumberofDays2 { get; set; }
            public int NotifyBeforeNumberofDays3 { get; set; }
            public int NotifyBeforeNumberofDays4 { get; set; }
            public int NotifyBeforeNumberofDays5 { get; set; }
            public int NotifyBeforeNumberofDays6 { get; set; }
            public int NotifyBeforeNumberofDays7 { get; set; }
            public int NotifyBeforeNumberMinutes1 { get; set; }
            public int NotifyBeforeNumberMinutes2 { get; set; }
            public int NotifyBeforeNumberMinutes3 { get; set; }
            public string Proirity { get; set; }
            public DateTime? Entry_Dt { get; set; }
            public DateTime? Modified_Dt { get; set; }
            // public string Entered_By { get; set; }
            //   public string Modified_By { get; set; }
        }

        public class EndUserPostings : BaseEntity
        {
            public int UserId { get; set; }
            public int PostingId { get; set; }
            //public string Entered_By { get; set; }
            //public string Modified_By { get; set; }

        }
        public class EndUserEventsFav : BaseEntity
        {
            public int User_Id { get; set; }
            public int Event_Id { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }
        public class EndUserEventSpeakers : BaseEntity
        {
            [Key]
            public int User_Id { get; set; }
            public int Event_Id { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }

        public class EndUserMasjids : BaseEntity
        {
            [Key]
            public int UserId { get; set; }
            public int MasjidId { get; set; }
            public DateTime? JoinDate { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            //  public DateTime Assigned { get; set; }
            //    public int RoleId { get; set; }
            //  [Timestamp]
            // public byte[] LastChanged { get; set; }
        }


        public class OrgAdminToken : BaseEntity
        {
            public int Org_Id { get; set; }
            public string AdminToken { get; set; }
            public int? IsSuperAdmin { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }
        public class OrgAdmins : BaseEntity
        {
            public int Org_Id { get; set; }
            public int User_Id { get; set; }
            public string? AdminToken { get; set; }
            public int? IsSuperAdmin { get; set; }
            public string? Status { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            //  public DateTime Assigned { get; set; }
            //    public int RoleId { get; set; }
            //  [Timestamp]
            // public byte[] LastChanged { get; set; }
        }
        public class MasjidAdmins : BaseEntity
        {
            public int Masjid_Id { get; set; }
            public int User_Id { get; set; }

            public string? AdminToken { get; set; }
            public int? IsSuperAdmin { get; set; }
            public string? Status { get; set; }

            //public string Entered_By { get; set; }
            //public string Modified_By { get; set; }
            //  public DateTime Assigned { get; set; }
            //    public int RoleId { get; set; }
            //  [Timestamp]
            // public byte[] LastChanged { get; set; }
        }
        public class RSSFeed : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int? SourceId { get; set; }
            public string SourceModule { get; set; }
            public string RSSType { get; set; }
            public string CRUD { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public string Description { get; set; }
            public string? UserName { get; set; }
            public string? Fajr { get; set; }
            public string? Duhr { get; set; }
            public string? Asr { get; set; }
            public string? Maghrib { get; set; }
            public string? Isha { get; set; }
            public string? FirstJuma { get; set; }
            public string? SecondJuma { get; set; }
            public string? ThirdJuma { get; set; }
            public string? Title { get; set; }
        }

        public class AccommodationType : BaseEntity
        {
            [Key]

            public int Id { get; set; }
            public string Description { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public string Name { get; set; }
        }



        public class AccommodationAgreement : BaseEntity
        {
            [Key]

            public int Id { get; set; }
            public string Description { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public int MonthDuration { get; set; }
            public string Title { get; set; }


        }

        public class AccommodationPosting : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int? AccommodationType { get; set; }
            public string? Furnished { get; set; }
            public int? AggreementType { get; set; }

            public int? NoofBedrooms { get; set; }
            public double? NoofBathrooms { get; set; }
            public int? Rent { get; set; }
            public int? SizeInSqft { get; set; }
            public int? AdvancePayment { get; set; }
            public string? Description { get; set; }



            public string? Appliances { get; set; }
            public string? PetFriendly { get; set; }
            public string? AccessibleWashroomsInSuite { get; set; }
            public string? Location { get; set; }

            public string? Utilities_CableTv { get; set; }
            public string? Utilities_Heat { get; set; }
            public string? Utilities_Hydro { get; set; }
            public string? Utilities_Water { get; set; }

            public string? Wheelchair_Accessible { get; set; }
            public string? Appliances_Dishwasher { get; set; }
            public string? Appliances_FridgeFreezer { get; set; }
            public string? Appliances_Laundry { get; set; }

            public string? Security { get; set; }
            public string? BicycleParking { get; set; }

            public string? ElevatorInBuilding { get; set; }
            public string? Gym { get; set; }
            public string? Pool { get; set; }

            public string? StorageSpace { get; set; }

            public string? Concierge { get; set; }

            public string? Utilities_Internet { get; set; }
            public string? Barrier_free_entrancesAndRamps { get; set; }
            public string? VisualAids { get; set; }

            public string? PersonalOutdoorSpace { get; set; }
            public string? SmokingPermitted { get; set; }
            public string? ForRentBy { get; set; }
            public string? Photo { get; set; }
            public string? City { get; set; }
            public string? Title { get; set; }
            public string? StreetAddress { get; set; }
            public string? State { get; set; }
            public string? Country { get; set; }
            public int? ZipCode { get; set; }
            public int? PhoneNumber { get; set; }
            public int? UserId { get; set; }

            // public ICollection<AccommodationPostingAmenities> AccommodationPostingAmenities { get; set; }

        }

        public class PostingImages : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int PostingId { get; set; }
            public string ImageLink { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }

        public class EventImages : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int EventId { get; set; }
            public string ImageLink { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }


        public class AccommodationPostingAmenities : BaseEntity
        {
            public int Posting_Id { get; set; }
            public int Amenities_Id { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            //  public AccommodationPosting AccommodationPosting { get; set; }
        }


        public class Template : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Template_Name { get; set; }

            public string Template_Desc { get; set; }
            public int? Category_Id { get; set; }
            public int? Domain_Id { get; set; }
            public string Icon_Path { get; set; }
            public double? Price { get; set; }

            public string Currency { get; set; }
            //public DateTime? Entry_Dt { get; set; }
            // public DateTime? Modified_Dt { get; set; }


            public string Modified_By { get; set; }
            public string Entered_By { get; set; }
        }








        public class Template_Category : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Cat_Name { get; set; }
            public string Cat_Desc { get; set; }


            //    public DateTime Entry_Dt { get; set; }
            //    public DateTime Modified_Dt { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }


        public class template_domain : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Domain_Name { get; set; }
            public string Domain_Desc { get; set; }


            //    public DateTime Entry_Dt { get; set; }
            //    public DateTime Modified_Dt { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }
        public class Student : BaseEntity
        {
            [Key]
            public int Student_id { get; set; }
            public string? Student_FirstName { get; set; }
            public string? Student_LastName { get; set; }
            public string? Student_MiddleName { get; set; }
            public string? Address { get; set; }
            public string? Email { get; set; }
            public string? Student_PhoneNo { get; set; }
            public string? Student_DOB { get; set; }
            public string? Status { get; set; }
            public int? AptHouseNo { get; set; }
            public string? Street { get; set; }
            public string? City { get; set; }
            public string? Province { get; set; }
            public string? BirthCountry { get; set; }
            public string? FatherName { get; set; }
            public string? MotherName { get; set; }
            public string? GuardianName { get; set; }
            public string? TelHome { get; set; }
            public string? TelWork { get; set; }
            public string? LivesWith { get; set; }
            public string? LastSchoolAttended { get; set; }

            public int? HealthCardNumber { get; set; }
            public string? HealthProblem { get; set; }
            public string? EmergencyContact { get; set; }
            public string? Gender { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }
        public class parent : BaseEntity
        {
            [Key]
            public int Parent_Id { get; set; }
            public int Student_Id { get; set; }
            public int Parent_Type_Id { get; set; }
            public string Parent_First_Name { get; set; }
            public string Parent_Last_Name { get; set; }
            public int Home_Tel_No { get; set; }
            public int Work_Tel_No { get; set; }
            public int Apt_No { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public int Zip_Code { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }

        public class ParentType : BaseEntity
        {
            [Key]
            public string Name { get; set; }

            public int Parent_TypeId { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }
        public class Employee : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int Employee_type_Id { get; set; }

            public int Employee_PhoneNo { get; set; }
            public int Employee_Work_Ph_No { get; set; }
            public int Employee_No { get; set; }
            public string Employee_Email { get; set; }
            public string Other_Info { get; set; }
            public string Employee_Name { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public string Employee_Address { get; set; }
        }
        public class EmployeeType : BaseEntity
        {
            [Key]
            public string Description { get; set; }

            public int Id { get; set; }

            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }
        public class Grade : BaseEntity
        {
            [Key]

            public int Grade_Id { get; set; }
            public string? Description { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public string? Active { get; set; }

            public string? Grade_Name { get; set; }

        }

        public class Term : BaseEntity
        {
            [Key]
            public int Term_Id { get; set; }

            public string? Name { get; set; }
            public string? Description { get; set; }

            public DateTime? StartDate { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public int? Year { get; set; }
            public string? Active { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Courses : BaseEntity
        {
            [Key]
            public int Course_id { get; set; }
            public string Course_Code { get; set; }
            public string Course_Name { get; set; }
            public string Course_Description { get; set; }
            public int? Course_Type { get; set; }
            public int? Course_Category { get; set; }
            public string Course_Language { get; set; }
            public string? Course_Credit { get; set; }
            public int? Grade { get; set; }
            public string? PreRequisite1 { get; set; }
            public string? PreRequisite2 { get; set; }
            public string? PreRequisite3 { get; set; }
            public string? PreRequisite4 { get; set; }
            public string? PreRequisite5 { get; set; }
            public string? Pathway { get; set; }
            public string? Active { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }



        }
        public class CourseType : BaseEntity
        {
            [Key]

            public int Id { get; set; }
            public string Description { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public string Name { get; set; }
            public string? Active { get; set; }

        }

        public class CourseCatogary : BaseEntity
        {
            [Key]

            public int Id { get; set; }
            public string Description { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
            public string Name { get; set; }
            public string? Active { get; set; }

        }
        public class Admission : BaseEntity
        {
            [Key]
            public int Admission_Id { get; set; }
            public int Submitter_Id { get; set; }
            public int Approver_Id { get; set; }
            public int Admission_year { get; set; }
            public int School_Year { get; set; }
            public DateTime? Application_Date { get; set; }
            public DateTime? Approval_Date { get; set; }
            public string Application_Status { get; set; }
            public string Student_FirstName { get; set; }
            public string Student_LastName { get; set; }
            public string Student_DOB { get; set; }
            public string Student_PhoneNo { get; set; }
            public string Student_Email { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }


        public class Patient : BaseEntity
        {

            [Key]
            public int Id { get; set; }

            public string Patient_Id { get; set; }
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string Suffix { get; set; }
            public string AddressLine1 { get; set; }
            public string AddressLine2 { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string PostalCode { get; set; }
            public string Country { get; set; }
            public string HomePhone { get; set; }
            public string WorkPhone { get; set; }
            public string Email { get; set; }
            public string Gender { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public string MaritalStatusCode { get; set; }
            public string MaritalStatusText { get; set; }
            public string RaceCode { get; set; }
            public string RaceText { get; set; }
            public string EthnicGroupCode { get; set; }
            public string EthnicGroupText { get; set; }
            public string LanguageCode { get; set; }
            public string FacilityNPI { get; set; }
            public int? Facility_Id { get; set; }
            public string Document_Id { get; set; }
            public DateTime? DocumentDate { get; set; }
            public string EMRSource { get; set; }
            public string Site_Id { get; set; }
            public string IntakeQueue_Id { get; set; }
            public DateTime? ProcessDate { get; set; }
            public string Execution_Id { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }

        }


        public class AccommodationAmenities : BaseEntity
        {
            [Key]

            public int Id { get; set; }
            public string? Description { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public string Name { get; set; }
            public string Amenities_Cat { get; set; }
            public int? Priority { get; set; }
        }
        public class Family : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string MiddleName { get; set; }
            public int? RelationId { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }

            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            // [Timestamp]
            //public byte[] LastChanged { get; set; }
        }

        public class FamilyRelation : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Relation { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }

        public class School : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string Address { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string PostalCode { get; set; }
            public string Country { get; set; }
            public string Phone { get; set; }
            public string Fax { get; set; }
            public int org_Id { get; set; }
            public string OrgName { get; set; }
            public string Email { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }

        public class Exam : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Description { get; set; }

            public DateTime? StartDate { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public DateTime? EndDate { get; set; }
            public int? Term { get; set; }
            public int? Grade { get; set; }
            public string Name { get; set; }
        }

        public class ExamType : BaseEntity
        {
            [Key]
            public int Id { get; set; }

            public string Description { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public string Name { get; set; }
            public string Active { get; set; }
        }

        public class Section : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Description { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public string Name { get; set; }
            public string? Active { get; set; }
        }

        public class Score_Category : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Cat_Description { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public string Cat_Code { get; set; }
            public int? Defalt_weightage { get; set; }
        }

        public class Score_Unit : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Unit_Description { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public string Unit_Code { get; set; }

        }

        public class Score_Term_Course_Cat_AssType : BaseEntity
        {

            public int Term_Id { get; set; }
            public int Course_Id { get; set; }
            public int Section_Id { get; set; }
            public int Category_Id { get; set; }
            public int AssessmentType_Id { get; set; }

            public int weightage { get; set; }
            public string Remarks_Id { get; set; }
            public DateTime? Entry_Dt { get; set; }

            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }

        public class Score_Term_Course_Cat_Assess : BaseEntity
        {
            public int Term_Id { get; set; }
            public int Course_Id { get; set; }
            public int Section_Id { get; set; }
            public int Category_Id { get; set; }
            public int Unit_Id { get; set; }
            public int Student_Id { get; set; }
            public string Score { get; set; }
            public string Remark { get; set; }
            public string Entry_Dt { get; set; }
            public string Modified_Dt { get; set; }
            public string Entered_By { get; set; }
            public string Modified_By { get; set; }
        }
        public class Teacher : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string Teacher_First_Name { get; set; }
            public string Teacher_Last_Name { get; set; }
            public string Teacher_Middle_Name { get; set; }
            public string Email { get; set; }
            public string Teacher_Phone_No { get; set; }
            public string Address { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }
        /* public class GenerateCodeMasjid:BaseEntity
         {

             public int masjid_id { get; set; }
             public int User_Id { get; set; }
             public string GenerateCode { get; set; }

             public string? Entered_By { get; set; }
             public string? Modified_By { get; set; }
         }

         public class GenerateCodeOrg:BaseEntity
         {

             public int org_id { get; set; }
             public int User_Id { get; set; }
             public string GenerateCode { get; set; }

             public string? Entered_By { get; set; }
             public string? Modified_By { get; set; }
         }

         public class MasjidAdminPending:BaseEntity
         {

             public int masjid_id { get; set; }
             public int User_Id { get; set; }
             public string Status { get; set; }

             public string? Entered_By { get; set; }
             public string? Modified_By { get; set; }
         }

         public class MasjidSuperAdmin:BaseEntity
         {

             public int masjid_id { get; set; }
             public int User_Id { get; set; }

             public string? Entered_By { get; set; }
             public string? Modified_By { get; set; }
         }


        public class StudentCourses : BaseEntity
        {
            public int Student_id { get; set; }
            public int Course_id { get; set; }

            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }



        public class Room : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string? Description { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public int? RoomNo { get; set; }
            public int? BuildingNo { get; set; }
            public string? Active { get; set; }
            public int? Capacity { get; set; }
        }

        public class TimeSlot : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public string? Day { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public string? StartTime { get; set; }
            public string? EndTime { get; set; }
            public string? Active { get; set; }
        }

        public class CurrentTerm : BaseEntity
        {
            [Key]

            public int Id { get; set; }
            public string Semester { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public int Year { get; set; }
        }

        public class TermSectionCourse : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int SectionId { get; set; }
            public int CourseId { get; set; }
            public int TermId { get; set; }
            public int RoomId { get; set; }
            public int TimeSlot { get; set; }

            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }

        public class TscStudent : BaseEntity
        {
            public int Student_id { get; set; }
            public int Tsc_Id { get; set; }

            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }

        public class TscTeacher : BaseEntity
        {
            public int Teacher_Id { get; set; }
            public int Tsc_Id { get; set; }

            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }

        public class Attandence : BaseEntity
        {
            [Key]

            public int Id { get; set; }

            public int Student_Id { get; set; }
            public int Tsc_Id { get; set; }
            public string? Present { get; set; }
            public string? Late { get; set; }
            public string? Sick { get; set; }
            public string? Other { get; set; }
            public string? Holiday { get; set; }

            public string? Active { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }

        public class vu_iqamatime_rss
        {
            public int MasjidId { get; set; }
            public DateTime? effectivedate { get; set; }
            public string fajr_iqama { get; set; }
            public string duhr_iqama { get; set; }

            public string asr_iqama { get; set; }

            public string maghrib_iqama { get; set; }

            public string isha_iqama { get; set; }
        }

        public class Vu_YearlyIqamaTime
        {
            public int Id { get; set; }
            public DateTime? EffectiveDate_Old { get; set; }

            public DateTime? EffectiveDate { get; set; }

            public DateTime? EndDate { get; set; }
            public int? Year { get; set; }
            public int? Month { get; set; }
            public int? Day { get; set; }
            public string MonthName { get; set; }
            public string Fajr_Iqama { get; set; }
            public string Duhr_Iqama { get; set; }
            public string Asr_Iqama { get; set; }
            public string Maghrib_Iqama { get; set; }
            public string Isha_Iqama { get; set; }
            // public string FirstJuma_Iqama { get; set; }
            //public DateTime? FirstJuma_LectureTime { get; set; }
            //public DateTime? FirstJuma_KhutbaTime { get; set; }
            //public string SecondJuma_Iqama { get; set; }
            //public DateTime? SecondJuma_LectureTime { get; set; }
            //public DateTime? SecondJuma_KhutbaTime { get; set; }
            //public string ThirdJuma_Iqama { get; set; }
            //public DateTime? ThirdJuma_LectureTime { get; set; }
            //public DateTime? ThirdJuma_KhutbaTime { get; set; }
            public int? MasjidId { get; set; }

            public DateTime? Entry_Dt { get; set; }
            public DateTime? Modified_Dt { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public string DateRange { get; set; }
        }






        public class Chat_Subject : BaseEntity
        {
            [Key]
            public int Id { get; set; }
            public int? Source_Id { get; set; }
            public string Subject { get; set; }
            public string Chat_Password { get; set; }
            public int Chat_Sender_Id { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
            public string Chat_Type { get; set; }
            public string Chat_Type_Desc { get; set; }



        }

        public class Chat_User_Message : BaseEntity
        {
            [Key]

            public int Id { get; set; }
            public DateTime? Message_DateTime { get; set; }
            public string Message_Text { get; set; }
            public int Chat_Subject_Id { get; set; }
            public int Message_Sender_Id { get; set; }
            public int Message_Receiver_Id { get; set; }

            public int IsRead { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }

            public string userName { get; set; }
        }

        public class Chat_User : BaseEntity
        {
            // [Key]

            public int Chat_Message_Id { get; set; }
            public int Message_Receiver_Id { get; set; }

            public int Message_Fowarded_Id { get; set; }
            public int IsForwarded { get; set; }
            public int IsRead { get; set; }
            public string? Entered_By { get; set; }
            public string? Modified_By { get; set; }
        }

        public class JobPosting : BaseEntity
        {
            [Key]
            public int Job_Id { get; set; }
            public string Job_Title { get; set; }
            public string Job_Description { get; set; }
            public DateTime? Application_Deadline { get; set; }
            public string? Location { get; set; }
            public int Org_Id { get; set; }
            public int Masjid_Id { get; set; }

        }

        public class JobApplication : BaseEntity
        {
            [Key]
            public int Application_Id { get; set; }
            public DateTime Application_Dt { get; set; }
            public int Job_Id { get; set; }
            public int User_Id { get; set; }
            public string Status { get; set; }

      }
      public class Ticket : BaseEntity
      {
          [Key]

          public int Id { get; set; }
          public string Title { get; set; }
          public string Description { get; set; }
          public string Module_Name { get; set; }
          public string SubModule_Name { get; set; }
          public string Type { get; set; }
          public string Priority { get; set; }
          public string Assigned_To { get; set; }
          public string Developer_Remarks { get; set; }
          public DateTime? Report_Dt { get; set; }
          public DateTime? Due_Dt { get; set; }
          public DateTime? Completion_Dt { get; set; }
          public DateTime? Entry_Dt { get; set; }
          public DateTime? Modified_Dt { get; set; }
          public string Entered_By { get; set; }
          public string Modified_By { get; set; }
          public string? Default_Schema { get; set; }
          public string? Status { get; set; }
      }
    */
    public interface IDateCreated
    {
        DateTime? Entry_Dt { get; set; }
    }


    public interface IDateUpdated
    {
        DateTime? Modified_Dt { get; set; }
    }

    public interface IDateCreatedAndUpdated : IDateCreated, IDateUpdated
    {
    }



}
