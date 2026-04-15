namespace Coursework
{
    public partial class MainForm : Form
    {
        // Central data controller to manage all underlying objects
        private RecordManager recordManager;
        public MainForm()
        {
            InitializeComponent();

            // Wrap the initialization in a try-catch block to handle potential database connection issues
            try
            {
                // Initialize the RecordManager when the form loads to prevent null reference errors
                recordManager = new RecordManager();

                // Set default selections for dropdowns to prevent empty states
                cmbRole.SelectedIndex = 0;
                cmbFilterRole.SelectedIndex = 0;
                RefreshGrid(recordManager.GetAllRecords());
            }
            catch (Exception ex)
            {
                // Show a graceful error message, then safely close the app
                MessageBox.Show(this, ex.Message, "Database Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1); // Closes the app safely

            }
        }

        private void RefreshGrid(List<Person> dataList)
        {
            // 1. Unwire the event: Tell the form to STOP listening to the grid
            gridRecords.SelectionChanged -= gridRecords_SelectionChanged;

            // Setting DataSource to null first forces the grid to completely redraw itself
            gridRecords.DataSource = null;
            gridRecords.DataSource = dataList;

            // 3. Force the grid to drop the auto-selection while no one is listening
            gridRecords.ClearSelection();

            // 4. Rewire the event: Tell the form to START listening again
            gridRecords.SelectionChanged += gridRecords_SelectionChanged;

            // Hide the GUID column from the user. 
            // The computer can still read it in the background, but the human won't see it.
            if (gridRecords.Columns["ID"] != null)
            {
                gridRecords.Columns["ID"].Visible = false;
            }
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRole.SelectedItem == null) return;
            string selectedRole = cmbRole.SelectedItem.ToString().Trim();

            // Hide all role-specific UI controls to establish a clean slate
            txtSubjects.Visible = false;
            numSalary.Visible = false;
            numWorkingHours.Visible = false;
            chkIsFullTime.Visible = false;

            lblSubjects.Visible = false;
            lblSalary.Visible = false;
            lblWorkingHours.Visible = false;
            chkIsFullTime.Visible = false;

            // Reveal only the specific inputs relevant to the chosen role
            if (selectedRole.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                numSalary.Visible = true;
                lblSalary.Visible = true;
                txtSubjects.Visible = true;
                lblSubjects.Visible = true;
            }
            else if (selectedRole.Equals("Administration", StringComparison.OrdinalIgnoreCase) ||
                     selectedRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                numSalary.Visible = true;
                lblSalary.Visible = true;
                chkIsFullTime.Visible = true;
                numWorkingHours.Visible = true;
                lblWorkingHours.Visible = true;
            }
            else if (selectedRole.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                txtSubjects.Visible = true;
                lblSubjects.Visible = true;
            }
        }

        // Event triggered when the "Add New" button is clicked
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return; // Halts the save process if validation fails

            // Duplicate Detection
            string inputEmail = txtEmail.Text.Trim();
            string inputPhone = txtPhone.Text.Trim();

            // Check if any existing record shares this exact email OR phone number
            // The UI asks the RecordManager. ID is not passed as this is new record.
            if (recordManager.IsDuplicate(inputEmail, inputPhone))
            {
                // If a match is found, block the Add to protect data integrity
                MessageBox.Show(this, "A record with this Email or Phone number already exists in the system.\n\nIf you are trying to update them, click 'Edit Record'. If this is a new person, please provide a unique Email and Phone.", "Duplicate Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create the appropriate object based on the role dropdown
            string selectedRole = cmbRole.SelectedItem.ToString();
            Person newPerson = null;

            // [VALIDATION] Instantiate the correct child class based on the UI dropdown
            if (selectedRole == "Teacher")
            {
                newPerson = new Teacher
                {
                    Salary = numSalary.Value,
                    Subjects = txtSubjects.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                };
            }
            else if (selectedRole == "Administration")
            {
                newPerson = new Administration
                {
                    Salary = numSalary.Value,
                    IsFullTime = chkIsFullTime.Checked,
                    WorkingHours = (double)numWorkingHours.Value
                };
            }
            else if (selectedRole == "Student")
            {
                newPerson = new Student
                {
                    Subjects = txtSubjects.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                };
            }

            if (newPerson != null)
            {
                // Automatically generate a unique identifier
                newPerson.ID = Guid.NewGuid().ToString();
                newPerson.Name = txtName.Text;
                newPerson.Telephone = txtPhone.Text;
                newPerson.Email = txtEmail.Text;

                // Send the fully populated object to the manager and refresh the UI
                recordManager.AddRecord(newPerson);
                RefreshGrid(recordManager.GetAllRecords());

                // Show confirmation message after successful addition
                MessageBox.Show("Record added successfully!");

                // Automatically wipe the form clean after a successful add
                btnClear_Click(null, null);
            }
        }

        // Event triggered when the "Delete" button is clicked
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridRecords.SelectedRows.Count > 0)
            {
                Person selectedPerson = (Person)gridRecords.SelectedRows[0].DataBoundItem;

                // [UX] Prompt for confirmation to prevent accidental data loss
                DialogResult result = MessageBox.Show($"Delete {selectedPerson.Name}?", "Confirm", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    recordManager.DeleteRecord(selectedPerson);
                    RefreshGrid(recordManager.GetAllRecords());
                }
            }
        }

        // Event triggered when the top "Search" button is clicked
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text;
            List<Person> results = recordManager.SearchRecords(keyword);
            RefreshGrid(results);
        }

        // Event triggered when the Filter By Role dropdown is changed
        private void cmbFilterRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilterRole.SelectedItem == null) return;
            string filter = cmbFilterRole.SelectedItem.ToString();

            if (filter == "All")
            {
                RefreshGrid(recordManager.GetAllRecords());
            }
            else
            {
                RefreshGrid(recordManager.GetRecordsByRole(filter));
            }
        }

        // Event triggered when the "View Details" button is clicked
        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (gridRecords.SelectedRows.Count > 0)
            {
                Person selectedPerson = (Person)gridRecords.SelectedRows[0].DataBoundItem;
                string details = recordManager.GetRecordDetails(selectedPerson);
                MessageBox.Show(details, "Record Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select a record from the grid first.");
            }
        }

        // Utility method to clear all input fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSubjects.Clear();
            numSalary.Value = 0;
            numWorkingHours.Value = 0;
            chkIsFullTime.Checked = false;
            cmbRole.SelectedIndex = 0;

            gridRecords.ClearSelection();
        }

        // Auto-populate the Right Panel when a user clicks a row in the Left Panel grid
        private void gridRecords_SelectionChanged(object sender, EventArgs e)
        {
            if (gridRecords.SelectedRows.Count > 0)
            {
                // Edit mode
                // A record was clicked. Lock the role to protect data integrity.
                cmbRole.Enabled = false;
                Person selectedPerson = (Person)gridRecords.SelectedRows[0].DataBoundItem;

                txtName.Text = selectedPerson.Name;
                txtPhone.Text = selectedPerson.Telephone;
                txtEmail.Text = selectedPerson.Email;
                cmbRole.SelectedItem = selectedPerson.Role;

                // [NOTE] Use Pattern Matching to safely cast and retrieve role-specific properties
                if (selectedPerson is Teacher t)
                {
                    numSalary.Value = t.Salary;
                    txtSubjects.Text = t.Subjects != null ? string.Join(",", t.Subjects) : "";
                }
                else if (selectedPerson is Administration a)
                {
                    numSalary.Value = a.Salary;
                    chkIsFullTime.Checked = a.IsFullTime;
                    numWorkingHours.Value = (decimal)a.WorkingHours;
                }
                else if (selectedPerson is Student s)
                {
                    txtSubjects.Text = s.Subjects != null ? string.Join(",", s.Subjects) : "";
                }
            }
            else
            {
                // No record is selected (they clicked empty space or cleared the grid).

                // 1. Instantly unlock the Role dropdown so they can make new records
                cmbRole.Enabled = true;

                // 2. Optional: NOT clear the textboxes here! 
                // By leaving the textboxes populated, the user can use the previously 
                // selected record as a "Template" for the Add feature
            }
        }

        // Event triggered when the "Update/Edit" button is clicked
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // 1. Ensure a record is actually selected
            if (gridRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Please select a record from the grid to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Run basic form validation (Email format, Subject counts, etc.)
            if (!ValidateForm()) return;

            Person selectedPerson = (Person)gridRecords.SelectedRows[0].DataBoundItem;
            string inputEmail = txtEmail.Text.Trim();
            string inputPhone = txtPhone.Text.Trim();

            // 3. Duplicate Check: Ask the RecordManager, but explicitly ignore the person we are editing
            if (recordManager.IsDuplicate(inputEmail, inputPhone, selectedPerson.ID))
            {
                MessageBox.Show(this, "Another record with this Email or Phone number already exists.", "Duplicate Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Update the core data
            selectedPerson.Name = txtName.Text.Trim();
            selectedPerson.Telephone = inputPhone;
            selectedPerson.Email = inputEmail;

            // 5. Update the role-specific data safely (Role is locked, so no class morphing required)
            if (selectedPerson is Teacher t)
            {
                t.Salary = numSalary.Value;
                t.Subjects = txtSubjects.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            }
            else if (selectedPerson is Administration a)
            {
                a.Salary = numSalary.Value;
                a.IsFullTime = chkIsFullTime.Checked;
                a.WorkingHours = (double)numWorkingHours.Value;
            }
            else if (selectedPerson is Student s)
            {
                s.Subjects = txtSubjects.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            }

            // 5.5 Update the record through recordManager to ensure it is updated in MongoDB
            recordManager.UpdateRecord(selectedPerson);

            // 6. Refresh the UI and confirm success
            RefreshGrid(recordManager.GetAllRecords());
            MessageBox.Show(this, "Record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Form Validation
        private bool ValidateForm()
        {
            // 1. Basic Email Validation
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show(this, "Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 2. Phone Validation (Ensures it's not empty and only contains digits/spaces/plus)
            if (string.IsNullOrWhiteSpace(txtPhone.Text) || !txtPhone.Text.All(c => char.IsDigit(c) || c == ' ' || c == '+'))
            {
                MessageBox.Show(this, "Please enter a valid phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 3. Subject Count Validation
            string selectedRole = cmbRole.Text.Trim();

            // Use RemoveEmptyEntries so a trailing comma doesn't count as an extra subject
            string[] subjects = txtSubjects.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (selectedRole.Equals("Teacher", StringComparison.OrdinalIgnoreCase) && subjects.Length != 2)
            {
                MessageBox.Show(this, "Teachers must have exactly 2 subjects, separated by a comma.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (selectedRole.Equals("Student", StringComparison.OrdinalIgnoreCase) && subjects.Length != 3)
            {
                MessageBox.Show(this, "Students must have exactly 3 subjects, separated by a comma.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // If it survives all checks, validation passes
            return true;
        }

        private void gridRecords_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Prevent errors if they double-click the header row
            if (e.RowIndex >= 0)
            {
                btnViewDetails_Click(null, null); // Trigger your existing method
            }
        }

        private void label2_Click(object sender, EventArgs e)

        {



        }



        private void gridRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)

        {



        }



        private void MainForm_Load(object sender, EventArgs e)
        {
            // 1. Temporarily unwire the event so it doesn't trigger
            gridRecords.SelectionChanged -= gridRecords_SelectionChanged;

            // 2. Force the grid to drop the startup selection 
            // (This works now because the form is fully visible!)
            gridRecords.ClearSelection();

            // 3. Rewire the event
            gridRecords.SelectionChanged += gridRecords_SelectionChanged;

            // 4. Ensure the Role dropdown is unlocked for adding new records
            cmbRole.Enabled = true;

            btnClear_Click(null, null); // Clear the form on load to ensure a clean slate
        }



        private void cmbFilterRole_DrawItem(object sender, DrawItemEventArgs e)

        {



        }

        private void gridRecords_MouseDown(object sender, MouseEventArgs e)
        {
            // Perform a "hit test" using the exact X and Y coordinates of the mouse click
            DataGridView.HitTestInfo hit = gridRecords.HitTest(e.X, e.Y);

            // HitTestType.None means they clicked the empty gray background of the grid
            if (hit.Type == DataGridViewHitTestType.None)
            {
                // Drop the current selection
                gridRecords.ClearSelection();
            }
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        // --- MENU: DELETE RECORD ---
        private void deToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Please select a record from the grid to delete.", "Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            btnDelete_Click(null, null);
        }

        private void detailToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // --- MENU: ADD RECORD ---
        private void addRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Wipe the form clean
            btnClear_Click(null, null);

            // 2. Put the user's cursor directly into the Name box to alert them to the form
            txtName.Focus();
        }

        // --- MENU: VIEW RECORD ---
        private void allToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // This automatically triggers cmbFilterRole_SelectedIndexChanged event to all!
            cmbFilterRole.SelectedItem = "All";
        }

        private void teacherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // This automatically triggers cmbFilterRole_SelectedIndexChanged event to Teacher!
            cmbFilterRole.SelectedItem = "Teacher";
        }

        private void administrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // This automatically triggers cmbFilterRole_SelectedIndexChanged event to Administration!
            cmbFilterRole.SelectedItem = "Administration";
        }

        private void studentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // This automatically triggers cmbFilterRole_SelectedIndexChanged event to Student!
            cmbFilterRole.SelectedItem = "Student";
        }

        // --- MENU: EDIT RECORD ---
        private void editRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // If they use the menu but haven't selected anything, guide them.
            if (gridRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Please click on a record in the grid first, then make your changes in the right panel and click Edit.", "Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Otherwise, trigger the actual edit logic
            btnEdit.Focus();
        }

        private void searchRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtSearch.Focus();
        }

        private void gridRecords_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Loop through every row in the grid that was just loaded
            foreach (DataGridViewRow row in gridRecords.Rows)
            {
                // Set the row header (the little gray box on the far left) to the row index + 1
                row.HeaderCell.Value = (row.Index + 1).ToString();
            }
        }

        private void viewRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // --- MENU: VIEW RECORD DETAIL ---
        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // If they use the menu but haven't selected anything, guide them.
            if (gridRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Please double click on a record in the grid or choose and record and press View Details!", "Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Otherwise, trigger the actual edit logic
            btnViewDetails_Click(null, null);
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            // 1. Clear the selection in the grid
            gridRecords.ClearSelection();

            // 2. Instantly unlock the Role dropdown so they can make new records
            cmbRole.Enabled = true;
        }
    }

}
