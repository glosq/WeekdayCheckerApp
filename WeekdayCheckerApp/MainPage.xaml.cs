namespace WeekdayCheckerApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // обработчик изменения выбора дня недели
    private void OnDayChanged(object sender, CheckedChangedEventArgs e)
    {
        // получение выбранной радиокнопки
        var radioButton = sender as RadioButton;

        // если кнопка выбрана
        if (e.Value && radioButton != null)
        {
            string day = radioButton.Content.ToString();

            // определяем выходной ли день
            bool isWeekend = (day == "Суббота" || day == "Воскресенье");

            // результат
            ResultEntry.Text = isWeekend ? "Выходной" : "Рабочий день";
        }
    }
}