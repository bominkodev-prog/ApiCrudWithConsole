using ApiCrudWithConsole;
using System.Threading.Tasks;
using System.Xml.Linq;
using static ApiCrudWithConsole.ProductService;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace WindowFormCrud
{

    public partial class Form1 : Form
    {
        private string _id;
        private ProductService _service;
        public Form1()
        {
            InitializeComponent();
            dgv.AutoGenerateColumns = false;
            _service = new ProductService();
        }

        //Read
        private async void button4_Click(object sender, EventArgs e)
        {
            Bind();
        }
        // Bind Data
        private async Task Bind()
        {
            try
            {
                var result = await _service.GetData();
                dgv.DataSource = result.Data;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtPrice.Text) ||
                    string.IsNullOrWhiteSpace(txtQty.Text))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                var newProduct = new ProductCreaterequestDto
                {

                    ProductCode = txtCode.Text.Trim(),
                    ProductName = txtName.Text.Trim(),
                    Price = decimal.Parse(txtPrice.Text),
                    Quantity = int.Parse(txtQty.Text)
                };

                var result = await _service.CreateProduct(newProduct);
                MessageBox.Show(result.Message, "Add Product", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await Bind();
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Clear()
        {
            txtCode.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            _id = null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {

            try
            {
                if (string.IsNullOrEmpty(_id))
                {
                    MessageBox.Show("Please select a product to update.");
                    return;
                }

                var updateRequest = new ProductUpdaterequestDto
                {
                    ProductId = _id,
                    ProductCode = txtCode.Text.Trim(),
                    ProductName = txtName.Text.Trim(),
                    Price = decimal.Parse(txtPrice.Text),
                    Quantity = int.Parse(txtQty.Text)
                };

                var result = await _service.UpdateProduct(updateRequest);
                MessageBox.Show(result.Message, "Update Product", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await Bind();
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string id = dgv.Rows[e.RowIndex].Cells["colProductId"].Value.ToString();

                txtCode.Text = dgv.Rows[e.RowIndex].Cells["colProductCode"].Value.ToString();

                txtName.Text = dgv.Rows[e.RowIndex].Cells["colProductName"].Value.ToString();

                txtPrice.Text = dgv.Rows[e.RowIndex].Cells["colPrice"].Value.ToString();

                txtQty.Text = dgv.Rows[e.RowIndex].Cells["colQty"].Value.ToString();

                _id = id;
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_id))
                {
                    MessageBox.Show("Please select a product to delete.");
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to delete this product?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;

                var deleteRequest = new ProductDeleterequestDto
                {
                    ProductId = _id
                };

                var result = await _service.DeleteProduct(deleteRequest);
                MessageBox.Show(result.Message, "Delete Product", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await Bind();
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }
        }
    }
}
