using System;
using System.Data;
using System.Configuration; 
using System.Windows.Forms;
using Npgsql; 
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private string connection_string;

        private DataSet dataset = new DataSet();
        private NpgsqlDataAdapter adapter_clients;
        private NpgsqlDataAdapter adapter_subs;
        private NpgsqlCommandBuilder builder_clients;
        private NpgsqlCommandBuilder builder_subs;
        public Form1()
        {
            InitializeComponent();
            connection_string = ConfigurationManager.ConnectionStrings["dateb"].ConnectionString;


            LoadData();
        }
        private void LoadData()
        {
            adapter_clients = new NpgsqlDataAdapter("SELECT * FROM client", connection_string);
            builder_clients = new NpgsqlCommandBuilder(adapter_clients);
            adapter_clients.Fill(dataset, "client");
            dataGridView3.DataSource = dataset.Tables["client"];
            adapter_subs = new NpgsqlDataAdapter("SELECT * FROM subscription", connection_string);
            builder_subs = new NpgsqlCommandBuilder(adapter_subs);
            adapter_subs.Fill(dataset, "subscription");
            dataGridView2.DataSource = dataset.Tables["subscription"];
            DataGridViewComboBoxColumn comboColumn = (DataGridViewComboBoxColumn)dataGridView2.Columns["client_id"];


            comboColumn.DataSource = dataset.Tables["client"];

            comboColumn.DisplayMember = "full_name";


            comboColumn.ValueMember = "client_id";



        }
        private void btnSaveclients_Click(object sender, EventArgs e)
        {
            adapter_clients.Update(dataset, "client");
        }
        private void btnSavesubscription_Click(object sender, EventArgs e)
        {
            adapter_subs.Update(dataset, "subscription");
        }
        private void btnSearchRawSql_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connection_string))
            {
                conn.Open();
                string sql = @"SELECT 
                          s.subscription_id AS ""ID Абонемента"", 
                          c.full_name AS ""ФИО Клиента"", 
                          s.purchase_date AS ""Дата начала"", 
                          s.validity_period AS ""Дата окончания""
                       FROM subscription s
                       JOIN client c ON s.client_id = c.client_id
                       WHERE c.full_name ILIKE @name";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", "%" + txtClientId.Text.Trim() + "%");
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);


                        dataGridView4.DataSource = dt;
                    }
                }
            }
        }
        private void btnCallProc_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connection_string))
            {
                string sql = "SELECT * FROM show_expired_subscription()";
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();


                    adapter.Fill(dt);

                    
                    dataGridView1.DataSource = dt;
                }
            }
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
    }
}
