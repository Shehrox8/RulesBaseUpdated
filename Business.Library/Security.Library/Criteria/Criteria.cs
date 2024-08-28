using System;
using System.Collections.Generic;
using System.Text;

namespace Security.BusinessLibrary.Criteria
{
    [Serializable]
    public class Criteria
    {
        public int categoryId;
        public double minPrice;
        public double maxPrice;
        public double domainId;
    }

    [Serializable]
    public class CriteriaForAccommodationPosting
    {
       //public int Id { get; set; }
       //public int AccommodationType_Id { get; set; }
       // public string Location { get; set; }
        //public int Rent { get; set; }
        //public int SizeInSqft { get; set; }
        public int? NoofBedrooms { get; set; }
        public double? NoofBathrooms { get; set; }
        /*public string? Utilities_CableTv { get; set; }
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
        public string Description { get; set; }
        //public DateTime? EntryDate { get; set; }
        //public DateTime? ModifiedDate { get; set; }
        public string EnteredBy { get; set; }
      // public string ModifiedBy { get; set; }
         public string Furnished { get; set; }
         public string Appliances { get; set; }
         public string PetFriendly { get; set; }
         public string Barrier_free_entrancesAndRamps { get; set; }
         public string VisualAids { get; set; }
         public string AccessibleWashroomsInSuite { get; set; }
        public string PersonalOutdoorSpace { get; set; }
        public string SmokingPermitted { get; set; }
        public string ForRentBy { get; set; }*/
       // public int AggreementType_Id { get; set; }
       // public int AdvancePayment { get; set; }

        //public string City { get; set; }
        public string Title { get; set; }
        //public string StreetAddress { get; set; }
        //public string State { get; set; }
        //public string Country { get; set; }
        //public int ZipCode { get; set; }
       // public int PhoneNumber { get; set; }

        
        
        //public string Photo { get; set; }
       

    }

    [Serializable]

    public class CriteriaForCommunityEvent
    {
        public string Location { get; set; }
        public string Name { get; set; }

        public string HostName { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    [Serializable]

    public class CriteriaForMasjid
    {
        public string City { get; set; }
        public string Name { get; set; }
    }



}
