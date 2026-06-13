namespace Tienda_de_celulares__J_Tech.Models
{
    public class Marca
    {
        public int id {  get; set; }
        public string Nombre { get; set; }
        public string PaisOrigen { get; set; }

        public ICollection<Producto> Productos { get; set; }
    }
}
