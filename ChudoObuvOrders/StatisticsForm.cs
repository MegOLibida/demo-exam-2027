using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChudoObuvOrders
{
    public partial class StatisticsForm : Form
    {
        public StatisticsForm()
        {
            InitializeComponent();
            LoadStats();
        }

        void LoadStats()
        {
            var t = Db.Table(@"SELECT o.Код_заказа AS Номер, o.Дата_заказа AS Дата,
        u.Фамилия + ' ' + u.Имя AS Клиент,
        ISNULL(SUM(oi.Количество * oi.Цена_за_единицу), 0) AS Сумма
        FROM Заказы o
        JOIN Пользователи u ON u.Код_пользователя = o.Код_пользователя
        LEFT JOIN Строки_заказов oi ON oi.Код_заказа = o.Код_заказа
        GROUP BY o.Код_заказа, o.Дата_заказа, u.Фамилия, u.Имя
        ORDER BY o.Код_заказа");
            gridOrders.DataSource = t;

            decimal total = 0m, max = 0m, min = 0m;
            if (t.Rows.Count > 0)
                max = min = Convert.ToDecimal(t.Rows[0]["Сумма"]);

            foreach (DataRow r in t.Rows)
            {
                decimal v = Convert.ToDecimal(r["Сумма"]);
                total += v;
                if (v > max) max = v;
                if (v < min) min = v;
            }

            decimal avg = t.Rows.Count == 0 ? 0m : total / t.Rows.Count;

            lblCount.Text = "Всего заказов: " + t.Rows.Count;
            lblRevenue.Text = "Общая выручка: " + total.ToString("N2") + " ₽";
            lblAverage.Text = "Средняя стоимость: " + avg.ToString("N2") + " ₽";
            lblMax.Text = "Максимальная стоимость: " + max.ToString("N2") + " ₽";
            lblMin.Text = "Минимальная стоимость: " + min.ToString("N2") + " ₽";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
