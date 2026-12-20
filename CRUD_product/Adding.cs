namespace CRUD_product
{
    public partial class Adding : Form
    {
        public Product? NewProduct { get; private set; }

        public Adding()
        {
            InitializeComponent();
        }

        public Adding(int nextId) : this()
        {
            id.Text = nextId.ToString();
            id.ReadOnly = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name.Text))
            {
                MessageBox.Show("Please enter a product name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                name.Focus();
                return;
            }

            if (category.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                category.Focus();
                return;
            }

            if (!decimal.TryParse(price.Text.Trim(), out decimal unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price.Focus();
                return;
            }

            if (!int.TryParse(stock.Text.Trim(), out int unitsInStock) || unitsInStock < 0)
            {
                MessageBox.Show("Please enter a valid whole number for stock.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stock.Focus();
                return;
            }

            NewProduct = new Product
            {
                ProductID = int.Parse(id.Text),
                ProductName = name.Text.Trim(),
                Category = category.SelectedItem.ToString() ?? string.Empty,
                UnitPrice = unitPrice,
                UnitsInStock = unitsInStock
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name.Text))
            {
                MessageBox.Show("Please enter a product name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                name.Focus();
                return;
            }

            if (category.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                category.Focus();
                return;
            }

            if (!decimal.TryParse(price.Text.Trim(), out decimal unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price.Focus();
                return;
            }

            if (!int.TryParse(stock.Text.Trim(), out int unitsInStock) || unitsInStock < 0)
            {
                MessageBox.Show("Please enter a valid whole number for stock.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stock.Focus();
                return;
            }

            // Optional: ask for confirmation before saving
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to save this product?",
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
                return;

            NewProduct = new Product
            {
                ProductID = int.Parse(id.Text),
                ProductName = name.Text.Trim(),
                Category = category.SelectedItem.ToString() ?? string.Empty,
                UnitPrice = unitPrice,
                UnitsInStock = unitsInStock
            };

            MessageBox.Show(
                $"\"{NewProduct.ProductName}\" has been saved successfully.",
                "Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}