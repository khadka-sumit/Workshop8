namespace Workshop_8.Components.Pages
{
    public partial class Calculator
    {
        double num1;
        double num2;
        string result = "";

        void Add()
        {
            result = (num1 + num2).ToString();
        }

        void Subtract()
        {
            result = (num1 - num2).ToString();
        }

        void Multiply()
        {
            result = (num1 * num2).ToString();
        }

        void Divide()
        {
            if (num2 == 0)
                result = "Cannot divide by zero";
            else
                result = (num1 / num2).ToString();
        }
    }
}