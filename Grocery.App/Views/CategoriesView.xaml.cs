using Grocery.App.ViewModels;
using Microsoft.Maui.Controls;
using Grocery.App.Views;
using Grocery.Core.Models;

namespace Grocery.App.Views
{
    public partial class CategoriesView : ContentPage
    {
        public CategoriesView(CategoriesViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        private async void OnCategorySelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Category selectedCategory)
            {
                ((CollectionView)sender).SelectedItem = null;

                await Shell.Current.GoToAsync(nameof(ProductCategoriesView),
                    new Dictionary<string, object>
                    {
                        { "Category", selectedCategory }
                    });
            }
        }
    }
}