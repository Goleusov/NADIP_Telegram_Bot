using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelegramBotMenu
{
    internal class AvailableRecord
    {

        public string TimeRecord { get; private set; }// время записи
        public int NumberOfSeats { get; private set; }// количество мест
        public string DayOfClasses { get; private set; }// день занятий
        public string Direction { get; private set; }// направление
        public AvailableRecord(string timeRecord, int numberOfSeats, string dayOfClasses)
        {
            this.TimeRecord = timeRecord;
            this.NumberOfSeats = numberOfSeats;
            this.DayOfClasses = dayOfClasses;
        }

        public AvailableRecord(string timeRecord, int numberOfSeats, string dayOfClasses, string direction)
        {
            this.TimeRecord = timeRecord;
            this.NumberOfSeats = numberOfSeats;
            this.DayOfClasses = dayOfClasses;
            this.Direction = direction;
        }


    }
}
