using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Storage;

namespace MauiAppAnis
{
    public class CounterViewModel : INotifyPropertyChanged
    {
        private int _counter;

        public event PropertyChangedEventHandler PropertyChanged;

        public int Counter
        {
            get => _counter;
            set
            {
                if (_counter != value)
                {
                    _counter = value;
                    OnPropertyChanged();
                    Preferences.Set("counter_value", _counter);
                }
            }
        }

        public ICommand IncrementCommand { get; }
        public ICommand ResetCommand { get; }

        public CounterViewModel()
        {
            IncrementCommand = new Command(() => Counter++);
            ResetCommand = new Command(() => Counter = 0);

            Counter = Preferences.Get("counter_value", 0);
        }

        void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}