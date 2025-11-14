using System.Windows.Input;


namespace ExercisesApp.ViewModels;


public class Exercise1ViewModel : BaseViewModel
{
    private string _input = string.Empty;
    public string Input
    {
        get => _input;
        set => SetProperty(ref _input, value);
    }


    private string _result = string.Empty;
    public string Result
    {
        get => _result;
        set => SetProperty(ref _result, value);
    }


    private string _error = string.Empty;
    public string Error
    {
        get => _error;
        set => SetProperty(ref _error, value);
    }


    public ICommand CheckPrimeCommand { get; }


    public Exercise1ViewModel()
    {
        CheckPrimeCommand = new Command(CheckPrime);
    }


    private void CheckPrime()
    {
        Error = string.Empty;
        Result = string.Empty;

        if (!int.TryParse(Input?.Trim(), out var n))
        {
            Error = "Please enter a valid integer (e.g., 7).";
            return;
        }

        if (n < 2)
        {
            Result = $"{n} is NOT prime.";
            return;
        }

        if (n % 2 == 0)
        {
            Result = n == 2 ? "2 is prime." : $"{n} is NOT prime.";
            return;
        }

        var limit = (int)Math.Sqrt(n);
        for (int i = 3; i <= limit; i += 2)
        {
            if (n % i == 0)
            {
                Result = $"{n} is NOT prime.";
                return;
            }
        }
        Result = $"{n} is prime.";
    }
}