using CommunityToolkit.Mvvm.ComponentModel;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;

namespace Grocery.App.ViewModels
{
    public class ProductCategoryWithIndex : ProductCategory
    {
        public int Index { get; set; }
        public ProductCategoryWithIndex(ProductCategory category, int index)
            : base(category.Id, category.Name, category.ProductId, category.CategoryId)
        {
            this.Product = category.Product;
            this.Index = index;
        }
    }

    [QueryProperty(nameof(Category), nameof(Category))]
    public partial class ProductCategoriesViewModel : BaseViewModel
    {
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductService _productService;

        public ObservableCollection<ProductCategoryWithIndex> ProductCategories { get; set; } = [];

        public ObservableCollection<Product> AvailableProducts { get; set; } = [];

        private string searchText = "";

        [ObservableProperty]
        private Category category = new(0, "None");

        public ProductCategoriesViewModel(IProductCategoryService productCategoryService, IProductService productService)
        {
            _productCategoryService = productCategoryService;
            _productService = productService;
        }

        public void LoadProductCategoriesByCategory(Category category)
        {
            ProductCategories.Clear();

            var productCategories = _productCategoryService.GetAllOnCategoryId(category.Id);
            int idx = 1;
            foreach (var productCategory in productCategories)
                ProductCategories.Add(new ProductCategoryWithIndex(productCategory, idx++));
        }

        private void GetAvailableProducts()
        {
            AvailableProducts.Clear();
            foreach (Product p in _productService.GetAll())
                if (ProductCategories.FirstOrDefault(g => g.ProductId == p.Id) == null && p.Stock > 0 && (searchText == "" || p.Name.ToLower().Contains(searchText.ToLower())))
                    AvailableProducts.Add(p);
        }

        [RelayCommand]
        public void PerformSearch(string searchText)
        {
            this.searchText = searchText;
            GetAvailableProducts();
        }
        partial void OnCategoryChanged(Category value)
        {
            LoadProductCategoriesByCategory(value);
            GetAvailableProducts();
        }

        [RelayCommand]
        public void AddProduct(Product product)
        {
            if (product == null) return;
            ProductCategory category = new(0, "", product.Id, Category.Id);
            _productCategoryService.Add(category);
            product.Stock--;
            _productService.Update(product);
            AvailableProducts.Remove(product);
            OnCategoryChanged(Category);
        }
    }
}