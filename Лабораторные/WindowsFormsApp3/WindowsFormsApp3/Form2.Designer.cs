using System;
using System.Windows.Forms;
using BLL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp3
{
    public partial class Form2 : Form
    {
        // Свойство, через которое главная форма получит данные
        public clientdto clientdto { get; private set; }

        public Form2(clientdto client = null)
        {
            InitializeComponent();

            if (client != null)   // режим редактирования
            {
                clientdto = client;

                textBox1.Text = client.fullname;
                dateTimePicker1.Value = client.birthdate;
                textBox2.Text = client.contact;
                comboBox1.Text = client.gender;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (clientdto == null)
                clientdto = new clientdto();

            clientdto.fullname = textBox1.Text.Trim();
            clientdto.birthdate = dateTimePicker1.Value;
            clientdto.contact = textBox2.Text.Trim();
            clientdto.gender = comboBox1.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
    }
}