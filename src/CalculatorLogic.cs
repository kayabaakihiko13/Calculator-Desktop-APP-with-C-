using System;
using System.Security.Cryptography.X509Certificates;
namespace Kalkulator
{
    public class CalculatorLogic
    {
        private float _firstOperand = 0f;
        private float _secondOperand = 0f;
        private string _operator = "";
        private bool _isNewInput = true;

        public string CurrentDisplay { get; private set; } = "0";
        public string Expression { get; private set; } = "";

        // create function input digit

        public void InputDigit(string digit)
        {
            if (_isNewInput)
            {
                CurrentDisplay = digit;
                _isNewInput = false;
            }
            else
            {
                if(CurrentDisplay == "0" && digit != ".")
                    CurrentDisplay = digit;
                else if (digit == "." && CurrentDisplay.Contains("."))
                    return ;
                else
                    CurrentDisplay += digit;
            }
        }

        // setup Operator
        public void SetOperator(string op)
        {
            _firstOperand = float.Parse(CurrentDisplay);
            _operator = op;
            Expression = $"{FormatNumber(_firstOperand)} {op}";
            _isNewInput = true;
        }

        public void Calculate()
        {
            if (_operator == "") return ;
            _secondOperand = float.Parse(CurrentDisplay);
            Expression = $"{FormatNumber(_firstOperand)} {_operator} {FormatNumber(_secondOperand)} =";
            float result = _operator switch
            {
                "+" => _firstOperand + _secondOperand,
                "−" => _firstOperand - _secondOperand,
                "×" => _firstOperand * _secondOperand,
                "÷" => _secondOperand != 0
                        ? _firstOperand / _secondOperand
                        : throw new DivideByZeroException(),
                _ => _firstOperand
            };
            CurrentDisplay = FormatNumber(result);
            _operator = "";
            _isNewInput = true;
        }

        public void ToggleSign()
        {
            if(CurrentDisplay != "0")
            {
                if (CurrentDisplay.StartsWith("-"))
                    CurrentDisplay = CurrentDisplay.Substring(1);
                else
                    CurrentDisplay  = "-" + CurrentDisplay;
            }
        }

        // fungi untuk formation percengt
        public void Percentange()
        {
            float val = float.Parse(CurrentDisplay) /100;
            CurrentDisplay = FormatNumber(val);
        }
        public void BackSpace()
        {
            if (!_isNewInput && CurrentDisplay.Length > 1)
                CurrentDisplay = CurrentDisplay.Substring(0, CurrentDisplay.Length - 1);
            else
                CurrentDisplay = "0";
        }

        public void Clear()
        {
            CurrentDisplay = "0";
            Expression = "";
            _operator = "";
            _firstOperand = 0;
            _secondOperand = 0;
            _isNewInput = true;
        }
        // untuk format numberic
        private string FormatNumber(double number)
        {
            // Hapus trailing zeros
            return number % 1 == 0
                ? ((long)number).ToString()
                : number.ToString("0.00");
        }
    
    }
    

}