namespace PartyPlannerApp
{
    public partial class FormHome : Form
    {
        static List<Party> parties = new List<Party>();
        static List<Guest> guests = new List<Guest>();
        BindingSource PartiesBindingSource = new BindingSource();
        BindingSource GuestsBindingSource = new BindingSource();

        public FormHome()
        {
            InitializeComponent();
            // Hide tabControl buttons
            tabControlHome.Appearance = TabAppearance.FlatButtons;
            tabControlHome.ItemSize = new Size(0, 1);
            tabControlHome.SizeMode = TabSizeMode.Fixed;
            // Add demo parties to the listbox
            parties.Add(new Party { Name = "Party01" });
            parties.Add(new Party { Name = "Party02" });
            parties.Add(new Party { Name = "Party03" });
            // Refresh ListBoxParty
            refreshParty();
        }

        public void refreshParty()
        {
            // Set the data source for the binding
            PartiesBindingSource.DataSource = parties;
            // Set the binding to the listbox
            listBoxParty.DataSource = null;
            listBoxParty.DataSource = PartiesBindingSource;
            listBoxParty.DisplayMember = "Name";
        }

        public void refreshGuest()
        {
            // Set the data source for the binding
            GuestsBindingSource.DataSource = guests;
            // Set the binding to the listbox
            listBoxGuests.DataSource = null;
            listBoxGuests.DataSource = GuestsBindingSource;
            listBoxGuests.DisplayMember = "Name";
        }

        private void buttonNewParty_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageParty;
            buttonSaveParty.Visible = false;
            buttonCreateParty.Visible = true;

        }

        private void buttonEditParty_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageParty;
            textBoxPartyName.Text = parties[listBoxParty.SelectedIndex].Name;            
            buttonSaveParty.Visible = true;
            buttonCreateParty.Visible = false;

        }

        private void buttonDeleteParty_Click(object sender, EventArgs e)
        {
            int selectedIndex = listBoxParty.SelectedIndex;
            parties.RemoveAt(selectedIndex);
            refreshParty();
        }

        private void buttonCreateParty_Click(object sender, EventArgs e)
        {
            parties.Add(new Party { Name = textBoxPartyName.Text, StartingTime = dateTimeStartTime.Value, EndingTime = dateTimeEndTime.Value });
            tabControlHome.SelectedTab = tabPageHome;
            refreshParty();
        }

        private void buttonSaveParty_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageHome;
            parties[listBoxParty.SelectedIndex].Name = textBoxPartyName.Text;
            refreshParty();
        }

        private void buttonReturnParty_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageHome;
        }

        private void buttonAddLocation_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageLocation;
        }

        private void buttonAddNewLocation_Click(object sender, EventArgs e)
        {
            Location location = new Location { Name = textBoxLocationName.Text, Street = textBoxLocationStreet.Text, City = textBoxLocationCity.Text, PostalCode = textBoxLocationPostalCode.Text };
            labelLocation.Text = textBoxLocationName.Text + ", " + textBoxLocationStreet.Text + ", " + textBoxLocationCity.Text + ", " + textBoxLocationPostalCode.Text;
            tabControlHome.SelectedTab = tabPageParty;
        }

        private void buttonReturnLocation_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageParty;
        }

        private void buttonAddGuest_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageGuest;

        }

        private void buttonEditGuest_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageGuest;
        }

        private void buttonRemoveGuest_Click(object sender, EventArgs e)
        {
            int selectedIndex = listBoxGuests.SelectedIndex;
            guests.RemoveAt(selectedIndex);
            refreshGuest();

        }

        private void buttonAddNewGuest_Click(object sender, EventArgs e)
        {
            guests.Add(new Guest { Name = textBoxGuestName.Text, Surname = textBoxGuestSurname.Text, Age = (int)numericUpDownGuestAge.Value });
            tabControlHome.SelectedTab = tabPageParty;
            refreshGuest();
        }

        private void buttonReturnGuest_Click(object sender, EventArgs e)
        {
            tabControlHome.SelectedTab = tabPageParty;
            refreshGuest();
        }
    }
}