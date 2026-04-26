using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ListasSimplementeLigadas
{
    internal class Lista
    {
        private Nodo nodoInicial;

        public Lista()
        {
            nodoInicial = new Nodo();
        }

        private bool EstaVacia()
        {
            return nodoInicial.Siguiente == null;
        }

        private void Vaciar()
        {
            nodoInicial.Siguiente = null;
        }

        public void Agregar(string valor)
        {
            Nodo nodoActual = nodoInicial;
            while (nodoActual.Siguiente != null)
            {
                nodoActual = nodoActual.Siguiente;
            }

            Nodo nodoNuevo = new Nodo(valor);

            nodoActual.Siguiente = nodoNuevo;
        }

        public Nodo? Buscar(string valor)

        {
            if (EstaVacia())
            {
                return null;
            }

            Nodo nodoActual = nodoInicial;
            while (nodoActual.Siguiente != null)
            {
                nodoActual = nodoActual.Siguiente;

                if (nodoActual.Valor == valor)
                {
                    return nodoActual;
                }
            }
            return null;
        }

        public string Imprimir()
        {
            if (EstaVacia())
            {
                return "La lista está vacía.";
            }
            StringBuilder resultado = new StringBuilder();
            Nodo nodoActual = nodoInicial;
            while (nodoActual.Siguiente != null)
            {
                nodoActual = nodoActual.Siguiente;
                resultado.Append(nodoActual.Valor + " ");
            }
            return resultado.ToString();
        }

        public void Eliminar(string valor)
        {
            if (EstaVacia())
            {
                return;
            }
            Nodo nodoActual = nodoInicial;
            while (nodoActual.Siguiente != null)
            {
                if (nodoActual.Siguiente.Valor == valor)
                {
                    nodoActual.Siguiente = nodoActual.Siguiente.Siguiente;
                    return;
                }
                nodoActual = nodoActual.Siguiente;
            }
        }

        public Nodo? BuscarAnterior(string valor)

        {
            if (EstaVacia())
            {
                return null;
            }

            Nodo nodoActual = nodoInicial;
            while (nodoActual.Siguiente != null)
            {
                nodoActual = nodoActual.Siguiente;

                if (nodoActual.Siguiente.Valor == valor)
                {
                    return nodoActual;
                }
            }
            return null;
        }
    }
}

