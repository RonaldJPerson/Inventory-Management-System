using System;
using System.Windows.Forms;

namespace IMSv4
{
    public partial class Form1 : Form
    {
        private readonly ICRUD crud = new CRUD();
        private string editingStockNumber;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ResetEditor();
            RefreshRecords();
        }

        private void btnAddNewItem_Click(object sender, EventArgs e)
        {
            ResetEditor();
            btnSubmitNew.Enabled = true;
        }

        private void btnSubmitNew_Click(object sender, EventArgs e)
        {
            if (!TryReadItem(out Inventory item)) return;
            if (RunDatabaseAction(() => crud.AddItem(item)))
            {
                MessageBox.Show("Item added.");
                ResetEditor();
                RefreshRecords();
            }
        }

        private void btnSelectToUpdate_Click(object sender, EventArgs e)
        {
            var selected = SelectedItem();
            if (selected == null) return;
            Inventory item = null;
            if (!RunDatabaseAction(() => item = crud.FindStockNumber(selected.Stock_Number))) return;
            if (item == null)
            {
                MessageBox.Show("This item no longer exists. Refresh the records.");
                return;
            }

            editingStockNumber = item.Stock_Number;
            txtStockNumber.Text = item.Stock_Number.TrimEnd();
            txtName.Text = item.Item_Name.TrimEnd();
            txtDescription.Text = (item.Description ?? "").TrimEnd();
            txtQuantity.Text = item.Quantity.ToString();
            txtUnitPrice.Text = item.Unit_Price.ToString();
            txtdept.Text = item.Department.TrimEnd();
            txtStockNumber.ReadOnly = true;
            btnSubmitNew.Enabled = false;
            btnUpdateItem.Enabled = true;
        }

        private void btnUpdateItem_Click(object sender, EventArgs e)
        {
            if (editingStockNumber == null || !TryReadItem(out Inventory item)) return;
            bool updated = false;
            if (!RunDatabaseAction(() => updated = crud.UpdateItem(editingStockNumber, item))) return;
            MessageBox.Show(updated ? "Item updated." : "This item no longer exists.");
            ResetEditor();
            RefreshRecords();
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            var item = SelectedItem();
            if (item == null) return;
            if (MessageBox.Show("Delete the selected item?", "Confirm deletion", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            bool deleted = false;
            if (!RunDatabaseAction(() => deleted = crud.DeleteItem(item.Stock_Number))) return;
            MessageBox.Show(deleted ? "Item deleted." : "This item no longer exists.");
            ResetEditor();
            RefreshRecords();
        }

        private Inventory SelectedItem()
        {
            var item = dataGridView1.CurrentRow == null ? null : dataGridView1.CurrentRow.DataBoundItem as Inventory;
            if (item == null) MessageBox.Show("Select an inventory item first.");
            return item;
        }

        private bool TryReadItem(out Inventory item)
        {
            string error;
            if (InventoryValidation.TryCreate(txtStockNumber.Text, txtName.Text, txtQuantity.Text,
                txtDescription.Text, txtUnitPrice.Text, txtdept.Text, out item, out error)) return true;
            MessageBox.Show(error, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool RunDatabaseAction(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("The database operation could not be completed. Check the connection and try again.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void RefreshRecords()
        {
            RunDatabaseAction(() => dataGridView1.DataSource = crud.GetAll());
        }

        private void ResetEditor()
        {
            editingStockNumber = null;
            txtStockNumber.ReadOnly = false;
            txtStockNumber.Clear();
            txtQuantity.Clear();
            txtDescription.Clear();
            txtUnitPrice.Clear();
            txtName.Clear();
            txtdept.Clear();
            btnSubmitNew.Enabled = false;
            btnUpdateItem.Enabled = false;
        }

        private void btnRefreshRecord_Click(object sender, EventArgs e)
        {
            RefreshRecords();
        }

        private void txtdept_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
