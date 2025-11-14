using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form13
{
    public partial class Form1 : Form
    {
        List<Menu> MenuList = new List<Menu>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Создаем и добавляем данные
            MenuList.Add(new Menu { ID = 1, Name = "Стейк", Ves = 300, Price = 750 });
            MenuList.Add(new Menu { ID = 2, Name = "Салат Цезарь", Ves = 250, Price = 450 });
            MenuList.Add(new Menu { ID = 3, Name = "Тирамису", Ves = 150, Price = 350 });
            MenuList.Add(new Menu { ID = 4, Name = "Паста Карбонара", Ves = 350, Price = 480 });
            MenuList.Add(new Menu { ID = 5, Name = "Борщ", Ves = 400, Price = 320 });

            // Устанавливаем источник данных
            dataGridView1.DataSource = MenuList;

            // Настройка внешнего вида
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false; // Скрыть нумерацию строк
        }

        public class Menu
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public int Ves { get; set; }
            public decimal Price { get; set; }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}


