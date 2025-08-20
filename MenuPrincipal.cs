using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Proyecto_restaurante_CR_5toA
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("ingrese la cantidad:"));
            dataGridView1.Rows.Add(cantidad, "Pasta", 15, cantidad * 15);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("ingrese la cantidad:"));
            dataGridView1.Rows.Add(cantidad, "Pizza ", 15, cantidad * 15);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("ingrese la cantidad:"));
            dataGridView1.Rows.Add(cantidad, "Papas", 15, cantidad * 15);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("ingrese la cantidad:"));
            dataGridView1.Rows.Add(cantidad, "Hamburgesa", 15, cantidad * 15);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("ingrese la cantidad:"));
            dataGridView1.Rows.Add(cantidad, "Sandwich", 15, cantidad * 15);
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {

        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            int suma = 0;
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                suma += (int)fila.Cells[3].Value;
            }
            txtTotal.Text = suma.ToString();
        }

        private void btnNuevaOrden_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear(); 
        }
    }
}
