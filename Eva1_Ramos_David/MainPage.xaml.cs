using System.Globalization;
using Eva1_Ramos_David.Data;
using Eva1_Ramos_David.Models;

namespace Eva1_Ramos_David
{
    public partial class MainPage : ContentPage
    {
        private enum ModoPagina
        {
            Completo,
            Nuevo,
            Edicion
        }

        private const string NombreBdd = "concesionario.db";
        private readonly Marcas _marcasDb;
        private readonly Carros _carrosDb;
        private readonly ModoPagina _modo;
        private int? _idMarcaPreseleccionada;

        public MainPage()
        {
            InitializeComponent();
            _marcasDb = new Marcas(NombreBdd);
            _carrosDb = new Carros(NombreBdd);
            _modo = ModoPagina.Completo;
            CargarMarcasEnPicker();
            CargarCarros();
            ConfigurarVisibilidad();
        }

        public MainPage(int? idMarcaInicial)
        {
            InitializeComponent();
            _marcasDb = new Marcas(NombreBdd);
            _carrosDb = new Carros(NombreBdd);
            _modo = ModoPagina.Nuevo;
            _idMarcaPreseleccionada = idMarcaInicial;

            Title = "Nuevo Carro";
            lblTitulo.Text = "Nuevo Carro";
            lblId.IsVisible = false;
            IdEntry.IsVisible = false;

            CargarMarcasEnPicker(idMarcaInicial);
            ConfigurarVisibilidad();
        }

        public MainPage(Carro carroEditar)
        {
            InitializeComponent();
            _marcasDb = new Marcas(NombreBdd);
            _carrosDb = new Carros(NombreBdd);
            _modo = ModoPagina.Edicion;
            _idMarcaPreseleccionada = carroEditar.IdMarca;

            Title = "Editar Carro";
            lblTitulo.Text = "Editar Carro";
            IdEntry.IsReadOnly = true;

            CargarMarcasEnPicker(carroEditar.IdMarca);
            CargarCarroEnFormulario(carroEditar);
            ConfigurarVisibilidad();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (_modo == ModoPagina.Completo)
            {
                int? idActual = (MarcaPicker.SelectedItem as Marca)?.Id ?? _idMarcaPreseleccionada;
                CargarMarcasEnPicker(idActual);
                CargarCarros();
            }
            else
            {
                ConfigurarVisibilidad();
            }
        }

        private void ConfigurarVisibilidad()
        {
            bool esNuevo = _modo == ModoPagina.Nuevo;
            bool esEdicion = _modo == ModoPagina.Edicion;

            cmdCrear.IsVisible = esNuevo || _modo == ModoPagina.Completo;
            cmdActualizar.IsVisible = esEdicion || _modo == ModoPagina.Completo;
            cmdBorrar.IsVisible = esEdicion || _modo == ModoPagina.Completo;
            cmdCancelar.IsVisible = _modo != ModoPagina.Completo;

            cmdLeer.IsVisible = _modo == ModoPagina.Completo;
            lblResultados.IsVisible = _modo == ModoPagina.Completo;
            ListaCarros.IsVisible = _modo == ModoPagina.Completo;
            Grid.SetColumnSpan(cmdCrear, esNuevo ? 2 : 1);
        }

        private void CargarMarcasEnPicker(int? idMarcaSeleccionar = null)
        {
            List<Marca> marcas = _marcasDb.LeerMarcas();
            MarcaPicker.ItemsSource = marcas;

            if (idMarcaSeleccionar.HasValue)
            {
                Marca? match = marcas.FirstOrDefault(m => m.Id == idMarcaSeleccionar.Value);
                if (match is not null)
                    MarcaPicker.SelectedItem = match;
            }
        }

        private void CargarCarroEnFormulario(Carro carro)
        {
            IdEntry.Text = carro.Id.ToString();
            ModeloEntry.Text = carro.Modelo;
            AnioEntry.Text = carro.Anio.ToString();
            ColorEntry.Text = carro.Color;
            PrecioEntry.Text = carro.Precio.ToString(CultureInfo.InvariantCulture);

            List<Marca>? marcas = MarcaPicker.ItemsSource as List<Marca>;
            if (marcas is not null)
                MarcaPicker.SelectedItem = marcas.FirstOrDefault(m => m.Id == carro.IdMarca);
        }

        private void CargarCarros()
        {
            ListaCarros.ItemsSource = _carrosDb.LeerCarros();
        }

        private void LimpiarCampos()
        {
            IdEntry.Text = string.Empty;
            ModeloEntry.Text = string.Empty;
            AnioEntry.Text = string.Empty;
            ColorEntry.Text = string.Empty;
            PrecioEntry.Text = string.Empty;
            MarcaPicker.SelectedIndex = -1;
        }

        private static bool TryParseDouble(string? texto, out double valor)
        {
            return double.TryParse(
                texto?.Trim().Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out valor);
        }

        private async Task<Carro?> LeerCarroDesdeFormularioAsync(bool requiereId)
        {
            int id = 0;
            if (requiereId && !int.TryParse(IdEntry.Text?.Trim(), out id))
            {
                await DisplayAlertAsync("Error", "Ingresa un Id numérico válido.", "OK");
                return null;
            }

            if (MarcaPicker.SelectedItem is not Marca marcaSeleccionada)
            {
                await DisplayAlertAsync("Falta marca", "Selecciona una marca para el carro (créala primero en Marcas si no hay).", "OK");
                return null;
            }

            string modelo = ModeloEntry.Text?.Trim() ?? string.Empty;
            string color = ColorEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(modelo) || string.IsNullOrWhiteSpace(color))
            {
                await DisplayAlertAsync("Campos vacíos", "Completa Modelo y Color.", "OK");
                return null;
            }

            if (!int.TryParse(AnioEntry.Text?.Trim(), out int anio) ||
                !TryParseDouble(PrecioEntry.Text, out double precio))
            {
                await DisplayAlertAsync("Datos inválidos", "Año y Precio deben ser números válidos.", "OK");
                return null;
            }

            return new Carro
            {
                Id = id,
                Modelo = modelo,
                Anio = anio,
                Color = color,
                Precio = precio,
                IdMarca = marcaSeleccionada.Id
            };
        }

        private async void cmdCrear_Clicked(object? sender, EventArgs e)
        {
            Carro? carro = await LeerCarroDesdeFormularioAsync(false);
            if (carro is null)
                return;

            _carrosDb.InsertarCarro(carro);
            await DisplayAlertAsync("Éxito", $"Carro guardado con Id {carro.Id}.", "OK");

            if (_modo != ModoPagina.Completo)
            {
                await Navigation.PopAsync();
                return;
            }

            CargarCarros();
            LimpiarCampos();
        }

        private async void cmdLeer_Clicked(object? sender, EventArgs e)
        {
            List<Carro> lista = _carrosDb.LeerCarros();
            ListaCarros.ItemsSource = lista;

            if (lista.Count == 0)
                await DisplayAlertAsync("Información", "No hay carros registrados todavía.", "OK");
        }

        private async void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            Carro? carro = await LeerCarroDesdeFormularioAsync(true);
            if (carro is null)
                return;

            if (_carrosDb.ActualizarCarro(carro))
            {
                await DisplayAlertAsync("Éxito", "Carro actualizado correctamente.", "OK");
                if (_modo != ModoPagina.Completo)
                {
                    await Navigation.PopAsync();
                    return;
                }

                CargarCarros();
                LimpiarCampos();
            }
            else
            {
                await DisplayAlertAsync("Aviso", "No se encontró un carro con ese Id.", "OK");
            }
        }

        private async void cmdBorrar_Clicked(object? sender, EventArgs e)
        {
            if (!int.TryParse(IdEntry.Text?.Trim(), out int id))
            {
                await DisplayAlertAsync("Error", "Ingresa un Id numérico válido para borrar.", "OK");
                return;
            }

            if (_carrosDb.EliminarCarro(id))
            {
                await DisplayAlertAsync("Éxito", "Carro eliminado correctamente.", "OK");
                if (_modo != ModoPagina.Completo)
                {
                    await Navigation.PopAsync();
                    return;
                }

                CargarCarros();
                LimpiarCampos();
            }
            else
            {
                await DisplayAlertAsync("Aviso", "No se encontró un carro con ese Id.", "OK");
            }
        }

        private void ListaCarros_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Carro seleccionado)
                return;

            CargarCarroEnFormulario(seleccionado);
        }

        private async void cmdCancelar_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
