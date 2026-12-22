using System;
using System.Windows.Forms;
using Interfaces;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        private readonly IClientService _clients;
        private readonly ISubscriptionService _subs;

        public Form1(IClientService clients, ISubscriptionService subs)//нужны IClientService 
        {
            _clients = clients;
            _subs = subs;
            InitializeComponent();
            Loadcl();
            Loadsubs();
        }

        private void Loadcl()
        {
            dataGridView1.AutoGenerateColumns = true;
            bindingSource1.DataSource = _clients.GetAll();
            dataGridView1.DataSource = bindingSource1;
        }

        private void Loadsubs()
        {
            dataGridView2.Columns.Clear();
            dataGridView2.AutoGenerateColumns = true;
            bindingSource2.DataSource = _subs.GetAll();
            dataGridView2.DataSource = bindingSource2;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new Form2();
            if (form.ShowDialog() == DialogResult.OK)
            {
                _clients.Add(form.clientdto);
                Loadcl();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var selected = bindingSource1.Current as clientdto;
            if (selected == null) return;
            var form = new Form2(selected);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _clients.Update(form.clientdto);
                Loadcl();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var selected = dataGridView1.CurrentRow?.DataBoundItem as clientdto;
            if (selected == null) return;
            if (MessageBox.Show($"Удалить {selected.fullname}?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _clients.Delete(selected.id);
                Loadcl();
            }
        }

        private void button6_Click(object sender, EventArgs e) // Сохранить абонемент
        {
            dataGridView2.EndEdit();
            bindingSource2.EndEdit();
            var selected = dataGridView2.CurrentRow?.DataBoundItem as subscriptiondto;
            if (selected == null || selected.client_id <= 0)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }
            if (selected.id <= 0)
                _subs.Add(selected);
            else
                _subs.Update(selected);
            Loadsubs();
            MessageBox.Show("Сохранено!");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var selected = dataGridView2.CurrentRow?.DataBoundItem as subscriptiondto;
            if (selected == null || selected.id <= 0)
            {
                MessageBox.Show("Выберите абонемент!");
                return;
            }

            try
            {
                var cost = _subs.Calculcost(selected.id, selected.cost ?? 0, selected.total_class ?? 0);
                Loadsubs();
                MessageBox.Show($"Итоговая стоимость: {cost:F2} руб.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView3.DataSource = _subs.GetClientsSumOver5000();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            int id = (int)numericUpDown1.Value;
            decimal d = _subs.GetSocialDiscount(id);
            label2.Text = $"Соц. скидка: {d}%";
        }
        private void tabPage4_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView2_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void btnAddSub_Click(object sender, EventArgs e)
        {
            var form = new Form3(_clients.GetAll());
            if (form.ShowDialog() == DialogResult.OK)
            {
                _subs.Add(form.SubscriptionDto);
                Loadsubs();
            }
        }
        private void btnEditSub_Click(object sender, EventArgs e)
        {
            var selected = dataGridView2.CurrentRow?.DataBoundItem as subscriptiondto;
            if (selected == null || selected.id <= 0)
            {
                MessageBox.Show("Выберите абонемент!");
                return;
            }

            var form = new Form3(_clients.GetAll(), selected);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _subs.Update(form.SubscriptionDto);
                Loadsubs();
            }
        }
        private void btnDeleteSub_Click(object sender, EventArgs e)
        {
            var selected = dataGridView2.CurrentRow?.DataBoundItem as subscriptiondto;
            if (selected == null || selected.id <= 0) return;

            if (MessageBox.Show("Удалить абонемент?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _subs.Delete(selected.id);
                Loadsubs();
            }
        }
        private void dataGridView2_AllowUserToAddRowsChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    } 
}