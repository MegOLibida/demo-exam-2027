using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ChudoObuvOrders
{
    public partial class ProductForm : Form
    {
        string savedTitle;
        decimal savedCost;
        public ProductForm(DataRow r)
        {
            InitializeComponent();
            int productId = Convert.ToInt32(r["ProductId"]);
            string name = Convert.ToString(r["ProductName"]);
            decimal price = Convert.ToDecimal(r["Price"]);

            savedTitle = name;
            savedCost = price;

            // Все поля заполняются данными выбранного товара.
            Text = "Чудо Обувь — " + name;
            lblName.Text = name;
            lblManufacturer.Text = "Производство: " + r["Manufacturer"];
            lblCategory.Text = "Категория: " + r["CategoryName"];
            lblPrice.Text = "Цена со скидкой: " + price.ToString("N0") + " ₽";
            lblComposition.Text = "Состав: " + r["Composition"];
            lblDescription.Text = "Описание: " + r["Description"];
            picImage.Image = ProductCard.LoadImage(r["ImageFileName"] as string);

            // Размерный ряд — все размеры модели, от наименьшего до наибольшего.
            var range = Db.Table(@"SELECT MIN(z.Размер) AS MinSize, MAX(z.Размер) AS MaxSize FROM Товарные_позиции s
                               JOIN Размеры z ON z.Код_размера = s.Код_размера WHERE s.Код_товара = @p", "@p", productId);
            lblRange.Text = range.Rows[0]["MinSize"] is DBNull ? "Размерный ряд: нет данных"
                : "Размерный ряд: " + ((decimal)range.Rows[0]["MinSize"]).ToString("0.#") + " – " + ((decimal)range.Rows[0]["MaxSize"]).ToString("0.#");

            // Доступные для заказа размеры — только те, что есть на складе.
            var sizes = Db.Table(@"SELECT s.Код_позиции AS StockItemId, z.Размер AS SizeValue, s.Количество AS Quantity FROM Товарные_позиции s
                               JOIN Размеры z ON z.Код_размера = s.Код_размера
                               WHERE s.Код_товара = @p AND s.Количество > 0 ORDER BY z.Размер", "@p", productId);
            cmbSize.DisplayMember = "SizeValue";
            cmbSize.ValueMember = "StockItemId";
            cmbSize.DataSource = sizes;
            btnAdd.Visible = Session.IsAuth && sizes.Rows.Count > 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var picked = cmbSize.SelectedItem as DataRowView;
            if (picked == null) return;

            int posId = Convert.ToInt32(picked["StockItemId"]);
            decimal shoeSize = Convert.ToDecimal(picked["SizeValue"]);
            int count = (int)nudQty.Value;

            foreach (var item in Session.Cart)
            {
                if (item.StockItemId == posId)
                {
                    item.Qty += count;
                    MessageBox.Show("Добавлено");
                    return;
                }
            }

            Session.Cart.Add(new CartLine
            {
                StockItemId = posId,
                Name = savedTitle,
                Size = shoeSize,
                Qty = count,
                Price = savedCost
            });
            MessageBox.Show("Добавлено");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            var picked = cmbSize.SelectedItem as DataRowView;
            if (picked == null) return;
            int left = Convert.ToInt32(picked["Quantity"]);
            nudQty.Minimum = 1;
            nudQty.Maximum = left > 0 ? left : 1;

        }
    }
}
