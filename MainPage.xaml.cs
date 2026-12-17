namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        string? translatedNumber;
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private void OnTranslate(object sender, EventArgs e)
        {
            string enteredNumber = PhoneNumberText.Text;
            translatedNumber = PhoneNumberText.Text.ToNumber(enteredNumber);
            if (!string.IsNullOrEmpty(translatedNumber))
            {
                CallButton.IsEnabled = true;
                CallButton.Text = "Call " + translatedNumber;
            }
            else
            {
                CallButton.IsEnabled = false;
                CallButton.Text = "Call";
            }
        }

    }
}
