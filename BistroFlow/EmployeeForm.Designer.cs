namespace BistroFlow
{
    partial class EmployeeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.lblQty = new System.Windows.Forms.Label();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnSaveOrder = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblSearch.Location = new System.Drawing.Point(20, 23);
            this.lblSearch.Size = new System.Drawing.Size(70, 25);
            this.lblSearch.Text = "Search";

            this.txtSearch.Location = new System.Drawing.Point(95, 20);
            this.txtSearch.Size = new System.Drawing.Size(325, 29);

            this.dgvItems.Location = new System.Drawing.Point(20, 65);
            this.dgvItems.Size = new System.Drawing.Size(400, 360);

            this.dgvCart.Location = new System.Drawing.Point(440, 65);
            this.dgvCart.Size = new System.Drawing.Size(440, 360);

            this.lblQty.Location = new System.Drawing.Point(20, 448);
            this.lblQty.Size = new System.Drawing.Size(80, 25);
            this.lblQty.Text = "Quantity";

            this.numQty.Location = new System.Drawing.Point(105, 445);
            this.numQty.Size = new System.Drawing.Size(80, 29);
            this.numQty.Minimum = 1;
            this.numQty.Value = 1;

            this.btnAdd.Location = new System.Drawing.Point(200, 440);
            this.btnAdd.Size = new System.Drawing.Size(220, 40);
            this.btnAdd.Text = "Add to Order";

            this.btnRemove.Location = new System.Drawing.Point(440, 440);
            this.btnRemove.Size = new System.Drawing.Size(180, 40);
            this.btnRemove.Text = "Remove Item";

            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(640, 440);
            this.lblTotal.Size = new System.Drawing.Size(240, 40);
            this.lblTotal.Text = "Total: 0.00";

            this.btnSaveOrder.Location = new System.Drawing.Point(640, 500);
            this.btnSaveOrder.Size = new System.Drawing.Size(240, 45);
            this.btnSaveOrder.Text = "Save Order";

            this.btnLogout.Location = new System.Drawing.Point(20, 500);
            this.btnLogout.Size = new System.Drawing.Size(140, 45);
            this.btnLogout.Text = "Logout";

            this.ClientSize = new System.Drawing.Size(900, 565);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.dgvCart);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnSaveOrder);
            this.Controls.Add(this.btnLogout);
            this.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "EmployeeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Employee - New Order";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnSaveOrder;
        private System.Windows.Forms.Button btnLogout;
    }
}