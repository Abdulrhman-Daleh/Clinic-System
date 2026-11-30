using Business;
using ClinicSystem.Helpers;

namespace ClinicSystem.Penaltes
{
    public partial class ViewPenalty : FormsDefaultSettings
    {
        public ViewPenalty(int penaltyId)
        {
            InitializeComponent();
            FillCtrls(penaltyId);
        }
        private async void FillCtrls(int penaltyId)
        {
            await viewPenaltyCtrl1.LoadPenaltyInfo(penaltyId);

            Penalty penalty = viewPenaltyCtrl1.CurrentPenalty;
            if (ValidationHelper.IsEmptyOrNull(penalty))
                return;

            await viewAppointmentInfoCtrl1.LoadUpAppointmentInfo(penalty.AppointmentID);

            viewPersonInfoCtrl1.SetData(viewAppointmentInfoCtrl1.CurrentAppointment.Patient);
        }
        private void btnClose_Click(object sender, System.EventArgs e) => Close();
    }
}
