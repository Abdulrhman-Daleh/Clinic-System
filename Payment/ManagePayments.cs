using Business;
using ClinicSystem.Helpers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicSystem.Payment
{
    public partial class ManagePayments : FormsDefaultSettings
    {
        BindingList<PaymentList> payments = new BindingList<PaymentList>();
        private int appointmentId;
        private string FilterName { get; set; }
        public ManagePayments()
        {
            InitializeComponent();
            appointmentId = -1;
        }
        public ManagePayments(int appointemtnId)
        {
            InitializeComponent();
            this.appointmentId = appointemtnId;
        }
        private void cbFilterBy_KeyPress(object sender, KeyPressEventArgs e) => ValidationHelper.LockComboBox(e);
        private void SetToolTipControlStatus(bool status)
        {
            viewPaymentToolStripMenuItem.Enabled = status;
        }
        private void cmsPayments_Opening(object sender, CancelEventArgs e)
        {
            SetToolTipControlStatus(!ValidationHelper.IsDgvEmptyOrNull(dgvPayments));
        }
        private void btnClose_Click(object sender, System.EventArgs e) => Close();
        private async void ManagePayments_Load(object sender, System.EventArgs e)
        {
            cbFilterBy.Items.AddRange(new object[]
            { "None", "PaymentID", "AppointmentID","Patient", "Doctor" });

            await LoadPaymentsToDGV();

            findAppointmentCtrl1.OnFind += ReciveAppointmentInfo;

            cbFilterBy.SelectedIndex = 0;
        }
        private async void ReciveAppointmentInfo(Appointment appointment)
        {
            if (ValidationHelper.IsEmptyOrNull(appointment))
            {
                this.payments = new BindingList<PaymentList>();
                CommonOperations.ResetDataGrid(dgvPayments, payments, lblRecords, "");
                return;
            }

            this.appointmentId = appointment.AppointmentID;
            await LoadPaymentsToDGV();
        }
        private async Task LoadPaymentsToDGV()
        {
            if (appointmentId <= 0)
                payments = await PaymentList.GetPaymentLists();
            else
                payments = await PaymentList.GetPaymentListByAppointmentId(appointmentId);
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            FilterName = CommonOperations.GetFilterName(cbFilterBy);
            CommonOperations.ResetDataGrid(dgvPayments, payments, lblRecords, txtFilter.Text.Trim());

            ValidationHelper.SetApproperiteMaxLength(txtFilter, new System.Collections.Generic.List<string>() { "PaymentID", "AppointmentID" }, FilterName, 5, 50);

            CommonOperations.HandleSwitchingFilter(cbFilterBy, null, txtFilter, dgvPayments, payments, lblRecords, null);
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (FilterName == "PaymentID" || FilterName == "AppointmentID")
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

                List<object> temp = CommonOperations.FilterData(payments, FilterName, value);

                if (CommonOperations.ResetDataGrid(dgvPayments, payments, lblRecords, value))
                    return;

                CommonOperations.LoadDataToDGV(dgvPayments, temp, lblRecords);
            }
        }
        private void dgvPayments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ValidationHelper.IsDgvEmptyOrNull(dgvPayments))
                return;

            int paymentId = (int)dgvPayments.CurrentRow.Cells["PaymentID"].Value;

            ViewPayment viewPayment = new ViewPayment(paymentId);
            viewPayment.ShowDialog();
        }
        private void viewPaymentToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            int paymentId = (int)dgvPayments.CurrentRow.Cells["PaymentID"].Value;

            ViewPayment viewPayment = new ViewPayment(paymentId);
            viewPayment.ShowDialog();
        }
    }
}
