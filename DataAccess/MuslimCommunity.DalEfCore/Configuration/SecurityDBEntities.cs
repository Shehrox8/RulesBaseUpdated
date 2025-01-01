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
        public DbSet<Meal_Time> Meal_Time { get; set; }
        public DbSet<Day> Day { get; set; }
        public DbSet<Day_Time> Day_Time { get; set; }
        public DbSet<Meals> Meals { get; set; }
        public DbSet<Meal_FoodItems> Meal_FoodItems { get; set; }
        public DbSet<Nutrition_Facts> Nutrition_Facts { get; set; }
        public DbSet<Patient_Diet_Plan> Patient_Diet_Plan { get; set; }
        public DbSet<Patient_Diet_Plan_Meals> Patient_Diet_Plan_Meals { get; set; }
        public DbSet<Patient_Diet_Plan_Notes> Patient_Diet_Plan_Notes { get; set; }
        public DbSet<Severity> Severity { get; set; }
        public DbSet<Units> Units { get; set; }
        public DbSet<Diet_Plan_Timing> Diet_Plan_Timing { get; set; }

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
          



        }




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
        public bool Show_In_Menu { get; set; }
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
        public double? Standard_Quantity { get; set; }
        public string? Standard_Unit { get; set; }
        public int? Standard_Unit_Id { get; set; }
        public int? Category_Id { get; set; }
        public double? User_Friendly_Quantity { get; set; }
        public string? User_Friendly_Unit { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public bool Active { get; set; }
        public double? Carbs { get; set; }
        public int? Carb_Unit_Id { get; set; }
        public double? Calcium { get; set; }
        public int? Calcium_Unit_Id { get; set; }
        public double? Cholesterol { get; set; }
        public int? Cholesterol_Unit_Id { get; set; }
        public double? Dietary_Fiber { get; set; }
        public int? Dietary_Fiber_Unit_Id { get; set; }
        public double? Saturated_Fat { get; set; }
        public int? Saturated_Fat_Unit_Id { get; set; }
        public double? Polyunsaturated_Fat { get; set; }
        public int? Polyunsaturated_Fat_Unit_Id { get; set; }
        public double? Monounsaturated_Fat { get; set; }
        public int? Monounsaturated_Fat_Unit_Id { get; set; }
        public double? Trans_Fat { get; set; }
        public int? Trans_Fat_Unit_Id { get; set; }

        public double? Total_Fat { get; set; }
        public int? Total_Fat_Unit_Id { get; set; }

        public double? Iron { get; set; }
        public int? Iron_Unit_Id { get; set; }

        public double? Potassium { get; set; }
        public int? Potassium_Unit_Id { get; set; }

        public double? Protein { get; set; }
        public int? Protein_Unit_Id { get; set; }

        public double? Sugars { get; set; }
        public int? Sugars_Unit_Id { get; set; }

        public double? Sodium { get; set; }
        public int? Sodium_Unit_Id { get; set; }

        public double? VitaminA { get; set; }
        public int? VitaminA_Unit_Id { get; set; }

        public double? VitaminC { get; set; }
        public int? VitaminC_Unit_Id { get; set; }

        public double? Calories { get; set; }
        public int? Calories_Unit_Id { get; set; }
    }

    public class Meal_Time
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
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
        public int? Meal_Time_Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public double? Carbs { get; set; }
        public int? Carb_Unit_Id { get; set; }
        public double? Calcium { get; set; }
        public int? Calcium_Unit_Id { get; set; }
        public double? Cholesterol { get; set; }
        public int? Cholesterol_Unit_Id { get; set; }
        public double? Dietary_Fiber { get; set; }
        public int? Dietary_Fiber_Unit_Id { get; set; }
        public double? Saturated_Fat { get; set; }
        public int? Saturated_Fat_Unit_Id { get; set; }
        public double? Polyunsaturated_Fat { get; set; }
        public int? Polyunsaturated_Fat_Unit_Id { get; set; }
        public double? Monounsaturated_Fat { get; set; }
        public int? Monounsaturated_Fat_Unit_Id { get; set; }
        public double? Trans_Fat { get; set; }
        public int? Trans_Fat_Unit_Id { get; set; }

        public double? Total_Fat { get; set; }
        public int? Total_Fat_Unit_Id { get; set; }

        public double? Iron { get; set; }
        public int? Iron_Unit_Id { get; set; }

        public double? Potassium { get; set; }
        public int? Potassium_Unit_Id { get; set; }

        public double? Protein { get; set; }
        public int? Protein_Unit_Id { get; set; }

        public double? Sugars { get; set; }
        public int? Sugars_Unit_Id { get; set; }

        public double? Sodium { get; set; }
        public int? Sodium_Unit_Id { get; set; }

        public double? VitaminA { get; set; }
        public int? VitaminA_Unit_Id { get; set; }

        public double? VitaminC { get; set; }
        public int? VitaminC_Unit_Id { get; set; }

        public double? Calories { get; set; }
        public int? Calories_Unit_Id { get; set; }
    }

    public class Meal_FoodItems
    {
        [Key]
        public int Id { get; set; }
        public int Meal_id { get; set; }
        public int FoodItem_id { get; set; }
        public double Serving_Size { get; set; }
        public string? Serving_Unit { get; set; }
        public int? Serving_Unit_Id { get; set; }
        public int Sequence_no { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public double? Carbs { get; set; }
        public int? Carb_Unit_Id { get; set; }
        public double? Calcium { get; set; }
        public int? Calcium_Unit_Id { get; set; }
        public double? Cholesterol { get; set; }
        public int? Cholesterol_Unit_Id { get; set; }
        public double? Dietary_Fiber { get; set; }
        public int? Dietary_Fiber_Unit_Id { get; set; }
        public double? Saturated_Fat { get; set; }
        public int? Saturated_Fat_Unit_Id { get; set; }
        public double? Polyunsaturated_Fat { get; set; }
        public int? Polyunsaturated_Fat_Unit_Id { get; set; }
        public double? Monounsaturated_Fat { get; set; }
        public int? Monounsaturated_Fat_Unit_Id { get; set; }
        public double? Trans_Fat { get; set; }
        public int? Trans_Fat_Unit_Id { get; set; }

        public double? Total_Fat { get; set; }
        public int? Total_Fat_Unit_Id { get; set; }

        public double? Iron { get; set; }
        public int? Iron_Unit_Id { get; set; }

        public double? Potassium { get; set; }
        public int? Potassium_Unit_Id { get; set; }

        public double? Protein { get; set; }
        public int? Protein_Unit_Id { get; set; }

        public double? Sugars { get; set; }
        public int? Sugars_Unit_Id { get; set; }

        public double? Sodium { get; set; }
        public int? Sodium_Unit_Id { get; set; }

        public double? VitaminA { get; set; }
        public int? VitaminA_Unit_Id { get; set; }

        public double? VitaminC { get; set; }
        public int? VitaminC_Unit_Id { get; set; }

        public double? Calories { get; set; }
        public int? Calories_Unit_Id { get; set; }

    }

    public class Nutrition_Facts
    {
        [Key]
        public int Id { get; set; }
        public int Food_id { get; set; }
        public static double? Carbs { get; set; }
        public int? Carb_Unit_Id { get; set; }
        public double? Calcium { get; set; }
        public int? Calcium_Unit_Id { get; set; }
        public double? Cholesterol { get; set; }
        public int? Cholesterol_Unit_Id { get; set; }
        public double? Dietary_Fiber { get; set; }
        public int? Dietary_Fiber_Unit_Id { get; set; }
        public double? Saturated_Fat { get; set; }
        public int? Saturated_Fat_Unit_Id { get; set; }
        public double? Polyunsaturated_Fat { get; set; }
        public int? Polyunsaturated_Fat_Unit_Id { get; set; }
        public double? Monounsaturated_Fat { get; set; }
        public int? Monounsaturated_Fat_Unit_Id { get; set; }
        public double? Trans_Fat { get; set; }
        public int? Trans_Fat_Unit_Id { get; set; }

        public double? Total_Fat { get; set; }
        public int? Total_Fat_Unit_Id { get; set; }

        public double? Iron { get; set; }
        public int? Iron_Unit_Id { get; set; }

        public double? Potassium { get; set; }
        public int? Potassium_Unit_Id { get; set; }

        public double? Protein { get; set; }
        public int? Protein_Unit_Id { get; set; }

        public double? Sugars { get; set; }
        public int? Sugars_Unit_Id { get; set; }

        public double? Sodium { get; set; }
        public int? Sodium_Unit_Id { get; set; }

        public double? VitaminA { get; set; }
        public int? VitaminA_Unit_Id { get; set; }

        public double? VitaminC { get; set; }
        public int? VitaminC_Unit_Id { get; set; }

        public double? Calories { get; set; }
        public int? Calories_Unit_Id { get; set; }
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
        public int? Serving_Unit_Id { get; set; }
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
        public int Active { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Units
    {
        [Key]
        public int Id { get; set; }
        public bool Active { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }

    public class Diet_Plan_Timing
    {
        [Key]
        public int Id { get; set; }
        public int Diet_Plan_Id { get; set; }
        public int Timing_Id { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }


    }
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
