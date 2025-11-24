using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace matriz
{

    public partial class Form1 : Form
    {
        Matriz x1, x2;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            x1 = new Matriz();
            x2 = new Matriz();
        }

        //CARGAR/DESCARGAR =======================================================================================================
        private void cargarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //CARGAR
            x1.cargar(int.Parse(textBox1.Text), int.Parse(textBox2.Text), int.Parse(textBox3.Text), int.Parse(textBox4.Text));
            textBox5.Text = x1.descargar();
        }

        private void descargarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
           //DESCARGAR
            textBox5.Text = x1.descargar();
        }

        // EXAMEN LLAMADAS =======================================================================================================

        //PREGUNTA 1

        private void pregunta1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Llamada del ejercicio 1
            x1.ejercicio1(int.Parse(textBox1.Text), int.Parse(textBox2.Text), int.Parse(textBox3.Text), int.Parse(textBox4.Text));
            textBox6.Text = x1.descargar();
        }

        //PREGUNTA 2
        private void pregunta2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Llamada del ejercicio 1

        }
    }
}

