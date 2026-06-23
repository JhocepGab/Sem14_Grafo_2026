using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblio
{
    public class Grafo
    {
        //1. Lista Vertice
        //2. Matriz
        //3. Crearg rafo
        //4. Recorrer grafo
        ListaSimple l_vertice = new ListaSimple();
        int[,] ma;

        public Grafo(int cant)
        {
            for (int i = 0; i < cant; i++)
            {
                ciudad c = new ciudad();
                Console.Write("Ingrese nombre de la ciudad: ");
                c.nombre = Console.ReadLine();
                Console.Write("Ingrese el tipo de clima: ");
                c.tipo_clima = Console.ReadLine();
                Console.Write("Temperatura: ");
                c.temperatura = float.Parse(Console.ReadLine());

                l_vertice.ingresar(c);
            }
            ma = new int[cant, cant];
        }
        public VerticeNodo GetInicio()
        {
            return l_vertice.primero;
        }
        //matrices
        public void GenerarMatriz()
        {
            Random r = new Random();
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    ma[i, j] = r.Next(0, 2);
                }
            }
        }
        public void mostrarMatriz()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(i); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        public void CrearGrafo()
        {
            VerticeNodo temp_i = l_vertice.primero;
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                VerticeNodo temp_j = l_vertice.primero;
                for (int j = 0; j < ma.GetLength(i); j++)
                {
                    //i,j
                    //temp_i, temp_j
                    if (ma[i, j] == 1)
                    {
                        //unir temp_i con el temp_j
                        if (temp_i.arista1 == null) temp_i.arista1 = temp_j;
                        else if (temp_i.arista2 == null) temp_i.arista2 = temp_j;
                        else if (temp_i.arista3 == null) temp_i.arista3 = temp_j;
                        else if (temp_i.arista4 == null) temp_i.arista4 = temp_j;
                        else if (temp_i.arista5 == null) temp_i.arista5 = temp_j;
                    }
                    temp_j = temp_j.sig;
                }
                temp_i = temp_i.sig;
            }
        }
        public void Recorrer(VerticeNodo v)
        {
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("Ciudad actual: \n" + v);
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("caminos: ");
            if (v.arista1 != null) Console.WriteLine("1. " + v.arista1);
            if (v.arista2 != null) Console.WriteLine("2. " + v.arista2);
            if (v.arista3 != null) Console.WriteLine("3. " + v.arista3);
            if (v.arista4 != null) Console.WriteLine("4. " + v.arista4);
            if (v.arista5 != null) Console.WriteLine("5. " + v.arista5);
            Console.Write("Ingresa una alternativa: ");
            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    Recorrer(v.arista1);
                    break;
                case 2:
                    Recorrer(v.arista2);
                    break;
                case 3:
                    Recorrer(v.arista3);
                    break;
                case 4:
                    Recorrer(v.arista4);
                    break;
                case 5:
                    Recorrer(v.arista5);
                    break;
                default:
                    break;
            }
        }
    }
}
