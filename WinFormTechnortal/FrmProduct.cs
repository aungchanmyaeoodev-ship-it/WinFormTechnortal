using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormTechnortal
{
    public partial class FrmProduct : Form
    {
        private string? _productId = null;


        public FrmProduct()
        {
            InitializeComponent();
            dgvData.AutoGenerateColumns = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var result = CheckRequiredFields();
            if (result == false) return;

            SaveProduct();

        }

        private void SaveProduct()
        {
            string id = Guid.NewGuid().ToString();
            ProductDto dto = new ProductDto()
            {
                DeleteFlag = false,
                Price = Convert.ToDecimal(txtPrice.Text.Trim()),
                ProductCode = txtCode.Text.Trim(),
                ProductId = id,
                ProductName = txtName.Text.Trim(),
                Quantity = Convert.ToInt32(txtQty.Text.Trim())

            };
            using (IDbConnection db = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
            {
                string query = @"INSERT INTO [dbo].[Tbl_Product]
           ([ProductId]
           ,[ProductCode]
           ,[ProductName]
           ,[Price]
           ,[Quantity]
           ,[DeleteFlag])
     VALUES
           (@ProductId,
		   @ProductCode,
		   @ProductName,
		   @Price,
		   @Quantity,
		   @DeleteFlag)";
                db.Open();
                int result = db.Execute(query, dto);
                string message = result > 0 ? "Product Saved Successfully " : "Failed to save Product";
                MessageBox.Show(message);
                ClearControls();
                BindData();
            }

        }

        private bool CheckRequiredFields()
        {
            if (string.IsNullOrEmpty(txtCode.Text.Trim()))
            {
                MessageBox.Show("Product Code is Required", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                MessageBox.Show("Product Name is Required", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus(); return false;
            }
            if (string.IsNullOrEmpty(txtPrice.Text.Trim()))
            {
                MessageBox.Show("Product Price is Required", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus(); return false;
            }
            if (string.IsNullOrEmpty(txtQty.Text.Trim()))
            {
                MessageBox.Show("Product Quantity is Required", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus(); return false;
            }
            return true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            if (e.ColumnIndex == 0 && e.RowIndex >= 0) //Edit Action
            {
                string productId = dgvData.Rows[e.RowIndex].Cells["colProductId"].Value.ToString();
                using (IDbConnection db = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
                {
                    db.Open();
                    string query = @"select * from tbl_product where ProductId =@ProductId";
                    ProductDto item = db.QueryFirstOrDefault<ProductDto>(query, new { ProductId = productId })!;

                    if (item is null)
                    {
                        MessageBox.Show("Product not Found ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        BindData();
                        return;
                    }

                    _productId = productId;
                    txtCode.Text = item.ProductCode;
                    txtName.Text = item.ProductName;
                    txtPrice.Text = item.Price.ToString();
                    txtQty.Text = item.Quantity.ToString();
                    btnUpdate.Visible = true;
                    btnSave.Visible = false;

                }
            }
            else if (e.ColumnIndex == 1 && e.RowIndex >= 0) //Delete Action
            {
                DialogResult dia = MessageBox.Show("Are you sure want to delete?", "Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(dia == DialogResult.No) return;


                string productId = dgvData.Rows[e.RowIndex].Cells["colProductId"].Value.ToString();
                using (IDbConnection db = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
                {
                    db.Open();
                    string query = @"select * from tbl_product where ProductId =@ProductId";
                    ProductDto item = db.QueryFirstOrDefault<ProductDto>(query, new { ProductId = productId })!;

                    if (item is null)
                    {
                        MessageBox.Show("Product not Found ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        BindData();
                        return;
                    }

                    string deleteQuery = @"UPDATE [dbo].[Tbl_Product]
                   SET [DeleteFlag] = 1
                 WHERE ProductId = @ProductId";
                    int result  = db.Execute(deleteQuery, new { ProductId = productId });
                    string message = result > 0 ? "Product Deleted Successfully " : "Failed to Delete Product";
                    MessageBox.Show(message);
                    ClearControls();
                    BindData();
                }
            }
        }

        private void FrmProduct_Load(object sender, EventArgs e)
        {
            BindData();
        }

        private void ClearControls()
        {
            txtCode.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            txtName.Clear();
            btnSave.Visible = true;
            btnUpdate.Visible = false;
            _productId = null;
            txtCode.Focus();

        }

        private void BindData()
        {
            using (IDbConnection db = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
            {
                db.Open();
                List<ProductDto> lst = db.Query<ProductDto>("select * from tbl_product where DeleteFlag = 0").ToList();
                dgvData.DataSource = lst;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControls();

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            BindData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_productId))
            {
                MessageBox.Show("Please select a product to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ProductDto dto = new ProductDto()
            {
                Price = Convert.ToDecimal(txtPrice.Text.Trim()),
                ProductCode = txtCode.Text.Trim(),
                ProductId = _productId,
                ProductName = txtName.Text.Trim(),
                Quantity = Convert.ToInt32(txtQty.Text.Trim())

            };

            using (IDbConnection db = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
            {
                db.Open();
                string query = @"UPDATE [dbo].[Tbl_Product]
                   SET [ProductCode] = @ProductCode
                      ,[ProductName] = @ProductName
                      ,[Price] = @Price
                      ,[Quantity] = @Quantity
                 WHERE ProductId = @ProductId";
                ProductDto item = db.QueryFirstOrDefault<ProductDto>(query, dto)!;
                int result = db.Execute(query, dto) ;
                string message = result > 0 ? "Product Updated Successfully " : "Failed to Update Product";
                MessageBox.Show(message);
                ClearControls();
                BindData();
            }
        }
    }
}
