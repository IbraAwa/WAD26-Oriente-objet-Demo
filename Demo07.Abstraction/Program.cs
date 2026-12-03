using Demo07.Abstraction.Models;

Form form01 = new Cercle() { Color= "Rose pale", Radius = 10 };
Form form02 = new Rectangle() { Color="Orange", Larg = 2, Long = 10 };
Form form03 = new Square() { Color="Bleu", Larg = 4 };

List<Form> example = [form01, form02, form03];
foreach(Form form in example)
{
    form.Draw();
};