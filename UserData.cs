using Telegram.Bot.Types;

namespace TelegramBotMenu
{
    internal class UserData
    {
        public Record User_Record;
      // public EditData editData;
        public GoogleHelper Helper;
        public bool IsEdit { get; set; }
        public string State { get; set; }
        public int Countdown { get; set; }

        public UserData()
        {
            IsEdit = false;
            Countdown = 0;
            User_Record = new Record();
         //   editData = new EditData();
            Helper = new GoogleHelper(TelegramBotMenu.Properties.Resources.SheetFileName);
        }

        public bool WorkWithRecord(long user_id)
        {
            if (IsEdit)
            {
                string table_info = SQL.GetTable_info(user_id);
                string[] tableText = table_info.Split(new char[] { ' ' });
                string sheetName = tableText[0];
                int[] rowCol = new int[2] { Convert.ToInt32(tableText[1]), Convert.ToInt32(tableText[2]) };
                string[] groupText = SQL.GetGroup(user_id).Split(new char[] { ' ' });
                string direction = tableText[3];
                if (User_Record.DayOfClasses == groupText[0] && User_Record.Time == groupText[1] && sheetName == User_Record.Filial && direction==User_Record.Direction)
                {
                    if (Helper.EditRecordTable(User_Record, rowCol))
                    {
                        if (SQL.RegisterUser(user_id, table_info, User_Record))
                        {
                            return true;
                        }
                        else
                        {
                            Helper.DeleteRecord(rowCol);
                            return false;
                        }
                    }
                }
                else
                {
                    if (Helper.Get(cellName1: "A1", cellName2: "AZ300"))
                    {
                        if (Helper.MakeRecordTable(User_Record))
                        {
                            table_info = Helper.sheetName + " " + Helper.cellNumber;
                            if (SQL.RegisterUser(user_id, table_info, User_Record))
                            {
                                Helper.DeleteRecord(sheetName, rowCol);
                                return true;
                            }
                            return false;
                        }
                    }
                }
            }

            else
            {
                if (Helper.Get(cellName1: "A1", cellName2: "AZ300"))
                {
                    int[] rowCol = Helper.FindingPlaceTable(User_Record);
                    string table_info = Helper.sheetName + " " + rowCol[0] + " " + rowCol[1];
                    if (SQL.RegisterUser(user_id, table_info, User_Record))
                    {
                        if (Helper.MakeRecordTable(User_Record))
                        {
                            return true;
                        }
                        else
                        {
                            SQL.DeleteUser(user_id);
                            return false;
                        }
                    }

                }
            }
            return false;

        }

        public void MakeRecordTimeAndDay(int num_group, long user_id)
        {
            this.State = "inputFIO";

            // проерка на выбор своей группы в редактировании записи
            if (IsEdit)
            {
                string[] groupText = SQL.GetGroup(user_id).Split(new char[] { ' ' });
                if (num_group >= Helper.records.Count || Helper.records[num_group].DayOfClasses == groupText[0] && Helper.records[num_group].TimeRecord == groupText[1])
                {
                    User_Record.DayOfClasses = groupText[0];
                    User_Record.Time = groupText[1];
                    return;
                }
            }
            User_Record.DayOfClasses = Helper.records[num_group].DayOfClasses;
            User_Record.Time = Helper.records[num_group].TimeRecord;
        }

        public bool DeleteRecord(long user_id)
        {
            string table_info = SQL.GetTable_info(user_id);
            string[] textArray = table_info.Split(new char[] { ' ' });
            Helper.sheetName = textArray[0];
            int[] rowCol = { Convert.ToInt32(textArray[1]), Convert.ToInt32(textArray[2]) };

            if (SQL.DeleteUser(user_id))
            {
                Helper.DeleteRecordTable(rowCol);
                return true;
            }
            return false;

        }
        public bool InformationOutput()
        {
            if (Helper.Start(filial: User_Record.Filial).Result)
            {
                if (Helper.Get(cellName1: "A1", cellName2: "AZ300"))
                {
                    if (Helper.InformationOutput(User_Record))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

       
    }
}
