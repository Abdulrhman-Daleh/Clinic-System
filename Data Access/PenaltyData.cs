using AppEnums.cs;
using Data_Access.DTOs;
using Data_Access.ListingDTOs;
using Log;
using LoggerMessage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Data_Access
{
    public class PenaltyData
    {
        private static PenaltyListDto PenaltyListMapper(SqlDataReader reader)
        {
            try
            {
                return new PenaltyListDto()
                {
                    PenaltyID = (int)reader["PenaltyID"],
                    Patient = (string)reader["Patient"],
                    Price = (decimal)reader["Price"],
                    PenaltyClosedDate = (reader["PenaltyClosedDate"] == DBNull.Value) ? (DateTime?)null : (DateTime)reader["PenaltyClosedDate"],
                    PenaltyDueDate = (DateTime)reader["PenaltyDueDate"],
                    Status = (string)reader["Status"],
                    AppointmentID = (int)reader["AppointmentID"]
                };
            }
            catch (Exception ex)
            {
                Logger.LogMessage(new LogMessageInformation(ex.Message, "PenaltyData", "Application", EventLogEntryType.Error));
                return null;
            }
        }
        public static async Task<BindingList<PenaltyListDto>> GetAllPenalties()
        {
            string query = @"select 
				PenaltyID,
                appo.AppointmentID,
				concat(person.Firstname, ' ', person.Lastname) as Patient,
				PenaltyAmount as Price,
				PenaltyDueDate,
				PenaltyClosedDate,
				s.PenaltyStatusText as Status
			from Penalties as p
				inner join Appointments as appo on appo.AppointmentID = p.AppointmentID
				inner join Patients as pat on pat.PatientID = appo.PatientID
				inner join People as person on person.PersonID = pat.PersonID
				inner join PenaltyStatuses as s on s.PenaltyStatusID = p.PenaltyStatusID
                ";
            return await DataAccessHelper.ExecuteObjectList(query, null, PenaltyListMapper);
        }
        public static async Task<BindingList<PenaltyListDto>> GetAllPenaltiesByAppointmentID(int appointmentId)
        {
            string query = @"select 
				PenaltyID,
                appo.AppointmentID,
				concat(person.Firstname, ' ', person.Lastname) as Patient,
				PenaltyAmount as Price,
				PenaltyDueDate,
				PenaltyClosedDate,
				s.PenaltyStatusText as Status
			from Penalties as p
				inner join Appointments as appo on appo.AppointmentID = p.AppointmentID
				inner join Patients as pat on pat.PatientID = appo.PatientID
				inner join People as person on person.PersonID = pat.PersonID
				inner join PenaltyStatuses as s on s.PenaltyStatusID = p.PenaltyStatusID
                where appo.AppointmentID = @appointmentId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@appointmentId", SqlDbType.Int) { Value =  appointmentId }
            };

            return await DataAccessHelper.ExecuteObjectList(query, parameters, PenaltyListMapper);
        }
        public static async Task<PenaltyListDto> FindPenaltyListByID(int penaltyId)
        {
            string query = @"select 
				PenaltyID,
                appo.AppointmentID,
				concat(person.Firstname, ' ', person.Lastname) as Patient,
				PenaltyAmount as Price,
				PenaltyDueDate,
				PenaltyClosedDate,
				s.PenaltyStatusText as Status
			from Penalties as p
				inner join Appointments as appo on appo.AppointmentID = p.AppointmentID
				inner join Patients as pat on pat.PatientID = appo.PatientID
				inner join People as person on person.PersonID = pat.PersonID
				inner join PenaltyStatuses as s on s.PenaltyStatusID = p.PenaltyStatusID
                where p.PenaltyID = @PenaltyId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@PenaltyId", SqlDbType.Int) {Value = penaltyId},
            };

            return await DataAccessHelper.ExecuteOneObject(query, parameters, PenaltyListMapper);
        }
        private static PenaltyDto PenaltyMapper(SqlDataReader reader)
        {
            try
            {
                return new PenaltyDto()
                {
                    PenaltyID = (int)reader["PenaltyID"],
                    PenaltyClosedDate = (reader["PenaltyClosedDate"] == DBNull.Value) ? (DateTime?)null : (DateTime)reader["PenaltyClosedDate"],
                    PenaltyDueDate = (DateTime)reader["PenaltyDueDate"],
                    PenaltyStatus = (EnPenaltyStatuses)reader["PenaltyStatusID"],
                    AppointmentID = (int)reader["AppointmentID"],
                    PenaltyAmount = (decimal)reader["PenaltyAmount"],
                    PenaltyWrittenDate = (DateTime)reader["PenaltyWrittenDate"],
                    PolicyID = (int)reader["PolicyID"],
                };
            }
            catch (Exception ex)
            {
                Logger.LogMessage(new LogMessageInformation(ex.Message, "PenaltyData", "Application", EventLogEntryType.Error));
                return null;
            }
        }
        public static async Task<PenaltyDto> FindPenaltyById(int penaltyId)
        {
            string query = @"select PenaltyID, PenaltyStatusID, AppointmentID, PenaltyAmount, PenaltyWrittenDate, PolicyID,
            PenaltyDueDate, PenaltyClosedDate from Penalties
            	where PenaltyID = @PenaltyId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@PenaltyId", SqlDbType.Int) {Value = penaltyId},
            };

            return await DataAccessHelper.ExecuteOneObject(query, parameters, PenaltyMapper);
        }
        public static bool PatientHasAPenalty(int patientId)
        {
            string query = @"select
				 1
				from Penalties as p
				inner join PenaltyStatuses as pStatus on p.PenaltyStatusID = pStatus.PenaltyStatusID
				inner join Appointments as appo on appo.AppointmentID = p.AppointmentID
				where pStatus.PenaltyStatusText in ('Unpaid', 'Overdue') and p.PenaltyClosedDate is null and appo.PatientID = @patientId
				and p.PenaltyID not in
				(
					select PenaltyID from Payments as pay
					inner join PaymentStatuses as payStatus on pay.PaymentStatusID = pay.PaymentStatusID
					where payStatus.PaymentStatusText not in ('Completed', 'Cancelled')
				)";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@patientId", SqlDbType.Int) { Value =  patientId}
            };

            object result = DataAccessHelper.ExecuteScalar(query, parameters);

            if (result != null && int.TryParse(result.ToString(), out int r))
                return r > 0;

            return false;
        }
        public static bool PatientHasFreezePeriod(int patientId)
        {
            string query = @"select
				 1
				from Penalties as p
				inner join PenaltyStatuses as pStatus on p.PenaltyStatusID = pStatus.PenaltyStatusID
				inner join Appointments as appo on appo.AppointmentID = p.AppointmentID
				inner join AppointmentTypes as appoTypes on appoTypes.AppointmentTypeID = appo.AppointmentTypeID
				inner join Policies as policy on policy.PolicyID = p.PolicyID
				where appoTypes.AppointmentTypeText = 'No Show' and GETDATE() <= DATEADD(year, policy.NoShowFreezeDays, p.PenaltyWrittenDate)
				and appo.PatientID = @patientId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@patientId", SqlDbType.Int) { Value =  patientId}
            };

            object result = DataAccessHelper.ExecuteScalar(query, parameters);

            if (result != null && int.TryParse(result.ToString(), out int r))
                return r > 0;

            return false;
        }
        public static decimal RemainingAmountToPay(int penaltyId)
        {
            decimal amount = 0;

            string query = @"select 
                (
                    PenaltyAmount - 
                 (select ISNULL((select Sum(PaymentAmount) from Payments
        	        where PenaltyID = @PenaltyId), 0))
                ) 
                from Penalties
	            where PenaltyID = @PenaltyId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@PenaltyId", SqlDbType.Int) { Value =  penaltyId}
            };

            object result = DataAccessHelper.ExecuteScalar(query, parameters);

            if (result != null && decimal.TryParse(result.ToString(), out decimal r))
                amount = r;

            return amount;
        }
    }
}
