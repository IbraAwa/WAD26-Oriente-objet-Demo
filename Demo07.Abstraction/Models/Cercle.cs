namespace Demo07.Abstraction.Models
{
    internal class Cercle : Form
    {
        public int Radius { get; set; }

        public override void Draw()
        {
            Console.WriteLine($"Cercle de {Radius} de rayon");
        }
    }
}
