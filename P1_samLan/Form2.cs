using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static P1_samLan.Form1;

namespace P1_samLan
{
    public partial class Form2 : Form
    {
        Form1 objformulario;
        int idmodificar = 0;
        public Form2(Form1 formulario1)
        {
            InitializeComponent();
           objformulario = formulario1;
            inicializarCajas();
        }

        private void inicializarCajas()
        {
            producto productoSeleccionado = objformulario.obtenerRegistroSeleccionado();
            nombre.Text = productoSeleccionado.nombre;
            precio.Text = productoSeleccionado.precio.ToString();
            cantidad.Text = productoSeleccionado.cantidad.ToString();
            idmodificar = productoSeleccionado.id;
        }

        private void guardar_Click(object sender, EventArgs e)
        {
            float precioModificado;
            int cantidadModificada;
            if (!float.TryParse(precio.Text, out precioModificado))
            {
                MessageBox.Show("Ingrese un precio válido.");
                return;
            }
            if (!int.TryParse(cantidad.Text, out cantidadModificada))
            {
                MessageBox.Show("Ingrese una cantidad válida.");
                return;
            }
            producto productoModificado = new producto(idmodificar, nombre.Text, precioModificado, cantidadModificada);
            objformulario.actualizarLista(productoModificado);
            this.Close();
        }
    }
}
