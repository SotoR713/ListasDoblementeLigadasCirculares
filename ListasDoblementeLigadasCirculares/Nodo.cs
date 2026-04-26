namespace ListasSimplementeLigadas
{
    internal class Nodo
    {
        public Nodo Anterior { get; set; }
        public string Valor { get; set; }
        public Nodo Siguiente { get; set; }

        public Nodo(Nodo anterior = nodoNuevo, string valor = "", Nodo siguiente = nodoInicial)
        {
            Anterior = anterior;
            Valor = valor;
            Siguiente = siguiente;
        }
    }
}
