namespace PetiteApplication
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtid = new TextBox();
            txtprenom = new TextBox();
            txtpostnom = new TextBox();
            txtsomme = new TextBox();
            dataGridView1 = new DataGridView();
            btninserer = new Button();
            btneffacer = new Button();
            btnmodifier = new Button();
            btnsupprimer = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Agency FB", 14.25F, FontStyle.Bold);
            label1.Location = new Point(27, 76);
            label1.Name = "label1";
            label1.Size = new Size(21, 24);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Agency FB", 14.25F, FontStyle.Bold);
            label2.Location = new Point(27, 109);
            label2.Name = "label2";
            label2.Size = new Size(56, 24);
            label2.TabIndex = 1;
            label2.Text = "Prénom";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Agency FB", 14.25F, FontStyle.Bold);
            label3.Location = new Point(27, 143);
            label3.Name = "label3";
            label3.Size = new Size(65, 24);
            label3.TabIndex = 2;
            label3.Text = "Post-nom";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Agency FB", 14.25F, FontStyle.Bold);
            label4.Location = new Point(27, 177);
            label4.Name = "label4";
            label4.Size = new Size(54, 24);
            label4.TabIndex = 3;
            label4.Text = "Somme";
            label4.Click += label4_Click;
            // 
            // txtid
            // 
            txtid.Location = new Point(125, 76);
            txtid.Name = "txtid";
            txtid.Size = new Size(137, 23);
            txtid.TabIndex = 4;
            txtid.TextChanged += txtid_TextChanged;
            // 
            // txtprenom
            // 
            txtprenom.Location = new Point(125, 109);
            txtprenom.Name = "txtprenom";
            txtprenom.Size = new Size(137, 23);
            txtprenom.TabIndex = 5;
            txtprenom.TextChanged += txtprenom_TextChanged;
            // 
            // txtpostnom
            // 
            txtpostnom.Location = new Point(125, 148);
            txtpostnom.Name = "txtpostnom";
            txtpostnom.Size = new Size(137, 23);
            txtpostnom.TabIndex = 6;
            // 
            // txtsomme
            // 
            txtsomme.Location = new Point(125, 182);
            txtsomme.Name = "txtsomme";
            txtsomme.Size = new Size(137, 23);
            txtsomme.TabIndex = 7;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(268, 73);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(455, 132);
            dataGridView1.TabIndex = 8;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btninserer
            // 
            btninserer.BackColor = Color.LawnGreen;
            btninserer.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btninserer.ForeColor = Color.Black;
            btninserer.Location = new Point(27, 224);
            btninserer.Name = "btninserer";
            btninserer.Size = new Size(92, 36);
            btninserer.TabIndex = 9;
            btninserer.Text = "Inserer";
            btninserer.UseVisualStyleBackColor = false;
            btninserer.Click += btninserer_Click;
            // 
            // btneffacer
            // 
            btneffacer.BackColor = Color.LawnGreen;
            btneffacer.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btneffacer.ForeColor = Color.Black;
            btneffacer.Location = new Point(152, 224);
            btneffacer.Name = "btneffacer";
            btneffacer.Size = new Size(98, 36);
            btneffacer.TabIndex = 10;
            btneffacer.Text = "Effacer";
            btneffacer.UseVisualStyleBackColor = false;
            btneffacer.Click += btneffacer_Click;
            // 
            // btnmodifier
            // 
            btnmodifier.BackColor = Color.LawnGreen;
            btnmodifier.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnmodifier.ForeColor = Color.Black;
            btnmodifier.Location = new Point(290, 224);
            btnmodifier.Name = "btnmodifier";
            btnmodifier.Size = new Size(95, 36);
            btnmodifier.TabIndex = 11;
            btnmodifier.Text = "Modifier";
            btnmodifier.UseVisualStyleBackColor = false;
            btnmodifier.Click += btnmodifier_Click;
            // 
            // btnsupprimer
            // 
            btnsupprimer.BackColor = Color.LawnGreen;
            btnsupprimer.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsupprimer.ForeColor = Color.Black;
            btnsupprimer.Location = new Point(419, 224);
            btnsupprimer.Name = "btnsupprimer";
            btnsupprimer.Size = new Size(114, 36);
            btnsupprimer.TabIndex = 12;
            btnsupprimer.Text = "Supprimer";
            btnsupprimer.UseVisualStyleBackColor = false;
            btnsupprimer.Click += btnsupprimer_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(779, 281);
            Controls.Add(btnsupprimer);
            Controls.Add(btnmodifier);
            Controls.Add(btneffacer);
            Controls.Add(btninserer);
            Controls.Add(dataGridView1);
            Controls.Add(txtsomme);
            Controls.Add(txtpostnom);
            Controls.Add(txtprenom);
            Controls.Add(txtid);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "SimpleApp";
            TransparencyKey = Color.Black;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtid;
        private TextBox txtprenom;
        private TextBox txtpostnom;
        private TextBox txtsomme;
        private DataGridView dataGridView1;
        private Button btninserer;
        private Button btneffacer;
        private Button btnmodifier;
        private Button btnsupprimer;
    }
}
