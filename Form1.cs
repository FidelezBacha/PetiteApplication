namespace PetiteApplication
{
    public partial class Form1 : Form
    {
        System.Data.DataTable table = new System.Data.DataTable("table");
        int index;
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            table.Columns.Add("Id", Type.GetType("System.Int32"));
            table.Columns.Add("Prénom", Type.GetType("System.String"));
            table.Columns.Add("Post-nom", Type.GetType("System.String"));
            table.Columns.Add("Somme", Type.GetType("System.Double"));
            dataGridView1.DataSource = table;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            index = e.RowIndex;
            DataGridViewRow row = dataGridView1.Rows[index];
            txtid.Text = row.Cells[0].Value.ToString();
            txtprenom.Text = row.Cells[1].Value.ToString();
            txtpostnom.Text = row.Cells[2].Value.ToString();
            txtsomme.Text = row.Cells[3].Value.ToString();
        }

        private void btninserer_Click(object sender, EventArgs e)
        {
            table.Rows.Add(txtid.Text, txtprenom.Text, txtpostnom.Text, txtsomme.Text);
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnnouveau_Click(object sender, EventArgs e)
        {
            txtid.Text = string.Empty;
            txtprenom.Text = string.Empty;
            txtpostnom.Text = String.Empty;
            txtsomme.Text = string.Empty;
        }

        private void btnmodifier_Click(object sender, EventArgs e)
        {
            DataGridViewRow newdata = dataGridView1.Rows[index];
            newdata.Cells[0].Value = txtid.Text;
            newdata.Cells[1].Value = txtprenom.Text;
            newdata.Cells[2].Value = txtpostnom.Text;
            newdata.Cells[3].Value = txtsomme.Text;
        }

        private void btneffacer_Click(object sender, EventArgs e)
        {
            txtid.Text = String.Empty;
            txtprenom.Text = String.Empty;
            txtpostnom.Text = String.Empty;
            txtsomme.Text = String.Empty;
        }

        private void btnsupprimer_Click(object sender, EventArgs e)
        {
            index = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.Rows.RemoveAt(index);
        }

        private void txtprenom_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
