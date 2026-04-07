using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelegramBotMenu
{
    internal class Record
    {
        public string Phone_Number { get;  set; }// Телефон
        public string FIO { get;  set; }// ФИО
        public string School { get;  set; }// школа
        public string Class { get;  set; }// класс
        public string Time { get;  set; }// время занятий
        public string DayOfClasses { get;  set; }// день занятий
        public string Direction { get;  set; }// направление
        public string Filial { get;  set; }// филиал
        public string Group { get; set; }// группа

        public Dictionary<string, string> SubmenuDataOutput; 
        public Record()
        {
            this.SubmenuDataOutput = new Dictionary<string, string>();

        }
    }
}
