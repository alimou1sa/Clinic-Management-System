namespace Clinice_Managment_System
{
    partial class frmAddUpdateAppointment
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpDoctorInfo = new System.Windows.Forms.TabPage();
            this.ctrlDoctorCardWithFilter1 = new Clinice_Managment_System.ctrlDoctorCardWithFilter();
            this.tpPatientInfo = new System.Windows.Forms.TabPage();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.ctrlPatentCardWithFilter1 = new Clinice_Managment_System.ctrlPatentCardWithFilter();
            this.tpAppointmentInfo = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpAppointmentDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddMedicalRecord = new Guna.UI2.WinForms.Guna2Button();
            this.btmAddPayments = new Guna.UI2.WinForms.Guna2Button();
            this.cbStatusAppointment = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblPaymentID = new System.Windows.Forms.Label();
            this.lblMedicalRecordID = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblAppointmentID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lblTitel = new System.Windows.Forms.Label();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnNext = new Guna.UI2.WinForms.Guna2Button();
            this.tabControl1.SuspendLayout();
            this.tpDoctorInfo.SuspendLayout();
            this.tpPatientInfo.SuspendLayout();
            this.tpAppointmentInfo.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpDoctorInfo);
            this.tabControl1.Controls.Add(this.tpPatientInfo);
            this.tabControl1.Controls.Add(this.tpAppointmentInfo);
            this.tabControl1.Location = new System.Drawing.Point(1, 48);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(998, 581);
            this.tabControl1.TabIndex = 0;
            // 
            // tpDoctorInfo
            // 
            this.tpDoctorInfo.Controls.Add(this.btnNext);
            this.tpDoctorInfo.Controls.Add(this.ctrlDoctorCardWithFilter1);
            this.tpDoctorInfo.Location = new System.Drawing.Point(4, 25);
            this.tpDoctorInfo.Name = "tpDoctorInfo";
            this.tpDoctorInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpDoctorInfo.Size = new System.Drawing.Size(990, 552);
            this.tpDoctorInfo.TabIndex = 0;
            this.tpDoctorInfo.Text = "Doctor Info";
            this.tpDoctorInfo.UseVisualStyleBackColor = true;
            // 
            // ctrlDoctorCardWithFilter1
            // 
            this.ctrlDoctorCardWithFilter1.BackColor = System.Drawing.Color.Gainsboro;
            this.ctrlDoctorCardWithFilter1.FilterEnabled = true;
            this.ctrlDoctorCardWithFilter1.Location = new System.Drawing.Point(3, 3);
            this.ctrlDoctorCardWithFilter1.Name = "ctrlDoctorCardWithFilter1";
            this.ctrlDoctorCardWithFilter1.ShowAddDoctor = true;
            this.ctrlDoctorCardWithFilter1.Size = new System.Drawing.Size(980, 497);
            this.ctrlDoctorCardWithFilter1.TabIndex = 0;
            // 
            // tpPatientInfo
            // 
            this.tpPatientInfo.Controls.Add(this.guna2Button1);
            this.tpPatientInfo.Controls.Add(this.ctrlPatentCardWithFilter1);
            this.tpPatientInfo.Location = new System.Drawing.Point(4, 25);
            this.tpPatientInfo.Name = "tpPatientInfo";
            this.tpPatientInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpPatientInfo.Size = new System.Drawing.Size(990, 552);
            this.tpPatientInfo.TabIndex = 1;
            this.tpPatientInfo.Text = "Patient Info";
            this.tpPatientInfo.UseVisualStyleBackColor = true;
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 11;
            this.guna2Button1.BorderThickness = 3;
            this.guna2Button1.CheckedState.Parent = this.guna2Button1;
            this.guna2Button1.CustomImages.Parent = this.guna2Button1;
            this.guna2Button1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.guna2Button1.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.HoverState.Parent = this.guna2Button1;
            this.guna2Button1.Image = global::Clinice_Managment_System.Properties.Resources.Next_32;
            this.guna2Button1.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2Button1.Location = new System.Drawing.Point(815, 495);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.ShadowDecoration.Parent = this.guna2Button1;
            this.guna2Button1.Size = new System.Drawing.Size(149, 40);
            this.guna2Button1.TabIndex = 20;
            this.guna2Button1.Text = "Next";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // ctrlPatentCardWithFilter1
            // 
            this.ctrlPatentCardWithFilter1.BackColor = System.Drawing.Color.Gainsboro;
            this.ctrlPatentCardWithFilter1.FilterEnabled = true;
            this.ctrlPatentCardWithFilter1.Location = new System.Drawing.Point(5, 18);
            this.ctrlPatentCardWithFilter1.Name = "ctrlPatentCardWithFilter1";
            this.ctrlPatentCardWithFilter1.ShowAddPatent = true;
            this.ctrlPatentCardWithFilter1.Size = new System.Drawing.Size(979, 452);
            this.ctrlPatentCardWithFilter1.TabIndex = 0;
            // 
            // tpAppointmentInfo
            // 
            this.tpAppointmentInfo.Controls.Add(this.groupBox1);
            this.tpAppointmentInfo.Location = new System.Drawing.Point(4, 25);
            this.tpAppointmentInfo.Name = "tpAppointmentInfo";
            this.tpAppointmentInfo.Size = new System.Drawing.Size(990, 552);
            this.tpAppointmentInfo.TabIndex = 2;
            this.tpAppointmentInfo.Text = "Appointment Info";
            this.tpAppointmentInfo.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Controls.Add(this.dtpAppointmentDate);
            this.groupBox1.Controls.Add(this.btnAddMedicalRecord);
            this.groupBox1.Controls.Add(this.btmAddPayments);
            this.groupBox1.Controls.Add(this.cbStatusAppointment);
            this.groupBox1.Controls.Add(this.lblPaymentID);
            this.groupBox1.Controls.Add(this.lblMedicalRecordID);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lblAppointmentID);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Location = new System.Drawing.Point(5, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(976, 417);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Appointments";
            // 
            // dtpAppointmentDate
            // 
            this.dtpAppointmentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAppointmentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAppointmentDate.Location = new System.Drawing.Point(654, 171);
            this.dtpAppointmentDate.Name = "dtpAppointmentDate";
            this.dtpAppointmentDate.Size = new System.Drawing.Size(200, 28);
            this.dtpAppointmentDate.TabIndex = 148;
            // 
            // btnAddMedicalRecord
            // 
            this.btnAddMedicalRecord.BorderRadius = 11;
            this.btnAddMedicalRecord.BorderThickness = 3;
            this.btnAddMedicalRecord.CheckedState.Parent = this.btnAddMedicalRecord;
            this.btnAddMedicalRecord.CustomImages.Parent = this.btnAddMedicalRecord;
            this.btnAddMedicalRecord.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnAddMedicalRecord.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMedicalRecord.ForeColor = System.Drawing.Color.White;
            this.btnAddMedicalRecord.HoverState.Parent = this.btnAddMedicalRecord;
            this.btnAddMedicalRecord.Location = new System.Drawing.Point(324, 158);
            this.btnAddMedicalRecord.Name = "btnAddMedicalRecord";
            this.btnAddMedicalRecord.ShadowDecoration.Parent = this.btnAddMedicalRecord;
            this.btnAddMedicalRecord.Size = new System.Drawing.Size(67, 38);
            this.btnAddMedicalRecord.TabIndex = 147;
            this.btnAddMedicalRecord.Text = "Add";
            this.btnAddMedicalRecord.Click += new System.EventHandler(this.btnAddMedicalRecord_Click);
            // 
            // btmAddPayments
            // 
            this.btmAddPayments.BorderRadius = 11;
            this.btmAddPayments.BorderThickness = 3;
            this.btmAddPayments.CheckedState.Parent = this.btmAddPayments;
            this.btmAddPayments.CustomImages.Parent = this.btmAddPayments;
            this.btmAddPayments.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btmAddPayments.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btmAddPayments.ForeColor = System.Drawing.Color.White;
            this.btmAddPayments.HoverState.Parent = this.btmAddPayments;
            this.btmAddPayments.Location = new System.Drawing.Point(324, 292);
            this.btmAddPayments.Name = "btmAddPayments";
            this.btmAddPayments.ShadowDecoration.Parent = this.btmAddPayments;
            this.btmAddPayments.Size = new System.Drawing.Size(67, 38);
            this.btmAddPayments.TabIndex = 19;
            this.btmAddPayments.Text = "Add";
            this.btmAddPayments.Click += new System.EventHandler(this.btmAddPayments_Click);
            // 
            // cbStatusAppointment
            // 
            this.cbStatusAppointment.BackColor = System.Drawing.Color.Transparent;
            this.cbStatusAppointment.BorderRadius = 10;
            this.cbStatusAppointment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbStatusAppointment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatusAppointment.FocusedColor = System.Drawing.Color.Empty;
            this.cbStatusAppointment.FocusedState.Parent = this.cbStatusAppointment;
            this.cbStatusAppointment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbStatusAppointment.ForeColor = System.Drawing.Color.Black;
            this.cbStatusAppointment.FormattingEnabled = true;
            this.cbStatusAppointment.HoverState.Parent = this.cbStatusAppointment;
            this.cbStatusAppointment.ItemHeight = 30;
            this.cbStatusAppointment.ItemsAppearance.Parent = this.cbStatusAppointment;
            this.cbStatusAppointment.Location = new System.Drawing.Point(588, 44);
            this.cbStatusAppointment.Name = "cbStatusAppointment";
            this.cbStatusAppointment.ShadowDecoration.Parent = this.cbStatusAppointment;
            this.cbStatusAppointment.Size = new System.Drawing.Size(266, 36);
            this.cbStatusAppointment.TabIndex = 146;
            this.cbStatusAppointment.SelectedIndexChanged += new System.EventHandler(this.cbStatusAppointment_SelectedIndexChanged);
            // 
            // lblPaymentID
            // 
            this.lblPaymentID.AutoSize = true;
            this.lblPaymentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentID.Location = new System.Drawing.Point(218, 294);
            this.lblPaymentID.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblPaymentID.Name = "lblPaymentID";
            this.lblPaymentID.Size = new System.Drawing.Size(60, 22);
            this.lblPaymentID.TabIndex = 145;
            this.lblPaymentID.Text = "[????]";
            // 
            // lblMedicalRecordID
            // 
            this.lblMedicalRecordID.AutoSize = true;
            this.lblMedicalRecordID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicalRecordID.Location = new System.Drawing.Point(218, 174);
            this.lblMedicalRecordID.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblMedicalRecordID.Name = "lblMedicalRecordID";
            this.lblMedicalRecordID.Size = new System.Drawing.Size(60, 22);
            this.lblMedicalRecordID.TabIndex = 144;
            this.lblMedicalRecordID.Text = "[????]";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 171);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(189, 25);
            this.label3.TabIndex = 143;
            this.label3.Text = "Medical RecordID:";
            // 
            // lblAppointmentID
            // 
            this.lblAppointmentID.AutoSize = true;
            this.lblAppointmentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppointmentID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblAppointmentID.Location = new System.Drawing.Point(218, 58);
            this.lblAppointmentID.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblAppointmentID.Name = "lblAppointmentID";
            this.lblAppointmentID.Size = new System.Drawing.Size(60, 22);
            this.lblAppointmentID.TabIndex = 141;
            this.lblAppointmentID.Text = "[????]";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 291);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 25);
            this.label2.TabIndex = 140;
            this.label2.Text = "PaymentID:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(457, 50);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 25);
            this.label1.TabIndex = 139;
            this.label1.Text = "Status :";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(457, 171);
            this.label17.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(191, 25);
            this.label17.TabIndex = 136;
            this.label17.Text = "Appointment Date:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(8, 52);
            this.label18.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(161, 25);
            this.label18.TabIndex = 135;
            this.label18.Text = "AppointmentID:";
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.Font = new System.Drawing.Font("Mongolian Baiti", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTitel.Location = new System.Drawing.Point(342, 9);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(367, 50);
            this.lblTitel.TabIndex = 19;
            this.lblTitel.Text = "Add Appointment";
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
            this.btnClose.Location = new System.Drawing.Point(569, 633);
            this.btnClose.Name = "btnClose";
            this.btnClose.ShadowDecoration.Parent = this.btnClose;
            this.btnClose.Size = new System.Drawing.Size(184, 45);
            this.btnClose.TabIndex = 18;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 11;
            this.btnSave.BorderThickness = 3;
            this.btnSave.CheckedState.Parent = this.btnSave;
            this.btnSave.CustomImages.Parent = this.btnSave;
            this.btnSave.Enabled = false;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnSave.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.Parent = this.btnSave;
            this.btnSave.Image = global::Clinice_Managment_System.Properties.Resources.SaveSettings42;
            this.btnSave.ImageSize = new System.Drawing.Size(30, 30);
            this.btnSave.Location = new System.Drawing.Point(804, 632);
            this.btnSave.Name = "btnSave";
            this.btnSave.ShadowDecoration.Parent = this.btnSave;
            this.btnSave.Size = new System.Drawing.Size(184, 45);
            this.btnSave.TabIndex = 17;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnNext
            // 
            this.btnNext.BorderRadius = 11;
            this.btnNext.BorderThickness = 3;
            this.btnNext.CheckedState.Parent = this.btnNext;
            this.btnNext.CustomImages.Parent = this.btnNext;
            this.btnNext.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnNext.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.HoverState.Parent = this.btnNext;
            this.btnNext.Image = global::Clinice_Managment_System.Properties.Resources.Next_32;
            this.btnNext.ImageSize = new System.Drawing.Size(30, 30);
            this.btnNext.Location = new System.Drawing.Point(811, 506);
            this.btnNext.Name = "btnNext";
            this.btnNext.ShadowDecoration.Parent = this.btnNext;
            this.btnNext.Size = new System.Drawing.Size(149, 40);
            this.btnNext.TabIndex = 19;
            this.btnNext.Text = "Next";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // frmAddUpdateAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(993, 686);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "frmAddUpdateAppointment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Update Appointment";
            this.Load += new System.EventHandler(this.frmAddUpdateAppointment_Load);
            this.tabControl1.ResumeLayout(false);
            this.tpDoctorInfo.ResumeLayout(false);
            this.tpPatientInfo.ResumeLayout(false);
            this.tpAppointmentInfo.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpDoctorInfo;
        private System.Windows.Forms.TabPage tpPatientInfo;
        private System.Windows.Forms.TabPage tpAppointmentInfo;
        private ctrlDoctorCardWithFilter ctrlDoctorCardWithFilter1;
        private ctrlPatentCardWithFilter ctrlPatentCardWithFilter1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblAppointmentID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lblMedicalRecordID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPaymentID;
        private Guna.UI2.WinForms.Guna2ComboBox cbStatusAppointment;
        private Guna.UI2.WinForms.Guna2Button btnNext;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button btnAddMedicalRecord;
        private Guna.UI2.WinForms.Guna2Button btmAddPayments;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.DateTimePicker dtpAppointmentDate;
    }
}