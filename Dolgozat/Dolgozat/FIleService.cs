using System.Collections.ObjectModel;

namespace Dolgozat
{
    public class FIleService
    {
        public ObservableCollection<Data> lista = new ObservableCollection<Data>();
        public void ReadFile()
        {
            var list = new List<Data>();
            var rows = File.ReadAllLines("Games.csv");
            foreach (var row in rows.Skip(1))
            {
                var data = row.Split(',');
                lista.Add(new Data
                {
                    Name = data[0],
                    OrderDate = DateOnly.Parse(data[1]),
                    ExpirationDate = DateOnly.Parse(data[2]),
                    Price = int.Parse(data[3]),
                });
            }
        }
    }
}
