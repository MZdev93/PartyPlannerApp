namespace PartyPlannerApp
{
    partial class FormHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHome));
            this.buttonNewParty = new System.Windows.Forms.Button();
            this.buttonEditParty = new System.Windows.Forms.Button();
            this.buttonDeleteParty = new System.Windows.Forms.Button();
            this.listBoxParty = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tabControlHome = new System.Windows.Forms.TabControl();
            this.tabPageHome = new System.Windows.Forms.TabPage();
            this.tabPageParty = new System.Windows.Forms.TabPage();
            this.labelLocation = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.buttonAddLocation = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimeEndTime = new System.Windows.Forms.DateTimePicker();
            this.dateTimeStartTime = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxPartyName = new System.Windows.Forms.TextBox();
            this.buttonReturnParty = new System.Windows.Forms.Button();
            this.buttonSaveParty = new System.Windows.Forms.Button();
            this.buttonCreateParty = new System.Windows.Forms.Button();
            this.tabPageLocation = new System.Windows.Forms.TabPage();
            this.buttonReturnLocation = new System.Windows.Forms.Button();
            this.buttonAddNewLocation = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxLocationPostalCode = new System.Windows.Forms.TextBox();
            this.textBoxLocationCity = new System.Windows.Forms.TextBox();
            this.textBoxLocationStreet = new System.Windows.Forms.TextBox();
            this.textBoxLocationName = new System.Windows.Forms.TextBox();
            this.tabPageGuest = new System.Windows.Forms.TabPage();
            this.listBoxGuests = new System.Windows.Forms.ListBox();
            this.label10 = new System.Windows.Forms.Label();
            this.buttonAddGuest = new System.Windows.Forms.Button();
            this.buttonEditGuest = new System.Windows.Forms.Button();
            this.buttonRemoveGuest = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.textBoxGuestName = new System.Windows.Forms.TextBox();
            this.textBoxGuestSurname = new System.Windows.Forms.TextBox();
            this.numericUpDownGuestAge = new System.Windows.Forms.NumericUpDown();
            this.buttonAddNewGuest = new System.Windows.Forms.Button();
            this.buttonReturnGuest = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabControlHome.SuspendLayout();
            this.tabPageHome.SuspendLayout();
            this.tabPageParty.SuspendLayout();
            this.tabPageLocation.SuspendLayout();
            this.tabPageGuest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownGuestAge)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonNewParty
            // 
            this.buttonNewParty.Location = new System.Drawing.Point(164, 277);
            this.buttonNewParty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonNewParty.Name = "buttonNewParty";
            this.buttonNewParty.Size = new System.Drawing.Size(82, 22);
            this.buttonNewParty.TabIndex = 0;
            this.buttonNewParty.Text = "New Party";
            this.buttonNewParty.UseVisualStyleBackColor = true;
            this.buttonNewParty.Click += new System.EventHandler(this.buttonNewParty_Click);
            // 
            // buttonEditParty
            // 
            this.buttonEditParty.Location = new System.Drawing.Point(282, 277);
            this.buttonEditParty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonEditParty.Name = "buttonEditParty";
            this.buttonEditParty.Size = new System.Drawing.Size(82, 22);
            this.buttonEditParty.TabIndex = 1;
            this.buttonEditParty.Text = "Edit Party";
            this.buttonEditParty.UseVisualStyleBackColor = true;
            this.buttonEditParty.Click += new System.EventHandler(this.buttonEditParty_Click);
            // 
            // buttonDeleteParty
            // 
            this.buttonDeleteParty.Location = new System.Drawing.Point(394, 277);
            this.buttonDeleteParty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonDeleteParty.Name = "buttonDeleteParty";
            this.buttonDeleteParty.Size = new System.Drawing.Size(92, 22);
            this.buttonDeleteParty.TabIndex = 2;
            this.buttonDeleteParty.Text = "Delete Party";
            this.buttonDeleteParty.UseVisualStyleBackColor = true;
            this.buttonDeleteParty.Click += new System.EventHandler(this.buttonDeleteParty_Click);
            // 
            // listBoxParty
            // 
            this.listBoxParty.FormattingEnabled = true;
            this.listBoxParty.ItemHeight = 15;
            this.listBoxParty.Location = new System.Drawing.Point(164, 126);
            this.listBoxParty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listBoxParty.Name = "listBoxParty";
            this.listBoxParty.Size = new System.Drawing.Size(322, 79);
            this.listBoxParty.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(240, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 30);
            this.label1.TabIndex = 4;
            this.label1.Text = "PartyPlannerApp";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(310, 54);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 48);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // tabControlHome
            // 
            this.tabControlHome.Controls.Add(this.tabPageHome);
            this.tabControlHome.Controls.Add(this.tabPageParty);
            this.tabControlHome.Controls.Add(this.tabPageLocation);
            this.tabControlHome.Controls.Add(this.tabPageGuest);
            this.tabControlHome.Location = new System.Drawing.Point(12, 118);
            this.tabControlHome.Name = "tabControlHome";
            this.tabControlHome.SelectedIndex = 0;
            this.tabControlHome.Size = new System.Drawing.Size(676, 362);
            this.tabControlHome.TabIndex = 6;
            // 
            // tabPageHome
            // 
            this.tabPageHome.Controls.Add(this.buttonNewParty);
            this.tabPageHome.Controls.Add(this.buttonEditParty);
            this.tabPageHome.Controls.Add(this.listBoxParty);
            this.tabPageHome.Controls.Add(this.buttonDeleteParty);
            this.tabPageHome.Location = new System.Drawing.Point(4, 24);
            this.tabPageHome.Name = "tabPageHome";
            this.tabPageHome.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageHome.Size = new System.Drawing.Size(668, 334);
            this.tabPageHome.TabIndex = 0;
            this.tabPageHome.Text = "Home";
            this.tabPageHome.UseVisualStyleBackColor = true;
            // 
            // tabPageParty
            // 
            this.tabPageParty.Controls.Add(this.buttonRemoveGuest);
            this.tabPageParty.Controls.Add(this.buttonEditGuest);
            this.tabPageParty.Controls.Add(this.buttonAddGuest);
            this.tabPageParty.Controls.Add(this.label10);
            this.tabPageParty.Controls.Add(this.listBoxGuests);
            this.tabPageParty.Controls.Add(this.labelLocation);
            this.tabPageParty.Controls.Add(this.label9);
            this.tabPageParty.Controls.Add(this.buttonAddLocation);
            this.tabPageParty.Controls.Add(this.label4);
            this.tabPageParty.Controls.Add(this.label3);
            this.tabPageParty.Controls.Add(this.dateTimeEndTime);
            this.tabPageParty.Controls.Add(this.dateTimeStartTime);
            this.tabPageParty.Controls.Add(this.label2);
            this.tabPageParty.Controls.Add(this.textBoxPartyName);
            this.tabPageParty.Controls.Add(this.buttonReturnParty);
            this.tabPageParty.Controls.Add(this.buttonSaveParty);
            this.tabPageParty.Controls.Add(this.buttonCreateParty);
            this.tabPageParty.Location = new System.Drawing.Point(4, 24);
            this.tabPageParty.Name = "tabPageParty";
            this.tabPageParty.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageParty.Size = new System.Drawing.Size(668, 334);
            this.tabPageParty.TabIndex = 1;
            this.tabPageParty.Text = "Party";
            this.tabPageParty.UseVisualStyleBackColor = true;
            // 
            // labelLocation
            // 
            this.labelLocation.AutoSize = true;
            this.labelLocation.Location = new System.Drawing.Point(85, 149);
            this.labelLocation.Name = "labelLocation";
            this.labelLocation.Size = new System.Drawing.Size(12, 15);
            this.labelLocation.TabIndex = 12;
            this.labelLocation.Text = "-";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 151);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 15);
            this.label9.TabIndex = 11;
            this.label9.Text = "Location";
            // 
            // buttonAddLocation
            // 
            this.buttonAddLocation.Location = new System.Drawing.Point(71, 181);
            this.buttonAddLocation.Name = "buttonAddLocation";
            this.buttonAddLocation.Size = new System.Drawing.Size(117, 23);
            this.buttonAddLocation.TabIndex = 10;
            this.buttonAddLocation.Text = "Add location";
            this.buttonAddLocation.UseVisualStyleBackColor = true;
            this.buttonAddLocation.Click += new System.EventHandler(this.buttonAddLocation_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 15);
            this.label4.TabIndex = 9;
            this.label4.Text = "EndTime";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 15);
            this.label3.TabIndex = 8;
            this.label3.Text = "StartTime";
            // 
            // dateTimeEndTime
            // 
            this.dateTimeEndTime.Location = new System.Drawing.Point(71, 109);
            this.dateTimeEndTime.Name = "dateTimeEndTime";
            this.dateTimeEndTime.Size = new System.Drawing.Size(200, 23);
            this.dateTimeEndTime.TabIndex = 7;
            // 
            // dateTimeStartTime
            // 
            this.dateTimeStartTime.Location = new System.Drawing.Point(71, 72);
            this.dateTimeStartTime.Name = "dateTimeStartTime";
            this.dateTimeStartTime.Size = new System.Drawing.Size(200, 23);
            this.dateTimeStartTime.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Name:";
            // 
            // textBoxPartyName
            // 
            this.textBoxPartyName.Location = new System.Drawing.Point(71, 28);
            this.textBoxPartyName.Name = "textBoxPartyName";
            this.textBoxPartyName.Size = new System.Drawing.Size(100, 23);
            this.textBoxPartyName.TabIndex = 3;
            // 
            // buttonReturnParty
            // 
            this.buttonReturnParty.Location = new System.Drawing.Point(275, 305);
            this.buttonReturnParty.Name = "buttonReturnParty";
            this.buttonReturnParty.Size = new System.Drawing.Size(75, 23);
            this.buttonReturnParty.TabIndex = 2;
            this.buttonReturnParty.Text = "Return";
            this.buttonReturnParty.UseVisualStyleBackColor = true;
            this.buttonReturnParty.Click += new System.EventHandler(this.buttonReturnParty_Click);
            // 
            // buttonSaveParty
            // 
            this.buttonSaveParty.Location = new System.Drawing.Point(260, 276);
            this.buttonSaveParty.Name = "buttonSaveParty";
            this.buttonSaveParty.Size = new System.Drawing.Size(102, 23);
            this.buttonSaveParty.TabIndex = 1;
            this.buttonSaveParty.Text = "Save changes";
            this.buttonSaveParty.UseVisualStyleBackColor = true;
            this.buttonSaveParty.Click += new System.EventHandler(this.buttonSaveParty_Click);
            // 
            // buttonCreateParty
            // 
            this.buttonCreateParty.Location = new System.Drawing.Point(260, 247);
            this.buttonCreateParty.Name = "buttonCreateParty";
            this.buttonCreateParty.Size = new System.Drawing.Size(100, 23);
            this.buttonCreateParty.TabIndex = 0;
            this.buttonCreateParty.Text = "Create Party";
            this.buttonCreateParty.UseVisualStyleBackColor = true;
            this.buttonCreateParty.Click += new System.EventHandler(this.buttonCreateParty_Click);
            // 
            // tabPageLocation
            // 
            this.tabPageLocation.Controls.Add(this.buttonReturnLocation);
            this.tabPageLocation.Controls.Add(this.buttonAddNewLocation);
            this.tabPageLocation.Controls.Add(this.label8);
            this.tabPageLocation.Controls.Add(this.label7);
            this.tabPageLocation.Controls.Add(this.label6);
            this.tabPageLocation.Controls.Add(this.label5);
            this.tabPageLocation.Controls.Add(this.textBoxLocationPostalCode);
            this.tabPageLocation.Controls.Add(this.textBoxLocationCity);
            this.tabPageLocation.Controls.Add(this.textBoxLocationStreet);
            this.tabPageLocation.Controls.Add(this.textBoxLocationName);
            this.tabPageLocation.Location = new System.Drawing.Point(4, 24);
            this.tabPageLocation.Name = "tabPageLocation";
            this.tabPageLocation.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageLocation.Size = new System.Drawing.Size(668, 334);
            this.tabPageLocation.TabIndex = 2;
            this.tabPageLocation.Text = "Location";
            this.tabPageLocation.UseVisualStyleBackColor = true;
            // 
            // buttonReturnLocation
            // 
            this.buttonReturnLocation.Location = new System.Drawing.Point(264, 286);
            this.buttonReturnLocation.Name = "buttonReturnLocation";
            this.buttonReturnLocation.Size = new System.Drawing.Size(75, 23);
            this.buttonReturnLocation.TabIndex = 9;
            this.buttonReturnLocation.Text = "Return";
            this.buttonReturnLocation.UseVisualStyleBackColor = true;
            this.buttonReturnLocation.Click += new System.EventHandler(this.buttonReturnLocation_Click);
            // 
            // buttonAddNewLocation
            // 
            this.buttonAddNewLocation.Location = new System.Drawing.Point(238, 257);
            this.buttonAddNewLocation.Name = "buttonAddNewLocation";
            this.buttonAddNewLocation.Size = new System.Drawing.Size(135, 23);
            this.buttonAddNewLocation.TabIndex = 8;
            this.buttonAddNewLocation.Text = "Add location";
            this.buttonAddNewLocation.UseVisualStyleBackColor = true;
            this.buttonAddNewLocation.Click += new System.EventHandler(this.buttonAddNewLocation_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(11, 115);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(67, 15);
            this.label8.TabIndex = 7;
            this.label8.Text = "PostalCode";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 86);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(28, 15);
            this.label7.TabIndex = 6;
            this.label7.Text = "City";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 54);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 15);
            this.label6.TabIndex = 5;
            this.label6.Text = "Street";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 15);
            this.label5.TabIndex = 4;
            this.label5.Text = "Naam";
            // 
            // textBoxLocationPostalCode
            // 
            this.textBoxLocationPostalCode.Location = new System.Drawing.Point(84, 107);
            this.textBoxLocationPostalCode.Name = "textBoxLocationPostalCode";
            this.textBoxLocationPostalCode.Size = new System.Drawing.Size(100, 23);
            this.textBoxLocationPostalCode.TabIndex = 3;
            // 
            // textBoxLocationCity
            // 
            this.textBoxLocationCity.Location = new System.Drawing.Point(84, 78);
            this.textBoxLocationCity.Name = "textBoxLocationCity";
            this.textBoxLocationCity.Size = new System.Drawing.Size(100, 23);
            this.textBoxLocationCity.TabIndex = 2;
            // 
            // textBoxLocationStreet
            // 
            this.textBoxLocationStreet.Location = new System.Drawing.Point(84, 46);
            this.textBoxLocationStreet.Name = "textBoxLocationStreet";
            this.textBoxLocationStreet.Size = new System.Drawing.Size(100, 23);
            this.textBoxLocationStreet.TabIndex = 1;
            // 
            // textBoxLocationName
            // 
            this.textBoxLocationName.Location = new System.Drawing.Point(84, 14);
            this.textBoxLocationName.Name = "textBoxLocationName";
            this.textBoxLocationName.Size = new System.Drawing.Size(100, 23);
            this.textBoxLocationName.TabIndex = 0;
            // 
            // tabPageGuest
            // 
            this.tabPageGuest.Controls.Add(this.buttonReturnGuest);
            this.tabPageGuest.Controls.Add(this.buttonAddNewGuest);
            this.tabPageGuest.Controls.Add(this.numericUpDownGuestAge);
            this.tabPageGuest.Controls.Add(this.textBoxGuestSurname);
            this.tabPageGuest.Controls.Add(this.textBoxGuestName);
            this.tabPageGuest.Controls.Add(this.label13);
            this.tabPageGuest.Controls.Add(this.label12);
            this.tabPageGuest.Controls.Add(this.label11);
            this.tabPageGuest.Location = new System.Drawing.Point(4, 24);
            this.tabPageGuest.Name = "tabPageGuest";
            this.tabPageGuest.Size = new System.Drawing.Size(668, 334);
            this.tabPageGuest.TabIndex = 3;
            this.tabPageGuest.Text = "Guest";
            this.tabPageGuest.UseVisualStyleBackColor = true;
            // 
            // listBoxGuests
            // 
            this.listBoxGuests.FormattingEnabled = true;
            this.listBoxGuests.ItemHeight = 15;
            this.listBoxGuests.Location = new System.Drawing.Point(426, 28);
            this.listBoxGuests.Name = "listBoxGuests";
            this.listBoxGuests.Size = new System.Drawing.Size(120, 94);
            this.listBoxGuests.TabIndex = 13;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(373, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(42, 15);
            this.label10.TabIndex = 14;
            this.label10.Text = "Guests";
            // 
            // buttonAddGuest
            // 
            this.buttonAddGuest.Location = new System.Drawing.Point(373, 147);
            this.buttonAddGuest.Name = "buttonAddGuest";
            this.buttonAddGuest.Size = new System.Drawing.Size(75, 23);
            this.buttonAddGuest.TabIndex = 15;
            this.buttonAddGuest.Text = "Add Guest";
            this.buttonAddGuest.UseVisualStyleBackColor = true;
            this.buttonAddGuest.Click += new System.EventHandler(this.buttonAddGuest_Click);
            // 
            // buttonEditGuest
            // 
            this.buttonEditGuest.Location = new System.Drawing.Point(454, 147);
            this.buttonEditGuest.Name = "buttonEditGuest";
            this.buttonEditGuest.Size = new System.Drawing.Size(75, 23);
            this.buttonEditGuest.TabIndex = 16;
            this.buttonEditGuest.Text = "Edit Guest";
            this.buttonEditGuest.UseVisualStyleBackColor = true;
            this.buttonEditGuest.Click += new System.EventHandler(this.buttonEditGuest_Click);
            // 
            // buttonRemoveGuest
            // 
            this.buttonRemoveGuest.Location = new System.Drawing.Point(535, 147);
            this.buttonRemoveGuest.Name = "buttonRemoveGuest";
            this.buttonRemoveGuest.Size = new System.Drawing.Size(92, 23);
            this.buttonRemoveGuest.TabIndex = 17;
            this.buttonRemoveGuest.Text = "Remove Guest";
            this.buttonRemoveGuest.UseVisualStyleBackColor = true;
            this.buttonRemoveGuest.Click += new System.EventHandler(this.buttonRemoveGuest_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(14, 22);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(39, 15);
            this.label11.TabIndex = 0;
            this.label11.Text = "Name";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(14, 49);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(54, 15);
            this.label12.TabIndex = 1;
            this.label12.Text = "Surname";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(14, 77);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(28, 15);
            this.label13.TabIndex = 2;
            this.label13.Text = "Age";
            // 
            // textBoxGuestName
            // 
            this.textBoxGuestName.Location = new System.Drawing.Point(92, 14);
            this.textBoxGuestName.Name = "textBoxGuestName";
            this.textBoxGuestName.Size = new System.Drawing.Size(100, 23);
            this.textBoxGuestName.TabIndex = 3;
            // 
            // textBoxGuestSurname
            // 
            this.textBoxGuestSurname.Location = new System.Drawing.Point(92, 43);
            this.textBoxGuestSurname.Name = "textBoxGuestSurname";
            this.textBoxGuestSurname.Size = new System.Drawing.Size(100, 23);
            this.textBoxGuestSurname.TabIndex = 4;
            // 
            // numericUpDownGuestAge
            // 
            this.numericUpDownGuestAge.Location = new System.Drawing.Point(92, 72);
            this.numericUpDownGuestAge.Name = "numericUpDownGuestAge";
            this.numericUpDownGuestAge.Size = new System.Drawing.Size(120, 23);
            this.numericUpDownGuestAge.TabIndex = 5;
            // 
            // buttonAddNewGuest
            // 
            this.buttonAddNewGuest.Location = new System.Drawing.Point(305, 251);
            this.buttonAddNewGuest.Name = "buttonAddNewGuest";
            this.buttonAddNewGuest.Size = new System.Drawing.Size(75, 23);
            this.buttonAddNewGuest.TabIndex = 6;
            this.buttonAddNewGuest.Text = "Add Guest";
            this.buttonAddNewGuest.UseVisualStyleBackColor = true;
            this.buttonAddNewGuest.Click += new System.EventHandler(this.buttonAddNewGuest_Click);
            // 
            // buttonReturnGuest
            // 
            this.buttonReturnGuest.Location = new System.Drawing.Point(305, 293);
            this.buttonReturnGuest.Name = "buttonReturnGuest";
            this.buttonReturnGuest.Size = new System.Drawing.Size(75, 23);
            this.buttonReturnGuest.TabIndex = 7;
            this.buttonReturnGuest.Text = "Return";
            this.buttonReturnGuest.UseVisualStyleBackColor = true;
            this.buttonReturnGuest.Click += new System.EventHandler(this.buttonReturnGuest_Click);
            // 
            // FormHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 496);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControlHome);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormHome";
            this.Text = "PartyPlannerApp";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabControlHome.ResumeLayout(false);
            this.tabPageHome.ResumeLayout(false);
            this.tabPageParty.ResumeLayout(false);
            this.tabPageParty.PerformLayout();
            this.tabPageLocation.ResumeLayout(false);
            this.tabPageLocation.PerformLayout();
            this.tabPageGuest.ResumeLayout(false);
            this.tabPageGuest.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownGuestAge)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button buttonNewParty;
        private Button buttonEditParty;
        private Button buttonDeleteParty;
        private ListBox listBoxParty;
        private Label label1;
        private PictureBox pictureBox1;
        private TabControl tabControlHome;
        private TabPage tabPageHome;
        private TabPage tabPageParty;
        private TabPage tabPageLocation;
        private TabPage tabPageGuest;
        private Label label2;
        private TextBox textBoxPartyName;
        private Button buttonReturnParty;
        private Button buttonSaveParty;
        private Button buttonCreateParty;
        private DateTimePicker dateTimeEndTime;
        private DateTimePicker dateTimeStartTime;
        private Label label4;
        private Label label3;
        private Button buttonAddLocation;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox textBoxLocationPostalCode;
        private TextBox textBoxLocationCity;
        private TextBox textBoxLocationStreet;
        private TextBox textBoxLocationName;
        private Button buttonReturnLocation;
        private Button buttonAddNewLocation;
        private Label labelLocation;
        private Label label9;
        private Button buttonRemoveGuest;
        private Button buttonEditGuest;
        private Button buttonAddGuest;
        private Label label10;
        private ListBox listBoxGuests;
        private Button buttonReturnGuest;
        private Button buttonAddNewGuest;
        private NumericUpDown numericUpDownGuestAge;
        private TextBox textBoxGuestSurname;
        private TextBox textBoxGuestName;
        private Label label13;
        private Label label12;
        private Label label11;
    }
}