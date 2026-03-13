using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamenEntornos
{
    public partial class Form1 : Form
    {
        List<Vehiculo> vehiculos = new List<Vehiculo>();
        double totalRecaudado = 0;
        
        public Form1()
        {
            InitializeComponent();
        }

        public void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtPlaca.Text == "" || txtMarca.Text == "" || txtModelo.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            if (dateEntrada.Value < dateSalida.Value)
            {
                MessageBox.Show("La hora de salida es incorrecta");
                return;
            }

            foreach (Vehiculo v in vehiculos)
            {
                if (v.Placa == txtPlaca.Text)
                {
                    MessageBox.Show("La placa ya existe");
                    return;
                }
            }

            Vehiculo vehiculo;

            if (cmbTipoVehiculo.Text == "Automovil")
            {
                vehiculo = new Automovil();
            }
            else if (cmbTipoVehiculo.Text == "Motocicleta")
            {
                vehiculo = new Motocicleta();
            }
            else
            {
                vehiculo = new Camion();
            }

            vehiculo.Placa = txtPlaca.Text;
            vehiculo.Marca = txtMarca.Text;
            vehiculo.Modelo = txtModelo.Text;
            vehiculo.HoraEntrada = dateEntrada.Value;
            vehiculo.HoraSalida = dateSalida.Value;

            double pago = Math.Round(Math.Abs((vehiculo.CalcularPago())), 2);
            totalRecaudado += pago;

            vehiculos.Add(vehiculo);

            dataListVehiculos.Rows.Add(
                vehiculo.Placa,
                vehiculo.Marca,
                vehiculo.Modelo,
                Math.Round(Math.Abs((vehiculo.CalcularHoras())), 2),
                Math.Round(Math.Abs((pago)), 2)
            );

            label1.Text = "Total: " + Math.Round(Math.Abs((totalRecaudado)), 2);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string placaBuscada = txtBuscarPlaca.Text;

            foreach (Vehiculo v in vehiculos)
            {
                if (v.Placa == placaBuscada)
                {
                    MessageBox.Show(
                        "Placa: " + v.Placa +
                        "\nMarca: " + v.Marca +
                        "\nModelo: " + v.Modelo +
                        "\nHoras: " + Math.Round(Math.Abs(v.CalcularHoras()), 2) +
                        "\nPago: " + Math.Round(Math.Abs(v.CalcularPago()), 2)
                    );
                    return;
                }
            }

            MessageBox.Show("Vehículo no encontrado");
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            dataListVehiculos.Rows.Clear();

            foreach (Vehiculo v in vehiculos)
            {
                if (comboBox1.Text == "Todos" ||
                   (comboBox1.Text == "Automovil" && v is Automovil) ||
                   (comboBox1.Text == "Motocicleta" && v is Motocicleta) ||
                   (comboBox1.Text == "Camion" && v is Camion))
                {
                    dataListVehiculos.Rows.Add(
                        v.Placa,
                        v.Marca,
                        v.Modelo,
                        Math.Round(Math.Abs(v.CalcularHoras()), 2),
                        Math.Round(Math.Abs(v.CalcularPago()), 2)
                    );
                }
            }
        }
    }
}
