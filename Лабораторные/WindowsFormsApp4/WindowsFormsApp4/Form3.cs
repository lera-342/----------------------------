using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Interfaces;

namespace WindowsFormsApp4
{
    public partial class Form3 : Form
    {
        public subscriptiondto SubscriptionDto { get; private set; }
        private readonly List<clientdto> _clients;

        // clients — список для ComboBox; sub — null при добавлении
        public Form3(List<clientdto> clients, subscriptiondto sub = null)
        {
            InitializeComponent();
            _clients = clients;

            comboBox1.DataSource = clients;
            comboBox1.DisplayMember = "fullname";
            comboBox1.ValueMember = "id";

            if (sub != null)
            {
                SubscriptionDto = sub;
                comboBox1.SelectedValue = sub.client_id;
                dateTimePicker1.Value = sub.purchase_date;
                dateTimePicker2.Value = sub.validity_period;
                numericUpDown1.Value = sub.cost ?? 0;
                numericUpDown2.Value = sub.total_class ?? 0;
                numericUpDown3.Value = sub.remaining_class ?? 0;
            }
            else
            {
                SubscriptionDto = new subscriptiondto();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }

            SubscriptionDto.client_id = (int)comboBox1.SelectedValue;
            SubscriptionDto.purchase_date = dateTimePicker1.Value;
            SubscriptionDto.validity_period = dateTimePicker2.Value;
            SubscriptionDto.cost = numericUpDown1.Value;
            SubscriptionDto.total_class = (int)numericUpDown2.Value;
            SubscriptionDto.remaining_class = (int)numericUpDown3.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        private void Form3_Load(object sender, EventArgs e)
        {
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}