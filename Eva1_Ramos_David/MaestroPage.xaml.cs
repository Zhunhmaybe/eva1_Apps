using Eva1_Ramos_David.Data;
using Eva1_Ramos_David.Models;

namespace Eva1_Ramos_David
{
    public partial class MaestroPage : ContentPage
    {
        private const string NombreBdd = "concesionario.db";
        private readonly Marcas _marcasDb;
        private readonly Carros _carrosDb;

        public MaestroPage()
        {
            InitializeComponent();
            _marcasDb = new Marcas(NombreBdd);
            _carrosDb = new Carros(NombreBdd);
            CargarMarcas();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarMarcas();
            CargarCarrosDeMarcaActual();
        }

        private void CargarMarcas()
        {
            ListaMarcas.ItemsSource = _marcasDb.LeerMarcas();
        }

        private void CargarCarrosDeMarcaActual()
        {
            if (int.TryParse(IdEntry.Text?.Trim(), out int idMarca))
            {
                ListaCarros.ItemsSource = _carrosDb.LeerPorMarca(idMarca);
            }
            else
            {
                ListaCarros.ItemsSource = new List<Carro>();
            }
        }

        private void LimpiarCampos()
        {
            IdEntry.Text = string.Empty;
            NombreEntry.Text = string.Empty;
            PaisEntry.Text = string.Empty;
        }

        private async Task<Marca?> LeerMarcaDesdeFormularioAsync(bool requiereId)
        {
            int id = 0;
            if (requiereId && !int.TryParse(IdEntry.Text?.Trim(), out id))
            {
                await DisplayAlertAsync("Error", "Ingresa un Id numérico válido.", "OK");
                return null;
            }

            string nombre = NombreEntry.Text?.Trim() ?? string.Empty;
            string pais = PaisEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(pais))
            {
                await DisplayAlertAsync("Campos vacíos", "Completa el Nombre y el País de la marca.", "OK");
                return null;
            }

            return new Marca
            {
                Id = id,
                Nombre = nombre,
                Pais = pais
            };
        }

        private async void cmdCrear_Clicked(object? sender, EventArgs e)
        {
            Marca? marca = await LeerMarcaDesdeFormularioAsync(false);
            if (marca is null)
                return;

            _marcasDb.InsertarMarca(marca);
            IdEntry.Text = marca.Id.ToString();
            CargarMarcas();
            CargarCarrosDeMarcaActual();
            await DisplayAlertAsync("Éxito", $"Marca guardada con Id {marca.Id}.", "OK");
        }

        private async void cmdLeer_Clicked(object? sender, EventArgs e)
        {
            string nombreBuscar = NombreEntry.Text?.Trim() ?? string.Empty;
            List<Marca> marcas = string.IsNullOrWhiteSpace(nombreBuscar)
                ? _marcasDb.LeerMarcas()
                : _marcasDb.LeerMarcasPorNombre(nombreBuscar);

            ListaMarcas.ItemsSource = marcas;

            if (int.TryParse(IdEntry.Text?.Trim(), out int idMarca))
            {
                Marca? encontrada = _marcasDb.LeerMarcaPorId(idMarca);
                if (encontrada is not null)
                {
                    NombreEntry.Text = encontrada.Nombre;
                    PaisEntry.Text = encontrada.Pais;
                    ListaCarros.ItemsSource = _carrosDb.LeerPorMarca(encontrada.Id);
                    return;
                }
            }

            if (marcas.Count > 0)
            {
                Marca primera = marcas[0];
                IdEntry.Text = primera.Id.ToString();
                NombreEntry.Text = primera.Nombre;
                PaisEntry.Text = primera.Pais;
                ListaCarros.ItemsSource = _carrosDb.LeerPorMarca(primera.Id);
            }
            else
            {
                ListaCarros.ItemsSource = new List<Carro>();
                await DisplayAlertAsync("Información", "No se encontraron marcas registradas.", "OK");
            }
        }

        private async void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            Marca? marca = await LeerMarcaDesdeFormularioAsync(true);
            if (marca is null)
                return;

            if (_marcasDb.ActualizarMarca(marca))
            {
                CargarMarcas();
                CargarCarrosDeMarcaActual();
                await DisplayAlertAsync("Éxito", "Marca actualizada correctamente.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Aviso", "No se encontró una marca con ese Id.", "OK");
            }
        }

        private async void cmdBorrar_Clicked(object? sender, EventArgs e)
        {
            if (!int.TryParse(IdEntry.Text?.Trim(), out int id))
            {
                await DisplayAlertAsync("Error", "Ingresa un Id numérico válido para borrar.", "OK");
                return;
            }

            if (_marcasDb.EliminarMarca(id))
            {
                LimpiarCampos();
                CargarMarcas();
                CargarCarrosDeMarcaActual();
                await DisplayAlertAsync("Éxito", "Marca eliminada correctamente.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Aviso", "No se encontró una marca con ese Id.", "OK");
            }
        }

        private void ListaMarcas_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Marca seleccionada)
                return;

            IdEntry.Text = seleccionada.Id.ToString();
            NombreEntry.Text = seleccionada.Nombre;
            PaisEntry.Text = seleccionada.Pais;
            ListaCarros.ItemsSource = _carrosDb.LeerPorMarca(seleccionada.Id);
        }

        private async void ListaCarros_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Carro carroSeleccionado)
                return;

            ListaCarros.SelectedItem = null;
            await Navigation.PushAsync(new MainPage(carroSeleccionado));
        }

        private async void cmdNuevoCarro_Clicked(object? sender, EventArgs e)
        {
            int? idMarcaActual = int.TryParse(IdEntry.Text?.Trim(), out int id) ? id : null;
            await Navigation.PushAsync(new MainPage(idMarcaActual));
        }
    }
}
