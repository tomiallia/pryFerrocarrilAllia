using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryFerrocarrilAllia
{
  public partial class frmMain : Form
    {
        public frmMain() 
        {
        InitializeComponent();

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
           if (txtDistancia.Text == "")
           {
              MessageBox.Show("Debe ingresar la distancia", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) ;
              return;
           }

              double distancia = Convert.ToDouble(txtDistancia.Text);
              int dias = Convert.ToInt32(numDias.Value);

              double precio = distancia * 2 * 5;

           if (distancia >= 100 && dias >= 7)
           {
              precio = precio / 2;
           }

            dgvTabla.Rows.Add(distancia, dias, precio);
            MessageBox.Show("El precio del boleto es: $" + precio , "Ferrocarril - Precio", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtDistancia.Clear();
            numDias.Value = 1;
            txtDistancia.Focus();
        }

        private void txtDistancia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}
