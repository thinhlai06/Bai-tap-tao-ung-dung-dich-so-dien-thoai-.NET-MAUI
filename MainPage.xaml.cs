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
            translatedNumber = PhonewordTranslator.ToNumber(enteredNumber);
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
        async void OnCall(object sender, System.EventArgs e)
        {
            if(await this.DisplayAlertAsync("Dial a Number", "Would you like to call" + translatedNumber + "?", "Yes", "No"))
            {
                try
                {
                    if (PhoneDialer.Default.IsSupported && !string.IsNullOrWhiteSpace(translatedNumber))
                        PhoneDialer.Default.Open(translatedNumber);
                }
                catch(ArgumentNullException anEx)
                {                    
                    await this.DisplayAlertAsync("Unable to dial", "Phone number was not valid.", "OK");
                }                
                catch (Exception ex)
                {
                    await this.DisplayAlertAsync("Unable to dial", "Phone dialing failed: " , "OK");
                }                
            }
        }

    }
}
