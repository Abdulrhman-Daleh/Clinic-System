using Business;
using Business.ListingClasses;
using ClinicSystem.Helpers;
using ClinicSystem.Payment;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicSystem.Penaltes
{
    public partial class ManagePenalties : FormsDefaultSettings
    {
        BindingList<PenaltyList> Penalties { get; set; }
        private int appointmentId;
        private string FilterName { get; set; }
        public ManagePenalties()
        {
            InitializeComponent();
        }
        public ManagePenalties(int appointmentId)
        {
            InitializeComponent();
            this.appointmentId = appointmentId;
        }
        private void cbFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidationHelper.LockComboBox(e);
        }
        private void btnClose_Click(object sender, System.EventArgs e) => Close();
        private void RefreshFilter(int newFilterIndex)
        {
            cbFilterBy.SelectedIndex = newFilterIndex;

            CommonOperations.HandleSwitchingFilter(cbFilterBy, null, txtFilter, dgvPenalties, Penalties, lblRecords, null);

            ValidationHelper.SetApproperiteMaxLength(
                txtFilter,
                new List<string> { "PenaltyID" },
                FilterName,
                5, 50);
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            FilterName = CommonOperations.GetFilterName(cbFilterBy);
            RefreshFilter(cbFilterBy.SelectedIndex);
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (FilterName == "PenaltyID" || FilterName == "AppointmentID")
                ValidationHelper.HandleInputType(e, true, false);
            else
                ValidationHelper.HandleInputType(e, false, true);
        }
        private string PreviousText { get; set; } = string.Empty;
        private void txtFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                PerformFilter();
            }
        }
        private void PerformFilter()
        {
            string value = txtFilter.Text.Trim();
            if (PreviousText != value)
            {
                PreviousText = value;

                if (CommonOperations.ResetDataGrid(dgvPenalties, Penalties, lblRecords, value))
                    return;

                List<object> temp = CommonOperations.FilterData(Penalties, FilterName, value);

                CommonOperations.LoadDataToDGV(dgvPenalties, temp, lblRecords);
            }
        }
        private void SetUp()
        {
            cbFilterBy.Items.AddRange(new string[] { "None", "PenaltyID", "Patient", "Status" });
        }
        private async Task LoadPenalties()
        {
            if (appointmentId <= 0)
                Penalties = await PenaltyList.GetAllPenalties();
            else
                Penalties = await PenaltyList.GetAllPenaltiesByAppointmentID(appointmentId);


            CommonOperations.LoadDataToDGV(dgvPenalties, Penalties, lblRecords);
            cbFilterBy.SelectedIndex = 0;
        }
        private async void ManagePenalties_Load(object sender, System.EventArgs e)
        {
            SetUp();
            findAppointmentCtrl1.OnFind += ReciveAppointmentInfo;
            await LoadPenalties();
        }
        private async void ReciveAppointmentInfo(Appointment appointment)
        {
            if (ValidationHelper.IsEmptyOrNull(appointment))
            {
                this.Penalties = new BindingList<PenaltyList>();
                CommonOperations.ResetDataGrid(dgvPenalties, Penalties, lblRecords, "");
                return;
            }

            this.appointmentId = appointment.AppointmentID;
            await LoadPenalties();
        }
        private void payPenaltyToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            int penaltyId = (int)dgvPenalties.CurrentRow.Cells["PenaltyID"].Value;
            int appointmentId = (int)dgvPenalties.CurrentRow.Cells["AppointmentID"].Value;

            AddNewPayment payPenalty = new AddNewPayment(appointmentId, penaltyId, AddNewPayment.EnAddMode.AddImmediately);
            payPenalty.OnSave += RefreshDgv;
            payPenalty.ShowDialog();
        }

        private async void RefreshDgv(Business.Payment payment)
        {
            PenaltyList penalty = await PenaltyList.FindPenaltyListByID(payment.PenaltyID ?? -1);

            if (ValidationHelper.IsEmptyOrNull(penalty, "Penalty is not found"))
                return;

            int targetIndex = CommonOperations.FindTargetIndexOfObj(Penalties, "PenaltyID", penalty.PenaltyID);
            CommonOperations.UpdateAfterAdding(Penalties, penalty, targetIndex);
            lblRecords.Text = $"{dgvPenalties.Rows.Count} records";
        }
        private void viewPaymentToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            int penaltyId = (int)dgvPenalties.CurrentRow.Cells["PenaltyID"].Value;

            ViewPenalty viewPenalty = new ViewPenalty(penaltyId);
            viewPenalty.ShowDialog();
        }
        private void dgvPenalties_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ValidationHelper.IsDgvEmptyOrNull(dgvPenalties))
                return;

            int penaltyId = (int)dgvPenalties.CurrentRow.Cells["PenaltyID"].Value;

            ViewPenalty viewPenalty = new ViewPenalty(penaltyId);
            viewPenalty.ShowDialog();
        }
        private void SetToolTipControlStatus(bool status)
        {
            viewPaymentToolStripMenuItem.Enabled = status;
            payPenaltyToolStripMenuItem.Enabled = status;
        }
        private void cmsPenalties_Opening(object sender, CancelEventArgs e)
        {
            SetToolTipControlStatus(!ValidationHelper.IsDgvEmptyOrNull(dgvPenalties));

            if (ValidationHelper.IsDgvEmptyOrNull(dgvPenalties))
                return;

            int penaltyId = (int)dgvPenalties.CurrentRow.Cells["PenaltyID"].Value;
            payPenaltyToolStripMenuItem.Enabled = Penalty.HasRemainingAmountToPay(penaltyId);
        }
    }
}
