//Цифровий лічильник — це змінна з обмеженим діапазоном.
//Значення якої скидається, коли її ціле значення досягає певного максимуму
//(наприклад, k приймає значення в діапазоні від 0..100).
//Як приклад такого лічильника можна навести цифрові годинники, лічильник кілометражу.
//Опишіть клас такого лічильника.
//Забезпечте можливість встановлення максимального та мінімального значень,
//збільшення лічильника на 1, повернення поточного значення.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW4
{
    public class DigitalCounter
    {
        private int MinValue;
        private int MaxValue;
        private int CurrentValue;

        public DigitalCounter(int min, int max, int start)
        {
            MinValue = min; 
            MaxValue = max;

            if (start < MinValue || start > MaxValue)
                CurrentValue = MinValue;
            else
                CurrentValue = start;
        }

        public void SetRange(int min , int max)
        {
            MinValue = min;
            MaxValue = max;

            if (CurrentValue < MinValue) CurrentValue = MinValue;
            if (CurrentValue > MaxValue) CurrentValue = MaxValue;
        }

        public void Increase()
        {
            CurrentValue++;
            if (CurrentValue > MaxValue) CurrentValue = MinValue;

        }
        public int GetValue()
        {
            return CurrentValue;
        }
    }
}
