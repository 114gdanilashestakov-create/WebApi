using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace WpfApi1
{
   
    public class CalcRequest
    {
        public int A { get; set; }
        public int B { get; set; }
    }

    public class Calculation
    {
        public int Id { get; set; }
        public int A { get; set; }
        public int B { get; set; }
        public int Result { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CalculationDto
    {
        public double A { get; set; }
        public double B { get; set; }
        public double Result { get; set; }
        public string Operation { get; set; }
    }

    public class CreateCalculationDto
    {
        public int A { get; set; }
        public int B { get; set; }
    }

    public partial class MainWindow : Window
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7022/") 
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private async System.Threading.Tasks.Task LoadHistoryAsync()
        {
            try
            {
                var history = await _client.GetFromJsonAsync<List<Calculation>>("api/calculator");
                HistoryGrid.ItemsSource = history;
                TextBoxResult.Text = $"Всего записей: {history.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории: {ex.Message}");
            }
        }

        private async void ButtonCalculate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TextBoxA.Text, out int a) ||
                !int.TryParse(TextBoxB.Text, out int b))
            {
                MessageBox.Show("Введите целые числа!");
                return;
            }

            var request = new CalcRequest { A = a, B = b };
            try
            {
                var response = await _client.PostAsJsonAsync("api/calculator/calculate", request);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    TextBoxResult.Text = $"Результат: {result}";

                    await LoadHistoryAsync();
                }
                else
                {
                    MessageBox.Show($"Ошибка сервера: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void ButtonHistory_Click(object sender, RoutedEventArgs e)
        {
            await LoadHistoryAsync();
        }

        private async void ButtonRouteTest_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TextBoxA.Text, out int a) ||
                !int.TryParse(TextBoxB.Text, out int b))
            {
                MessageBox.Show("Введите целые числа!");
                return;
            }

            try
            {
                var response = await _client.GetAsync($"api/calculator/calc-route/{a}/{b}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    TextBoxResult.Text = result;
                }
                else
                {
                    MessageBox.Show($"Ошибка: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void ButtonQueryTest_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TextBoxA.Text, out int a) ||
                !int.TryParse(TextBoxB.Text, out int b))
            {
                MessageBox.Show("Введите целые числа!");
                return;
            }

            try
            {
                var response = await _client.GetAsync($"api/calculator/calc-query?a={a}&b={b}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    TextBoxResult.Text = result;
                }
                else
                {
                    MessageBox.Show($"Ошибка: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void ButtonDtoList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dtoList = await _client.GetFromJsonAsync<List<CalculationDto>>("api/calculator/dto-list");
                HistoryGrid.ItemsSource = dtoList;
                TextBoxResult.Text = $"Найдено записей: {dtoList.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void ButtonFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var response = await _client.GetAsync("api/calculator/filter?minResult=10&maxResult=50");

                if (response.IsSuccessStatusCode)
                {
                    var filtered = await response.Content.ReadFromJsonAsync<List<CalculationDto>>();
                    HistoryGrid.ItemsSource = filtered;
                    TextBoxResult.Text = $"Найдено записей с результатом 10-50: {filtered.Count}";
                }
                else
                {
                    MessageBox.Show($"Ошибка: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void ButtonCreateResource_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TextBoxA.Text, out int a) ||
                !int.TryParse(TextBoxB.Text, out int b))
            {
                MessageBox.Show("Введите целые числа!");
                return;
            }

            var createDto = new CreateCalculationDto { A = a, B = b };

            try
            {
                var response = await _client.PostAsJsonAsync("api/calculator", createDto);

                if (response.IsSuccessStatusCode)
                {
                    var createdResource = await response.Content.ReadFromJsonAsync<Calculation>();

                    TextBoxResult.Text = $"Создан ресурс: ID={createdResource.Id}, " +
                                        $"{createdResource.A} * {createdResource.B} = {createdResource.Result}";

                    if (response.Headers.Location != null)
                    {
                        TextBoxResult.Text += $"\nURL: {response.Headers.Location}";
                    }

                    await LoadHistoryAsync();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка: {response.StatusCode}\n{error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void ButtonCreateWithDto_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TextBoxA.Text, out int a) ||
                !int.TryParse(TextBoxB.Text, out int b))
            {
                MessageBox.Show("Введите целые числа!");
                return;
            }

            var createDto = new CreateCalculationDto { A = a, B = b };

            try
            {
                var response = await _client.PostAsJsonAsync("api/calculator/create-dto", createDto);

                if (response.IsSuccessStatusCode)
                {
                    var createdDto = await response.Content.ReadFromJsonAsync<CalculationDto>();
                    TextBoxResult.Text = $"Создан через DTO: {createdDto.A} * {createdDto.B} = {createdDto.Result}";

                    await LoadHistoryAsync();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка: {response.StatusCode}\n{error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void ButtonCreateBulk_Click(object sender, RoutedEventArgs e)
        {
            var list = new List<CreateCalculationDto>
            {
                new CreateCalculationDto { A = 2, B = 3 },
                new CreateCalculationDto { A = 4, B = 5 },
                new CreateCalculationDto { A = 6, B = 7 }
            };

            try
            {
                var response = await _client.PostAsJsonAsync("api/calculator/bulk", list);

                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<List<Calculation>>();
                    TextBoxResult.Text = $"Создано ресурсов: {created.Count}";

                    await LoadHistoryAsync();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка: {response.StatusCode}\n{error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void ButtonGetById_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TextBoxId.Text, out int id))
            {
                MessageBox.Show("Введите ID!");
                return;
            }

            try
            {
                var response = await _client.GetAsync($"api/calculator/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var calculation = await response.Content.ReadFromJsonAsync<Calculation>();

                    TextBoxResult.Text = $"Найдено: ID={calculation.Id}, " +
                                        $"{calculation.A} * {calculation.B} = {calculation.Result} " +
                                        $"(дата: {calculation.CreatedAt})";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show($"Запись с ID {id} не найдена");
                }
                else
                {
                    MessageBox.Show($"Ошибка: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}