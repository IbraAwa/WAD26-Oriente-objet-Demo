namespace Demo07.Abstraction.Models
{
    internal abstract class Form
    {
        public string Color { get; set; }

        public abstract void Draw();
    }
}
