using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetodoMezclaDiracta
{
    internal class ClassMezclaNatural
    {
        const int velocidad = 400;

        private Form1 form;

        public ClassMezclaNatural(Form1 formsito)
        {
            form = formsito;
        }
      
        public void Ordenar(int[] arreglo, Graphics g,Panel panel)//metodo principal que inicia el proceso de ordenamiento con mezcla natural
        {
            MezclaNaturalRecursiva(arreglo, g,panel);
        }

        private void MezclaNaturalRecursiva(int[] arreglo, Graphics g,Panel panel) // Recursividad que realiza la Mezcla Natural completa
        {
            var corridas = FindRuns(arreglo, g,panel);// Buscar corridas naturales dentro del arreglo

            if (corridas.Count <= 1)// Si solo hay 1 corrida, el arreglo ya está ordenado
                return; // ya está ordenado

            // Mezclar corridas de 2 en 2
            for (int i = 0; i < corridas.Count - 1; i += 2)
            {
                Merge(arreglo, g,corridas[i].inicio, corridas[i].fin, corridas[i + 1].inicio, corridas[i + 1].fin,panel);
            }

           
            form.Dibujar_arreglo(g, arreglo, panel); // Dibujar resultado parcial dentro del panel
            Thread.Sleep(velocidad);

          
            MezclaNaturalRecursiva(arreglo, g, panel);  //se vuelve a llamar al método hasta que quede completamente ordenado
        }

        private List<(int inicio, int fin)> FindRuns(int[] arreglo, Graphics g, Panel panel) // Encuentra corridas naturales dentro del arreglo
        {
            List<(int inicio, int fin)> runs = new List<(int inicio, int fin)>();

            int numero  = arreglo.Length;
            int indice = 0;

            while (indice < numero) 
            {
                int inicio = indice;

                while (indice < numero- 1 && arreglo[indice] <= arreglo[indice + 1]) // Avanza mientras la secuencia siga ordenada
                {
                    ColorTupla(arreglo, inicio, indice + 1, Brushes.Red, g, panel); // Colorear la corrida actual encontrada
                    indice++;
                }

                runs.Add((inicio, indice)); //se guarda la tupla (inicio, fin)
                indice++;
            }

            return runs;
        }

        private void Merge(int[] arreglo, Graphics g, int inicio1, int fin1,int inicio2, int fin2,Panel panel)  // Mezcla dos corridas dentro del arreglo
        {
            int[] aux = new int[arreglo.Length];  // Arreglo auxiliar para almacenar la mezcla

            int i = inicio1;// puntero o indice para la primera corrida
            int j = inicio2;// puntero o indice para la segunda corrida
            int k = inicio1;// puntero para el arreglo auxiliar

            while (i <= fin1 && j <= fin2) // Mezclar comparando las dos corridas
            {
                if (arreglo[i] <= arreglo[j])
                {
                    aux[k] = arreglo[i];
                    PintarMovimiento(arreglo, g, i, k, panel);
                    i++;
                }
                else
                {
                    aux[k] = arreglo[j];
                    PintarMovimiento(arreglo, g, j, k, panel);
                    j++;
                }
                k++;
            }

            while (i <= fin1) // Copiar los elementos que queden en la primera corrida
            {
                aux[k] = arreglo[i];
                PintarMovimiento(arreglo, g, i, k, panel);
                i++;
                k++;
            }

            while (j <= fin2) // Copiar los elementos que queden en la segunda corrida
            {
                aux[k] = arreglo[j];
                PintarMovimiento(arreglo, g, j, k, panel);
                j++;
                k++;
            }

           
            for (int x = inicio1; x <= fin2; x++) // copiar al arreglo real
            {
                arreglo[x] = aux[x];
                form.Colorear_elemento(g, arreglo, x, Brushes.LightBlue, panel);
            }

            Thread.Sleep(velocidad);
            form.Dibujar_arreglo(g, arreglo, panel);
        }

        private void PintarMovimiento(int[] arreglo, Graphics g, int origen, int destino, Panel panel)
        {
            form.Colorear_elemento(g, arreglo, origen, Brushes.Yellow, panel);
            Thread.Sleep(velocidad / 2);

            form.Colorear_elemento(g, arreglo, destino, Brushes.Orange, panel);
            Thread.Sleep(velocidad / 2);

            form.Dibujar_arreglo(g, arreglo, panel);
            Thread.Sleep(velocidad);
        }

        private void ColorTupla(int[] arreglo, int inicio, int fin, Brush color, Graphics g, Panel panel)
        {
            for (int i = inicio; i <= fin; i++)
            {
                form.Colorear_elemento(g, arreglo, i, color, panel);
                Thread.Sleep(velocidad / 3);
            }
        }
    }
}
