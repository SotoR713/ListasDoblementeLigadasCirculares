namespace ListasDoblementeLigadasCirculares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lista lista = new Lista();

            lista.Agregar("A");
            lista.Agregar("B");
            lista.Agregar("C");
            lista.Eliminar("B");
            lista.Agregar("D");
            Console.WriteLine(lista.Imprimir());
        }
    }
}
