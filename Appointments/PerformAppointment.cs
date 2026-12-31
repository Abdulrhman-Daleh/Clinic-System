using AppEnums.cs;
using Business;
using ClinicSystem.Appointments.SOAPNotes;
using ClinicSystem.Helpers;
using ClinicSystem.Insurance;
using ClinicSystem.LabOrderTest;
using ClinicSystem.MedicalRecord;
using ClinicSystem.Medicine.Prescription;
using ClinicSystem.Payment;
using ClinicSystem.Referral;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ClinicSystem.Appointments
{
    public partial class PerformAppointment : FormsDefaultSettings
    {
        private Appointment Appointment { get; set; }
        private Business.MedicalRecord MedicalRecord { get; set; }
        private Business.Insurance Insurance { get; set; }

        private readonly int _appointmentId;
        public PerformAppointment(int appointmentId)
        {
            InitializeComponent();

            _appointmentId = appointmentId;
            Load += PerformAppointment_Load;
            findPolicyInfo1.SendPolicy += FindPolicyInfo1_SendPolicy;
        }

        private Policy foundpolicy = null;
        private void FindPolicyInfo1_SendPolicy(Policy policy)
        {
            this.foundpolicy = policy;
        }

        public delegate void SendAppointmentInfo(Appointment appointment);
        public event SendAppointmentInfo OnSave;
        private async void PerformAppointment_Load(object sender, System.EventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Doctor, EnRole.Receptionist))
            {
                Close();
                return;
            }

            Appointment = await Appointment.FindAppointmentByID(_appointmentId);
            SetUpForm();
        }
        private async void SetUpForm()
        {
            if (ValidationHelper.IsEmptyOrNull(Appointment))
            {
                CommonOperations.SetUpDefaultControlsValue(new List<Control>()
                {
                    lblAppointmentId, lblPatientName, lblName, lblAllergies, lblCurrentMedication, lblInsurance, lblStatus, lblMedicalRecord, lblType
                }, "Not Set");

                lnkViewInsurance.Enabled = false;
                lnkViewMedicalRecord.Enabled = false;
                return;
            }

            if (Appointment.IsAppointmentOutDated())
            {
                MessageBox.Show("Appointment got outdated it's no longer available choose a policy to close it", "policy required", MessageBoxButtons.OK, MessageBoxIcon.Error);
                gbActions.Enabled = false;
                gbPatient.Enabled = false;
                gbSOAPNote.Enabled = false;
                return;
            }

            MedicalRecord = await Business.MedicalRecord.FindMedicalRecordByPatientID(Appointment.PatientID);
            Insurance = await Business.Insurance.FindInsuranceByPatientId(Appointment.PatientID);

            lblAppointmentId.Text = Appointment.AppointmentDate.ToShortDateString() + " . " + Appointment.AppointmentTime.ToString(@"hh\mm") + " - " + Appointment.AppointmentEndTime.ToString(@"hh\mm");
            lblName.Text = Appointment.Patient.GetFullName() + " . Dr. " + Global.CurrentLoggedInStaff.GetFullName();

            lblType.Text = $"[{Appointment.AppointmentTypes}]";

            lblStatus.Text = $"[{Appointment.AppointmentStatuses}]";

            lblPatientName.Text = $"{Appointment.Patient.GetFullName()} . since {Appointment.Patient.RegisterDate.ToShortDateString()} . {Appointment.Patient.GetTotalVisits()} vists";

            lnkSOAPNote.Enabled = !Appointment.HasSOAPNotes();
            lnkPayment.Enabled = !Appointment.HasPayment();
            lnkPrescribe.Enabled = !Appointment.HasPrescription();
            lnkRefer.Enabled = !Appointment.HasReferral();

            SetUpMedicalRecord();
            SetUpInsurance();
        }
        private void SetUpMedicalRecord()
        {
            if (ValidationHelper.IsEmptyOrNull(MedicalRecord))
            {
                CommonOperations.SetUpDefaultControlsValue(new List<Control>()
                {
                    lblCurrentMedication, lblMedicalRecord, lblAllergies
                }, "Not Set");

                lnkViewMedicalRecord.Enabled = false;
                lnkSOAPNote.Enabled = false;
                return;
            }

            string Allergies = ValidationHelper.IsEmptyOrNull(MedicalRecord.Allergies) ? "None" : MedicalRecord.Allergies;
            string CurrentMedication = ValidationHelper.IsEmptyOrNull(MedicalRecord.CurrentMedication) ? "None" : MedicalRecord.CurrentMedication;

            lblAllergies.Text = $"Allergies - {Allergies}";
            lblCurrentMedication.Text = $"Current medication - {CurrentMedication}";
            lblMedicalRecord.Text = $"Medical record - {MedicalRecord.MedicalNumber} . {Appointment.AppointmentTypes}";
        }
        private void SetUpInsurance()
        {
            if (ValidationHelper.IsEmptyOrNull(Insurance))
            {
                lblInsurance.Text = "None";
                lnkViewInsurance.Enabled = false;
                return;
            }

            bool IsActive = ValidationHelper.Date1BeforeDate2(Insurance.CoverageStartDate, Insurance.CoverageEndDate);

            lblInsurance.Text = $"Insurance - {Insurance.InsuranceProvider} {Insurance.PolicyNumber} . ";
            if (IsActive)
            {
                lblInsurance.Text += "[Active]";
                lnkViewInsurance.Enabled = true;
            }
            else
            {
                lblInsurance.Text += "[Not Active]";
                lnkViewInsurance.Enabled = false;
            }
        }
        private void lnkViewMedicalRecord_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Doctor, EnRole.Nurse))
                return;

            if (MedicalRecord == null)
                return;

            ViewMedicalRecord medicalRecord = new ViewMedicalRecord(MedicalRecord.MedicalRecordID);
            medicalRecord.ShowDialog();
        }
        private void lnkViewInsurance_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Doctor, EnRole.Receptionist))
                return;

            if (Insurance == null)
                return;

            ViewInsuranceInfo viewInsurance = new ViewInsuranceInfo(Insurance.InsuranceID);
            viewInsurance.ShowDialog();
        }
        private void BtnCancel_Click(object sender, System.EventArgs e) => Close();
        private void lnkSOAPNote_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Doctor))
                return;

            if (Appointment == null)
                return;

            AddUpdateSOAPNote writeSOAP = new AddUpdateSOAPNote(Appointment.AppointmentID);
            writeSOAP.OnSave += ReciveNotifyOnNoteSave;
            writeSOAP.ShowDialog();
        }
        private void ReciveNotifyOnNoteSave() => lnkSOAPNote.Enabled = false;
        private async void btnSave_Click(object sender, System.EventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Doctor, EnRole.Receptionist))
                return;

            if (Appointment == null)
                return;

            var currentStatus = Appointment.AppointmentStatuses;
            Appointment.AppointmentStatuses = EnAppointmentStatuses.Completed;

            OperationResult result = await Appointment.Save(addedPayment, foundpolicy, currentStatus);
            MessageBox.Show(result.Message, result.Title, MessageBoxButtons.OK, result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (!result.IsSuccess)
                return;

            btnSave.Enabled = false;
            OnSave?.Invoke(Appointment);
        }
        private void lnkPrescribe_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Doctor))
                return;

            if (Appointment == null)
                return;

            CreatePrescribion prescribe = new CreatePrescribion(Appointment.AppointmentID);
            prescribe.OnSave += ReciveNotifyOnPrescriptionAdd;
            prescribe.ShowDialog();
        }
        private void ReciveNotifyOnPrescriptionAdd() => lnkPrescribe.Enabled = false;
        private void lnkOrderTests_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Doctor))
                return;

            if (Appointment == null)
                return;

            AddUpdateLabTest addLabTest = new AddUpdateLabTest(Appointment.AppointmentID);
            addLabTest.ShowDialog();
        }
        private void lnkRefer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Doctor))
                return;

            AddUpdateReferral addRef = new AddUpdateReferral(Appointment.AppointmentID, EnMode.Add);
            addRef.OnSave += ReciveRefInfo;
            addRef.ShowDialog();
        }
        private void ReciveRefInfo(Business.Referral refInfo) => lnkRefer.Enabled = false;
        private void lnkPayment_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddNewPayment addPayment = new AddNewPayment(Appointment.AppointmentID, null, AddNewPayment.EnAddMode.ReturnDtaft);
            addPayment.OnSave += RecivePaymentInfo;
            addPayment.ShowDialog();
        }

        private Business.Payment addedPayment = null;
        private void RecivePaymentInfo(Business.Payment paymentInfo)
        {
            addedPayment = paymentInfo;
            lnkPayment.Enabled = false;
        }
    }
}
