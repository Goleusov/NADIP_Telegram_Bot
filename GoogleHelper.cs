using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Sheets.v4;
using Google.Apis.Auth;
using Google.Apis.Util.Store;
using Google.Apis.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Newtonsoft.Json;
namespace TelegramBotMenu
{
    internal class GoogleHelper
    {
       // private readonly string token;
        private readonly string sheetFileName;//имя таблицы
        private DriveService driveService;
        private SheetsService sheetService;
        private Google.Apis.Auth.OAuth2.ServiceAccountCredential credentials;
        private string sheetFileId;
        public string sheetName;
        private int numberOfSeats;// количество мест
        public List<AvailableRecord> records ;// список записей
        IList<IList<object>> res;// гугл таблица
        public string ApplicationName { get; private set; } = "LearningTelegramBot";
        public string cellNumber { get; set; }

        public string[] Scopes { get; private set; } = new string[] {
            DriveService.Scope.Drive,
            SheetsService.Scope.Spreadsheets
        };

        public GoogleHelper(string sheetFileName)
        {
            this.sheetFileName = sheetFileName;
        }


       
     
        internal int SearchForNumberOfSeats(IList<IList<object>> result, Record rec)
        {
            for (int i = 0; i < result.Count; i++)
            {
                if (result[i].Count != 0 && ((string)result[i][0]).ToLower() == "количество мест в группе")
                {
                    if (rec.Filial == "Бердск" && rec.Direction == "графический дизайн")
                        return 12;
                    return Convert.ToInt32(result[i][1]);
                }
            }
            return 0;
        }


        internal bool DeleteRecordTable(int [] rowCol)
        {
            if (Start(sheetName).Result)
            {
                var range = this.sheetName + "!R" + rowCol[0] + "C" + rowCol[1] + ":R" + rowCol[0] + "C" + (rowCol[1] + 3);

                cellNumber = rowCol[0] + " " + rowCol[1];

                var values = new List<List<object>> { new List<object> { "", "", "" ,""} };

                var request = this.sheetService.Spreadsheets.Values.Update(
                    new Google.Apis.Sheets.v4.Data.ValueRange { Values = new List<IList<object>>(values) },
                    spreadsheetId: this.sheetFileId,
                    range: range
                    );
                request.ValueInputOption =
                            SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

                var responce = request.Execute();
                return true;
            }
            return false;
        }

        //сбор информации о доступном времени занятий
        internal void CollectionOfInformation(Record rec_of_num_of_seats)
        {
            numberOfSeats = SearchForNumberOfSeats(res, rec_of_num_of_seats);

            if (numberOfSeats != 0)
            {
                string timeRecord = null;// время записи
                string dayClasses = null;// день занятий
                int numStrDay = 0;// номер строки, где находится день
                for (int i = 0; i < res.Count; i++)
                {
                    if (res[i].Count != 0 && ((string)res[i][0]).ToLower() == "день")
                    {
                        numStrDay = i;
                        break;
                    }
                }

                // тут мы знаем номер строки, где указывается день занятий

                if (numStrDay != 0)
                {
                    for (int i = 0; i < res[numStrDay].Count; i++)// цикл прохождения по строке дней
                    {
                        if (res[numStrDay].Count != 0 && ((string)res[numStrDay][i]).ToLower() == "день")// нашли день, опускаемся в глубь
                        {
                            dayClasses = (string)res[numStrDay][i+1];// запомнили день занятия
                            for (int j = numStrDay+1; j < res.Count; j++)// цикл для спуска в глубь
                            {
                                if (res[j].Count != 0 && res[j].Count > i && ((string)res[j][i]).ToLower() == "направление" &&
                                    ((string)res[j][i + 1]).ToLower() == rec_of_num_of_seats.Direction)// проверка нужного направления
                                {
                                    for (int k = j + 1; k < res.Count; k++)
                                    {
                                        //if(res[k].Count > i)
                                        if (res[k].Count>i && ((string)res[k][i]).ToLower() == "направление")// проверка на встречу другого направления и и остановки запоминания времени
                                        {
                                            break;
                                        }

                                        if (res[k].Count > i && ((string)res[k][i]).ToLower() == "время")
                                        {
                                            timeRecord = (string)res[k][i + 1];
                                            int remainingSeats = numberOfSeats;// переменная оставшихся мест
                                            for (int t = k + 1; t < k + numberOfSeats + 1 && t  < res.Count; t++)// цикл проверки свободных мест в группе (времени)
                                            {
                                                if (res[t].Count > i && (string)res[t][i] != "" && (string)res[t][i + 1] != "" && (string)res[t][i + 2] != "")
                                                    remainingSeats--;

                                            }
                                            if (remainingSeats > 0)
                                            {
                                                AvailableRecord record = new(timeRecord: timeRecord, numberOfSeats: remainingSeats, dayOfClasses: dayClasses);
                                                if(Check_duplicate_group(record))
                                                    records.Add(record);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        bool Check_duplicate_group(AvailableRecord record)// true - нет дубликатов, false - есть
        {
            foreach(var x in records)
            {
                if (record.TimeRecord == x.TimeRecord && record.Direction == x.Direction && record.DayOfClasses == x.DayOfClasses)
                    return false;
            }
            return true;
        }

        internal bool InformationOutput(Record rec)
        {
            records = new List<AvailableRecord>();
            CollectionOfInformation(rec);
            bool EmptyPlaces = false;
            foreach (var x in records)
            {
                if (x.NumberOfSeats > 0)
                {
                    EmptyPlaces = true;
                }
            }

            return EmptyPlaces;

           
        }

        internal int[] FindingPlaceTable(Record record)// поиск ячейки, куда будет произодиться запись
        {
            int[] RowCol = new int[2] { 0, 0 };
            if (numberOfSeats != 0)
            {
                string timeRecord = record.Time;// время записи
                string dayClasses = record.DayOfClasses;// день занятий
                string direction = record.Direction;// день занятий
                int numStrDay = 0;// номер строки, где находится день
                for (int i = 0; i < res.Count; i++)
                {
                    if (res[i].Count != 0 && ((string)res[i][0]).ToLower() == "день")
                    {
                        numStrDay = i;
                        break;
                    }
                }

                if (numStrDay != 0)
                {
                    for (int i = 0; i < res[numStrDay].Count; i++)// цикл прохождения по строке дней
                    {
                        if (res[numStrDay].Count >= i && ((string)res[numStrDay][i]).ToLower() == "день" && ((string)res[numStrDay][i + 1]).ToLower() == dayClasses.ToLower())// нашли день, опускаемся в глубь
                        {
                            for (int j = numStrDay + 1; j < res.Count; j++)// цикл для спуска в глубь по строкам ( j - номер строки для поиска направления)
                            {
                                if (res[j].Count != 0 && res[j].Count > i && ((string)res[j][i]).ToLower() == "направление" &&
                                    ((string)res[j][i + 1]).ToLower() == direction)// проверка нужного направления
                                {
                                    for (int k = j + 1; k < res.Count; k++)
                                    {
                                        if (res[k].Count > i && ((string)res[k][i]).ToLower() == "направление")// проверка на встречу другого направления и и остановки запоминания времени
                                        {
                                            break;
                                        }

                                        if (res[k].Count > i && ((string)res[k][i]).ToLower() == "время" && ((string)res[k][i + 1]).ToLower() == timeRecord)
                                        {
                                            int remainingSeats = numberOfSeats;// переменная оставшихся мест
                                            for (int t = k + 1; t < k + numberOfSeats + 1; t++)// цикл проверки свободных мест в группе (времени)
                                            {

                                                if (t >= res.Count)
                                                {
                                                    RowCol[0] = t + 1;
                                                    RowCol[1] = i + 1;
                                                    return RowCol;
                                                }

                                                if (res[t].Count > i && (string)res[t][i] != "" && (string)res[t][i + 1] != "" && (string)res[t][i + 2] != "")
                                                {
                                                    remainingSeats--;
                                                }
                                                else
                                                {
                                                    RowCol[0] = t + 1;
                                                    RowCol[1] = i + 1;
                                                    return RowCol;
                                                }
                                            }

                                            //if (remainingSeats == 0)
                                            //{
                                            //    return RowCol;
                                            //}
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return RowCol;

        }

        internal bool MakeRecordTable(Record record)
        {
            int [] rowCol = FindingPlaceTable(record);
            if (rowCol[0] == 0 && rowCol[1] == 0)
            {
                return false;
            }
            else
            {
                var range = this.sheetName + "!R" + rowCol[0] + "C" + rowCol[1] + ":R" + rowCol[0] + "C" + (rowCol[1] + 3);

                cellNumber = rowCol[0] + " " + rowCol[1];

                var values = new List<List<object>> { new List<object> { record.FIO, record.School, record.Class,record.Phone_Number } };

                var request = this.sheetService.Spreadsheets.Values.Update(
                    new Google.Apis.Sheets.v4.Data.ValueRange { Values = new List<IList<object>>(values) },
                    spreadsheetId: this.sheetFileId,
                    range: range
                    );
                request.ValueInputOption =
                    SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

                var responce = request.Execute();
                return true;
            }
        }

        internal bool EditRecordTable(Record record,int [] rowCol)
        {
                var range = this.sheetName + "!R" + rowCol[0] + "C" + rowCol[1] + ":R" + rowCol[0] + "C" + (rowCol[1] + 3);

                cellNumber = rowCol[0] + " " + rowCol[1];

                var values = new List<List<object>> { new List<object> { record.FIO, record.School, record.Class,record.Phone_Number } };

                var request = this.sheetService.Spreadsheets.Values.Update(
                    new Google.Apis.Sheets.v4.Data.ValueRange { Values = new List<IList<object>>(values) },
                    spreadsheetId: this.sheetFileId,
                    range: range
                    );
                request.ValueInputOption =
                    SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

                var responce = request.Execute();
                return true;
        }

        internal bool DeleteRecord(string sheetName, int[] rowCol)
        {
            var range = sheetName + "!R" + rowCol[0] + "C" + rowCol[1] + ":R" + rowCol[0] + "C" + (rowCol[1] + 3);

            cellNumber = rowCol[0] + " " + rowCol[1];

            var values = new List<List<object>> { new List<object> { "", "", "","" } };

            var request = this.sheetService.Spreadsheets.Values.Update(
                new Google.Apis.Sheets.v4.Data.ValueRange { Values = new List<IList<object>>(values) },
                spreadsheetId: this.sheetFileId,
                range: range
                );
            request.ValueInputOption =
                SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

            var responce = request.Execute();
            return true;
        }

        internal bool DeleteRecord(int[] rowCol)
        {
            var range = sheetName + "!R" + rowCol[0] + "C" + rowCol[1] + ":R" + rowCol[0] + "C" + (rowCol[1] + 3);

            cellNumber = rowCol[0] + " " + rowCol[1];

            var values = new List<List<object>> { new List<object> { "", "", "","" } };

            var request = this.sheetService.Spreadsheets.Values.Update(
                new Google.Apis.Sheets.v4.Data.ValueRange { Values = new List<IList<object>>(values) },
                spreadsheetId: this.sheetFileId,
                range: range
                );
            request.ValueInputOption =
                SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

            var responce = request.Execute();
            return true;
        }

        internal bool Get(string cellName1, string cellName2)
        {
            var range = this.sheetName + "!" + cellName1 + ":" + cellName2;
            var request = this.sheetService.Spreadsheets.Values.Get(
               spreadsheetId: this.sheetFileId,
               range: range
               );

            var responce = request.Execute();
            res = (IList<IList<object>>)responce.Values;

            if (res!=null && res.Count > 0)
                return true;
            else
                return false;
        }

        internal async Task<bool> Start(string filial)
        {
            string googleJsonPath = Path.Combine(Environment.CurrentDirectory, "google_bot.json");

            using (var strm = new FileStream(googleJsonPath, FileMode.Open, FileAccess.Read))
            {
                this.credentials = GoogleCredential.FromStream(strm).CreateScoped(this.Scopes).UnderlyingCredential as ServiceAccountCredential;
            }

            this.driveService = new DriveService(new Google.Apis.Services.BaseClientService.Initializer
            {
                HttpClientInitializer = this.credentials,
                ApplicationName = ApplicationName
            });
            this.sheetService = new SheetsService(new Google.Apis.Services.BaseClientService.Initializer
            {
                HttpClientInitializer = this.credentials,
                ApplicationName = ApplicationName
            });

            var request = this.driveService.Files.List();
            var responce = request.Execute();

            foreach (var file in responce.Files)
            {
                if (file.Name == this.sheetFileName)
                {
                    this.sheetFileId = file.Id;
                    break;
                }
            }

            if (!string.IsNullOrEmpty(this.sheetFileId))
            {
                var sheetRequest = this.sheetService.Spreadsheets.Get(this.sheetFileId);
                var sheetResponce = sheetRequest.Execute();

                foreach (var x in sheetResponce.Sheets)
                {
                    if (x.Properties.Title == filial)
                    {
                        this.sheetName = x.Properties.Title;
                    }
                }
                return true;
            }
            return false;
        }
    }
}
