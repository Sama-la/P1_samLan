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

namespace P1_samLan
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// samantha Languren Bazaldua
        /// 12/05/2026
        /// </summary>
        /// 
        List<producto> productos = new List<producto>();
        private DataGridView unoD;
        public Form1()
        {
            InitializeComponent();
            unoD = new DataGridView();
          
            unoD.Dock = DockStyle.Fill;
            this.Controls.Add(unoD);
            iniciar();
        }

        public class producto
        {
            public int id { get; set; }
            public string nombre { get; set; }
            public double precio { get; set; }
            public int cantidad { get; set; }
            public producto(int id,string nombre, double precio, int cantidad)
            {
                this .id = id;
                this.nombre = nombre;
                this.precio = precio;
                this.cantidad = cantidad;
            }

        }

        public void iniciar()
        {
            productos.Add(new producto(1, "manzana", 0.5, 10));
            productos.Add(new producto(2, "naranja", 0.7, 20));
            productos.Add(new producto(3, "plátano", 0.3, 15));
            productos.Add(new producto(4, "pera", 0.6, 12));
            productos.Add(new producto(5, "uva", 1.0, 8));
       
            unoD.DataSource = productos;

            unoD.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            unoD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            unoD.AllowUserToAddRows = false;
            unoD.AllowUserToDeleteRows = false;

            unoD.Columns["id"].HeaderText = "ID";
            unoD.Columns["nombre"].HeaderText = "Nombre";
            unoD.Columns["precio"].HeaderText = "Precio";
            unoD.Columns["cantidad"].HeaderText = "Cantidad";

            File.WriteAllText("productos.txt", "ID\tNombre\tPrecio\tCantidad\n");
            foreach (var producto in productos)
            {
                File.AppendAllText("productos.txt", $"{producto.id}\t{producto.nombre}\t{producto.precio}\t{producto.cantidad}\n");
            }
        }

        public producto obtenerRegistroSeleccionado()
        {
            return(producto)unoD.CurrentRow.DataBoundItem;
        }

        public void actualizarLista(producto regristroModificado)
        {
            producto datosModif = productos.FirstOrDefault(p => p.id == regristroModificado.id);
            datosModif.nombre = regristroModificado.nombre;
            datosModif.precio = regristroModificado.precio;
            datosModif.cantidad = regristroModificado.cantidad;
            unoD.DataSource = null;
            unoD.DataSource = productos;
            File.WriteAllText("productos.txt", "ID\tNombre\tPrecio\tCantidad\n");
            foreach (var producto in productos)
            {
                File.AppendAllText("productos.txt", $"{producto.id}\t{producto.nombre}\t{producto.precio}\t{producto.cantidad}\n");
            }
        }


        private void agregar_Click(object sender, EventArgs e)
        {
            int nuevoid = productos.Count + 1;
            productos.Add(new producto(nuevoid, "fresa", 0.8, 18));
            unoD.DataSource = null;
            unoD.DataSource = productos;

            File.AppendAllText("productos.txt", $"{nuevoid}\tfresa\t0.8\t18\n");
        }

        private void modificar_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(this);
            form2.ShowDialog();
            File.WriteAllText("productos.txt", "ID\tNombre\tPrecio\tCantidad\n");
            foreach (var producto in productos)
            {
                File.AppendAllText("productos.txt", $"{producto.id}\t{producto.nombre}\t{producto.precio}\t{producto.cantidad}\n");
            }

        }

        private void eliminar_Click(object sender, EventArgs e)
        {
           producto datosEliminado=(producto)unoD.CurrentRow.DataBoundItem;
           DialogResult resultado = MessageBox.Show($"¿Desea eliminar el producto {datosEliminado.nombre}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
           if (resultado == DialogResult.Yes)
           {
               productos.Remove(datosEliminado);
               unoD.DataSource = null;
               unoD.DataSource = productos;

               File.WriteAllText("productos.txt", "ID\tNombre\tPrecio\tCantidad\n");
               foreach (var producto in productos)
               {
                   File.AppendAllText("productos.txt", $"{producto.id}\t{producto.nombre}\t{producto.precio}\t{producto.cantidad}\n");
               }
           }
        }

        private void salir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {

                Application.Exit();
                File.WriteAllText("productos.txt", "ID\tNombre\tPrecio\tCantidad\n");
                foreach (var producto in productos)
                {
                    File.AppendAllText("productos.txt", $"{producto.id}\t{producto.nombre}\t{producto.precio}\t{producto.cantidad}\n");
                }
            }
        }
    }
}
