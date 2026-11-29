using System.Collections.ObjectModel;
using Microsoft.Data.SqlClient;

namespace Lab10_part1
{
    public partial class Page2 : ContentPage
    {
        private readonly string connectionString =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=Lab9_part2;Integrated Security=True;Encrypt=False;Trust Server Certificate=True";

        private static readonly ObservableCollection<Book> BuyBooks = new();

        public Page2(Book bk)
        {
            InitializeComponent();

            if (bk != null)
            {
                var existing = BuyBooks.FirstOrDefault(b => b.Title == bk.Title);
                if (existing != null)
                {
                    existing.quant += bk.quant > 0 ? bk.quant : 1;
                }
                else
                {
                    if (bk.quant <= 0) bk.quant = 1;
                    BuyBooks.Add(bk);
                }
            }

            myListView.ItemsSource = BuyBooks;
        }

        private void IncreaseQty_Clicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is Book item)
            {
                item.quant++;
                RefreshCart();
            }
        }

        private void DecreaseQty_Clicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is Book item)
            {
                if (item.quant > 1)
                {
                    item.quant--;
                }
                else
                {
                    BuyBooks.Remove(item);
                }
                RefreshCart();
            }
        }

        private void RefreshCart()
        {
            myListView.ItemsSource = null;
            myListView.ItemsSource = BuyBooks;
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Page1());
        }

        private async void Button_Clicked_1(object sender, EventArgs e)
        {
            if (BuyBooks.Count == 0)
            {
                await DisplayAlert("Alert", "Your cart is empty.", "OK");
                return;
            }

            string custname = Preferences.Get("Name", "Guest");

            try
            {
                using var con = new SqlConnection(connectionString);
                await con.OpenAsync();

                string insertOrderSql = @"
                    INSERT INTO [dbo].[bookorder] ([custname], [orderdate], [total])
                    VALUES (@custname, @orderdate, 0);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int orderId;
                using (var orderCmd = new SqlCommand(insertOrderSql, con))
                {
                    orderCmd.Parameters.AddWithValue("@custname", custname);
                    orderCmd.Parameters.AddWithValue("@orderdate", DateTime.Today);
                    orderId = Convert.ToInt32(await orderCmd.ExecuteScalarAsync());
                }

                int totalAmount = 0;

                foreach (var bookItem in BuyBooks.ToList())
                {
                    if (bookItem.quant > 0)
                    {
                        string insertLineSql = @"
                            INSERT INTO [dbo].[orderline] ([orderid], [itemname], [itemquant], [itemprice])
                            VALUES (@orderid, @itemname, @itemquant, @itemprice)";

                        using (var lineCmd = new SqlCommand(insertLineSql, con))
                        {
                            lineCmd.Parameters.AddWithValue("@orderid", orderId);
                            lineCmd.Parameters.AddWithValue("@itemname", bookItem.Title);
                            lineCmd.Parameters.AddWithValue("@itemquant", bookItem.quant);
                            lineCmd.Parameters.AddWithValue("@itemprice", bookItem.Price);
                            await lineCmd.ExecuteNonQueryAsync();
                        }

                        string updateBookQtySql = @"
                            UPDATE [dbo].[book]
                            SET [bookquantity] = CASE WHEN [bookquantity] >= @q THEN [bookquantity] - @q ELSE 0 END
                            WHERE [title] = @title";

                        using (var qtyCmd = new SqlCommand(updateBookQtySql, con))
                        {
                            qtyCmd.Parameters.AddWithValue("@q", bookItem.quant);
                            qtyCmd.Parameters.AddWithValue("@title", bookItem.Title);
                            await qtyCmd.ExecuteNonQueryAsync();
                        }

                        totalAmount += bookItem.quant * bookItem.Price;
                    }
                }

                string updateTotalSql = "UPDATE [dbo].[bookorder] SET [total] = @total WHERE [Id] = @id";
                using (var totalCmd = new SqlCommand(updateTotalSql, con))
                {
                    totalCmd.Parameters.AddWithValue("@total", totalAmount);
                    totalCmd.Parameters.AddWithValue("@id", orderId);
                    await totalCmd.ExecuteNonQueryAsync();
                }

                BuyBooks.Clear();
                RefreshCart();

                await DisplayAlert("Alert", $"Thank You for your purchase you need to pay {totalAmount} SR", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void ImageButton_Clicked(object sender, EventArgs e)
        {
            if (Preferences.ContainsKey("Pass"))
            {
                Preferences.Remove("Pass");
            }

            if (Preferences.ContainsKey("Name"))
            {
                Preferences.Remove("Name");
            }

            await Navigation.PushAsync(new MainPage());
        }
    }
}