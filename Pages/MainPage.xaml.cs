using ProjetoSobre.Models;
using ProjetoSobre.PageModels;

namespace ProjetoSobre.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}