using System.Text;

namespace ListasDoblementeLigadasCirculares
{
    internal class Lista
    {
        private Nodo nodoInicial;
        private Nodo nodoActual;
        public Lista()
        {
            nodoInicial = new Nodo();
            nodoActual = nodoInicial;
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

            if (EstaVacia())
            {
                Nodo nodoSegundo = new Nodo(nodoInicial, valor, nodoInicial);
                nodoInicial.Anterior = nodoSegundo;
                nodoInicial.Siguiente = nodoSegundo;

                return;

            }

            Nodo nodoActual = nodoInicial;
            while (nodoActual.Siguiente != nodoInicial)
            {
                nodoActual = nodoActual.Siguiente;
            }

            Nodo nodoNuevo = new Nodo(nodoActual, valor, nodoInicial);

            nodoActual.Siguiente = nodoNuevo;
            nodoInicial.Anterior = nodoNuevo;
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
            while (nodoActual.Siguiente != nodoInicial)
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
            while (nodoActual.Siguiente != nodoInicial)
            {
                if (nodoActual.Siguiente.Valor == valor)
                {
                    nodoActual.Siguiente.Siguiente.Anterior = nodoActual;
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

