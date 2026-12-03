namespace Demo07.Abstraction.Models
{
    internal class Rectangle : Form
    {
        public virtual int Long { get; set; }
        public virtual int Larg { get; set; }

        public override void Draw()
        {
            Console.WriteLine($"Rectangle de {Long} sur {Larg}");
        }
    }
}
