using Business;
using ClinicSystem.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicSystem.Penaltes.Controls
{
    public partial class ViewPenaltyCtrl : UserCtrlDefaultSettings
    {
        private Penalty penalty;
        public Penalty CurrentPenalty { get { return penalty; } }
        public ViewPenaltyCtrl()
        {
            InitializeComponent();
            CommonOperations.SetUpDefaultControlsValue(new List<Control>()
            {
                lblClosedDate, lblDueDate, lblPrice, lblStatus
            }, "Not Set");
        }
        public async Task LoadPenaltyInfo(int penaltyId)
        {
            penalty = await Penalty.FindPenaltyById(penaltyId);

            if (ValidationHelper.IsEmptyOrNull(penalty, "Penalty is not found"))
            {
                CommonOperations.SetUpDefaultControlsValue(new List<Control>()
                {
                    lblClosedDate, lblDueDate, lblPrice, lblStatus
                }, "Not Set");
                return;
            }

            lblPrice.Text = penalty.PenaltyAmount.ToString();
            lblStatus.Text = penalty.PenaltyStatus.ToString();
            lblDueDate.Text = penalty.PenaltyDueDate.ToShortDateString();

            if (penalty.PenaltyClosedDate.HasValue)
                lblClosedDate.Text = penalty.PenaltyClosedDate.Value.ToShortDateString();
            else
                lblClosedDate.Text = "Not closed"; ;
        }
    }
}
