namespace Сalculator_Charp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Калькулятор");

            bool continueCalculating = true;
            while (continueCalculating)
            {
                try
                {
                    Console.Write("\nВведите первое число: ");
                    double num1 = GetValidNumber();

                    Console.Write("Введите оператор (+, -, *, /, %): ");
                    char operation = GetValidOperator();

                    Console.Write("Введите второе число: ");
                    double num2 = GetValidNumber();

                    double result = Calculate(num1, num2, operation);

                    Console.WriteLine($"\nРезультат: {num1} {operation} {num2} = {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

                Console.Write("\nПродолжить вычисления? (да/нет): ");
                string response = Console.ReadLine();
                continueCalculating = CheckContinueResponse(response);
            }

            Console.WriteLine("\nСпасибо за использование калькулятора!");
        }
     
        
        
        
        static bool CheckContinueResponse(string response)
        {
            if (string.IsNullOrWhiteSpace(response))
                return false;

            string lowerResponse = response.ToLower();



            // Поддерживаем различные варианты написания "да"
            if (lowerResponse == "да" || lowerResponse == "д" || lowerResponse == "yes" || lowerResponse == "y")
                return true;

            // Поддерживаем различные варианты написания "нет"  
            if (lowerResponse == "нет" || lowerResponse == "н" || lowerResponse == "no" || lowerResponse == "n")
                return false;

            Console.Write("Неверный ответ! Введите 'да' или 'нет': ");
            string newResponse = Console.ReadLine();
            return CheckContinueResponse(newResponse);
        }





        static double GetValidNumber()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (double.TryParse(input, out double number))
                {
                    return number;
                }
                Console.Write("Неверный формат числа! Попробуйте снова: ");
            }
        }
        static char GetValidOperator()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input) && "+-*/%".Contains(input[0]))
                {
                    return input[0];
                }
                Console.Write("Неверный оператор! Используйте +, -, *, /, %: ");
            }
        }
      
        
        
        
        
        
        
        
        static double Calculate(double num1, double num2, char operation)
        {
            double result;

            switch (operation)
            {
                case '+':
                    result = num1 + num2;
                    break;

                case '-':
                    result = num1 - num2;
                    break;

                case '*':
                    result = num1 * num2;
                    break;

                case '/':
                    if (num2 == 0)
                    {
                        throw new DivideByZeroException("Деление на ноль невозможно!");
                    }
                    result = num1 / num2;
                    break;

                case '%':
                    if (num2 == 0)
                    {
                        throw new DivideByZeroException("Деление на ноль невозможно для операции остатка!");
                    }
                    result = num1 % num2;
                    break;

                default:
                    throw new InvalidOperationException($"Неизвестный оператор: {operation}. Используйте +, -, *, /, %");
            }

            return result;
        }
    }
}