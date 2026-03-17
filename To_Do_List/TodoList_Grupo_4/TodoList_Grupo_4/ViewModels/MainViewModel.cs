using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TodoList_Grupo_4.Models;

namespace TodoList_Grupo_4.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<TareaItem> Tareas { get; set; }

        private string nuevaTarea = string.Empty;
        public string NuevaTarea
        {
            get => nuevaTarea;
            set
            {
                nuevaTarea = value;
                OnPropertyChanged();
                ((Command)AgregarTareaCommand).ChangeCanExecute();
            }
        }

        public ICommand AgregarTareaCommand { get; set; }

        // Nueva propiedad para el comando de eliminar
        public ICommand EliminarTareaCommand { get; set; }

        public MainViewModel()
        {
            Tareas = new ObservableCollection<TareaItem>();

            AgregarTareaCommand = new Command(
                execute: () =>
                {
                    if (!string.IsNullOrWhiteSpace(NuevaTarea))
                    {
                        Tareas.Add(new TareaItem
                        {
                            Titulo = NuevaTarea,
                            Completada = false
                        });
                        NuevaTarea = string.Empty;
                    }
                },
                canExecute: () => !string.IsNullOrWhiteSpace(NuevaTarea));

            // Lógica del comando de eliminar dentro del constructor
            EliminarTareaCommand = new Command<TareaItem>((tarea) =>
            {
                if (tarea != null)
                {
                    Tareas.Remove(tarea);
                }
            });
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}