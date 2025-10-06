namespace Zadanie1;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();
    }

    // Синхронизация возраста
    private void OnAgeChanged(object sender, ValueChangedEventArgs e)
    {
        if (sender == AgeSlider)
            AgeStepper.Value = e.NewValue;
        else if (sender == AgeStepper)
            AgeSlider.Value = e.NewValue;

        AgeLabel.Text = $"Возраст: {Convert.ToInt32(e.NewValue)}";
    }
    
    // Изменение цвета телефона
    private void OnPhoneTextChanged(object sender, TextChangedEventArgs e)
    {
        if (PhoneEntry.Text?.Length == 11)
            PhoneEntry.TextColor = Colors.Green;
        else
            PhoneEntry.TextColor = Colors.Red;
    }
    
    // Активация кнопки только при согласии
    private void OnAgreementToggled(object sender, ToggledEventArgs e)
    {
        SubmitButton.IsEnabled = e.Value;
    }
    
}