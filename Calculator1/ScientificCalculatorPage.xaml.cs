using Microsoft.Maui.Controls;
using System;
using static System.Math; 

namespace Calculator1
{
    public partial class ScientificCalculatorPage : ContentPage
    {
        private double _firstOperand = 0;
        private string _operator = string.Empty;
        private bool _isOperatorClicked = false;

        public ScientificCalculatorPage()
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

        

        private void CalculateResult()
        {
            if (string.IsNullOrEmpty(_operator)) return;

            if (!double.TryParse(ResultLabel.Text, out double secondOperand))
            {
                ShowError("Geçersiz Sayı Girişi");
                return;
            }

            double result = 0;

            try
            {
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
                        if (secondOperand == 0) throw new DivideByZeroException("Sıfıra Bölme Hatası");
                        result = _firstOperand / secondOperand;
                        break;
                    case "xʸ": 
                        result = Pow(_firstOperand, secondOperand);
                        break;
                    case "mod": 
                        result = _firstOperand % secondOperand;
                        break;
                    default:
                        return;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return;
            }

            ResultLabel.Text = result.ToString("G15");
            _firstOperand = result;
        }

        
        private void UnaryFunction_Clicked(object sender, EventArgs e)
        {
            if (!double.TryParse(ResultLabel.Text, out double value))
            {
                ShowError("Geçersiz Sayı Girişi");
                return;
            }

            Button button = sender as Button;
            string function = button.Text;
            double result = 0;
            bool isAngleInDegrees = true; 

            try
            {
                switch (function)
                {
                    
                    case "x²": 
                        result = Pow(value, 2);
                        break;
                    case "√x": 
                        if (value < 0) throw new ArgumentException("Negatif sayının karekökü alınamaz.");
                        result = Sqrt(value);
                        break;
                    case "log": 
                        if (value <= 0) throw new ArgumentException("Logaritma için pozitif sayı giriniz.");
                        result = Log10(value);
                        break;
                    case "ln": 
                        if (value <= 0) throw new ArgumentException("Doğal logaritma için pozitif sayı giriniz.");
                        result = Log(value);
                        break;
                    case "exp": 
                        result = Exp(value);
                        break;
                    case "1/x": 
                        if (value == 0) throw new DivideByZeroException("Sıfıra bölme hatası.");
                        result = 1 / value;
                        break;
                    case "|x|": 
                        result = Abs(value);
                        break;
                    case "+/-": 
                        result = -value;
                        break;

                    
                    case "π":
                        result = PI;
                        break;
                    case "e":
                        result = E;
                        break;

                    
                    case "sin":
                        
                        if (isAngleInDegrees) value = value * PI / 180;
                        result = Sin(value);
                        break;
                    case "cos":
                        if (isAngleInDegrees) value = value * PI / 180;
                        result = Cos(value);
                        break;
                    case "tan":
                        if (isAngleInDegrees) value = value * PI / 180;
                        result = Tan(value);
                        break;
                    default:
                        return;
                }

                ResultLabel.Text = result.ToString("G15");
                _isOperatorClicked = true;
                _firstOperand = result;

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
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