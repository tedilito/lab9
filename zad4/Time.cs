using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad4
{
    internal class Time
    {

        private int hours;
        private int minutes;
        private int seconds;


        public void SetTime(int hours, int minutes, int seconds)
        {
            if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59 || seconds < 0 || seconds > 59)
            {
                throw new Exception("Invalid time");
            }
            this.hours = hours;
            this.minutes = minutes;
            this.seconds = seconds;
        }




    }
}
