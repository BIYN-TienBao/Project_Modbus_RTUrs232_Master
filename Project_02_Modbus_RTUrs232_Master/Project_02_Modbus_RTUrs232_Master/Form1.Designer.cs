namespace Project_02_Modbus_RTUrs232_Master
{
    partial class Form1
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
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_close = new System.Windows.Forms.Button();
            this.button_open = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSlaveAddress_R = new System.Windows.Forms.TextBox();
            this.txtFunctionCode_R = new System.Windows.Forms.TextBox();
            this.txtStartingAddress_R = new System.Windows.Forms.TextBox();
            this.txtNumberOfRegisters_R = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtCRC_R = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtResponseFrame_R = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtAnnouncement = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtRequestFrame_R = new System.Windows.Forms.TextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label47 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.txtData = new System.Windows.Forms.TextBox();
            this.label45 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.txtCRC_W = new System.Windows.Forms.TextBox();
            this.label33 = new System.Windows.Forms.Label();
            this.txtRequestFrame_W = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.txtSlaveAddress_W = new System.Windows.Forms.TextBox();
            this.txtResponseFrame_W = new System.Windows.Forms.TextBox();
            this.txtFunctionCode_W = new System.Windows.Forms.TextBox();
            this.label38 = new System.Windows.Forms.Label();
            this.txtStartingAddress_W = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.txtNumberOfRegisters_W = new System.Windows.Forms.TextBox();
            this.label40 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.txtByteCount = new System.Windows.Forms.TextBox();
            this.label42 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.button_write = new System.Windows.Forms.Button();
            this.button_read = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button_close);
            this.groupBox2.Controls.Add(this.button_open);
            this.groupBox2.Controls.Add(this.comboBox1);
            this.groupBox2.Controls.Add(this.comboBox2);
            this.groupBox2.Controls.Add(this.progressBar1);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 304);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(163, 363);
            this.groupBox2.TabIndex = 46;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Serial";
            // 
            // button_close
            // 
            this.button_close.BackColor = System.Drawing.Color.Lime;
            this.button_close.Enabled = false;
            this.button_close.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_close.Location = new System.Drawing.Point(5, 308);
            this.button_close.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_close.Name = "button_close";
            this.button_close.Size = new System.Drawing.Size(149, 46);
            this.button_close.TabIndex = 7;
            this.button_close.Text = "Close";
            this.button_close.UseVisualStyleBackColor = false;
            this.button_close.Click += new System.EventHandler(this.close_port);
            // 
            // button_open
            // 
            this.button_open.BackColor = System.Drawing.Color.Lime;
            this.button_open.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_open.Location = new System.Drawing.Point(5, 257);
            this.button_open.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_open.Name = "button_open";
            this.button_open.Size = new System.Drawing.Size(149, 46);
            this.button_open.TabIndex = 6;
            this.button_open.Text = "Open";
            this.button_open.UseVisualStyleBackColor = false;
            this.button_open.Click += new System.EventHandler(this.open_port);
            // 
            // comboBox1
            // 
            this.comboBox1.BackColor = System.Drawing.Color.LawnGreen;
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(5, 57);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(151, 33);
            this.comboBox1.TabIndex = 0;
            // 
            // comboBox2
            // 
            this.comboBox2.BackColor = System.Drawing.Color.Lime;
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "9600",
            "14400",
            "115200"});
            this.comboBox2.Location = new System.Drawing.Point(5, 126);
            this.comboBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(151, 33);
            this.comboBox2.TabIndex = 1;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(5, 194);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(149, 23);
            this.progressBar1.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 171);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Status";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Port names";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Baud rate";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(11, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Slave Address";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(11, 121);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 20);
            this.label5.TabIndex = 48;
            this.label5.Text = "Starting Address";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(11, 153);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(164, 20);
            this.label6.TabIndex = 49;
            this.label6.Text = "Number of Registers";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(11, 80);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 20);
            this.label7.TabIndex = 50;
            this.label7.Text = "Function Code";
            // 
            // txtSlaveAddress_R
            // 
            this.txtSlaveAddress_R.Location = new System.Drawing.Point(207, 37);
            this.txtSlaveAddress_R.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSlaveAddress_R.Name = "txtSlaveAddress_R";
            this.txtSlaveAddress_R.Size = new System.Drawing.Size(75, 28);
            this.txtSlaveAddress_R.TabIndex = 51;
            // 
            // txtFunctionCode_R
            // 
            this.txtFunctionCode_R.Location = new System.Drawing.Point(207, 73);
            this.txtFunctionCode_R.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtFunctionCode_R.Name = "txtFunctionCode_R";
            this.txtFunctionCode_R.Size = new System.Drawing.Size(75, 28);
            this.txtFunctionCode_R.TabIndex = 52;
            // 
            // txtStartingAddress_R
            // 
            this.txtStartingAddress_R.Location = new System.Drawing.Point(207, 110);
            this.txtStartingAddress_R.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtStartingAddress_R.Name = "txtStartingAddress_R";
            this.txtStartingAddress_R.Size = new System.Drawing.Size(75, 28);
            this.txtStartingAddress_R.TabIndex = 53;
            // 
            // txtNumberOfRegisters_R
            // 
            this.txtNumberOfRegisters_R.Location = new System.Drawing.Point(207, 146);
            this.txtNumberOfRegisters_R.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNumberOfRegisters_R.Name = "txtNumberOfRegisters_R";
            this.txtNumberOfRegisters_R.Size = new System.Drawing.Size(75, 28);
            this.txtNumberOfRegisters_R.TabIndex = 54;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(288, 44);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 20);
            this.label8.TabIndex = 55;
            this.label8.Text = "(1 byte)";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(288, 80);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(66, 20);
            this.label9.TabIndex = 56;
            this.label9.Text = "(1 byte)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(288, 117);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 20);
            this.label10.TabIndex = 57;
            this.label10.Text = "(2 byte)";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(288, 153);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(66, 20);
            this.label11.TabIndex = 58;
            this.label11.Text = "(2 byte)";
            // 
            // txtCRC_R
            // 
            this.txtCRC_R.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtCRC_R.Enabled = false;
            this.txtCRC_R.Location = new System.Drawing.Point(207, 182);
            this.txtCRC_R.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCRC_R.Name = "txtCRC_R";
            this.txtCRC_R.Size = new System.Drawing.Size(75, 28);
            this.txtCRC_R.TabIndex = 59;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(371, 21);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(218, 20);
            this.label12.TabIndex = 60;
            this.label12.Text = "Request frame of Master";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(11, 190);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(110, 20);
            this.label13.TabIndex = 61;
            this.label13.Text = "CRC16 Value";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(288, 186);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(66, 20);
            this.label14.TabIndex = 62;
            this.label14.Text = "(2 byte)";
            // 
            // txtResponseFrame_R
            // 
            this.txtResponseFrame_R.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtResponseFrame_R.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.txtResponseFrame_R.Location = new System.Drawing.Point(375, 106);
            this.txtResponseFrame_R.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtResponseFrame_R.Multiline = true;
            this.txtResponseFrame_R.Name = "txtResponseFrame_R";
            this.txtResponseFrame_R.Size = new System.Drawing.Size(279, 106);
            this.txtResponseFrame_R.TabIndex = 63;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(371, 78);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(220, 20);
            this.label15.TabIndex = 64;
            this.label15.Text = "Response frame of Slave";
            // 
            // txtAnnouncement
            // 
            this.txtAnnouncement.Enabled = false;
            this.txtAnnouncement.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAnnouncement.Location = new System.Drawing.Point(241, 22);
            this.txtAnnouncement.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAnnouncement.Name = "txtAnnouncement";
            this.txtAnnouncement.Size = new System.Drawing.Size(441, 34);
            this.txtAnnouncement.TabIndex = 65;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(5, 22);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(206, 32);
            this.label16.TabIndex = 66;
            this.label16.Text = "Announcement";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtRequestFrame_R);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txtSlaveAddress_R);
            this.groupBox1.Controls.Add(this.txtResponseFrame_R);
            this.groupBox1.Controls.Add(this.txtFunctionCode_R);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txtStartingAddress_R);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtNumberOfRegisters_R);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtCRC_R);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 71);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(671, 225);
            this.groupBox1.TabIndex = 68;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Read Holding Registers (FC = 03H)";
            // 
            // txtRequestFrame_R
            // 
            this.txtRequestFrame_R.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtRequestFrame_R.Enabled = false;
            this.txtRequestFrame_R.Location = new System.Drawing.Point(375, 44);
            this.txtRequestFrame_R.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRequestFrame_R.Name = "txtRequestFrame_R";
            this.txtRequestFrame_R.Size = new System.Drawing.Size(279, 28);
            this.txtRequestFrame_R.TabIndex = 71;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.label47);
            this.groupBox5.Controls.Add(this.label48);
            this.groupBox5.Controls.Add(this.txtData);
            this.groupBox5.Controls.Add(this.label45);
            this.groupBox5.Controls.Add(this.label46);
            this.groupBox5.Controls.Add(this.txtCRC_W);
            this.groupBox5.Controls.Add(this.label33);
            this.groupBox5.Controls.Add(this.txtRequestFrame_W);
            this.groupBox5.Controls.Add(this.label34);
            this.groupBox5.Controls.Add(this.label35);
            this.groupBox5.Controls.Add(this.label36);
            this.groupBox5.Controls.Add(this.label37);
            this.groupBox5.Controls.Add(this.txtSlaveAddress_W);
            this.groupBox5.Controls.Add(this.txtResponseFrame_W);
            this.groupBox5.Controls.Add(this.txtFunctionCode_W);
            this.groupBox5.Controls.Add(this.label38);
            this.groupBox5.Controls.Add(this.txtStartingAddress_W);
            this.groupBox5.Controls.Add(this.label39);
            this.groupBox5.Controls.Add(this.txtNumberOfRegisters_W);
            this.groupBox5.Controls.Add(this.label40);
            this.groupBox5.Controls.Add(this.label41);
            this.groupBox5.Controls.Add(this.txtByteCount);
            this.groupBox5.Controls.Add(this.label42);
            this.groupBox5.Controls.Add(this.label43);
            this.groupBox5.Controls.Add(this.label44);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(706, 71);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Size = new System.Drawing.Size(671, 347);
            this.groupBox5.TabIndex = 69;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Preset Multiple Registers (FC = 10H)";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label47.Location = new System.Drawing.Point(25, 254);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(66, 20);
            this.label47.TabIndex = 70;
            this.label47.Text = "(2 byte)";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label48.Location = new System.Drawing.Point(35, 233);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(45, 20);
            this.label48.TabIndex = 69;
            this.label48.Text = "Data";
            // 
            // txtData
            // 
            this.txtData.Location = new System.Drawing.Point(109, 210);
            this.txtData.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtData.Multiline = true;
            this.txtData.Name = "txtData";
            this.txtData.Size = new System.Drawing.Size(256, 83);
            this.txtData.TabIndex = 68;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label45.Location = new System.Drawing.Point(288, 306);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(66, 20);
            this.label45.TabIndex = 67;
            this.label45.Text = "(2 byte)";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label46.Location = new System.Drawing.Point(11, 306);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(110, 20);
            this.label46.TabIndex = 66;
            this.label46.Text = "CRC16 Value";
            // 
            // txtCRC_W
            // 
            this.txtCRC_W.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtCRC_W.Enabled = false;
            this.txtCRC_W.Location = new System.Drawing.Point(207, 299);
            this.txtCRC_W.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCRC_W.Name = "txtCRC_W";
            this.txtCRC_W.Size = new System.Drawing.Size(75, 28);
            this.txtCRC_W.TabIndex = 65;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(11, 149);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(164, 20);
            this.label33.TabIndex = 49;
            this.label33.Text = "Number of Registers";
            // 
            // txtRequestFrame_W
            // 
            this.txtRequestFrame_W.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtRequestFrame_W.Enabled = false;
            this.txtRequestFrame_W.Location = new System.Drawing.Point(375, 70);
            this.txtRequestFrame_W.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRequestFrame_W.Multiline = true;
            this.txtRequestFrame_W.Name = "txtRequestFrame_W";
            this.txtRequestFrame_W.Size = new System.Drawing.Size(279, 131);
            this.txtRequestFrame_W.TabIndex = 47;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.Location = new System.Drawing.Point(11, 41);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(117, 20);
            this.label34.TabIndex = 8;
            this.label34.Text = "Slave Address";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(11, 113);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(134, 20);
            this.label35.TabIndex = 48;
            this.label35.Text = "Starting Address";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.Location = new System.Drawing.Point(11, 80);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(117, 20);
            this.label36.TabIndex = 50;
            this.label36.Text = "Function Code";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.Location = new System.Drawing.Point(371, 233);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(220, 20);
            this.label37.TabIndex = 64;
            this.label37.Text = "Response frame of Slave";
            // 
            // txtSlaveAddress_W
            // 
            this.txtSlaveAddress_W.Location = new System.Drawing.Point(207, 31);
            this.txtSlaveAddress_W.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSlaveAddress_W.Name = "txtSlaveAddress_W";
            this.txtSlaveAddress_W.Size = new System.Drawing.Size(75, 28);
            this.txtSlaveAddress_W.TabIndex = 51;
            // 
            // txtResponseFrame_W
            // 
            this.txtResponseFrame_W.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtResponseFrame_W.Enabled = false;
            this.txtResponseFrame_W.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.txtResponseFrame_W.Location = new System.Drawing.Point(375, 263);
            this.txtResponseFrame_W.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtResponseFrame_W.Multiline = true;
            this.txtResponseFrame_W.Name = "txtResponseFrame_W";
            this.txtResponseFrame_W.Size = new System.Drawing.Size(279, 31);
            this.txtResponseFrame_W.TabIndex = 63;
            // 
            // txtFunctionCode_W
            // 
            this.txtFunctionCode_W.Location = new System.Drawing.Point(207, 66);
            this.txtFunctionCode_W.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtFunctionCode_W.Name = "txtFunctionCode_W";
            this.txtFunctionCode_W.Size = new System.Drawing.Size(75, 28);
            this.txtFunctionCode_W.TabIndex = 52;
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label38.Location = new System.Drawing.Point(288, 182);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(66, 20);
            this.label38.TabIndex = 62;
            this.label38.Text = "(1 byte)";
            // 
            // txtStartingAddress_W
            // 
            this.txtStartingAddress_W.Location = new System.Drawing.Point(207, 103);
            this.txtStartingAddress_W.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtStartingAddress_W.Name = "txtStartingAddress_W";
            this.txtStartingAddress_W.Size = new System.Drawing.Size(75, 28);
            this.txtStartingAddress_W.TabIndex = 53;
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.Location = new System.Drawing.Point(11, 182);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(92, 20);
            this.label39.TabIndex = 61;
            this.label39.Text = "Byte Count";
            // 
            // txtNumberOfRegisters_W
            // 
            this.txtNumberOfRegisters_W.Location = new System.Drawing.Point(207, 139);
            this.txtNumberOfRegisters_W.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNumberOfRegisters_W.Name = "txtNumberOfRegisters_W";
            this.txtNumberOfRegisters_W.Size = new System.Drawing.Size(75, 28);
            this.txtNumberOfRegisters_W.TabIndex = 54;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label40.Location = new System.Drawing.Point(371, 41);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(218, 20);
            this.label40.TabIndex = 60;
            this.label40.Text = "Request frame of Master";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label41.Location = new System.Drawing.Point(288, 38);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(66, 20);
            this.label41.TabIndex = 55;
            this.label41.Text = "(1 byte)";
            // 
            // txtByteCount
            // 
            this.txtByteCount.BackColor = System.Drawing.Color.White;
            this.txtByteCount.Location = new System.Drawing.Point(207, 175);
            this.txtByteCount.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtByteCount.Name = "txtByteCount";
            this.txtByteCount.Size = new System.Drawing.Size(75, 28);
            this.txtByteCount.TabIndex = 59;
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label42.Location = new System.Drawing.Point(288, 70);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(66, 20);
            this.label42.TabIndex = 56;
            this.label42.Text = "(1 byte)";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.Location = new System.Drawing.Point(288, 146);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(66, 20);
            this.label43.TabIndex = 58;
            this.label43.Text = "(2 byte)";
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(288, 110);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(66, 20);
            this.label44.TabIndex = 57;
            this.label44.Text = "(2 byte)";
            // 
            // button_write
            // 
            this.button_write.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.button_write.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_write.Location = new System.Drawing.Point(387, 311);
            this.button_write.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_write.Name = "button_write";
            this.button_write.Size = new System.Drawing.Size(149, 87);
            this.button_write.TabIndex = 8;
            this.button_write.Text = "WRITE";
            this.button_write.UseVisualStyleBackColor = false;
            this.button_write.Click += new System.EventHandler(this.write);
            // 
            // button_read
            // 
            this.button_read.BackColor = System.Drawing.Color.Crimson;
            this.button_read.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_read.Location = new System.Drawing.Point(219, 311);
            this.button_read.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_read.Name = "button_read";
            this.button_read.Size = new System.Drawing.Size(149, 87);
            this.button_read.TabIndex = 8;
            this.button_read.Text = "READ";
            this.button_read.UseVisualStyleBackColor = false;
            this.button_read.Click += new System.EventHandler(this.read);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(1400, 665);
            this.Controls.Add(this.button_write);
            this.Controls.Add(this.button_read);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtAnnouncement);
            this.Controls.Add(this.groupBox2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Modbus_RTUrs232_Master";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button_close;
        private System.Windows.Forms.Button button_open;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSlaveAddress_R;
        private System.Windows.Forms.TextBox txtFunctionCode_R;
        private System.Windows.Forms.TextBox txtStartingAddress_R;
        private System.Windows.Forms.TextBox txtNumberOfRegisters_R;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtCRC_R;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtResponseFrame_R;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtAnnouncement;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.TextBox txtRequestFrame_W;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.TextBox txtSlaveAddress_W;
        private System.Windows.Forms.TextBox txtResponseFrame_W;
        private System.Windows.Forms.TextBox txtFunctionCode_W;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.TextBox txtStartingAddress_W;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.TextBox txtNumberOfRegisters_W;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.TextBox txtByteCount;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.TextBox txtCRC_W;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.TextBox txtData;
        private System.Windows.Forms.Button button_write;
        private System.Windows.Forms.Button button_read;
        private System.Windows.Forms.TextBox txtRequestFrame_R;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
    }
}

