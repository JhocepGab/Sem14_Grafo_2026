using Biblio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem_14_Grafito_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo gf = new Grafo(4);
            gf.GenerarMatriz();
            gf.mostrarMatriz();
            Console.ReadKey();
            gf.CrearGrafo();
            gf.Recorrer(gf.GetInicio());
        }
    }
}
