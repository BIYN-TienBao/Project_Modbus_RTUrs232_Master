using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO.Ports;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project_02_Modbus_RTUrs232_Master
{
    public partial class Form1 : Form
    {
        byte SID_R; byte FnCode_R; ushort StarAddr_R; ushort NORegs_R;
        byte SID_W; byte FnCode_W; ushort StarAddr_W; ushort NORegs_W; byte Bytecnt; ushort[] Data;
        public Form1()
        {
            InitializeComponent();
            GetAvailablePorts();
        }

        // Hàm lấy tên com port
        void GetAvailablePorts()
        {
            String[] ports = SerialPort.GetPortNames();
            comboBox1.Items.AddRange(ports);
        }

        // Hàm tính CRC-16bit
        public ushort CRC16_Check(byte[] data, byte length)
        {
            ushort crc = 0xFFFF; // Giá trị khởi tạo

            for (byte x = 0; x < length; ++x) // Lặp qua mảng byte
            {
                crc ^= data[x]; // Tính toán CRC bằng phép XOR với byte hiện tại

                for (byte i = 0; i < 8; i++) // Xử lý từng bit
                {
                    if ((crc & 0x0001) != 0) // Nếu LSB (bit thấp nhất) được đặt
                    {
                        crc = (ushort)(crc >> 1); // Shift right
                        crc ^= 0xA001; // XOR với hằng số polynomial
                    }
                    else // Nếu LSB không được đặt
                    {  byte SID_W; byte FnCode_W; ushort StarAddr_W; ushort NORegs_W; byte Bytecnt; ushort[] Data;
                        crc >>= 1; // Chỉ shift right
                    }
                }
            }
            return crc; // Trả về CRC_16 đã tính toán
        }

        private bool CheckResponse(byte[] response, byte fncode)
        {
            // Nếu độ dài phản hồi không hợp lệ, trả về false
            if ((response.Length < 5) && (fncode == 03))
            {
                return false;
            }
            // Nếu độ dài phản hồi không hợp lệ, trả về false
            if ((response.Length < 8) && (fncode == 10))
            {
                return false;
            }

            // Tính toán CRC cho các byte trong phản hồi
            ushort calculatedCRC = CRC16_Check(response, (byte)(response.Length - 2)); // Tính CRC từ respone
            ushort receivedCRC = (ushort)(response[response.Length - 2] | (response[response.Length - 1] << 8));

            return calculatedCRC == receivedCRC; // So sánh CRC đã tính với CRC đã nhận
        }

        private void ReadHoldingRegisters(byte slaveaddr, byte fncode, ushort startaddr, ushort noregs)
        {
            if (serialPort1.IsOpen)
            {
                // Xóa bộ đệm vào/ra
                serialPort1.DiscardOutBuffer();
                serialPort1.DiscardInBuffer();

                // Tạo thông điệp yêu cầu
                byte[] message = new byte[8];
                message[0] = slaveaddr; // Địa chỉ slave
                message[1] = fncode; // Mã chức năng Function 03
                message[2] = (byte)(startaddr >> 8); // Địa chỉ thanh ghi (byte cao)
                message[3] = (byte)(startaddr & 0xFF); // Địa chỉ thanh ghi (byte thấp)
                message[4] = (byte)(noregs >> 8); // Số lượng thanh ghi (chỉ đọc 1)
                message[5] = (byte)(noregs & 0xFF); // Số lượng thanh ghi (1 thanh ghi)
                // Tính toán CRC và thêm vào thông điệp
                ushort crc = CRC16_Check(message, 6);
                txtCRC_R.Text = crc.ToString("X4"); // Hiển thị CRC dưới dạng hex trong textBox
                message[6] = (byte)(crc & 0xFF); // Byte thấp của CRC
                message[7] = (byte)(crc >> 8); // Byte cao của CRC

                // Gửi thông điệp sang slave
                serialPort1.Write(message, 0, message.Length);
                // In ra giá trị của thông điệp message (dưới dạng chuỗi hex) trong textBox
                StringBuilder messageString = new StringBuilder();
                foreach (byte b in message)
                {
                    messageString.Append(b.ToString("X2") + " "); // Chuyển mỗi byte thành chuỗi hex và cách nhau bởi dấu cách
                }
                txtRequestFrame_R.Text = messageString.ToString(); // Hiển thị thông điệp trong textBox

       
                // Tính toán kích thước phản hồi
                int expectedBytes = 5 + 2 * noregs; // 5 byte header + (2 byte cho mỗi thanh ghi) * (số thanh ghi)
                // Tạo mảng chưa dữ liệu phản hồi
                byte[] response = new byte[expectedBytes];
                // Chờ cho đến khi nhận đủ số byte mong đợi
                int bytesRead = 0;
                while (bytesRead < expectedBytes)
                {
                    if (serialPort1.BytesToRead > 0) // Kiểm tra nếu có dữ liệu đến
                    {
                        bytesRead += serialPort1.Read(response, bytesRead, expectedBytes - bytesRead); // Đọc số byte còn thiếu
                    }
                }

                // Kiểm tra CRC của phản hồi
                if (CheckResponse(response, fncode))
                {
                    txtAnnouncement.Text = "Dữ liệu gửi từ slave về đúng.";

                    // In ra giá trị của thông điệp response (dưới dạng chuỗi hex) trong textBox
                    StringBuilder responseString = new StringBuilder();
                    foreach (byte b in response)
                    {
                        responseString.Append(b.ToString("X2") + " "); // Chuyển mỗi byte thành chuỗi hex và cách nhau bởi dấu cách
                    }
                    txtResponseFrame_R.Text = responseString.ToString(); // Hiển thị thông điệp trong textBox
                }
                else
                {
                    txtAnnouncement.Text = "Dữ liệu gửi từ slave về sai.";
                }
            }
            else
            {
                MessageBox.Show("Cổng serial chưa open.");
            }
        }

        // Hàm xử lý dữ liệu đầu vào từ TextBox
        private ushort[] ProcessInputData(string dataInput, ushort noregs)
        {
            // Xóa khoảng trắng ở đầu và cuối chuỗi (nếu có)
            dataInput = dataInput.Trim();

            // Tách chuỗi bằng dấu cách
            string[] dataString = dataInput.Split(' ');

            // Kiểm tra số lượng thanh ghi khớp với dữ liệu đầu vào
            if (dataString.Length != (int)noregs)
            {
                throw new ArgumentException("Số lượng thanh ghi không khớp với dữ liệu đầu vào.");
            }

            // Chuyển đổi chuỗi hex thành mảng giá trị ushort
            ushort[] data = new ushort[(int)noregs];
            for (byte i = 0; i < (byte)noregs; i++)
            {
                data[i] = Convert.ToUInt16(dataString[i], 16); // Chuyển mỗi chuỗi hex thành ushort
            }
            // Trả về mảng giá trị ushort
            return data;
        }

        private void PresetMultipleRegisters(byte slaveaddr, byte fncode, ushort startaddr, ushort noregs, byte bytecount, ushort[] data)
        {
            if (serialPort1.IsOpen)
            {
                // Xóa bộ đệm vào/ra
                serialPort1.DiscardOutBuffer();
                serialPort1.DiscardInBuffer();

                // Tính số thanh ghi cần ghi
                int regscount = noregs;
                // Tạo mảng thông điệp yêu cầu
                byte[] message = new byte[9 + 2*regscount];
                message[0] = slaveaddr; // Địa chỉ slave
                message[1] = fncode; // Mã chức năng Function 03
                message[2] = (byte)(startaddr >> 8); // Địa chỉ thanh ghi (byte cao)
                message[3] = (byte)(startaddr & 0xFF); // Địa chỉ thanh ghi (byte thấp)
                message[4] = (byte)(noregs >> 8); // Số lượng thanh ghi (chỉ đọc 1)
                message[5] = (byte)(noregs & 0xFF); // Số lượng thanh ghi (1 thanh ghi)
                message[6] = bytecount; // Số lượng byte cần ghi
                // Thêm dữ liệu cần ghi vào thông điệp
                 for (int i = 0; i < regscount; i++)
                 {
                    // Sửa chỉ mục để thêm dữ liệu vào mảng message
                    message[7 + 2*i] = (byte)(data[i] >> 8);     // Byte cao
                    message[8 + 2*i] = (byte)(data[i] & 0xFF);  // Byte thấp
                 } 
                // Tính toán CRC và thêm vào thông điệp
                ushort crc = CRC16_Check(message, (byte)(9 + 2*regscount - 2));
                txtCRC_W.Text = crc.ToString("X4"); // Hiển thị CRC dưới dạng hex trong textBox
                message[9 + 2*regscount - 2] = (byte)(crc & 0xFF); // Byte thấp của CRC
                message[9 + 2*regscount - 1] = (byte)(crc >> 8); // Byte cao của CRC

                // Gửi thông điệp sang slave
                serialPort1.Write(message, 0, message.Length);
                // In ra giá trị của thông điệp message (dưới dạng chuỗi hex) trong textBox
                StringBuilder messageString = new StringBuilder();
                foreach (byte b in message)
                {
                    messageString.Append(b.ToString("X2") + " "); // Chuyển mỗi byte thành chuỗi hex và cách nhau bởi dấu cách
                }
                txtRequestFrame_W.Text = messageString.ToString(); // Hiển thị thông điệp trong textBox

                // Tạo mảng chưa dữ liệu phản hồi
                byte[] response = new byte[8];
                // Chờ cho đến khi nhận đủ số byte mong đợi
                int bytesRead = 0;
                while (bytesRead < 8)
                {
                    if (serialPort1.BytesToRead > 0) // Kiểm tra nếu có dữ liệu đến
                    {
                        bytesRead += serialPort1.Read(response, bytesRead, 8 - bytesRead); // Đọc số byte còn thiếu
                    }
                }

                // Kiểm tra CRC của phản hồi
                if (CheckResponse(response, fncode))
                {
                    txtAnnouncement.Text = "Dữ liệu gửi từ slave về đúng.";

                    // In ra giá trị của thông điệp response (dưới dạng chuỗi hex) trong textBox
                    StringBuilder responseString = new StringBuilder();
                    foreach (byte b in response)
                    {
                        responseString.Append(b.ToString("X2") + " "); // Chuyển mỗi byte thành chuỗi hex và cách nhau bởi dấu cách
                    }
                    txtResponseFrame_W.Text = responseString.ToString(); // Hiển thị thông điệp trong textBox
                }
                else
                {
                    txtAnnouncement.Text = "Dữ liệu gửi từ slave về sai.";
                }
            }
            else
            {
                MessageBox.Show("Cổng serial chưa open.");
            }
        }

        private void open_port(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.Text == "" || comboBox2.Text == "")
                {
                    txtAnnouncement.Text = "Please select a port and baud rate";
                }
                else
                {
                    serialPort1.PortName = comboBox1.Text;
                    serialPort1.BaudRate = Convert.ToInt32(comboBox2.Text);
                    serialPort1.Open();
                    progressBar1.Value = 100;
                    button_open.Enabled = false;
                    button_close.Enabled = true;
               
                }
            }
            catch (UnauthorizedAccessException)
            {
                txtAnnouncement.Text = "Unauthorized Access";
            }
        }

        private void close_port(object sender, EventArgs e)
        {
            serialPort1.Close();
            progressBar1.Value = 0;
            button_open.Enabled = true;
            button_close.Enabled = false;
           
        }

        private void read(object sender, EventArgs e)
        {
            timer1.Stop();
            SID_R = Convert.ToByte(txtSlaveAddress_R.Text, 16); // Địa chỉ Slave, hex
            FnCode_R = Convert.ToByte(txtFunctionCode_R.Text, 16); // Mã chức năng, hex
            StarAddr_R = Convert.ToUInt16(txtStartingAddress_R.Text, 16); // Địa chỉ thanh ghi bắt đầu, hex
            NORegs_R = Convert.ToUInt16(txtNumberOfRegisters_R.Text, 16); // Số lượng thanh ghi, hex
            timer1.Start();
        }

        private void write(object sender, EventArgs e)
        {
            timer2.Stop();
            SID_W = Convert.ToByte(txtSlaveAddress_W.Text, 16); // Địa chỉ Slave, hex
            FnCode_W = Convert.ToByte(txtFunctionCode_W.Text, 16); // Mã chức năng, hex
            StarAddr_W = Convert.ToUInt16(txtStartingAddress_W.Text, 16); // Địa chỉ thanh ghi bắt đầu, hex
            NORegs_W = Convert.ToUInt16(txtNumberOfRegisters_W.Text, 16); // Số lượng thanh ghi, hex
            Bytecnt = Convert.ToByte(txtByteCount.Text, 16);
            // Thay đổi dữ liệu đầu vào để phù hợp với quy trình
            string data_str = txtData.Text; // Nhập dữ liệu từ một TextBox khác, không phải từ địa chỉ slave
            Data = ProcessInputData(data_str, NORegs_W); // Xử lý dữ liệu nhập và nhận về mảng giá trị ushort
            timer2.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Gọi hàm đọc giá trị từ thanh ghi trên slave
            ReadHoldingRegisters(SID_R, FnCode_R, StarAddr_R, NORegs_R);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            // Gọi hàm để ghi dữ liệu vào Modbus slave
            PresetMultipleRegisters(SID_W, FnCode_W, StarAddr_W, NORegs_W, Bytecnt, Data);
        }
    }
}

