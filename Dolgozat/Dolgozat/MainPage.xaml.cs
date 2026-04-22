namespace Dolgozat
{
    public partial class MainPage : ContentPage
    {
        public FIleService FIleService { get; set; }
        public MainPage(FIleService fIleService)
        {
            InitializeComponent();
            FIleService = fIleService;
            FIleService.ReadFile();
            ReloadList();
        }
        private void ReloadList()
        {
            lista.ItemsSource = FIleService.lista;
        }

        private void AddButton(object sender, EventArgs e)
        {
            var name = nevmezo.Text;
            var oder = ordermezo.Date;
            var expire = lejarmezo.Date;
            var price = int.Parse(armezo.Text);
            FIleService.lista.Add(new Data
            {
                Name = name,
                OrderDate = DateOnly.FromDateTime(oder),
                ExpirationDate = DateOnly.FromDateTime(expire),
                Price = price,
            });
            ReloadList();
        }

        private void DeleteButton(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button?.BindingContext is Data toDelete)
                FIleService.lista.Remove(toDelete);
        }
        private async void ModifyButton(object sender, EventArgs e)
        {
            var newname = await DisplayPromptAsync("add meg az új nevét","ok");
            var button = sender as Button;
            if (button?.BindingContext is Data toDelete)
            {
                FIleService.lista.Remove(toDelete);
                FIleService.lista.Add(new Data { Name = newname, ExpirationDate = toDelete.ExpirationDate, OrderDate = toDelete.OrderDate, Price = toDelete.Price });
            }
            ReloadList();
        }
    }
}
