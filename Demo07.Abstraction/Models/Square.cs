namespace Demo07.Abstraction.Models
{
    internal class Square : Rectangle
    {
        public override int Larg
        {
            get { return base.Larg; }
            set 
            { 
                base.Long = value;
                base.Larg = value;
            }
        }

        public override int Long
        {
            get { return base.Long; }
            set 
            { 
                base.Long = value;
                base.Larg = value;
            }
        }

        public override void Draw()
        {
            Console.WriteLine($"Carré de {Larg} de coté");
        }
    }
}
