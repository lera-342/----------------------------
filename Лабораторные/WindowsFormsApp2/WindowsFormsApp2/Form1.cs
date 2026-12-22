using System;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        

        
        public Form1()
        {
            InitializeComponent();
           


            LoadData();
        }
        
        private basegEntities context = new basegEntities();
        private void LoadData()
        {
            
                context.client.Load();
                context.subscription.Load();
            
            if (dataGridView2.Columns["client_id"] is DataGridViewComboBoxColumn comboCol)
            {
                comboCol.DataSource = context.client.ToList();
                comboCol.DisplayMember = "full_name";    
                comboCol.ValueMember = "client_id";       
                comboCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton; //список 
            }
            dataGridView3.DataSource = context.client.Local.ToBindingList();
            dataGridView2.DataSource = context.subscription.Local.ToBindingList();
            
            if (dataGridView3.Columns["subscription"] != null)
                dataGridView3.Columns["subscription"].Visible = false;
            if (dataGridView2.Columns["client"] != null)
                dataGridView2.Columns["client"].Visible = false;
           
        }
        
        private void btnAddClient_Click(object sender, EventArgs e)
        {
            var form = new Form2();  
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();  
            }
        }

        
        private void btnEditClient_Click(object sender, EventArgs e)
        {
           
            var selected = dataGridView3.CurrentRow.DataBoundItem as client;//выбран строка
            
            var form = new Form2(selected);//передаем кл котор выбрали 
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        
        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            

            var selected = (client)dataGridView3.CurrentRow.DataBoundItem;

            if (MessageBox.Show($"Удалить клиента \"{selected.full_name}\"?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (var context = new basegEntities())
                {
                    var toDelete = context.client.Find(selected.client_id);//находим кл по id 
                    if (toDelete != null)
                    {
                        context.client.Remove(toDelete);
                        context.SaveChanges();
                    }
                }
                LoadData();  // перезагружаем таблицу
            }
        }
        private void btnSaveclients_Click(object sender, EventArgs e)
        {
           
        }
        private void btnSavesubscription_Click(object sender, EventArgs e)
        {
            try
            {
                context.SaveChanges();   
                MessageBox.Show("Абонементы сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void btnSearchRawSql_Click(object sender, EventArgs e)
        {
            
            using (var context = new basegEntities())
            {
                var report = from s in context.subscription
                             join c in context.client on s.client_id equals c.client_id

                             group s by new { c.client_id } into g//группа абонемен для 1 кл столб id c id s и про абонемнты 
                             where g.Sum(x => x.final_cost) > 5000
                             orderby g.Sum(x => x.final_cost) descending
                             select new
                             {
                                 ID_клиента = g.Key.client_id,
                                 ФИО_клиента = (from x in g select x.client.full_name).FirstOrDefault(),//список 
                                 
                                 Количество_абонементов = g.Count(),
                                 Общая_сумма = g.Sum(x => x.final_cost),
                                 a=(from x in g select x.subscription_id),
                                Первый_абонемент = g.Min(x => x.purchase_date),
                                Последний_абонемент = g.Max(x => x.purchase_date)

                            }; 
                dataGridView4.DataSource = report.ToList();
            }
        }
        public class SocialDiscountResult
        {
            public decimal SocialDiscount { get; set; }
        }
        private void btnGetSocialDiscount_Click(object sender, EventArgs e)
        {
            int clientId = (int)numericUpDown1.Value;

            try
            {
                using (var context = new basegEntities())
                {
                    
                    var result = context.Database.SqlQuery<SocialDiscountResult>(
                        "SELECT get_social_discount(:p_client_id) AS SocialDiscount",
                        new Npgsql.NpgsqlParameter(":p_client_id", clientId)
                    ).ToList();

                    if (result != null && result.Count > 0)
                    {
                        decimal discount = result[0].SocialDiscount;
                        label2.Text = $"Соц. скидка: {discount}%";
                        MessageBox.Show($"Клиент ID = {clientId}\nСоциальная скидка: {discount}%",
                            "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        label2.Text = "Нет данных";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnCallProc_Click(object sender, EventArgs e)
        {
            
        }
        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void dataGriФdView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnSaveclients_Click(sender, e);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            btnSearchRawSql_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            btnCallProc_Click(sender, e);
        }

        private void txtClientId_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void clientBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
