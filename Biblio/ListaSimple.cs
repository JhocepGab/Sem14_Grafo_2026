using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblio
{
    public class ListaSimple
    {
        public VerticeNodo primero = null;
        public void ingresar(ciudad d)
        {
            VerticeNodo nuevo = new VerticeNodo();
            nuevo.dato = d;
            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                VerticeNodo actual = primero;
                while (actual.sig != null)
                {
                    actual = actual.sig;
                }
                actual.sig = nuevo;
            }
        }
        public void Mostrar()
        {
            VerticeNodo temporal = primero;
            while (temporal != null)
            {
                Console.WriteLine(temporal.dato);
                temporal = temporal.sig;
            }
        }
    }
}
