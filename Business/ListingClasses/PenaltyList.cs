using Data_Access;
using Data_Access.ListingDTOs;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Business.ListingClasses
{
    public class PenaltyList
    {
        public int PenaltyID { get; set; }
        public string Patient { get; set; }
        public decimal Price { get; set; }
        public DateTime PenaltyDueDate { get; set; }
        public DateTime? PenaltyClosedDate { get; set; }
        public string Status { get; set; }
        public int AppointmentID { get; set; }
        private static PenaltyList FromDto(PenaltyListDto penalty)
        {
            return new PenaltyList()
            {
                PenaltyID = penalty.PenaltyID,
                Patient = penalty.Patient,
                Price = penalty.Price,
                PenaltyDueDate = penalty.PenaltyDueDate,
                PenaltyClosedDate = penalty.PenaltyClosedDate,
                Status = penalty.Status,
                AppointmentID = penalty.AppointmentID,
            };
        }
        public async static Task<BindingList<PenaltyList>> GetAllPenalties()
        {
            BindingList<PenaltyList> penalties = new BindingList<PenaltyList>();

            foreach (PenaltyListDto penaltyDto in await PenaltyData.GetAllPenalties())
                penalties.Add(FromDto(penaltyDto));

            return penalties;
        }
        public async static Task<BindingList<PenaltyList>> GetAllPenaltiesByAppointmentID(int appointmentId)
        {
            BindingList<PenaltyList> penalties = new BindingList<PenaltyList>();

            foreach (PenaltyListDto penaltyDto in await PenaltyData.GetAllPenaltiesByAppointmentID(appointmentId))
                penalties.Add(FromDto(penaltyDto));

            return penalties;
        }
        public static async Task<PenaltyList> FindPenaltyListByID(int penaltyId)
        {
            return FromDto(await PenaltyData.FindPenaltyListByID(penaltyId));
        }
    }
}
