using BudgetApp.Data;
using BudgetApp.Services;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace BudgetApp
{
    public partial class App : Application
    {
        public AppDbContext DbContext { get; private set; }
        public IDataService DataService { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var sv = CultureInfo.GetCultureInfo("sv-SE");
            CultureInfo.DefaultThreadCurrentCulture = sv;
            CultureInfo.DefaultThreadCurrentUICulture = sv;

            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(sv.IetfLanguageTag)));

            DbContext = new AppDbContext();
            DataService = new DataService(DbContext);
        }
    }
}
