using Microsoft.Data.SqlClient;

namespace Lab10_part1
{
    public partial class Page1 : ContentPage
    {
        private readonly string connectionString =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=Lab9_part2;Integrated Security=True;Encrypt=False;Trust Server Certificate=True";

        private readonly List<BookCata> BookC = new();

        public Page1()
        {
            InitializeComponent();

            BookC.Add(new BookCata { cataTitle = "Science Books", ImageUrl = "keybord.webp", cata = 1 });
            BookC.Add(new BookCata { cataTitle = "Programming Books", ImageUrl = "keybord.webp", cata = 2 });
            BookC.Add(new BookCata { cataTitle = "Math Books", ImageUrl = "keybord.webp", cata = 3 });
            BookC.Add(new BookCata { cataTitle = "IT Books", ImageUrl = "keybord.webp", cata = 4 });

            collView.ItemsSource = BookC;
        }

        private async void OnCollectionViewSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not BookCata current)
                return;

            List<Book> books = new();

            try
            {
                using var con = new SqlConnection(connectionString);
                await con.OpenAsync();

                string sql = "SELECT [Id], [title], [price], [image], [bookquantity], [description] FROM [dbo].[book] WHERE [cata] = @cata";
                using var comm = new SqlCommand(sql, con);
                comm.Parameters.AddWithValue("@cata", current.cata);

                using var reader = await comm.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    books.Add(new Book
                    {
                        Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                        Title = reader["title"]?.ToString() ?? string.Empty,
                        Price = reader["price"] != DBNull.Value ? Convert.ToInt32(reader["price"]) : 0,
                        ImageUrl = string.IsNullOrWhiteSpace(reader["image"]?.ToString()) ? "keybord.webp" : reader["image"]!.ToString()!,
                        quant = reader["bookquantity"] != DBNull.Value ? Convert.ToInt32(reader["bookquantity"]) : 0,
                        info = reader["description"]?.ToString() ?? string.Empty
                    });
                }

                myListView.ItemsSource = books;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void myListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is not Book selectedBook)
                return;

            ((ListView)sender).SelectedItem = null;

            Book itemToAdd = new()
            {
                Id = selectedBook.Id,
                Title = selectedBook.Title,
                Price = selectedBook.Price,
                ImageUrl = selectedBook.ImageUrl,
                info = selectedBook.info,
                quant = 1
            };

            await Navigation.PushAsync(new Page2(itemToAdd));
        }
    }
}