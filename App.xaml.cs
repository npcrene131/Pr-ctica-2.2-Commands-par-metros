using MVVM_RFCV.MVVM.Views;

namespace MVVM_RFCV
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NewPage1();
        }
    }
}
