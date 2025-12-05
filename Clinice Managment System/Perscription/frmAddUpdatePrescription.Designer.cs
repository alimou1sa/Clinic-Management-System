namespace Clinice_Managment_System
{
    partial class frmAddUpdatePrescription
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtPEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtPStartDate = new System.Windows.Forms.DateTimePicker();
            this.txtSpecialInstructions = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPrescriptionID = new System.Windows.Forms.Label();
            this.lblPres = new System.Windows.Forms.Label();
            this.lblSpecialInstructions = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblMedicalRecordID = new System.Windows.Forms.Label();
            this.txtDosage = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl = new System.Windows.Forms.Label();
            this.lblMedicationName = new System.Windows.Forms.Label();
            this.lblFrequency = new System.Windows.Forms.Label();
            this.txtFrequency = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtMedicationName = new Guna.UI2.WinForms.Guna2TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.lblTitel = new System.Windows.Forms.Label();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Controls.Add(this.dtPEndDate);
            this.groupBox1.Controls.Add(this.dtPStartDate);
            this.groupBox1.Controls.Add(this.txtSpecialInstructions);
            this.groupBox1.Controls.Add(this.lblPrescriptionID);
            this.groupBox1.Controls.Add(this.lblPres);
            this.groupBox1.Controls.Add(this.lblSpecialInstructions);
            this.groupBox1.Controls.Add(this.lblEndDate);
            this.groupBox1.Controls.Add(this.lblStartDate);
            this.groupBox1.Controls.Add(this.lblMedicalRecordID);
            this.groupBox1.Controls.Add(this.txtDosage);
            this.groupBox1.Controls.Add(this.lbl);
            this.groupBox1.Controls.Add(this.lblMedicationName);
            this.groupBox1.Controls.Add(this.lblFrequency);
            this.groupBox1.Controls.Add(this.txtFrequency);
            this.groupBox1.Controls.Add(this.txtMedicationName);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(1, 98);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(867, 388);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Prescription";
            // 
            // dtPEndDate
            // 
            this.dtPEndDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtPEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtPEndDate.Location = new System.Drawing.Point(146, 249);
            this.dtPEndDate.Name = "dtPEndDate";
            this.dtPEndDate.Size = new System.Drawing.Size(240, 28);
            this.dtPEndDate.TabIndex = 142;
            // 
            // dtPStartDate
            // 
            this.dtPStartDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtPStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtPStartDate.Location = new System.Drawing.Point(611, 246);
            this.dtPStartDate.Name = "dtPStartDate";
            this.dtPStartDate.Size = new System.Drawing.Size(240, 28);
            this.dtPStartDate.TabIndex = 141;
            // 
            // txtSpecialInstructions
            // 
            this.txtSpecialInstructions.BorderColor = System.Drawing.Color.Black;
            this.txtSpecialInstructions.BorderRadius = 11;
            this.txtSpecialInstructions.BorderThickness = 2;
            this.txtSpecialInstructions.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSpecialInstructions.DefaultText = "";
            this.txtSpecialInstructions.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSpecialInstructions.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSpecialInstructions.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSpecialInstructions.DisabledState.Parent = this.txtSpecialInstructions;
            this.txtSpecialInstructions.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSpecialInstructions.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSpecialInstructions.FocusedState.Parent = this.txtSpecialInstructions;
            this.txtSpecialInstructions.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSpecialInstructions.ForeColor = System.Drawing.Color.Black;
            this.txtSpecialInstructions.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSpecialInstructions.HoverState.Parent = this.txtSpecialInstructions;
            this.txtSpecialInstructions.Location = new System.Drawing.Point(233, 304);
            this.txtSpecialInstructions.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.txtSpecialInstructions.Name = "txtSpecialInstructions";
            this.txtSpecialInstructions.PasswordChar = '\0';
            this.txtSpecialInstructions.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtSpecialInstructions.PlaceholderText = "";
            this.txtSpecialInstructions.SelectedText = "";
            this.txtSpecialInstructions.ShadowDecoration.Parent = this.txtSpecialInstructions;
            this.txtSpecialInstructions.Size = new System.Drawing.Size(618, 59);
            this.txtSpecialInstructions.TabIndex = 140;
            // 
            // lblPrescriptionID
            // 
            this.lblPrescriptionID.AutoSize = true;
            this.lblPrescriptionID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrescriptionID.ForeColor = System.Drawing.Color.Maroon;
            this.lblPrescriptionID.Location = new System.Drawing.Point(197, 35);
            this.lblPrescriptionID.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblPrescriptionID.Name = "lblPrescriptionID";
            this.lblPrescriptionID.Size = new System.Drawing.Size(60, 22);
            this.lblPrescriptionID.TabIndex = 139;
            this.lblPrescriptionID.Text = "[????]";
            // 
            // lblPres
            // 
            this.lblPres.AutoSize = true;
            this.lblPres.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPres.Location = new System.Drawing.Point(13, 33);
            this.lblPres.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblPres.Name = "lblPres";
            this.lblPres.Size = new System.Drawing.Size(154, 25);
            this.lblPres.TabIndex = 138;
            this.lblPres.Text = "PrescriptionID:";
            // 
            // lblSpecialInstructions
            // 
            this.lblSpecialInstructions.AutoSize = true;
            this.lblSpecialInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecialInstructions.Location = new System.Drawing.Point(13, 327);
            this.lblSpecialInstructions.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblSpecialInstructions.Name = "lblSpecialInstructions";
            this.lblSpecialInstructions.Size = new System.Drawing.Size(208, 25);
            this.lblSpecialInstructions.TabIndex = 137;
            this.lblSpecialInstructions.Text = "Special Instructions:";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.Location = new System.Drawing.Point(13, 249);
            this.lblEndDate.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(108, 25);
            this.lblEndDate.TabIndex = 136;
            this.lblEndDate.Text = "End Date:";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.Location = new System.Drawing.Point(422, 249);
            this.lblStartDate.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(116, 25);
            this.lblStartDate.TabIndex = 135;
            this.lblStartDate.Text = "Start Date:";
            // 
            // lblMedicalRecordID
            // 
            this.lblMedicalRecordID.AutoSize = true;
            this.lblMedicalRecordID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicalRecordID.ForeColor = System.Drawing.Color.Maroon;
            this.lblMedicalRecordID.Location = new System.Drawing.Point(615, 35);
            this.lblMedicalRecordID.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblMedicalRecordID.Name = "lblMedicalRecordID";
            this.lblMedicalRecordID.Size = new System.Drawing.Size(60, 22);
            this.lblMedicalRecordID.TabIndex = 134;
            this.lblMedicalRecordID.Text = "[????]";
            // 
            // txtDosage
            // 
            this.txtDosage.BorderColor = System.Drawing.Color.Black;
            this.txtDosage.BorderRadius = 11;
            this.txtDosage.BorderThickness = 2;
            this.txtDosage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDosage.DefaultText = "";
            this.txtDosage.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDosage.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDosage.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDosage.DisabledState.Parent = this.txtDosage;
            this.txtDosage.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDosage.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDosage.FocusedState.Parent = this.txtDosage;
            this.txtDosage.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDosage.ForeColor = System.Drawing.Color.Black;
            this.txtDosage.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDosage.HoverState.Parent = this.txtDosage;
            this.txtDosage.Location = new System.Drawing.Point(146, 102);
            this.txtDosage.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.txtDosage.Name = "txtDosage";
            this.txtDosage.PasswordChar = '\0';
            this.txtDosage.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtDosage.PlaceholderText = "";
            this.txtDosage.SelectedText = "";
            this.txtDosage.ShadowDecoration.Parent = this.txtDosage;
            this.txtDosage.Size = new System.Drawing.Size(240, 32);
            this.txtDosage.TabIndex = 132;
            this.txtDosage.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(13, 102);
            this.lbl.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(93, 25);
            this.lbl.TabIndex = 131;
            this.lbl.Text = "Dosage:";
            // 
            // lblMedicationName
            // 
            this.lblMedicationName.AutoSize = true;
            this.lblMedicationName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicationName.Location = new System.Drawing.Point(419, 109);
            this.lblMedicationName.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblMedicationName.Name = "lblMedicationName";
            this.lblMedicationName.Size = new System.Drawing.Size(186, 25);
            this.lblMedicationName.TabIndex = 130;
            this.lblMedicationName.Text = "Medication Name:";
            // 
            // lblFrequency
            // 
            this.lblFrequency.AutoSize = true;
            this.lblFrequency.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrequency.Location = new System.Drawing.Point(13, 189);
            this.lblFrequency.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblFrequency.Name = "lblFrequency";
            this.lblFrequency.Size = new System.Drawing.Size(121, 25);
            this.lblFrequency.TabIndex = 129;
            this.lblFrequency.Text = "Frequency:";
            // 
            // txtFrequency
            // 
            this.txtFrequency.BorderColor = System.Drawing.Color.Black;
            this.txtFrequency.BorderRadius = 11;
            this.txtFrequency.BorderThickness = 2;
            this.txtFrequency.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFrequency.DefaultText = "";
            this.txtFrequency.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFrequency.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFrequency.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFrequency.DisabledState.Parent = this.txtFrequency;
            this.txtFrequency.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFrequency.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFrequency.FocusedState.Parent = this.txtFrequency;
            this.txtFrequency.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFrequency.ForeColor = System.Drawing.Color.Black;
            this.txtFrequency.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFrequency.HoverState.Parent = this.txtFrequency;
            this.txtFrequency.Location = new System.Drawing.Point(146, 180);
            this.txtFrequency.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.txtFrequency.Name = "txtFrequency";
            this.txtFrequency.PasswordChar = '\0';
            this.txtFrequency.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtFrequency.PlaceholderText = "";
            this.txtFrequency.SelectedText = "";
            this.txtFrequency.ShadowDecoration.Parent = this.txtFrequency;
            this.txtFrequency.Size = new System.Drawing.Size(240, 32);
            this.txtFrequency.TabIndex = 128;
            this.txtFrequency.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // txtMedicationName
            // 
            this.txtMedicationName.BorderColor = System.Drawing.Color.Black;
            this.txtMedicationName.BorderRadius = 11;
            this.txtMedicationName.BorderThickness = 2;
            this.txtMedicationName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMedicationName.DefaultText = "";
            this.txtMedicationName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMedicationName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMedicationName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMedicationName.DisabledState.Parent = this.txtMedicationName;
            this.txtMedicationName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMedicationName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMedicationName.FocusedState.Parent = this.txtMedicationName;
            this.txtMedicationName.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedicationName.ForeColor = System.Drawing.Color.Black;
            this.txtMedicationName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMedicationName.HoverState.Parent = this.txtMedicationName;
            this.txtMedicationName.Location = new System.Drawing.Point(611, 102);
            this.txtMedicationName.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.txtMedicationName.Name = "txtMedicationName";
            this.txtMedicationName.PasswordChar = '\0';
            this.txtMedicationName.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtMedicationName.PlaceholderText = "";
            this.txtMedicationName.SelectedText = "";
            this.txtMedicationName.ShadowDecoration.Parent = this.txtMedicationName;
            this.txtMedicationName.Size = new System.Drawing.Size(240, 32);
            this.txtMedicationName.TabIndex = 127;
            this.txtMedicationName.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(422, 35);
            this.label18.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(183, 25);
            this.label18.TabIndex = 122;
            this.label18.Text = "MedicalRecordID:";
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.Font = new System.Drawing.Font("Mongolian Baiti", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTitel.Location = new System.Drawing.Point(261, 26);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(345, 50);
            this.lblTitel.TabIndex = 23;
            this.lblTitel.Text = "Add Prescription";
            // 
            // btnClose
            // 
            this.btnClose.BorderRadius = 11;
            this.btnClose.BorderThickness = 3;
            this.btnClose.CheckedState.Parent = this.btnClose;
            this.btnClose.CustomImages.Parent = this.btnClose;
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClose.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.HoverState.Parent = this.btnClose;
            this.btnClose.Image = global::Clinice_Managment_System.Properties.Resources.close__3_1;
            this.btnClose.Location = new System.Drawing.Point(524, 493);
            this.btnClose.Name = "btnClose";
            this.btnClose.ShadowDecoration.Parent = this.btnClose;
            this.btnClose.Size = new System.Drawing.Size(148, 45);
            this.btnClose.TabIndex = 28;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 11;
            this.btnSave.BorderThickness = 3;
            this.btnSave.CheckedState.Parent = this.btnSave;
            this.btnSave.CustomImages.Parent = this.btnSave;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnSave.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.Parent = this.btnSave;
            this.btnSave.Image = global::Clinice_Managment_System.Properties.Resources.SaveSettings42;
            this.btnSave.ImageSize = new System.Drawing.Size(30, 30);
            this.btnSave.Location = new System.Drawing.Point(708, 493);
            this.btnSave.Name = "btnSave";
            this.btnSave.ShadowDecoration.Parent = this.btnSave;
            this.btnSave.Size = new System.Drawing.Size(148, 45);
            this.btnSave.TabIndex = 27;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmAddUpdatePrescription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(868, 550);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "frmAddUpdatePrescription";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddPrescription";
            this.Load += new System.EventHandler(this.frmAddPrescription_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblMedicalRecordID;
        private Guna.UI2.WinForms.Guna2TextBox txtDosage;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label lblMedicationName;
        private System.Windows.Forms.Label lblFrequency;
        private Guna.UI2.WinForms.Guna2TextBox txtFrequency;
        private Guna.UI2.WinForms.Guna2TextBox txtMedicationName;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblSpecialInstructions;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtPEndDate;
        private System.Windows.Forms.DateTimePicker dtPStartDate;
        private Guna.UI2.WinForms.Guna2TextBox txtSpecialInstructions;
        private System.Windows.Forms.Label lblPrescriptionID;
        private System.Windows.Forms.Label lblPres;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}