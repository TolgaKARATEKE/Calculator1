using Microsoft.Maui.Controls;
using System;


namespace Calculator1
{
    public partial class StandardCalculatorPage : ContentPage
    {
        private double _firstOperand = 0;
        private string _operator = string.Empty;
        private bool _isOperatorClicked = false;

        public StandardCalculatorPage()
        {
            InitializeComponent();
            ResultLabel.Text = "0";
        }

        private void Number_Clicked(object sender, EventArgs e)
        {
            Button button = sender as Button;
            string number = button.Text;

            if (ResultLabel.Text == "0" || _isOperatorClicked)
            {
                ResultLabel.Text = number;
                _isOperatorClicked = false;
            }
            else
            {
                ResultLabel.Text += number;
            }
        }

        private void Decimal_Clicked(object sender, EventArgs e)
        {
            if (_isOperatorClicked)
            {
                ResultLabel.Text = "0.";
                _isOperatorClicked = false;
            }
            else if (!ResultLabel.Text.Contains("."))
            {
                ResultLabel.Text += ".";
            }
        }

        private void Operator_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_operator))
            {
                CalculateResult(); 
            }

            Button button = sender as Button;
            _operator = button.Text;

            if (double.TryParse(ResultLabel.Text, out _firstOperand))
            {
                _isOperatorClicked = true;
            }
        }

        private void Equals_Clicked(object sender, EventArgs e)
        {
            CalculateResult();
            _operator = string.Empty;
            _isOperatorClicked = true;
        }

        private void C_Clicked(object sender, EventArgs e)
        {
            ResultLabel.Text = "0";
            _firstOperand = 0;
            _operator = string.Empty;
            _isOperatorClicked = false;
        }

        private void Percent_Clicked(object sender, EventArgs e)
        {
            if (double.TryParse(ResultLabel.Text, out double value))
            {
                value = value / 100.0;
                ResultLabel.Text = value.ToString("G15");
                _firstOperand = value;
            }
        }

        
        private void CalculateResult()
        {
            if (string.IsNullOrEmpty(_operator)) return;

            if (!double.TryParse(ResultLabel.Text, out double secondOperand))
            {
                ShowError("Geçersiz Sayı Girişi");
                return;
            }

            double result = 0;

            switch (_operator)
            {
                case "+":
                    result = _firstOperand + secondOperand;
                    break;
                case "-":
                    result = _firstOperand - secondOperand;
                    break;
                case "x":
                    result = _firstOperand * secondOperand;
                    break;
                case "÷": 
                    if (secondOperand == 0)
                    {
                        ShowError("Sıfıra Bölme Hatası");
                        return;
                    }
                    result = _firstOperand / secondOperand;
                    break;
            }

            ResultLabel.Text = result.ToString("G15");
            _firstOperand = result;
        }

        
        private async void ShowError(string message)
        {
            ResultLabel.Text = "Hata";
            _firstOperand = 0;
            _operator = string.Empty;
            _isOperatorClicked = true;

            
            await DisplayAlert("Hata", message, "Tamam");
        }
    }
}