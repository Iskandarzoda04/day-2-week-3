// var numbers = new List<int>() { 1, 2, 3, 2, 5, 2 };
//
// int last= numbers.LastIndexOf(2);
//
//Console.WriteLine(last);  

//task2
//  var numbersA = new List<int>() { 1, 2, 3, 4, 5 };
// var numbersB = new List<int>() { 2, 3, 5 };
//
// bool a = numbersB.All(n => numbersA.Contains(n));
//
// Console.WriteLine(a); 

//task3
//var letters = new List<string>() { "A", "B", "C", "D" };
//letters.Reverse();
//Console.WriteLine(string.Join(", ", letters));

//task4

 // var clearList = new List<int>() { 1, 2, 3 };
//
 //       Console.WriteLine("befire  clear: " + (clearList.Count == 0)); 
//
 //       clearList.Clear();
//
 //       Console.WriteLine("after clear: " + (clearList.Count == 0));

 //task5
 // var values = new List<int>() { 10, 20, 30, 40, 50 };
 //   
 //var s = values.GetRange(1, 3);
//
 //Console.WriteLine(string.Join(", ", s));  


 //task6
// var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };
//
//        
//        mixedNumbers.Sort();
//        Console.WriteLine("ziyodshavi: " + string.Join(", ", mixedNumbers));  
//
//       
//        mixedNumbers.Sort((a, b) => b - a);
//        Console.WriteLine("kamshavi: " + string.Join(", ", mixedNumbers));  

//task 8

//var minMaxList = new List<int>() { 12, 3, 45, 7, 19 };
//int min = minMaxList.Min();
       // int max = minMaxList.Max();

       // Console.WriteLine("Min: " + min);
       // Console.WriteLine("Max: " + max);

//task 9
//var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };
//
//  conditionList.RemoveAll(x => x % 2 == 0);
//   Console.WriteLine(string.Join(", ", conditionList));

//task10
//var shuffleList = new List<int>() { 1, 2, 3, 4, 5 };
//var r = new Random();
//System.Console.WriteLine();

using A;

var employees = new List<Employee>()
{
    new Employee()
    {
        Id = 1,
        FirstName = "Alijon",
        LastName = "Zabirov",
        Age = 24, 
        PhoneNumber = "881667007",
        Salary = 4000
    },
    new Employee()
    {
        Id = 2,
        FirstName = "Nurullo",
        LastName = "Sulaymonov",
        Age = 30, 
        PhoneNumber = "908765432",
        Salary = 8000
    },
    new Employee()
    {
        Id = 3,
        FirstName = "Shodmon",
        LastName = "Inoyatzoda",
        Age = 26, 
        PhoneNumber = "987009988",
        Salary = 7800
    },
};


var newEmployees = new List<Employee>()
{
    new Employee("Jura", "juraev") { Id = 4, Age = 28, PhoneNumber = "111111111", Salary = 6000 },
    new Employee("Karim", "karimov") { Id = 5, Age = 22, PhoneNumber = "222222222", Salary = 3000 }
};


employees.AddRange(newEmployees);

employees = employees.OrderBy(x => x.Salary).ToList();

employees.RemoveAll(x => x.Age < 25);

var a = employees.FindAll(x => x.Salary > 5000);

