using System;
using BLL;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        clientservices clients = new clientservices();
        subscriptionservices subscriptions = new subscriptionservices();
        public Form1()
        {
            InitializeComponent();
            Loadcl();
            Loadsubs();
        }
        private void Loadcl()
        {
            var clientList = clients.Getcl();
            dataGridView1.AutoGenerateColumns = true;

            
            bindingSource1.DataSource = clientList;
            dataGridView1.DataSource = bindingSource1;
           

        }
        private void Loadsubs()
        {
            dataGridView2.AutoGenerateColumns = true;

            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                if (col is DataGridViewComboBoxColumn comboCol &&
                    col.DataPropertyName == "client_id")
                {
                    comboCol.DataSource = clients.Getcl();
                    comboCol.DisplayMember = "fullname";
                    comboCol.ValueMember = "id";
                    comboCol.HeaderText = "Клиент";
                }
            }
            var subsList = subscriptions.Getsubsc();
            bindingSource2.DataSource = subsList;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new Form2();
            if (form.ShowDialog() == DialogResult.OK)
            {

                clients.Add(form.clientdto);
                Loadcl();                         
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var selected = bindingSource1.Current as clientdto;//выбран строка

            var form = new Form2(selected);//передаем кл котор выбрали 
            if (form.ShowDialog() == DialogResult.OK)
            {
                clients.Update(form.clientdto);
                Loadcl();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow == null) return;

            var selected = dataGridView1.CurrentRow.DataBoundItem as clientdto;
            if (selected == null) return;

            if (MessageBox.Show($"Удалить клиента \"{selected.fullname}\"?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clients.Delete(selected.id);
                Loadcl();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            dataGridView2.EndEdit();
            bindingSource2.EndEdit();
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Выберите абонемент!");
                return;
            }

            var selected = dataGridView2.CurrentRow.DataBoundItem as subscriptiondto;
            if (selected == null) return;

            try
            {
                
                var finalCost = subscriptions.Calculcost(
                selected.id,
                selected.cost ?? 0,
                selected.total_class ?? 0 
                );
               
                MessageBox.Show($"Итоговая стоимость абонемента: {finalCost:F2} руб.",
                    "Расчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView3.DataSource = subscriptions.Sum();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false; 
        }

        private void button8_Click(object sender, EventArgs e)
        {
            int clientId = (int)numericUpDown1.Value;

            try
            {
                // Вызов метода BLL
                decimal discount = subscriptions.GetSocialDiscount(clientId);

                label2.Text = $"Соц. скидка: {discount}%";

                MessageBox.Show($"Клиент ID = {clientId}\nСоциальная скидка: {discount}%",
                    "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            
            if (dataGridView2.CurrentRow == null) return;

            var selected = dataGridView2.CurrentRow.DataBoundItem as subscriptiondto;
            if (selected == null) return;

            if (selected.client_id <= 0)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }

           
            subscriptions.Add(selected);
            Loadsubs();  // обновить таблицу
            MessageBox.Show("Абонемент сохранён!");
        }

        private void dataGridView2_AllowUserToAddRowsChanged(object sender, EventArgs e)
        {

        }
    }
    
}
    

