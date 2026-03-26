namespace AppointmentsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFirstName = new Label();
            lblLastName = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            lblDate = new Label();
            lblVisitProvider = new Label();
            lblCareProvider = new Label();
            dtpDate = new DateTimePicker();
            cmbVisitProvider = new ComboBox();
            cmbCareProvider = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnAdd = new Button();
            lstDisplayAppointments = new ListBox();
            lblNameInList = new Label();
            lblVisitStaffInList = new Label();
            lblDateInList = new Label();
            lblTimeInList = new Label();
            btnChange = new Button();
            btnRemove = new Button();
            lblTotalAppointments = new Label();
            lblFilter = new Label();
            cmbFilterProvider = new ComboBox();
            lblNotesInList = new Label();
            btnReset = new Button();
            cmbFilterMonths = new ComboBox();
            msMainMenu = new MenuStrip();
            tsmiFile = new ToolStripMenuItem();
            tsmiView = new ToolStripMenuItem();
            tsmiHelp = new ToolStripMenuItem();
            msMainMenu.SuspendLayout();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(34, 66);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(116, 29);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name";
            // 
            // lblLastName
            // 
            lblLastName.Location = new Point(34, 106);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(116, 25);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(222, 65);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(158, 30);
            txtFirstName.TabIndex = 2;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(222, 101);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(158, 30);
            txtLastName.TabIndex = 3;
            // 
            // lblDate
            // 
            lblDate.Location = new Point(421, 72);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(62, 25);
            lblDate.TabIndex = 4;
            lblDate.Text = "Date";
            // 
            // lblVisitProvider
            // 
            lblVisitProvider.Location = new Point(421, 112);
            lblVisitProvider.Name = "lblVisitProvider";
            lblVisitProvider.Size = new Size(128, 25);
            lblVisitProvider.TabIndex = 5;
            lblVisitProvider.Text = "Reason for visit";
            // 
            // lblCareProvider
            // 
            lblCareProvider.AutoSize = true;
            lblCareProvider.Location = new Point(421, 151);
            lblCareProvider.Name = "lblCareProvider";
            lblCareProvider.Size = new Size(113, 23);
            lblCareProvider.TabIndex = 6;
            lblCareProvider.Text = "Care Provider";
            // 
            // dtpDate
            // 
            dtpDate.CustomFormat = "yyyy-MM-dd     HH:mm";
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.Location = new Point(511, 67);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(344, 30);
            dtpDate.TabIndex = 7;
            // 
            // cmbVisitProvider
            // 
            cmbVisitProvider.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVisitProvider.FormattingEnabled = true;
            cmbVisitProvider.Location = new Point(661, 106);
            cmbVisitProvider.Name = "cmbVisitProvider";
            cmbVisitProvider.Size = new Size(194, 31);
            cmbVisitProvider.TabIndex = 8;
            // 
            // cmbCareProvider
            // 
            cmbCareProvider.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCareProvider.FormattingEnabled = true;
            cmbCareProvider.Location = new Point(661, 143);
            cmbCareProvider.Name = "cmbCareProvider";
            cmbCareProvider.Size = new Size(194, 31);
            cmbCareProvider.TabIndex = 9;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(34, 195);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(55, 23);
            lblNotes.TabIndex = 10;
            lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(34, 221);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(821, 60);
            txtNotes.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(374, 302);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(160, 36);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAddAppointment_Click;
            // 
            // lstDisplayAppointments
            // 
            lstDisplayAppointments.Font = new Font("Consolas", 10F);
            lstDisplayAppointments.FormattingEnabled = true;
            lstDisplayAppointments.Location = new Point(34, 382);
            lstDisplayAppointments.Name = "lstDisplayAppointments";
            lstDisplayAppointments.Size = new Size(840, 164);
            lstDisplayAppointments.TabIndex = 13;
            lstDisplayAppointments.SelectedIndexChanged += LstDisplayAppointments_SelectedIndexChanged;
            // 
            // lblNameInList
            // 
            lblNameInList.AutoSize = true;
            lblNameInList.Location = new Point(94, 356);
            lblNameInList.Name = "lblNameInList";
            lblNameInList.Size = new Size(56, 23);
            lblNameInList.TabIndex = 14;
            lblNameInList.Text = "Name";
            // 
            // lblVisitStaffInList
            // 
            lblVisitStaffInList.AutoSize = true;
            lblVisitStaffInList.Location = new Point(298, 356);
            lblVisitStaffInList.Name = "lblVisitStaffInList";
            lblVisitStaffInList.Size = new Size(82, 23);
            lblVisitStaffInList.TabIndex = 15;
            lblVisitStaffInList.Text = "Visit/Staff";
            // 
            // lblDateInList
            // 
            lblDateInList.AutoSize = true;
            lblDateInList.Location = new Point(542, 356);
            lblDateInList.Name = "lblDateInList";
            lblDateInList.Size = new Size(46, 23);
            lblDateInList.TabIndex = 16;
            lblDateInList.Text = "Date";
            // 
            // lblTimeInList
            // 
            lblTimeInList.AutoSize = true;
            lblTimeInList.Location = new Point(687, 356);
            lblTimeInList.Name = "lblTimeInList";
            lblTimeInList.Size = new Size(47, 23);
            lblTimeInList.TabIndex = 17;
            lblTimeInList.Text = "Time";
            // 
            // btnChange
            // 
            btnChange.Location = new Point(428, 565);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(160, 35);
            btnChange.TabIndex = 18;
            btnChange.Text = "Change";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += BtnChangeAppointment_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(613, 565);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(160, 35);
            btnRemove.TabIndex = 19;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += BtnRemoveAppointment_Click;
            // 
            // lblTotalAppointments
            // 
            lblTotalAppointments.BorderStyle = BorderStyle.Fixed3D;
            lblTotalAppointments.Location = new Point(796, 560);
            lblTotalAppointments.Name = "lblTotalAppointments";
            lblTotalAppointments.Size = new Size(78, 36);
            lblTotalAppointments.TabIndex = 20;
            lblTotalAppointments.Text = "Total: ";
            lblTotalAppointments.TextAlign = ContentAlignment.BottomCenter;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(34, 578);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(47, 23);
            lblFilter.TabIndex = 21;
            lblFilter.Text = "Filter";
            // 
            // cmbFilterProvider
            // 
            cmbFilterProvider.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterProvider.FormattingEnabled = true;
            cmbFilterProvider.Location = new Point(94, 570);
            cmbFilterProvider.Name = "cmbFilterProvider";
            cmbFilterProvider.Size = new Size(145, 31);
            cmbFilterProvider.TabIndex = 22;
            cmbFilterProvider.SelectedIndexChanged += CmbFilterProvider_SelectedIndexChanged;
            // 
            // lblNotesInList
            // 
            lblNotesInList.AutoSize = true;
            lblNotesInList.Location = new Point(775, 356);
            lblNotesInList.Name = "lblNotesInList";
            lblNotesInList.Size = new Size(99, 23);
            lblNotesInList.TabIndex = 23;
            lblNotesInList.Text = "Addi. Notes";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(211, 302);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(119, 36);
            btnReset.TabIndex = 24;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += BtnReset_Click;
            // 
            // cmbFilterMonths
            // 
            cmbFilterMonths.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterMonths.FormattingEnabled = true;
            cmbFilterMonths.Location = new Point(265, 569);
            cmbFilterMonths.Name = "cmbFilterMonths";
            cmbFilterMonths.Size = new Size(145, 31);
            cmbFilterMonths.TabIndex = 25;
            cmbFilterMonths.SelectedIndexChanged += CmbFilterMonths_SelectedIndexChanged;
            // 
            // msMainMenu
            // 
            msMainMenu.BackColor = SystemColors.Control;
            msMainMenu.ImageScalingSize = new Size(20, 20);
            msMainMenu.Items.AddRange(new ToolStripItem[] { tsmiFile, tsmiView, tsmiHelp });
            msMainMenu.Location = new Point(0, 0);
            msMainMenu.Name = "msMainMenu";
            msMainMenu.Size = new Size(900, 28);
            msMainMenu.TabIndex = 26;
            msMainMenu.Text = "Main Menu";
            // 
            // tsmiFile
            // 
            tsmiFile.Name = "tsmiFile";
            tsmiFile.Size = new Size(46, 24);
            tsmiFile.Text = "File";
            // 
            // tsmiView
            // 
            tsmiView.Name = "tsmiView";
            tsmiView.Size = new Size(55, 24);
            tsmiView.Text = "View";
            // 
            // tsmiHelp
            // 
            tsmiHelp.Name = "tsmiHelp";
            tsmiHelp.Size = new Size(55, 24);
            tsmiHelp.Text = "Help";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 608);
            Controls.Add(cmbFilterMonths);
            Controls.Add(btnReset);
            Controls.Add(lblNotesInList);
            Controls.Add(cmbFilterProvider);
            Controls.Add(lblFilter);
            Controls.Add(lblTotalAppointments);
            Controls.Add(btnRemove);
            Controls.Add(btnChange);
            Controls.Add(lblTimeInList);
            Controls.Add(lblDateInList);
            Controls.Add(lblVisitStaffInList);
            Controls.Add(lblNameInList);
            Controls.Add(lstDisplayAppointments);
            Controls.Add(btnAdd);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(cmbCareProvider);
            Controls.Add(cmbVisitProvider);
            Controls.Add(dtpDate);
            Controls.Add(lblCareProvider);
            Controls.Add(lblVisitProvider);
            Controls.Add(lblDate);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(msMainMenu);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MainMenuStrip = msMainMenu;
            Name = "MainForm";
            msMainMenu.ResumeLayout(false);
            msMainMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstName;                 // The label for the first name input field.
        private Label lblLastName;                  // The label for the last name input field.
        private TextBox txtFirstName;               // The textbox for first name input.
        private TextBox txtLastName;                // The textbox for last name input.
        private Label lblDate;                      // The label for the date input field.
        private Label lblVisitProvider;             // The label for visit reason selection.
        private Label lblCareProvider;              // The label for care provider selection.
        private DateTimePicker dtpDate;             // The DateTimePicker for selecting the appointment date and time.
        private ComboBox cmbVisitProvider;          // The comboBox for selecting the reason for visit.
        private ComboBox cmbCareProvider;           // The comboBox for selecting the care provider.
        private Label lblNotes;                     // The label for the notes input field.
        private TextBox txtNotes;                   // The textbox for entering additional notes.
        private Button btnAdd;                      // The button to add a new appointment.
        private ListBox lstDisplayAppointments;     // The ListBox to display the list of appointments.
        private Label lblNameInList;                // The label for the name column in the appointments list.
        private Label lblVisitStaffInList;          // The label for the visit/staff column in the appointments list.
        private Label lblDateInList;                // The label for the date column in the appointments list.
        private Label lblTimeInList;                // The label for the time column in the appointments list.
        private Button btnChange;                   // The button to change the selected appointment.
        private Button btnRemove;                   // The button to remove the selected appointment.
        private Label lblTotalAppointments;         // The label to display the total number of appointments.
        private Label lblFilter;                    // The label for the filter section.
        private ComboBox cmbFilterProvider;         // The comboBox for filtering appointments by care provider.
        private Label lblNotesInList;               // The label for the notes column in the appointments list.
        private Button btnReset;                    // The button to reset the input fields and filters to their default values.
        private ComboBox cmbFilterMonths;           // The comboBox for filtering appointments by month.
        private MenuStrip msMainMenu;               // The MenuStrip for the application.
        private ToolStripMenuItem tsmiFile;         // The File menu item in the MenuStrip.
        private ToolStripMenuItem tsmiView;         // The View menu item in the MenuStrip.
        private ToolStripMenuItem tsmiHelp;         // The Help menu item in the MenuStrip.
    }
}
