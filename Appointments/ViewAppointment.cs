using AppEnums.cs;
using Business;
using ClinicSystem.Helpers;

namespace ClinicSystem.Appointments
{
    public partial class ViewAppointment : FormsDefaultSettings
    {
        private readonly int AppointmentId;
        private readonly string ResetDefaultValue = "Not Set";
        public ViewAppointment(int appointmentId)
        {
            InitializeComponent();
            AppointmentId = appointmentId;
        }
        public ViewAppointment()
        {
            InitializeComponent();
            findAppointmentCtrl1.OnFind += ReciveAppointmentId;
        }
        private void ReciveAppointmentId(Appointment appointment)
        {
            SetAppointment(appointment);
        }
        private void btnClose_Click(object sender, System.EventArgs e) => Close();
        private void SetAppointment(Appointment appointment)
        {
            if (ValidationHelper.IsEmptyOrNull(appointment))
            {
                btnReschedule.Enabled = false;
                patientInfoCtrl1.LoadPatientInfo(null);
                viewPersonInfoCtrl1.SetData(null);
                viewPersonContacts1.LoadUpPersonContact(-1);

                CommonOperations.SetUpDefaultControlsValue(new System.Collections.Generic.List<System.Windows.Forms.Control>()
                {
                    lblStatus, lblAppointmentId
                }, ResetDefaultValue);
                btnReschedule.Enabled = false;
                return;
            }

            patientInfoCtrl1.LoadPatientInfo(appointment.Patient);
            viewPersonContacts1.LoadUpPersonContact(appointment.Patient.PersonId);
            viewPersonInfoCtrl1.SetData(appointment.Staff);
            lblAppointmentId.Text = appointment.Patient.GetFullName() + " . " + appointment.Staff.Role.ToString() + " . " + appointment.Staff.GetFullName();
            lblStatus.Text = appointment.AppointmentStatuses.ToString();
            btnReschedule.Enabled = appointment.IsStillActive();
        }

        public delegate void SendAppointmentOnSave(Appointment appointment);
        public event SendAppointmentOnSave OnSave;
        private void btnReschedule_Click(object sender, System.EventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Receptionist, EnRole.Owner))
                return;

            BookAppointment rescheduleAppointment = new BookAppointment(findAppointmentCtrl1.CurrentAppointment.AppointmentID, EnAppointmentStatuses.Rescheduled);

            rescheduleAppointment.OnSave += RescheduleAppointment_OnSave;
            rescheduleAppointment.ShowDialog();
        }
        private void RescheduleAppointment_OnSave(Appointment appointment)
        {
            OnSave?.Invoke(appointment);
        }
        private async void ViewAppointment_Load(object sender, System.EventArgs e)
        {
            if (AppointmentId > 0)
            {
                await findAppointmentCtrl1.LoadAppointmentInfo(AppointmentId);
                lblAppointmentId.Text = $"App- {AppointmentId}";

                SetAppointment(findAppointmentCtrl1.CurrentAppointment);
            }

            lblAppointmentId.Text = "Enter appointment id to view details";
        }
    }
}
