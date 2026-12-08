using Demo06.Polymorphisme.Models;

Console.WriteLine("Hello, World!");


Person p1 = new Teacher();
p1.FirstName = "Della";
p1.LastName = "Duck";
p1.BirthDate = new DateTime(1988, 11, 12);

Teacher t1 = (Teacher)p1;
t1.Sector = "Informatique";

Console.WriteLine(p1);

// --------------------
Teacher ibrahim = new Teacher()
{
    FirstName = "Ibrahim",
    LastName = "Awaly",
    BirthDate = new DateTime(1999, 9, 4),
    Sector = "Dev"
};

Teacher aurelien = new Teacher()
{
    FirstName = "Aurélien",
    LastName = "St",
    BirthDate = new DateTime(1989, 11, 1),
    Sector = "Dev"
};

Formation f1 = new Formation()
{
    Name = "Web application Developer",
    Code = "WAD26",
    MainTeacher = ibrahim,
};
Formation f2 = new Formation()
{
    Name = "Unity App and Game developer",
    Code = "UnityGameDev06",
    MainTeacher = ibrahim,
};
Formation f3 = new Formation()
{
    Name = "Fullstack Javascript Developer",
    Code = "Web14",
    MainTeacher = aurelien,
};

List<Person> people = [
    new Person() {
        FirstName = "Gontran",
        LastName = "Bonheur",
        BirthDate = new DateTime(1987, 1, 11)
    },
    new Student() {
        FirstName = "Cathleen",
        LastName = "Pascal",
        BirthDate = new DateTime(1989, 11, 4),
        YearResult = 18
    },
    new Student() {
        FirstName = "Myriam",
        LastName = "Satti",
        BirthDate = new DateTime(1985, 11, 5),
        YearResult = 14
    },
    new Student() {
        FirstName = "Eva",
        LastName = "Dhib",
        BirthDate = new DateTime(1998, 2, 28),
        YearResult = 17.9
    },
    new Responsable() {
        FirstName = "Nicole",
        LastName = "Lenoir",
        BirthDate = new DateTime(1762, 1, 1),
        Role = "Coordinatrice",
        Formations = [f1, f2]
    },
    new Responsable() {
        FirstName = "Sonia",
        LastName = "Blazquez",
        BirthDate = new DateTime(1988, 6, 8),
        Role = "Coordinatrice",
        Formations= [f3]
    } 
];
people.Add(ibrahim);
people.Add(aurelien);

//------------------------------------------------------
Console.Clear();

Console.WriteLine("Liste des personnes : ");
foreach(Person person in people)
{
    // Affichage des éléments de la liste
    Console.WriteLine(" - " + person);

    // Ajout des "Student" dans la formation "f1" (WAD)
    //if(person.GetType() == typeof(Student))   // → Vérification du type de l'instance
    if (person is Student)                      // → Véfification que le type est compatible avec ...
    {
        f1.Students.Add((Student)person);
        Console.WriteLine($"   -> Ajout dans la formation {f1.Code}!");
    }

    // Afficher le role du responsable (Avec un cast implicite lors du test avec l'opérateur "is")
    if(person is Responsable resp)
    {
        Console.WriteLine($"   -> Role de {resp.FirstName} est {resp.Role}");
    }
}
