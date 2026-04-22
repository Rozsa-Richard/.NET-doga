using ConsoleApp;

var list = new List<Data>();
var rows = File.ReadAllLines("f1.csv");
foreach (var row in rows.Skip(1))
{
    var data = row.Split(',');
    list.Add(new Data
    {
        Name = data[0],
        OrderDate = DateOnly.Parse(data[1]),
        ExpirationDate = DateOnly.Parse(data[2]),
        Price = int.Parse(data[3]),
    });
}

Console.WriteLine("Sikeresen beolvasva");

Console.Write("Prémium tagságok érvényben: ");
var today = DateOnly.FromDateTime(DateTime.Now);
var ervenyes = list.Where(a => a.ExpirationDate > today).Count();
Console.WriteLine(ervenyes);

Console.Write("Márciusi bevétel: ");
var marcbevetel = list.Where(a => a.OrderDate.Month == 3).Sum(a => a.Price);
Console.WriteLine(marcbevetel);


Console.WriteLine("Lista a lejáró tagságokról a következő hónapban: ");
var lejaro = list.Where(a => a.ExpirationDate.Month == 5);
foreach (var item in lejaro)
{
    Console.WriteLine($" {item.Name} ár: {item.Price} rendelés: {item.OrderDate} lejár: {item.ExpirationDate}");
}
Console.Write("Az összes prémium tagság ideje napokban: ");
var osszes = list.Sum(item => item.ExpirationDate.DayNumber - item.OrderDate.DayNumber);
Console.WriteLine(osszes);

Console.WriteLine("Átlagosan egy prémium tagság napig tartott: " +osszes/list.Count());

Console.WriteLine("Melyik játékhoz mennyi prémium tagságot vásároltak: ");
var bygames = list.GroupBy(a => a.Name);
foreach (var item in bygames)
{
    Console.WriteLine($" {item.Key} {item.Count()} db volt vásárolva");
}

Console.Write("Melyik hónapban volt a legtöbb prémium tagság vásárlás? ");
var bymonths = list.GroupBy(a => a.OrderDate.Month).MaxBy(a => a.Count());
Console.WriteLine(bymonths.Key +". hóban");
