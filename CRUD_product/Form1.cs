using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace CRUD_product
{
    public partial class Form1 : Form
    {
        private readonly BindingList<Product> _products = new BindingList<Product>();

        public Form1()
        {
            InitializeComponent();

            mainlist.DataSource = _products;
            mainlist.Dock = DockStyle.Fill;
            mainlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            mainlist.ReadOnly = true;
            mainlist.AllowUserToAddRows = false;
            mainlist.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void infoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int nextId = _products.Count == 0
                ? 1
                : _products.Max(p => p.ProductID) + 1;

            this.Hide();
            using (Adding addForm = new Adding(nextId))
            {
                if (addForm.ShowDialog() == DialogResult.OK && addForm.NewProduct != null)
                {
                    _products.Add(addForm.NewProduct);
                }
            }
            this.Show();
        }
    }
}