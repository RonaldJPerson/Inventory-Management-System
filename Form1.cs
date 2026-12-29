using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Windows.Forms;

namespace IMSv4
{
    public partial class Form1 : Form
    {
        private readonly CRUD crud = new CRUD();
        private List<Inventory> inventory = new List<Inventory>();
        private readonly TextBox search = new TextBox();
        private readonly Label total = new Label();
        private string editingStockNumber;

        public Form1()
        {
            InitializeComponent();
            Text = "Inventory Management (demonstration)";
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CellFormatting += GridCellFormatting;
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ItemTotal",
                HeaderText = "Total",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N4" }
            });
            btnDeleteItem.Click += DeleteItem;

            var searchLabel = new Label { Text = "Search inventory:", Left = 295, Top = 155, AutoSize = true };
            search.SetBounds(395, 152, 200, 23);
            search.TextChanged += (sender, e) => DisplayInventory();
            total.SetBounds(610, 155, 250, 25);
            var save = new Button { Text = "Save inventory", Left = 870, Top = 150, Width = 120 };
            var load = new Button { Text = "Load inventory", Left = 1003, Top = 150, Width = 120 };
            save.Click += SaveInventory;
            load.Click += LoadInventory;
            Controls.AddRange(new Control[] { searchLabel, search, total, save, load });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnSubmitNew.Enabled = false;
            btnUpdateItem.Enabled = false;
            RefreshInventory();
        }

        private void RefreshInventory()
        {
            try
            {
                inventory = crud.GetAll();
                DisplayInventory();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load inventory from the database. Check the connection and database setup.", "Inventory");
            }
        }

        private void DisplayInventory()
        {
            string query = search.Text.Trim();
            var filtered = inventory.Where(i =>
                Contains(i.Stock_Number, query) || Contains(i.Item_Name, query) ||
                Contains(i.Description, query) || Contains(i.Department, query)).ToList();
            dataGridView1.DataSource = filtered;
            dataGridView1.ClearSelection();
            try
            {
                total.Text = "Displayed total: " + InventoryMath.Total(
                    filtered.Select(i => InventoryMath.ItemTotal(i.Quantity, i.Unit_Price))).ToString("N4");
            }
            catch (OverflowException)
            {
                total.Text = "Displayed total exceeds supported range";
            }
        }

        private static bool Contains(string value, string query)
        {
            return (value ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void GridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "ItemTotal")
            {
                var item = dataGridView1.Rows[e.RowIndex].DataBoundItem as Inventory;
                if (item != null)
                    e.Value = InventoryMath.ItemTotal(item.Quantity, item.Unit_Price);
            }
        }

        private void btnAddNewItem_Click(object sender, EventArgs e)
        {
            Clear();
            btnSubmitNew.Enabled = true;
            btnUpdateItem.Enabled = false;
        }

        private void btnSubmitNew_Click(object sender, EventArgs e)
        {
            Inventory item;
            if (!TryReadItem(out item)) return;
            try
            {
                if (crud.FindStockNumber(item.Stock_Number) != null)
                {
                    MessageBox.Show("That stock number already exists.", "Inventory");
                    return;
                }
                crud.AddItem(item);
                Clear();
                btnSubmitNew.Enabled = false;
                RefreshInventory();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not add the item. Check the database connection and stock number.", "Inventory");
            }
        }

        private void btnSelectToUpdate_Click(object sender, EventArgs e)
        {
            var item = SelectedItem();
            if (item == null) return;
            editingStockNumber = item.Stock_Number;
            txtStockNumber.Text = item.Stock_Number.Trim();
            txtStockNumber.ReadOnly = true;
            txtName.Text = item.Item_Name.Trim();
            txtDescription.Text = (item.Description ?? "").Trim();
            txtQuantity.Text = item.Quantity.ToString();
            txtUnitPrice.Text = item.Unit_Price.ToString();
            txtdept.Text = item.Department.Trim();
            btnSubmitNew.Enabled = false;
            btnUpdateItem.Enabled = true;
        }

        private void btnUpdateItem_Click(object sender, EventArgs e)
        {
            Inventory item;
            if (editingStockNumber == null || !TryReadItem(out item)) return;
            item.Stock_Number = editingStockNumber;
            try
            {
                crud.UpdateItem(item);
                Clear();
                btnUpdateItem.Enabled = false;
                RefreshInventory();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not update the item. Refresh the inventory and try again.", "Inventory");
            }
        }

        private void DeleteItem(object sender, EventArgs e)
        {
            var item = SelectedItem();
            if (item == null) return;
            if (MessageBox.Show("Delete the selected item?", "Inventory", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                crud.DeleteItem(item.Stock_Number);
                Clear();
                btnSubmitNew.Enabled = false;
                btnUpdateItem.Enabled = false;
                RefreshInventory();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not delete the item. Refresh the inventory and try again.", "Inventory");
            }
        }

        private Inventory SelectedItem()
        {
            var item = dataGridView1.SelectedRows.Count == 1
                ? dataGridView1.SelectedRows[0].DataBoundItem as Inventory : null;
            if (item == null)
                MessageBox.Show("Select an inventory item first.", "Inventory");
            return item;
        }

        private bool TryReadItem(out Inventory item)
        {
            int quantity;
            decimal price;
            item = null;
            if (!int.TryParse(txtQuantity.Text, out quantity) ||
                !decimal.TryParse(txtUnitPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out price))
            {
                MessageBox.Show("Enter a whole quantity and a valid unit price.", "Inventory");
                return false;
            }
            item = new Inventory { Stock_Number = txtStockNumber.Text, Item_Name = txtName.Text,
                Quantity = quantity, Unit_Price = price, Description = txtDescription.Text, Department = txtdept.Text };
            if (!NormalizeAndValidate(item))
            {
                MessageBox.Show("Stock number, name and department are required (maximum 10 characters). Description is limited to 10 characters. Quantity and price must be non-negative; price allows up to four decimal places.", "Inventory");
                return false;
            }
            return true;
        }

        private static bool NormalizeAndValidate(Inventory item)
        {
            if (item == null) return false;
            item.Stock_Number = (item.Stock_Number ?? "").Trim();
            item.Item_Name = (item.Item_Name ?? "").Trim();
            item.Department = (item.Department ?? "").Trim();
            item.Description = (item.Description ?? "").Trim();
            return item.Stock_Number.Length > 0 && item.Stock_Number.Length <= 10 &&
                item.Item_Name.Length > 0 && item.Item_Name.Length <= 10 &&
                item.Department.Length > 0 && item.Department.Length <= 10 &&
                item.Description.Length <= 10 && item.Quantity >= 0 && item.Unit_Price >= 0 &&
                item.Unit_Price <= 922337203685477.5807m &&
                decimal.Round(item.Unit_Price, 4) == item.Unit_Price;
        }

        private void SaveInventory(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog { Filter = "JSON files (*.json)|*.json", DefaultExt = "json" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var items = crud.GetAll().Select(InventoryFileItem.FromInventory).ToList();
                    string temporary = Path.Combine(Path.GetDirectoryName(dialog.FileName), Path.GetRandomFileName());
                    bool temporaryCreated = false;
                    try
                    {
                        using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
                        {
                            temporaryCreated = true;
                            new DataContractJsonSerializer(typeof(List<InventoryFileItem>)).WriteObject(stream, items);
                            if (stream.Length > 10 * 1024 * 1024)
                                throw new InvalidDataException();
                        }
                        if (File.Exists(dialog.FileName))
                            File.Replace(temporary, dialog.FileName, null);
                        else
                            File.Move(temporary, dialog.FileName);
                        temporaryCreated = false;
                    }
                    finally
                    {
                        if (temporaryCreated && File.Exists(temporary))
                            File.Delete(temporary);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Could not save inventory. Check the database and file permissions.", "Inventory");
                }
            }
        }

        private void LoadInventory(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "JSON files (*.json)|*.json", CheckFileExists = true })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    List<InventoryFileItem> fileItems;
                    using (var stream = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read))
                    {
                        if (stream.Length > 10 * 1024 * 1024)
                            throw new InvalidDataException();
                        fileItems = (List<InventoryFileItem>)new DataContractJsonSerializer(typeof(List<InventoryFileItem>)).ReadObject(stream);
                    }
                    if (fileItems == null || fileItems.Any(i => i == null))
                        throw new InvalidDataException();
                    var items = fileItems.Select(i => i.ToInventory()).ToList();
                    if (items.Any(i => !NormalizeAndValidate(i)) ||
                        items.Select(i => i.Stock_Number).Distinct(StringComparer.OrdinalIgnoreCase).Count() != items.Count)
                        throw new InvalidDataException();
                    if (MessageBox.Show("Replace all inventory with the items in this file?", "Inventory", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                    crud.ReplaceAll(items);
                    Clear();
                    btnSubmitNew.Enabled = false;
                    btnUpdateItem.Enabled = false;
                    RefreshInventory();
                }
                catch (Exception)
                {
                    MessageBox.Show("Could not load inventory. Check the file format, item values, and database connection; no changes were saved.", "Inventory");
                }
            }
        }

        private void Clear()
        {
            editingStockNumber = null;
            txtStockNumber.ReadOnly = false;
            txtStockNumber.Clear();
            txtQuantity.Clear();
            txtDescription.Clear();
            txtUnitPrice.Clear();
            txtName.Clear();
            txtdept.Clear();
        }

        private void btnRefreshRecord_Click(object sender, EventArgs e)
        {
            RefreshInventory();
        }

        private void txtdept_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
