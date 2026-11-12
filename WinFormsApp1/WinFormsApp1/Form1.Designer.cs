namespace WinFormsApp1
{
    partial class Form1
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
            Клиент = new TabControl();
            Client = new TabPage();
            button1 = new Button();
            dataGridView3 = new DataGridView();
            tabPage2 = new TabPage();
            button2 = new Button();
            dataGridView2 = new DataGridView();
            client_id = new DataGridViewComboBoxColumn();
            tabPage3 = new TabPage();
            button3 = new Button();
            txtClientId = new TextBox();
            dataGridView4 = new DataGridView();
            tabPage4 = new TabPage();
            button4 = new Button();
            dataGridView1 = new DataGridView();
            Клиент.SuspendLayout();
            Client.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Клиент
            // 
            Клиент.Controls.Add(Client);
            Клиент.Controls.Add(tabPage2);
            Клиент.Controls.Add(tabPage3);
            Клиент.Controls.Add(tabPage4);
            Клиент.Location = new Point(50, 12);
            Клиент.Name = "Клиент";
            Клиент.SelectedIndex = 0;
            Клиент.Size = new Size(653, 402);
            Клиент.TabIndex = 0;
            // 
            // Client
            // 
            Client.Controls.Add(button1);
            Client.Controls.Add(dataGridView3);
            Client.Location = new Point(4, 24);
            Client.Name = "Client";
            Client.Padding = new Padding(3);
            Client.Size = new Size(645, 374);
            Client.TabIndex = 0;
            Client.Text = "Клиент ";
            Client.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(287, 264);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Сохранить ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(23, 26);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.Size = new Size(564, 196);
            dataGridView3.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(dataGridView2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(645, 374);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Абонемент ";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // button2
            // 
            button2.Location = new Point(285, 291);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "Сохранить ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnSavesubscription_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { client_id });
            dataGridView2.Location = new Point(24, 21);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(600, 224);
            dataGridView2.TabIndex = 0;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // client_id
            // 
            client_id.DataPropertyName = "client_id";
            client_id.HeaderText = "Клиент";
            client_id.Name = "client_id";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(button3);
            tabPage3.Controls.Add(txtClientId);
            tabPage3.Controls.Add(dataGridView4);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(645, 374);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Поиск клиента ";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(184, 234);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 2;
            button3.Text = "Поиск клиента ";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // txtClientId
            // 
            txtClientId.Location = new Point(25, 208);
            txtClientId.Name = "txtClientId";
            txtClientId.Size = new Size(100, 23);
            txtClientId.TabIndex = 1;
            txtClientId.TextChanged += txtClientId_TextChanged;
            // 
            // dataGridView4
            // 
            dataGridView4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView4.Location = new Point(25, 25);
            dataGridView4.Name = "dataGridView4";
            dataGridView4.Size = new Size(407, 168);
            dataGridView4.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(button4);
            tabPage4.Controls.Add(dataGridView1);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(645, 374);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Действие абонемента ";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(149, 203);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 2;
            button4.Text = "Найти ";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(24, 27);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(336, 150);
            dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Клиент);
            Name = "Form1";
            Text = "Form1";
            Клиент.ResumeLayout(false);
            Client.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).EndInit();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl Клиент;
        private TabPage Client;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private DataGridView dataGridView3;
        private DataGridView dataGridView4;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private DataGridViewComboBoxColumn client_id;
        private TextBox txtClientId;
    }
}
