using AppEnums.cs;
using Business;
using ClinicSystem.Helpers;
using System.ComponentModel;

namespace ClinicSystem.People.Controls
{
    public partial class ViewPersonContacts : UserCtrlDefaultSettings
    {
        private int personId { get; set; }
        public ViewPersonContacts()
        {
            InitializeComponent();
        }
        public void LoadUpPersonContact(int personId)
        {
            this.personId = personId;
            LoadContactData(personId);
        }

        private async void LoadContactData(int personId)
        {
            BindingList<PersonContact> contacts = await PersonContact.GetShortContactInfo(personId);

            CommonOperations.LoadDataToDGV(dgvContact, contacts, lblRecords);
        }

        private void addPersonContactToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Receptionist, EnRole.Owner))
                return;

            AddPersonContacts addContacts = new AddPersonContacts(personId);
            addContacts.ShowDialog();
        }

        private void cmsPeopleContacts_Opening(object sender, CancelEventArgs e)
        {
            if (ValidationHelper.IsDgvEmptyOrNull(dgvContact))
                updatePersonToolStripMenuItem.Enabled = false;
        }

        private void updatePersonToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            if (!ValidationHelper.CheckAccess(EnRole.Receptionist, EnRole.Owner))
                return;

            int contactId = (int)dgvContact.CurrentRow.Cells["ContactID"].Value;
            AddPersonContacts addContacts = new AddPersonContacts(personId, contactId);
            addContacts.ShowDialog();
        }
    }
}
