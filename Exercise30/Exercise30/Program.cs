using Exercise30;

namespace Exercise {
    class Program {
        static void Main(string[] args) {

            Console.WriteLine("#### Boarding House ####");
            Console.WriteLine();
            Console.Write("How many rooms will be rented? ");
            int quantidade = int.Parse(Console.ReadLine());

            Student[] students = new Student[quantidade];

            Console.WriteLine();
            Console.WriteLine("Student data:");
            for (int i = 0; i < quantidade; i++) {
                Console.WriteLine("Rent #" + (i +1));

                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Room: ");
                int room = int.Parse(Console.ReadLine());
                Console.WriteLine();

                students[i] = new Student { Name = name, Email = email, Room = room };
            }

            int room_;
            string name_;
            string email_;

            for(int i = 0; i < quantidade ; i++) {
                for (int j = 0; j < quantidade - 1 - i; j++) {
                    if (students[j].Room > students[j + 1].Room) {
  
                        room_ = students[j].Room;
                        name_ = students[j].Name;
                        email_ = students[j].Email;
                        students[j].Room = students[j + 1].Room;
                        students[j].Name = students[j + 1].Name;
                        students[j].Email = students[j + 1].Email;
                        students[j + 1].Room = room_;
                        students[j + 1].Name = name_;
                        students[j + 1].Email = email_;
                    }
                }

            }

            Console.WriteLine("Busy rooms:");
            for (int i = 0; i < quantidade; i++) {
                Console.WriteLine(students[i].Room + ": " + students[i].Name + ", " + students[i].Email);
            }
        }
    }
}
