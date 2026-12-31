using AppEnums.cs;
using ClinicSystem.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace ClinicSystem.Medicine
{
    public partial class ManageMedicines : FormsDefaultSettings
    {
        private BindingList<Business.Medicine> Medicines { get; set; }
        private string FilterName { get; set; }
        public ManageMedicines()
        {
            InitializeComponent();
        }
        private void RefreshFilter(int newFilterIndex)
        {
            cbFilterBy.SelectedIndex = newFilterIndex;
            CommonOperations.HandleSwitchingFilter(cbFilterBy, null, txtFilter, dgvMedicines, Medicines, lblRecords, null);
            ValidationHelper.SetApproperiteMaxLength(txtFilter, new List<string> { "MedicineID" }, FilterName,
                5, 10);
        }
        private void SetUp()
        {
            cbFilterBy.Items.AddRange(new object[]
            {
                "None",
                "MedicineID",
                "DrugName",
                "StrengthUnitText",
                "DosageFormText"
            });

            cbFilterBy.SelectedIndex = 0;
        }
        private void cbFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidationHelper.LockComboBox(e);
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (FilterName == "MedicineID")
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

                if (CommonOperations.ResetDataGrid(dgvMedicines, Medicines, lblRecords, value.ToString()))
                    return;

                List<object> temp = CommonOperations.FilterData(Medicines, FilterName, value);
                CommonOperations.LoadDataToDGV(dgvMedicines, temp, lblRecords);
            }
        }
        private async void LoadMedicineInfo()
        {
            Medicines = await Business.Medicine.GetMedicines();

            CommonOperations.LoadDataToDGV(
                dgvMedicines, Medicines, lblRecords);

            RefreshFilter(0);
        }
        private void ManageMedicines_Load(object sender, EventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Owner, EnRole.Doctor))
            {
                Close();
                return;
            }

            LoadMedicineInfo();
            SetUp();
        }
        private void btnClose_Click(object sender, EventArgs e) => Close();
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterName = CommonOperations.GetFilterName(cbFilterBy);
            RefreshFilter(cbFilterBy.SelectedIndex);
        }
        private void SetControlEnableStatus(bool status)
        {
            updateMedicineToolStripMenuItem.Enabled = status;
        }
        private void cmsMedicine_Opening(object sender, CancelEventArgs e)
        {
            SetControlEnableStatus(
                !ValidationHelper.IsDgvEmptyOrNull(dgvMedicines));
        }
        private void RefreshDgv(Business.Medicine m)
        {
            int targetIndex = CommonOperations.FindTargetIndexOfObj(Medicines, "MedicineID", m);
            CommonOperations.UpdateAfterAdding(Medicines, m, targetIndex);

            lblRecords.Text = $"{dgvMedicines.Rows.Count} records";
        }
        private void addNewMedicineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Owner, EnRole.Doctor))
                return;

            AddUpdateMedicine addMedicine = new AddUpdateMedicine();

            addMedicine.OnSave += RefreshDgv;
            addMedicine.ShowDialog();
        }
        private void updateMedicineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Owner, EnRole.Doctor))
                return;

            if (ValidationHelper.IsDgvEmptyOrNull(dgvMedicines))
                return;

            int medicineID = (int)dgvMedicines.CurrentRow.Cells["MedicineID"].Value;

            AddUpdateMedicine updateMedicine =
                new AddUpdateMedicine(medicineID);

            updateMedicine.OnSave += RefreshDgv;
            updateMedicine.ShowDialog();
        }
        private void dgvMedicines_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Owner, EnRole.Doctor))
                return;

            if (ValidationHelper.IsDgvEmptyOrNull(dgvMedicines))
                return;

            if (e.RowIndex < 0)
                return;

            int medicineID = (int)dgvMedicines.Rows[e.RowIndex].Cells[0].Value;

            AddUpdateMedicine updateMedicine =
                new AddUpdateMedicine(medicineID);

            updateMedicine.OnSave += RefreshDgv;
            updateMedicine.ShowDialog();
        }
    }
}
