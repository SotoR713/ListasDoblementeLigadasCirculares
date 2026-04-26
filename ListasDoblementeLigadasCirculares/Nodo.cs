namespace ListasDoblementeLigadasCirculares
{
    internal class Nodo
    {
        public Nodo? Anterior { get; set; }
        public string Valor { get; set; }
        public Nodo? Siguiente { get; set; }

        public Nodo(Nodo? anterior = null, string valor = "", Nodo? siguiente = null)
        {
            Anterior = anterior;
            Valor = valor;
            Siguiente = siguiente;
        }
    }
}
