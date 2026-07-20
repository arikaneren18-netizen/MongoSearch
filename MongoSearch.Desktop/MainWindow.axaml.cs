using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MongoSearch.Models;

namespace MongoSearch.Desktop;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient;

    private int _currentPage = 1;
    private const int PageSize = 50;
    private string _currentSearchText = string.Empty;

    public MainWindow()
    {
        InitializeComponent();

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5157")
        };
    }

    private async void SearchButton_Click(
        object? sender,
        RoutedEventArgs e)
    {
        var searchText = SearchTextBox.Text?.Trim();

        if (string.IsNullOrWhiteSpace(searchText))
        {
            StatusTextBlock.Text = "Lütfen aranacak bir metin girin.";
            ResultsDataGrid.ItemsSource = null;

            PreviousButton.IsEnabled = false;
            NextButton.IsEnabled = false;

            return;
        }

        _currentSearchText = searchText;
        _currentPage = 1;

        await SearchAsync();
    }

    private async void PreviousButton_Click(
        object? sender,
        RoutedEventArgs e)
    {
        if (_currentPage <= 1)
        {
            return;
        }

        _currentPage--;

        await SearchAsync();
    }

    private async void NextButton_Click(
        object? sender,
        RoutedEventArgs e)
    {
        _currentPage++;

        await SearchAsync();
    }

    private async Task SearchAsync()
    {
        try
        {
            SetButtonsEnabled(false);

            StatusTextBlock.Text = "Arama yapılıyor...";

            var encodedText =
                Uri.EscapeDataString(_currentSearchText);

            var requestUrl =
                $"/search?text={encodedText}" +
                $"&page={_currentPage}" +
                $"&pageSize={PageSize}";

            var products =
                await _httpClient.GetFromJsonAsync<List<Product>>(
                    requestUrl);

            products ??= new List<Product>();

            ResultsDataGrid.ItemsSource = products;

            PageTextBlock.Text = $"Sayfa {_currentPage}";

            PreviousButton.IsEnabled = _currentPage > 1;

            NextButton.IsEnabled = products.Count == PageSize;

            if (products.Count == 0)
            {
                StatusTextBlock.Text =
                    _currentPage == 1
                        ? "Sonuç bulunamadı."
                        : "Bu sayfada sonuç bulunamadı.";

                NextButton.IsEnabled = false;
            }
            else
            {
                StatusTextBlock.Text =
                    $"{products.Count} sonuç gösteriliyor.";
            }
        }
        catch (HttpRequestException exception)
        {
            ResultsDataGrid.ItemsSource = null;

            StatusTextBlock.Text =
                $"API bağlantısı kurulamadı: {exception.Message}";

            PreviousButton.IsEnabled = false;
            NextButton.IsEnabled = false;
        }
        catch (Exception exception)
        {
            ResultsDataGrid.ItemsSource = null;

            StatusTextBlock.Text =
                $"Arama sırasında hata oluştu: {exception.Message}";

            PreviousButton.IsEnabled = false;
            NextButton.IsEnabled = false;
        }
        finally
        {
            SearchButton.IsEnabled = true;
        }
    }

    private void SetButtonsEnabled(bool isEnabled)
    {
        SearchButton.IsEnabled = isEnabled;
        PreviousButton.IsEnabled = isEnabled;
        NextButton.IsEnabled = isEnabled;
    }
}