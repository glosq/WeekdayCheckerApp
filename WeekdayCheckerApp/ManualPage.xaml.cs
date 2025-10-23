namespace WeekdayCheckerApp;

public partial class ManualPage : ContentPage
{
    public ManualPage()
    {
        InitializeComponent();
    }

    // при изменении выбора очищаем результат
    private void OnInputChanged(object sender, CheckedChangedEventArgs e)
    {
        ResultEntry.Text = string.Empty;
    }

    // расчёт по нажатию кнопки
    private void OnCalculateClicked(object sender, EventArgs e)
    {
        string selectedDay = "";

        // определяем какая кнопка выбрана
        if (MonBtn.IsChecked) selectedDay = "Понедельник";
        else if (TueBtn.IsChecked) selectedDay = "Вторник";
        else if (WedBtn.IsChecked) selectedDay = "Среда";
        else if (ThuBtn.IsChecked) selectedDay = "Четверг";
        else if (FriBtn.IsChecked) selectedDay = "Пятница";
        else if (SatBtn.IsChecked) selectedDay = "Суббота";
        else if (SunBtn.IsChecked) selectedDay = "Воскресенье";
        else
        {
            ResultEntry.Text = "Выберите день!";
            return;
        }

        bool isWeekend = (selectedDay == "Суббота" || selectedDay == "Воскресенье");
        ResultEntry.Text = isWeekend ? "Выходной" : "Рабочий день";
    }
}