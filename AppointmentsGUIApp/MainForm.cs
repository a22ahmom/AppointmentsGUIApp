namespace AppointmentsApp
{
    public partial class MainForm : Form
    {
        private const int maxElements = 100;    // Maximum number of appointments that can be stored
        private BookingManager bookingManager = new BookingManager(maxElements);

        /// <summary>
        /// Constructor for the MainForm class. Initializes the form and sets up the GUI components.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            InitializeGUI();
        }

        /// <summary>
        /// Initializes the graphical user interface components of the appointment manager.
        /// This method sets the form's properties, populates combo boxes with enum values,
        /// and sets default selections for the combo boxes.
        /// </summary>
        private void InitializeGUI()
        {
            // Set form properties
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "The Appointment Manager by <Sahand>";

            // Populate combo boxes with enum values
            string[] visitNames = Enum.GetNames(typeof(VisitType));
            string[] careNames = Enum.GetNames(typeof(CareType));
            string[] filterByProvider = Enum.GetNames(typeof(CareType));

            // Set data sources for combo boxes
            cmbVisitProvider.DataSource = visitNames;
            cmbCareProvider.DataSource = careNames;
            cmbFilterProvider.DataSource = filterByProvider;
            cmbFilterMonths.DataSource = Enum.GetValues(typeof(Months));

            // Set default selections for combo boxes
            cmbVisitProvider.SelectedIndex = (int)VisitType.RoutineCheck;
            cmbCareProvider.SelectedIndex = (int)CareType.Doctor;
            cmbFilterProvider.SelectedIndex = (int)CareType.Doctor;
            cmbFilterMonths.SelectedIndex = (int)Months.January;
        }

        /// <summary>
        /// Handles the Click event of the Add appointment button. Reads the appointment details from the
        /// input fields, validates the input, and if valid, adds the new appointment to the booking manager.
        /// </summary>
        /// <param name="sender">The instance that triggered the event, in this case the Add button.</param>
        /// <param name="e">Contains additional data related to the event (can be empty or specified).</param>
        private void BtnAddAppointment_Click(object sender, EventArgs e)
        {
            // Read and validate the appointment details from the input fields
            Appointment appointment = ReadAppointment();

            // If the appointment is valid, add it to the booking manager and update the GUI
            if (appointment != null)
            {
                bool success = bookingManager.AddNewAppointment(appointment);
                if (success)
                {
                    UpdateGUI();
                    // Select the newly added appointment in the list
                    lstDisplayAppointments.SelectedIndex = bookingManager.NumOfElements - 1;
                }
                else
                {
                    success = false;
                }
            }
        }

        /// <summary>
        /// Reads user input from the appointment form fields, validates the input, 
        /// and creates an Appointment object if the input is valid.
        /// </summary>
        /// <returns>Returns an Appointment object if all validation was successfull, otherwise null.</returns>
        private Appointment ReadAppointment()
        {
            string firstName = txtFirstName.Text;
            string lastName = txtLastName.Text;
            DateTime appointmentDateAndTime = dtpDate.Value;

            // Create an Appointment object with the provided input
            Appointment appointment = new Appointment(firstName, lastName, appointmentDateAndTime);

            // Validate the first and last name fields and the appointment date
            bool validateFirstAndLastName = (string.IsNullOrWhiteSpace(txtFirstName.Text)) 
                                        ||  (string.IsNullOrWhiteSpace(txtLastName.Text));
            bool validateDateTimePicker = dtpDate.Value < DateTime.Now;

            // If any validation fails, show an appropriate message and return null
            if (validateFirstAndLastName)
            {
                MessageBox.Show("Please enter your first and/or last name.");
                txtFirstName.Focus();
                return null;
            }

            if (validateDateTimePicker)
            {
                MessageBox.Show("The appointment cannot be in the present or in the past!");
                dtpDate.Focus();
                return null;
            }

            // If all validations pass, set the properties of the appointment object and return it
            appointment.FirstName = txtFirstName.Text;
            appointment.LastName = txtLastName.Text;
            appointment.AppointmentDateAndTime = dtpDate.Value;
            appointment.VisitType = (VisitType)cmbVisitProvider.SelectedIndex;
            appointment.CareType = (CareType)cmbCareProvider.SelectedIndex;
            appointment.Notes = txtNotes.Text;

            return appointment;
        }

        /// <summary>
        /// Refreshes the appointment list display and updates the total number of appointments shown in the GUI.
        /// </summary>
        private void UpdateGUI()
        {
            lstDisplayAppointments.Items.Clear();   // Clear the current list of appointments displayed

            // Get the string representations of all appointments from the booking manager
            string[] appointmentStrings = bookingManager.GetInfoStrings();  

            if (appointmentStrings != null)
            {
                // Add the appointment strings to the list box for display
                lstDisplayAppointments.Items.AddRange(appointmentStrings);
            }

            // Update the label to show the total number of appointments
            lblTotalAppointments.Text = $"Total: {bookingManager.NumOfElements}";
        }

        /// <summary>
        /// Handles the Click event of the Remove button. Removes the selected appointment 
        /// from the booking manager and updates the GUI to reflect the change.
        /// </summary>
        /// <param name="sender">The instance that triggered the event.</param>
        /// <param name="e">Contains additional data related to the event (can be empty or specified).</param>
        private void BtnRemoveAppointment_Click(object sender, EventArgs e)
        {
            // Get the index of the selected appointment in the list
            int index = lstDisplayAppointments.SelectedIndex;

            // If an appointment is selected, remove it from the booking manager and update the GUI.
            if (index != -1)
            {
                bookingManager.RemoveAppointment(index);    // Remove the appointment at the specified index
                UpdateGUI();
                
                // After removing the appointment, select the previous appointment in the list
                // if it exists, otherwise select the first appointment (if any remain).
                if ((index - 1) >= 0)
                    lstDisplayAppointments.SelectedIndex = Math.Max(0, index - 1);
            }
        }

        /// <summary>
        /// Handles the event that occurs when the selected appointment in the list changes, updating the form fields to
        /// display the details of the newly selected appointment.
        /// </summary>
        /// <param name="sender">The instance that triggered the event, usually the list box containing the appointments.</param>
        /// <param name="e">The event data associated with the selected index change event.</param>
        private void LstDisplayAppointments_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the index of the newly selected appointment in the list
            int index = lstDisplayAppointments.SelectedIndex;

            // If an appointment is selected, retrieve its details from the
            // booking manager and update the form fields accordingly.
            if (index != -1)
            {
                Appointment appointment = bookingManager.GetAppointment(index);
                if (appointment != null)
                {
                    // Update the form fields with the details of the selected appointment
                    txtFirstName.Text = appointment.FirstName;
                    txtLastName.Text = appointment.LastName;
                    dtpDate.Value = appointment.AppointmentDateAndTime;
                    cmbVisitProvider.SelectedIndex = (int)appointment.VisitType;
                    cmbCareProvider.SelectedIndex = (int)appointment.CareType;
                    txtNotes.Text = appointment.Notes;
                }
            }
        }

        /// <summary>
        /// Handles the Click event for the Change button that modifies the selected appointment in the list.
        /// </summary>
        /// <param name="sender">The instance that triggered the event, typically the Change button on the form.</param>
        /// <param name="e">The event data associated with the Click event.</param>
        private void BtnChangeAppointment_Click(object sender, EventArgs e)
        {
            int index = lstDisplayAppointments.SelectedIndex;

            // If an appointment is selected, read the updated details from
            // the form fields and update the appointment in the booking manager.
            if (index != -1)
            {
                Appointment appointment = ReadAppointment();

                if (appointment != null)
                {
                    // Update the appointment at the specified index in the booking manager with the new details
                    bookingManager.ChangeAtIndex(index, appointment);
                    UpdateGUI();
                    lstDisplayAppointments.SelectedIndex = index;
                }
            }
            else
            {
                MessageBox.Show("Please select an appointment in the list!");
            }
        }

        /// <summary>
        /// Handles the event that occurs when the selected index of the care provider filter combo box changes,
        /// updating the displayed list of appointments to match the selected care provider.
        /// </summary>
        /// <param name="sender">The instance that triggered the event, usually the combo box used for filtering appointments by care provider.</param>
        /// <param name="e">The event data associated with the selected index change event.</param>
        private void CmbFilterProvider_SelectedIndexChanged(object sender, EventArgs e)
        {
            // The selected care provider is determined by the index of the selected item
            // in the combo box, which corresponds to the values of the CareType enum.
            CareType selected = (CareType)cmbFilterProvider.SelectedIndex;            

            lstDisplayAppointments.Items.Clear();

            // Get the string representations of the appointments that match
            // the selected care provider from the booking manager
            string[,] matchedAppointmentsStr = bookingManager.FilterByCareProvider(selected);
            
            // Iterates through the matched appointments and adds their
            // string representations to the list box for display.
            if (matchedAppointmentsStr != null)
            {                
                for (int i = 0; i < matchedAppointmentsStr.GetLength(0); i++)
                {
                    // Extract the details of each matched appointment from
                    // the 2D array returned by the booking manager
                    string lastName = matchedAppointmentsStr[i, 0];
                    string firstName = matchedAppointmentsStr[i, 1];
                    string visitType = matchedAppointmentsStr[i, 2];
                    string careType = matchedAppointmentsStr[i, 3];
                    string appointmentDateAndTime = matchedAppointmentsStr[i, 4];
                    string notes = matchedAppointmentsStr[i, 5];

                    // Gets the string representation of the appointment using the GetInfoStrings method
                    string appointmentString = bookingManager.GetInfoStrings(
                        lastName, firstName, visitType,
                        careType, appointmentDateAndTime, notes);

                    // If the appointment string is not null, add it to the list box for display and select it.
                    if (appointmentString != null)
                    {
                        lstDisplayAppointments.Items.Add(appointmentString);
                        lstDisplayAppointments.SelectedIndex++; // Select the newly added appointment in the list box
                    }

                }
            }
            else
            {
                MessageBox.Show("The list contains a null value.");
            }                                                                          
        }

        /// <summary>
        /// Resets all form fields and filters to their default values when the Reset button is clicked.
        /// </summary>
        /// <param name="sender">The instance that triggered the event, in this case the Reset button.</param>
        /// <param name="e">Contains additional data related to the event.</param>
        private void BtnReset_Click(Object sender, EventArgs e)
        {
            // Reset the filter combo boxes to their default selections
            cmbFilterMonths.SelectedIndex = (int)Months.January;
            cmbFilterProvider.SelectedIndex = (int)CareType.Doctor;

            // Clear the input fields for the appointment details and reset the date picker to the current date
            txtFirstName.Clear();
            txtLastName.Clear();
            txtNotes.Clear();
            dtpDate.Value = DateTime.Now;
            cmbVisitProvider.SelectedIndex = (int)VisitType.RoutineCheck;
            cmbCareProvider.SelectedIndex = (int)CareType.Doctor;

            // Update the GUI to reflect the reset state
            UpdateGUI();
        }

        /// <summary>
        /// Handles the event that occurs when the selected index of the month filter combo box changes, updating the
        /// displayed list of appointments to match the selected month.
        /// </summary>
        /// <param name="sender">The instance that triggered the event, usually the combo box used for filtering appointments by month.</param>
        /// <param name="e">The event data associated with the selected index change event.</param>
        private void CmbFilterMonths_SelectedIndexChanged(object sender, EventArgs e)
        {
            // The selected month is determined by the index of the selected
            // item in the combo box, which corresponds to the values of the Months enum.
            Months selected = (Months)cmbFilterMonths.SelectedIndex;

            lstDisplayAppointments.Items.Clear();

            // Get the string representations of the appointments that match
            // the selected month from the booking manager
            string[,] matchedAppointmentsStr = bookingManager.FilterByMonths(selected);

            if (matchedAppointmentsStr != null)
            {
                for (int i = 0; i < matchedAppointmentsStr.GetLength(0); i++)
                {
                    // Extract the details of each matched appointment from
                    // the 2D array returned by the booking manager
                    string lastName = matchedAppointmentsStr[i, 0];
                    string firstName = matchedAppointmentsStr[i, 1];
                    string visitType = matchedAppointmentsStr[i, 2];
                    string careType = matchedAppointmentsStr[i, 3];
                    string appointmentDateAndTime = matchedAppointmentsStr[i, 4];
                    string notes = matchedAppointmentsStr[i, 5];

                    // Gets the string representation of the appointment using the GetInfoStrings method
                    string appointmentString = bookingManager.GetInfoStrings(
                        lastName, firstName, visitType,
                        careType, appointmentDateAndTime, notes);

                    if (!string.IsNullOrEmpty(appointmentString))
                    {
                        lstDisplayAppointments.Items.Add(appointmentString);
                        lstDisplayAppointments.SelectedIndex++;
                    }
                }
            }
            else
            {
                MessageBox.Show("The list contains a null value.");
            }
        }
    }
}