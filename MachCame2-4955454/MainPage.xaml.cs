using System.Diagnostics; // Para Stopwatch
using System.Timers;      // Para el Timer
namespace MachCame2_4955454;

public partial class MainPage : ContentPage
{
    Stopwatch cronometro;
    System.Timers.Timer timerUI;
    Button botonReiniciar;

    public MainPage()
    {
        InitializeComponent();
        // Esta línea es crucial y debe estar aquí para que el botón no sea null
        botonReiniciar = this.FindByName<Button>("BotonReiniciar");
        SetUpGame();
        IniciarCronometro();
    }
    //inicia el tiempo para la cuenta 
    private void IniciarCronometro()
    {
        cronometro = new Stopwatch();
        cronometro.Start();

        timerUI = new System.Timers.Timer(1000); // 1 segundo
        timerUI.Elapsed += (s, e) =>
        {//se muesra un label para mostrar el tiempo
            MainThread.BeginInvokeOnMainThread(() =>
            {
                lblTiempo.Text = $"Tiempo: {cronometro.Elapsed.Seconds + (cronometro.Elapsed.Minutes * 60)}s";
            });
        };
        timerUI.Start();
    }
    //este es para cuando termine el tiempo  se detendra y mostrara cuanto se tardo.

    private void DetenerCronometro()
    {
        cronometro.Stop();
        timerUI.Stop();
    }

    //aca se muestran los animales en una list
    List<string> animalEmoji = new List<string>()
        {
        "🐶","🐶",
        "🙈","🙈",
        "🦑","🦑",
        "🐘","🐘",
        "🦓","🦓",
        "🦒","🦒",
        "🦆","🦆",
        "🐬","🐬",
        };
    Dictionary<Button, (int Row, int Col)> posicionesOriginales = new();
    Button ultimoBoton = null;
    bool esperandoSegundo = false;

    //declaramos la funcion del aleatorio
    //usamos lo que declaramos anteriormente
    private void SetUpGame()
    {
        Random random = new Random();
        var botones = Grid1.Children.OfType<Button>().ToList();


        var emojisParaUsar = new List<string>(animalEmoji);

        foreach (var boton in botones)
        {
            int index = random.Next(emojisParaUsar.Count);
            boton.Text = emojisParaUsar[index];
            boton.IsVisible = true;

            int row = Grid.GetRow(boton);
            int col = Grid.GetColumn(boton);
            posicionesOriginales[boton] = (row, col);

            // Removemos de la copia, no de la lista original.
            emojisParaUsar.RemoveAt(index);
        }
    }
    //
    private void Button_Clicked_1(object sender, EventArgs e)
    {
        Button botonActual = sender as Button;


        if (botonActual == null || !botonActual.IsVisible) return;

        if (!esperandoSegundo)
        {
            // Primera selección: mover a nueva posición aleatoria
            var posiciones = posicionesOriginales.Values.ToList();
            Random rand = new Random();

            (int newRow, int newCol) = posiciones[rand.Next(posiciones.Count)];

            // Mover visualmente
            Grid.SetRow(botonActual, newRow);
            Grid.SetColumn(botonActual, newCol);

            ultimoBoton = botonActual;
            esperandoSegundo = true;
        }
        else
        {
            // Segunda selección: comparar texto
            if (botonActual == ultimoBoton) return; // Ignorar si toca el mismo botón otra vez

            if (botonActual.Text == ultimoBoton.Text)
            {
                // Match
                botonActual.IsVisible = false;
                ultimoBoton.IsVisible = false;
            }
            else
            {
                // No match → el primero vuelve a su posición original
                var (origRow, origCol) = posicionesOriginales[ultimoBoton];
                Grid.SetRow(ultimoBoton, origRow);
                Grid.SetColumn(ultimoBoton, origCol);
            }

            // Reiniciar el estado para la próxima selección
            ultimoBoton = null;
            esperandoSegundo = false;

            // Verificar si todos los botones están invisibles
            if (Grid1.Children.OfType<Button>().All(b => !b.IsVisible))
            {
                DetenerCronometro();
                DisplayAlert("Esoooooo!!!",
                    $"Tiempo record. Felicidadessss!! {cronometro.Elapsed.Seconds + (cronometro.Elapsed.Minutes * 60)} segundos",
                    "OK");

                botonReiniciar.IsVisible = true; // Hacemos visible el botón
            }
        }
    }
    private void Button_Reiniciar_Clicked(object sender, EventArgs e)
    {
        // Ocultar el botón de reinicio
        botonReiniciar.IsVisible = false;

        // Resetear las variables de control
        ultimoBoton = null;
        esperandoSegundo = false;

        // Limpiar el grid y las listas para el nuevo juego
        var botones = Grid1.Children.OfType<Button>().ToList();
        foreach (var boton in botones)
        {
            // Ocultar temporalmente para evitar que se vean los "trucos"
            boton.IsVisible = false;
        }

        // Resetea el juego y empieza de nuevo
        SetUpGame();
        IniciarCronometro();
    }
}
