using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetodoMezclaDiracta
{
    public partial class Form1 : Form
    {
        int[] arreglo;
        ClassMezclaNatural mezcla;
        public Form1()
        {
            InitializeComponent();
            mezcla = new ClassMezclaNatural(this);
        }
     
        private void btnCapturar_Click(object sender, EventArgs e)
        {
            int n = int.Parse(Interaction.InputBox("¿Cuántos elementos tendrá el arreglo?"));
            arreglo = new int[n];

            for (int i = 0; i < n; i++)
            {
                arreglo[i] = int.Parse(Interaction.InputBox($"Elemento {i + 1}:"));
            }

            MessageBox.Show("Arreglo capturado.");
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (arreglo == null)
            {
                MessageBox.Show("Genera un arreglo primero.");
                return;
            }

            Graphics g = panel1.CreateGraphics();
            ClassMezclaNatural mezcla = new ClassMezclaNatural(this);
            mezcla.Ordenar(arreglo, g,panel1);
            Dibujar_arreglo(g, arreglo,panel1);
        }
        public void Dibujar_arreglo(Graphics g, int[] numeros, Panel panel)
        {
            int ancho = panel.Width / numeros.Length;
            int alto = panel.Height - 10;

            for (int i = 0; i < numeros.Length; i++)
            {
                Point posicion = new Point(ancho * i, panel.Height / 2 - alto / 2);
                Rectangle rect = new Rectangle(posicion, new Size(ancho - 5, alto));

                g.FillRectangle(Brushes.LightBlue, rect);
                g.DrawRectangle(Pens.Black, rect);

                StringFormat formato = new StringFormat();
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;

                g.DrawString(numeros[i].ToString(),panel.Font,Brushes.Black,rect,formato);
            }
        }     
        // COLOREAR UN SOLO ELEMENTO
        public void Colorear_elemento(Graphics g, int[] numeros, int indice, Brush color, Panel panel)
        {
            if (numeros != null && indice >= 0 && indice < numeros.Length)
            {
                int ancho = panel.Width / numeros.Length;
                int alto = panel.Height - 10;

               
                Point posicion = new Point(ancho * indice, panel.Height / 2 - alto / 2); // Coordenada dentro del panel
                Rectangle rectangulo = new Rectangle(posicion, new Size(ancho - 5, alto));
              
                g.FillRectangle(color, rectangulo); // Rellenar o colorear el forndo del rectángulo
                g.DrawRectangle(Pens.Black, rectangulo);

              
                StringFormat formato = new StringFormat();  // se dibuja el numro en el centro del rectángulo
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;

                g.DrawString(numeros[indice].ToString(),panel.Font,Brushes.Black,rectangulo,formato);
            }
        }
    }
}
