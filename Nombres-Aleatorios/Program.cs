using System;

class Program
{
    static void Main()
    {
        string[] nombres =
        {
            "Neri", "Kevin", "Alexander", "Irvin", "Gael", "Axel", "Jacobo", "Said", "Joshua", "Ruth",
            "Miguel", "Valeria", "Pedro", "Daniela", "Diego", "Fernanda", "Andrés", "Camila", "Ricardo", "Malcom",
            "Fernando", "Reese", "Dewey", "Max", "Cristiano", "Andrea", "Eduardo", "Mia", "Meredith", "Francis",
            "Lois", "Alejandra", "Héctor", "Hall", "Walter", "Jesse", "Hank", "Gus", "Mike", "Kim",
            "Homer", "Ned", "Xam", "Joyce", "Steve", "Dustin", "Eddie", "Sheldon", "Leonard", "Howard",
            "Rajesh", "Amy", "Michael", "Dwight", "Jim", "Pam", "Ross", "Fernanfloo", "Samuel", "Rachel",
            "Chandler", "Joey", "Phoebe", "Willy", "Tony", "Jon", "Tyrion", "Daenerys", "Arya", "Rick",
            "Daryl", "Morty", "Sherlock", "John", "Thomas", "Polly", "Ted", "Barney", "Marshall", "Dexter",
            "Gregory", "Don", "Peter", "Bojack", "Philip", "Turanga", "Saul", "Lucifer", "Ragnar", "Frida",
            "Adrián", "Jude", "Keylor", "Kylian", "Bill", "Natanael", "Gael", "Lionel", "Mark", "Justin"
        };

        string[] apellidos =
        {
            "Hernández", "García", "Martínez", "López", "González", "Pérez", "Rodríguez", "Sánchez", "Ramírez", "Cruz",
            "Flores", "Gómez", "Morales", "Vázquez", "Reyes", "Jiménez", "Torres", "Díaz", "Gutiérrez", "Ruiz",
            "Mendoza", "Aguilar", "Ortiz", "Moreno", "Castillo", "Romero", "Álvarez", "Méndez", "Chávez", "Rivera",
            "Juárez", "Ramos", "Domínguez", "Herrera", "White", "Pinkman", "Schrader", "Fring", "Ehrmantraut", "Wexler",
            "Simpson", "Flanders", "Salazar", "Byers", "Harrington", "Henderson", "Munson", "Cooper", "Hofstadter", "Wolowitz",
            "Koothrappali", "Fowler", "Scott", "Schrute", "Halpert", "Beesly", "Geller", "Campos", "De Luque", "Green",
            "Bing", "Tribbiani", "Buffay", "Sandoval", "Soprano", "Snow", "Lannister", "Targaryen", "Stark", "Grimes",
            "Dixon", "Smith", "Holmes", "Watson", "Shelby", "Gray", "Mosby", "Stinson", "Eriksen", "Morgan",
            "House", "Draper", "Griffin", "Horseman", "Fry", "Leela", "Goodman", "Morningstar", "Lothbrok", "Kahlo",
            "Marcelo", "Bellingham", "Navas", "Mbappe", "Gates", "Cano", "Serrano", "Messi", "Zuckerberg", "Bieber"
        };

        Console.WriteLine("Total de nombres: " + nombres.Length);
        Console.WriteLine("Total de apellidos: " + apellidos.Length);
        Console.WriteLine();

        Random rnd = new Random();

        // Revolver nombres y apellidos
        for (int i = nombres.Length - 1; i > 0; i--)
        {
            int j = rnd.Next(0, i + 1);
            int k = rnd.Next(0, i + 1);

            string t = nombres[i];
            nombres[i] = nombres[j];
            nombres[j] = t;

            t = apellidos[i];
            apellidos[i] = apellidos[k];
            apellidos[k] = t;
        }

        // Imprimir 10 personas
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine((i + 1) + ". " + nombres[i * 2] + " " + nombres[i * 2 + 1] + " " + apellidos[i * 2] + " " + apellidos[i * 2 + 1]);
        }
    }
}
