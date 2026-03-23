using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Practica7_Contactos.Helpers;
using Practica7_Contactos.Models;

namespace Practica7_Contactos.ViewModels
{
    public class ContactosViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        // Lista completa de contactos
        private ObservableCollection<Contacto> todosLosContactos;

        // Lista filtrada (visible en UI)
        private ObservableCollection<Contacto> contactos;
        public ObservableCollection<Contacto> Contactos
        {
            get => contactos;
            set
            {
                contactos = value;
                OnPropertyChanged();
            }
        }

        // Texto de busqueda
        private string textoBusqueda;
        public string TextoBusqueda
        {
            get => textoBusqueda;
            set
            {
                textoBusqueda = value;
                OnPropertyChanged();
                FiltrarContactos();
            }
        }

        // Contacto seleccionado
        private Contacto contactoSeleccionado;
        public Contacto ContactoSeleccionado
        {
            get => contactoSeleccionado;
            set
            {
                contactoSeleccionado = value;
                OnPropertyChanged();
                if (value != null)
                {
                    MostrarDetalles(value);
                }
            }
        }

        // Commands
        public ICommand AgregarContactoCommand { get; set; }

        public ContactosViewModel()
        {
            CargarContactos();
            Contactos = new ObservableCollection<Contacto>(todosLosContactos);
            AgregarContactoCommand = new RelayCommand(async () => await AgregarContacto());
        }

        private void CargarContactos()
        {
            todosLosContactos = new ObservableCollection<Contacto>
            {
                new Contacto { Id = 1, Nombre = "Ana Garcia", Telefono = "809-555-0101", Email = "ana@email.com", Avatar = "A" },
                new Contacto { Id = 2, Nombre = "Carlos Perez", Telefono = "809-555-0102", Email = "carlos@email.com", Avatar = "C" },
                new Contacto { Id = 3, Nombre = "Maria Rodriguez", Telefono = "809-555-0103", Email = "maria@email.com", Avatar = "M" },
                new Contacto { Id = 4, Nombre = "Juan Lopez", Telefono = "809-555-0104", Email = "juan@email.com", Avatar = "J" },
                new Contacto { Id = 5, Nombre = "Laura Martinez", Telefono = "809-555-0105", Email = "laura@email.com", Avatar = "L" }
            };
        }

        private void FiltrarContactos()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                Contactos = new ObservableCollection<Contacto>(todosLosContactos);
            }
            else
            {
                var filtrados = todosLosContactos.Where(c =>
                    c.Nombre.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase) ||
                    c.Telefono.Contains(TextoBusqueda) ||
                    c.Email.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase)
                );

                Contactos = new ObservableCollection<Contacto>(filtrados);
            }
        }

        private async void MostrarDetalles(Contacto contacto)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Detalles del Contacto",
                $"Nombre: {contacto.Nombre}\nTelefono: {contacto.Telefono}\nEmail: {contacto.Email}",
                "OK"
            );

            ContactoSeleccionado = null;
        }

        private async Task AgregarContacto()
        {
            string nombre = await Application.Current.MainPage.DisplayPromptAsync(
                "Nuevo Contacto", "Nombre:");

            if (string.IsNullOrWhiteSpace(nombre)) return;

            string telefono = await Application.Current.MainPage.DisplayPromptAsync(
                "Nuevo Contacto", "Telefono:");
            string email = await Application.Current.MainPage.DisplayPromptAsync(
                "Nuevo Contacto", "Email:");

            var nuevoContacto = new Contacto
            {
                Id = todosLosContactos.Count + 1,
                Nombre = nombre,
                Telefono = telefono ?? "",
                Email = email ?? "",
                Avatar = nombre.Substring(0, 1).ToUpper()
            };

            todosLosContactos.Add(nuevoContacto);
            FiltrarContactos();
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
