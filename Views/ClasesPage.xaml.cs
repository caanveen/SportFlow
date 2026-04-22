using SportFlow.Clases;
using SportFlow.Disciplinas;
using SportFlow.Services;
using System.Linq;

namespace SportFlow.Views
{
    public partial class ClasesPage : ContentPage
    {
        public ClasesPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            ColeccionClases.ItemsSource = DataService.Actividades;
        }

        // 🔥 MÉTODO NUEVO (tap directo)
        private async void OnCardTapped(object sender, TappedEventArgs e)
        {
            var actividad = e.Parameter as Actividad;
            if (actividad == null) return;

            switch (actividad.Nombre)
            {
                case "Yoga":
                    await Navigation.PushAsync(new Yoga(actividad));
                    break;

                case "Crossfit":
                    await Navigation.PushAsync(new Crossfit(actividad));
                    break;

                case "Boxeo":
                    await Navigation.PushAsync(new Boxeo(actividad));
                    break;

                case "Natación":
                    await Navigation.PushAsync(new Natacion(actividad));
                    break;

                case "Spinning":
                    await Navigation.PushAsync(new Spinning(actividad));
                    break;
            }
        }
    }
}