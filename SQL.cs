using MySqlConnector;
using Telegram.Bot.Types;

namespace TelegramBotMenu
{
    internal class SQL
    {

        public static string CONNECTION_STRING
        {
            get
            {
                MySqlConnectionStringBuilder stringBuilder = new MySqlConnectionStringBuilder();

                stringBuilder.Server = "localhost";
                //stringBuilder.UserID = "root";
                //stringBuilder.UserID = "igor"; // имя для бд в линуксе
                if (OperatingSystem.IsLinux())
                    stringBuilder.UserID = "igor";
                else
                    stringBuilder.UserID = "root";

                stringBuilder.Password = "1998Q12w03e!";
                stringBuilder.Database = "user_info";

                return stringBuilder.ToString();
            }
        }

        //public static async Task CreateRecordAsync(Update update, string cellNumber, Record rec)
        //{
        //    if (update.CallbackQuery.From.Username != null)
        //        await Task.Run(() => RegisterUser(update.CallbackQuery.From.Username, cellNumber, rec));
        //    else
        //    {
        //        if (update.CallbackQuery.From.LastName != null)
        //            await Task.Run(() => RegisterUser(update.CallbackQuery.From.FirstName + " " + update.CallbackQuery.From.LastName, cellNumber, rec));
        //        else
        //            await Task.Run(() => RegisterUser(update.CallbackQuery.From.FirstName, cellNumber, rec));
        //    }

        //}

        //public static bool CheckingDifferentName(Update update)
        //{

        //}
        public static string GetInfoUser(long user_id)
        {
            using (var connection = new MySqlConnection(CONNECTION_STRING))
            {
                connection.Open();
                using (var command = new MySqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = $"select Direction,Filial,Group_time,FIO,school,class,phone_number from Users where user_id like '{user_id}'";
                    var reader = command.ExecuteReader();
                    reader.Read();

                    string text = $"<i><b>Ваши данные</b>\n" +
                               $"Направление: {reader.GetValue(0)}\n" +
                               $"Филиал: {reader.GetValue(1)}\n" +
                               $"Группа: {reader.GetValue(2)}\n" +
                               $"ФИО: {reader.GetValue(3)}\n" +
                               $"Школа: {reader.GetValue(4)}\n" +
                               $"Класс: {reader.GetValue(5)}\n"+
                               $"Телефон: {reader.GetValue(6)}\n</i>";
                    connection.Close();

                    return text;
                }
            }

        }
        public static string GetTable_info(long user_id)
        {
            using (var connection = new MySqlConnection(CONNECTION_STRING))
            {
                connection.Open();
                using (var command = new MySqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = $"select table_info,Direction from Users where user_id like '{user_id}'";
                    var reader = command.ExecuteReader();
                    reader.Read();

                    string text = reader.GetString(0)+" "+ reader.GetString(1);
                    connection.Close();

                    return text;
                }
            }

        }

        public static string GetDirection(long user_id)
        {
            using (var connection = new MySqlConnection(CONNECTION_STRING))
            {
                connection.Open();
                using (var command = new MySqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = $"select Direction from Users where user_id like '{user_id}'";
                    var reader = command.ExecuteReader();
                    reader.Read();

                    string text = reader.GetString(0);
                    connection.Close();

                    return text;
                }
            }

        }

        public static string GetGroup(long user_id)
        {
            using (var connection = new MySqlConnection(CONNECTION_STRING))
            {
                connection.Open();
                using (var command = new MySqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = $"select Group_time from Users where user_id like '{user_id}'";
                    var reader = command.ExecuteReader();
                    reader.Read();

                    string text = reader.GetString(0);
                    connection.Close();
                    return text;
                }
            }

        }
        //public static async void RegisterUserAsync(long user_id, string table_info, Record rec)
        //{
        //    using (var connection = new SQLiteConnection(CONNECTION_STRING))
        //    {
        //        connection.Open();
        //        using (var command = new SQLiteCommand())
        //        {
        //            command.Connection = connection;

        //            if (IsUserExists(user_id))
        //            {
        //                //command.CommandText = $"update Users set cellNumber = '9807' where username like '{username}'";
        //                //command.CommandText = $"update Users set table_info='{table_info}'," +
        //                //    $"Direction='{rec.SubmenuDataOutput[rec.Direction]}'," +
        //                //    $"Filial='{rec.SubmenuDataOutput[rec.Filial]}'," +
        //                //    $"[Group]='{rec.SubmenuDataOutput[rec.Group]}'," +
        //                //    $"FIO='{rec.FIO}'," +
        //                //    $"school='{rec.School}'," +
        //                //    $"class='{rec.Class}' where user_id like '{user_id}'";
        //                command.CommandText = $"update Users set table_info='{table_info}'," +
        //              $"Direction='{rec.SubmenuDataOutput[rec.Direction]}'," +
        //              $"Filial='{rec.SubmenuDataOutput[rec.Filial]}'," +
        //              $"[Group]='{rec.SubmenuDataOutput[rec.Group]}'," +
        //              $"FIO='{rec.FIO}'," +
        //              $"school='{rec.School}'," +
        //              $"class='{rec.Class}'," +
        //              $"dateAdded='{DateTime.Today.ToShortDateString()}' where user_id like '{user_id}'";
        //            }
        //            else
        //            {
        //                command.CommandText = $"insert into Users(user_id,table_info,Direction,Filial,[Group],FIO,school,class,dateAdded) " +
        //                    $"values('{user_id}','{table_info}'," +
        //                    $"'{rec.SubmenuDataOutput[rec.Direction]}'," +
        //                    $"'{rec.SubmenuDataOutput[rec.Filial]}'," +
        //                    $"'{rec.SubmenuDataOutput[rec.Group]}'," +
        //                    $"'{rec.FIO}'," +
        //                    $"'{rec.School}'," +
        //                    $"'{rec.Class}','{DateTime.Today.ToShortDateString()}')";
        //            }
        //            //command.ExecuteNonQueryAsync();
        //            command.
        //            command.ExecuteNonQuery();
        //            connection.Close();

        //        }
        //    }
        //}

        public static bool RegisterUser(long user_id, string table_info, Record rec)
        {
            try
            {
                using (var connection = new MySqlConnection(CONNECTION_STRING))
                {
                    connection.Open();
                    using (var command = new MySqlCommand())
                    {
                        command.Connection = connection;

                        if (IsUserExists(user_id))
                        {
                            command.CommandText = $"update Users set table_info='{table_info}'," +
                                $"Direction='{rec.SubmenuDataOutput[rec.Direction]}'," +
                                $"Filial='{rec.SubmenuDataOutput[rec.Filial]}'," +
                                $"Group_time='{rec.SubmenuDataOutput[rec.Group]}'," +
                                $"FIO='{rec.FIO}'," +
                                $"school='{rec.School}'," +
                                $"class='{rec.Class}'," +
                                $"phone_number='{rec.Phone_Number}' where user_id like '{user_id}'";
                            //command.CommandText = $"update Users set table_info='{table_info}'," +
                            //   $"Direction='HREN' where user_id like '{user_id}'";

                        }
                        else
                        {
                            command.CommandText = $"insert into Users(user_id,table_info,Direction,Filial,Group_time,FIO,school,class,phone_number,dateAdded) " +
                                $"values('{user_id}','{table_info}'," +
                                $"'{rec.SubmenuDataOutput[rec.Direction]}'," +
                                $"'{rec.SubmenuDataOutput[rec.Filial]}'," +
                                $"'{rec.SubmenuDataOutput[rec.Group]}'," +
                                $"'{rec.FIO}'," +
                                $"'{rec.School}'," +
                                $"'{rec.Class}',"+
                                $"'{rec.Phone_Number}','{DateTime.Today.ToShortDateString()}')";
                        }
                        command.ExecuteNonQuery();

                    }
                    connection.Close();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool DeleteUser(long user_id)
        {
            try
            {
                using (var connection = new MySqlConnection(CONNECTION_STRING))
                {
                    connection.Open();
                    using (var command = new MySqlCommand())
                    {
                        command.Connection = connection;
                        command.CommandText = $"DELETE from Users where user_id='{user_id}'";
                        command.ExecuteNonQuery();
                        connection.Close();
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool IsUserExists(long user_id)
        {
            using (var connection = new MySqlConnection(CONNECTION_STRING))
            {
                connection.Open();
                using (var command = new MySqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = $"select 1 from Users where user_id like '{user_id}'";
                    bool tmp = command.ExecuteScalar() != null;
                    connection.Close();
                    return tmp;
                }
            }
        }
    }
}
