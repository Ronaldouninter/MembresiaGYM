using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MembresiaGYM
{
    /// <summary>
    /// Ronaldo Nuñez  21/04/2026
    /// En este Examen se desarrollará una aplicación de escritorio en C# utilizando Windows Forms para calcular el costo total de una membresía de gimnasio, considerando diferentes tipos de membresías, servicios adicionales y descuentos según la edad del cliente. La aplicación permitirá a los usuarios ingresar su edad, seleccionar el tipo de membresía y los servicios adicionales que desean, y luego calculará el costo total a pagar, mostrando un resumen detallado del cálculo.
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextbEdad.Text))
            {
                MessageBox.Show("Por favor, ingrese la edad.");
                return;
            }

           
            if (!int.TryParse(TextbEdad.Text, out int edad) || edad < 12 || edad > 90)
            {
                MessageBox.Show("La edad debe ser un número entero entre 12 y 90 años.");
                return;
            }

            if (RbtnBasico.Checked == false && RbtnEstandar.Checked == false && RbtnPremium.Checked == false)
            {
                MessageBox.Show("Debe seleccionarse al menos un tipo de membresía.", "Falta selección", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            double total = 0;

           
            if (RbtnBasico.Checked) total = 300;
            else if (RbtnEstandar.Checked) total = 500;
            else if (RbtnPremium.Checked) total = 800;

         
            if (CheckbAlberca.Checked) total += 80;
            if (ChechbEstacionamiento.Checked) total += 50;
            if (CheckbNutriologo.Checked) total += 100;
            if (ChechbGuardarropa.Checked) total += 40;

            double descuento = 0;
            if (edad >= 12 && edad <= 17)
            {
                descuento = total * 0.15; 
            }
            else if (edad >= 60)
            {
                descuento = total * 0.20; 
            }

            double costoFinal = total - descuento;

            
            MessageBox.Show($"Resumen de Membresía:\n" +
                            $"- Costo Subtotal: ${total}\n" +
                            $"- Descuento aplicado: ${descuento}\n" +
                            $"-----------------------------\n" +
                            $"- TOTAL A PAGAR: ${costoFinal}",
                            "Cálculo de Total", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }





        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            TextbEdad.Clear();

           
            RbtnBasico.Checked = false;
            RbtnEstandar.Checked = false;
            RbtnPremium.Checked = false;

           
            CheckbAlberca.Checked = false;
            ChechbEstacionamiento.Checked = false;
            CheckbNutriologo.Checked = false;
            ChechbGuardarropa.Checked = false;

            TextbEdad.Focus();
        }
    }
}
