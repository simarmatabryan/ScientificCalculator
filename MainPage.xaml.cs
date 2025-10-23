using System;
using Microsoft.Maui.Controls;

namespace ScientificCalculator
{
    public partial class MainPage : ContentPage
    {
        double firstNumber = 0;
        string operatorUsed = "";
        bool isNewEntry = true;

        public MainPage()
        {
            InitializeComponent();
        }

        void OnNumberClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            string number = button.Text;

            if (isNewEntry || ResultLabel.Text == "0")
            {
                ResultLabel.Text = number;
                isNewEntry = false;
            }
            else
            {
                ResultLabel.Text += number;
            }
        }

        void OnOperatorClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            operatorUsed = button.Text;
            if (double.TryParse(ResultLabel.Text, out double val))
                firstNumber = val;
            isNewEntry = true;
        }

        void OnEqualClicked(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(ResultLabel.Text, out double secondNumber))
                {
                    ResultLabel.Text = "Error";
                    return;
                }

                double result = 0;
                switch (operatorUsed)
                {
                    case "+": result = firstNumber + secondNumber; break;
                    case "-": result = firstNumber - secondNumber; break;
                    case "×": result = firstNumber * secondNumber; break;
                    case "÷": result = secondNumber != 0 ? firstNumber / secondNumber : double.NaN; break;
                    default:
                        // no operator, just show current
                        result = secondNumber;
                        break;
                }

                ResultLabel.Text = result.ToString();
                isNewEntry = true;
            }
            catch
            {
                ResultLabel.Text = "Error";
            }
        }

        void OnFunctionClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            string func = button.Text;
            double value = 0;
            if (!double.TryParse(ResultLabel.Text, out value))
            {
                // if user pressed π, override
                if (func == "π")
                {
                    ResultLabel.Text = Math.PI.ToString();
                    isNewEntry = true;
                    return;
                }
                ResultLabel.Text = "Error";
                return;
            }

            double result = value;
            switch (func)
            {
                case "√": result = Math.Sqrt(value); break;
                case "x²": result = Math.Pow(value, 2); break;
                case "sin": result = Math.Sin(value * Math.PI / 180); break;
                case "cos": result = Math.Cos(value * Math.PI / 180); break;
                case "tan": result = Math.Tan(value * Math.PI / 180); break;
                case "π": result = Math.PI; break;
            }

            ResultLabel.Text = result.ToString();
            isNewEntry = true;
        }

        void OnClearClicked(object sender, EventArgs e)
        {
            ResultLabel.Text = "0";
            firstNumber = 0;
            operatorUsed = "";
            isNewEntry = true;
        }
    }
}
