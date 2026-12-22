using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BistroFlow
{
    public partial class EmployeeForm : Form
    {
        private readonly int userId;
        private readonly DataTable cart = new DataTable();

        public EmployeeForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;

            cart.Columns.Add("ItemId", typeof(int));
            cart.Columns.Add("Item", typeof(string));
            cart.Columns.Add("Price", typeof(decimal));
            cart.Columns.Add("Qty", typeof(int));
            cart.Columns.Add("Subtotal", typeof(decimal), "Price * Qty");
            cart.PrimaryKey = new[] { cart.Columns["ItemId"] };

            SetupGrid(dgvItems);
            SetupGrid(dgvCart);
            dgvCart.DataSource = cart;

            txtSearch.TextChanged += (s, e) => LoadItems();
            btnAdd.Click += btnAdd_Click;
            btnRemove.Click += btnRemove_Click;
            btnSaveOrder.Click += btnSaveOrder_Click;
            btnLogout.Click += (s, e) => Close();
            Load += (s, e) => LoadItems();
        }

        private void SetupGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeight = 35;
        }

        private void LoadItems()
        {
            try
            {
                using (SqlConnection con = new DbConnection().GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT ItemId, ItemName, Category, Price FROM Items " +
                        "WHERE IsAvailable=1 AND ItemName LIKE @search", con);
                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                    DataTable items = new DataTable();
                    da.Fill(items);
                    dgvItems.DataSource = items;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            DataRowView item = (DataRowView)dgvItems.CurrentRow.DataBoundItem;
            DataRow row = cart.Rows.Find(item["ItemId"]);
            int qty = (int)numQty.Value;

            if (row == null)
                cart.Rows.Add(item["ItemId"], item["ItemName"], item["Price"], qty);
            else
                row["Qty"] = (int)row["Qty"] + qty;

            UpdateTotal();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;
            ((DataRowView)dgvCart.CurrentRow.DataBoundItem).Row.Delete();
            cart.AcceptChanges();
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in cart.Rows) total += (decimal)row["Subtotal"];
            lblTotal.Text = "Total: " + total.ToString("0.00");
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (cart.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one item.");
                return;
            }

            try
            {
                using (SqlConnection con = new DbConnection().GetConnection())
                {
                    con.Open();
                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        SqlCommand order = new SqlCommand(
                            "INSERT INTO Orders (UserId) OUTPUT INSERTED.OrderId VALUES (@user)", con, tran);
                        order.Parameters.AddWithValue("@user", userId);
                        int orderId = (int)order.ExecuteScalar();

                        foreach (DataRow row in cart.Rows)
                        {
                            SqlCommand detail = new SqlCommand(
                                "INSERT INTO OrderDetails (OrderId, ItemId, Quantity, UnitPrice) " +
                                "VALUES (@order, @item, @qty, @price)", con, tran);
                            detail.Parameters.AddWithValue("@order", orderId);
                            detail.Parameters.AddWithValue("@item", row["ItemId"]);
                            detail.Parameters.AddWithValue("@qty", row["Qty"]);
                            detail.Parameters.AddWithValue("@price", row["Price"]);
                            detail.ExecuteNonQuery();
                        }

                        tran.Commit();
                        MessageBox.Show("Order saved successfully. Order ID: " + orderId);
                    }
                }
                cart.Clear();
                UpdateTotal();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}