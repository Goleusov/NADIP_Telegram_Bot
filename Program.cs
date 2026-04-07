using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using TelegramBotMenu;
//using System.Environment.OSVersion.Platform;
using TelegramBotMenu.Properties;
using static System.Net.Mime.MediaTypeNames;



// СОЗДАНИЕ И УДАЛЕНИЕ КНОПОК НА МЕСТЕ КЛАВИАТУРЫ С КНОПКАМИ
//ReplyKeyboardMarkup mainMenuReply = new(new[]
//{
//         KeyboardButton.WithRequestContact("Contact 1")
//});

////ReplyKeyboardRemove mainMenuReplyRemove = 
//ReplyKeyboardRemove replyKeyboardRemove = new ReplyKeyboardRemove();


//подключили таблицу
//if(helper == null)
//    helper = new GoogleHelper(TelegramBotMenu.Properties.Resources.SheetFileName);


// ТЕЛЕГРАМ БОТ
/////////////////////// 

//Dictionary<string, string> backmenu_main_menu;
Dictionary<string, string> group_list = new Dictionary<string, string>();
Dictionary<long, UserData> users_list = new Dictionary<long, UserData>();
Dictionary<string, string> recordMenu_list = new Dictionary<string, string>();
Dictionary<string, string> mainmenu_list = new Dictionary<string, string>();
Dictionary<string, string> infomenu_list = new Dictionary<string, string>()
{
     { "назад в глав меню", "< Назад"}
};

//Dictionary<string, string> mainmenu_list = new Dictionary<string, string>()
//{
//    { "запись в группе", "Запись в группе"}
//    //{ "заполнить договор", "Заполнение договора"}
//};


Dictionary<string, string> backmenu_fio = new Dictionary<string, string>()
{
    { "назад в группы", "< Назад"}
};

Dictionary<string, string> backmenu_school = new Dictionary<string, string>()
{
    { "назад в фио", "< Назад"}
};

Dictionary<string, string> backmenu_class = new Dictionary<string, string>()
{
    { "назад в школу", "< Назад"}
};

Dictionary<string, string> backmenu_phone = new Dictionary<string, string>()
{
    { "назад в класс", "< Назад"}
};


Dictionary<string, string> backmenu_proverka = new Dictionary<string, string>()
{  
    { "проверка записи", "Записаться"},
    { "назад в телефон", "< Назад"}
};


//Dictionary<string, string> filial_list = new Dictionary<string, string>()
//{
//    { "120", "120 школа (Дуси Ковальчук, 85)"},
//    { "210", "210 школа (Горский микрорайон, 7)"},
//    { "Фрунзе 9", "Офис на Фрунзе 9"},

//    { "назад в направления", "< Назад"}
//};


//Dictionary<string, string> direction_list = new Dictionary<string, string>()
//{
//    { "базовый 1 курс", "Базовый 1 курс"},
//    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
//    { "программирование c# 3 курс", "Программирование C# 3 курс"},
//    { "web-программирование 2 курс", "Web-программирование 2 курс"},
//    { "web-программирование 3 курс", "Web-программирование 3 курс"},
//    { "всезнайка 1 курс", "Всезнайка 1 курс"},
//    { "всезнайка 2 курс", "Всезнайка 2 курс"},
//    { "графический дизайн 2 курс", "Графический дизайн 2 курс"},
//    { "графический дизайн 3 курс", "Графический дизайн 3 курс"},
//    { "назад в филиалы", "< Назад"}

//};



Dictionary<string, string> direction_list_120 = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "графический дизайн 2 курс", "Графический дизайн 2 курс"},
    { "графический дизайн 3 курс", "Графический дизайн 3 курс"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_210 = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка", "Всезнайка"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_Berdsk = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование python 2 курс", "Программирование Python 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "графический дизайн", "Графический дизайн"},
    { "назад в филиалы", "< Назад"}
};



Dictionary<string, string> direction_list_27 = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_Stanik = new Dictionary<string, string>()
{
   { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "всезнайка", "Всезнайка"},
    { "графический дизайн", "Графический дизайн"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_Iskitim = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "графический дизайн", "Графический дизайн"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_Frunze = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "графический дизайн 2 курс", "Графический дизайн 2 курс"},
    { "графический дизайн 3 курс", "Графический дизайн 3 курс"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_4 = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_141 = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "графический дизайн", "Графический дизайн"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_Serebr = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2-3 курс", "Web-программирование 2-3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "графический дизайн 2 курс", "Графический дизайн 2 курс"},
    { "графический дизайн 3 курс", "Графический дизайн 3 курс"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_82 = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_13 = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2 курс", "Web-программирование 2 курс"},
    { "web-программирование 3 курс", "Web-программирование 3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "назад в филиалы", "< Назад"}
};


Dictionary<string, string> direction_list_165 = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2-3 курс", "Web-программирование 2-3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "графический дизайн", "Графический дизайн"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> direction_list_Gornostai = new Dictionary<string, string>()
{
    { "базовый 1 курс", "Базовый 1 курс"},
    { "программирование c++ 2 курс", "Программирование С++ 2 курс"},
    { "программирование c# 3 курс", "Программирование C# 3 курс"},
    { "web-программирование 2-3 курс", "Web-программирование 2-3 курс"},
    { "всезнайка 1 курс", "Всезнайка 1 курс"},
    { "всезнайка 2 курс", "Всезнайка 2 курс"},
    { "графический дизайн", "Графический дизайн"},
    { "назад в филиалы", "< Назад"}
};

Dictionary<string, string> filial_list = new Dictionary<string, string>()
{
    { "120", "120 школа (Дуси Ковальчук, 85)"},
    { "210", "210 школа (Горский микрорайон, 7)"},
    { "Бердск", "Бердск офис (Первомайская, д. 19А)"},
    { "27", "27 школа (Плахотного, 31)"},
    { "Станиславского", "офис на Станиславского (Станиславского, 2/3)"},
    { "Искитим", "Искитим (5 школа, Коротеева, 1а)"},
    { "Фрунзе", "офис на Фрунзе (Фрунзе, 57/1)"},
    { "4гим", "4 гимназия (Сибирская, 35)"},
    { "141", "141 школа (Пришвина, 3)"},
    { "Серебренниковская", "офис на Серебренниковская, 19/1"},

    { "82", "82 школа/Развитие (Гоголя, 195)"},
    { "13", "13 школа (Кропоткина, 110)"},
    { "165", "165 школа (​​Бердышева, 15)"},
    { "Горностай", "Горностай (​Полевая, 5)"},

};
var temp_fil_list = filial_list.ToArray();

Dictionary<string, Dictionary<string, string>> dic_filial_direction = new Dictionary<string, Dictionary<string, string>>()
{
    { temp_fil_list[0].Key,direction_list_120},
    { temp_fil_list[1].Key,direction_list_210},
    { temp_fil_list[2].Key,direction_list_Berdsk},
    { temp_fil_list[3].Key,direction_list_27},
    { temp_fil_list[4].Key,direction_list_Stanik},
    { temp_fil_list[5].Key,direction_list_Iskitim},
    { temp_fil_list[6].Key,direction_list_Frunze},
    { temp_fil_list[7].Key,direction_list_4},
    { temp_fil_list[8].Key,direction_list_141},
    { temp_fil_list[9].Key,direction_list_Serebr},
    { temp_fil_list[10].Key,direction_list_82},
    { temp_fil_list[11].Key,direction_list_13},
    { temp_fil_list[12].Key,direction_list_165},
    { temp_fil_list[13].Key,direction_list_Gornostai},


};


//1 базовый курс
//2 курс прогеры-питон
//3 курс прогеры-с#
//2 курс веб
//3 курс веб-бутстрап
//Всезнайка 1 курс
//Всезнайка 2 курс
//Графисты -2 год 
//Графисты -3 год


Dictionary<string, string> remove_list = new Dictionary<string, string>()
{
    { "удалить", "Да"},

    { "запись в группе", "< Назад"}
};

///////// СОЗДАНИЕ МЕНЮ С КНОПКАМИ В ОДНУ ИЛИ НЕСКОЛЬКО СТРОК
static InlineKeyboardButton[][] GenerateButtons(Dictionary<string, string> data_list, int buttonsPerRow = 0)
{
    var data = data_list.Select(c => InlineKeyboardButton.WithCallbackData(c.Value, c.Key));
    if (buttonsPerRow == 0)
        return new InlineKeyboardButton[][] { data.ToArray() };
    else
        return data.Chunk(buttonsPerRow).Select(c => c.ToArray()).ToArray();
}




// СОЗДАНИЕ РАЗНЫХ ПОДМЕНЮ
//InlineKeyboardMarkup submenu_filial = GenerateButtons(filial_list, 1);
InlineKeyboardMarkup submenu_filial;
InlineKeyboardMarkup submenu_fio = GenerateButtons(backmenu_fio, 1);
InlineKeyboardMarkup submenu_school = GenerateButtons(backmenu_school, 1);
InlineKeyboardMarkup submenu_phone = GenerateButtons(backmenu_phone, 1);
InlineKeyboardMarkup submenu_class = GenerateButtons(backmenu_class, 1);
InlineKeyboardMarkup submenu_proverka = GenerateButtons(backmenu_proverka, 1);
InlineKeyboardMarkup submenu_remove = GenerateButtons(remove_list, 2);
InlineKeyboardMarkup submenu_info = GenerateButtons(infomenu_list, 1);
InlineKeyboardMarkup submenu_direction;
InlineKeyboardMarkup mainmenu;
InlineKeyboardMarkup submenu_endRecord;
InlineKeyboardMarkup submenu_group;
InlineKeyboardMarkup submenu_startRecord;


//создание таймера

TimerCallback tm = new TimerCallback(Countdown);
// создаем таймер
Timer timer = new Timer(tm, 10, 0, 60000);

void Countdown(object obj)
{

    if (users_list.Count > 0)
    {
        Dictionary<long, UserData> tmp = new Dictionary<long, UserData>();
        foreach (var d in users_list)
        {
            d.Value.Countdown += 1;
            if (d.Value.Countdown < 60)
            {
                tmp.Add(d.Key, d.Value);
            }
            else
            {
               Console.WriteLine("Удален "+d.Key) ;
            }
        }
        users_list = tmp;
    }
}
TelegramBotClient botClient;
// инициализация бота
if(OperatingSystem.IsLinux())
    botClient = new TelegramBotClient("7178551317:AAGyEMZzhdqwMrUUpJEdRn9yZFrbpTV7zpg"); // Nadip bot
else
    botClient = new TelegramBotClient("5357297602:AAFs8NsuD1u1TdSkt70UgLw8w8G7ej6FdsA"); //тест бот


botClient.GetUpdatesAsync();

using var cts = new CancellationTokenSource();

var receiverOptions = new ReceiverOptions
{
    AllowedUpdates = { }
};
botClient.StartReceiving(
    HandleUpdateAsync,
    HandleErrorAsync,
    receiverOptions,
    cancellationToken: cts.Token);

var me = await botClient.GetMeAsync();

Console.WriteLine($"Start listening for @{me.Username}");
await Task.Delay(-1);

cts.Cancel();


// функция приема сообщений
async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
{
    try
    {
        //НАЧАЛО РАБОТЫ БОТА
        long chatId;
        Message sentMessage;
        if (update.Type == UpdateType.Message && update.Message!.Type == MessageType.Text)
        {
            chatId = update.Message.Chat.Id;

            var messageText = update.Message.Text;
            string firstName = update.Message.From.FirstName;

            if (messageText == "/start")
            {
                Console.WriteLine($"Received a '{messageText}' message in chat {chatId}.");

                if (!users_list.ContainsKey(chatId))
                    users_list.Add(chatId, new UserData());

                mainmenu_list = new Dictionary<string, string>();

                if (SQL.IsUserExists(chatId))// проверка на добавление в БД
                {
                    users_list[chatId].IsEdit = true;
                    mainmenu_list.Add("запись в группе", "Редактирование записи");
                    mainmenu_list.Add("информация о записи", "Информация о записи");
                }
                else
                {
                    mainmenu_list.Add("записаться на занятия", "Записаться на занятия");
                }

                mainmenu = GenerateButtons(mainmenu_list, 1);


                sentMessage = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: $"Главное меню",
                replyMarkup: mainmenu,
                cancellationToken: cancellationToken);
                return;
            }

            if (messageText == "/help")
            {
                string text = "Если у вас возникли трудности, описание ниже вам поможет.\n\n" +
                    "Меню имеет 2 вида - вы еще не делали запись и вы сделали запись в группу.\n\n" +
                    "<b>Если запись не сделана:</b>\n\n" +
                    "1. Главное меню - кнопка \"Записаться на занятия\" переведет вас на выбор направлений;\n\n" +
                    "2. Выберите направление - здесь представляется список доступных направлений, 1 курс предназначен для абитуриентов нашей академии," +
                    " 2 курс является первым годом обучения по профильному направлению" +
                    " и 3 курс предназначен для выпускников;\n" +
                    "если вы пошли на 4 или 5 курс, можете выбрать любой курс вашего профиля;\n\n" +
                    "3. Выберите филиал - здесь представляется список доступных филиалов, выберите ближайший к вам или в каком вы хотите обучаться;\n\n" +
                    "4. Выбор групп - здесь представляется список доступных групп, выберите удобные для вас дни и время занятий;\n\n" +
                    "5. Введите ФИО ребенка - здесь вы вводите ФИО вашего ребенка;\n\n" +
                    "6. Введите школу - здесь вы вводите школу, в которой обучается ребенок;\n\n" +
                    "7. Введите класс - здесь вы вводите класс, в котором обучается ребенок;\n\n" +
                    "8. Введите ваш номер телефона - здесь вы свой номер телефона, к которому привязан WhatsApp для обратной связи;\n\n" +
                    "В конце вы проверяете ваши данные и, если все в порядке, подтверждаете запись.\n\n\n" +
                    "<b>Если вы сделали запись:</b>\n\n" +
                    "1. Главное меню - кнопка \"Редактирование записи\" переведет вас на редактирование или удаление записи,\n" +
                    "     кнопка \"Информация о записи\" покажет вашу запись, если вы что то забыли;\n\n" +
                    "2. Редактирование записи - кнопка \"Изменить запись\" переведет вас на редактирование записи, " +
                    "далее пункты со 2 по 9 повторяются из раздела \"Если запись не сделана\"\n" +
                    "     кнопка \"Удалить запись\" предложит подтвердить удаление текущей записи, что позволит создать новую;\n\n" +
                    "В конце вы проверяете ваши данные и, если все в порядке, подтверждаете запись.\n\n\n" +
                    "Для связи с администратором вы можете написать по ссылке https://wa.me/79232337986 или позвонить по номеру +79232337986.";


                sentMessage = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: text,
                cancellationToken: cancellationToken,
                parseMode: ParseMode.Html);
                return;
            }

            if (users_list.Count > 0)
            {
                users_list[chatId].Countdown = 0;


                switch (users_list[chatId].State)
                {
                    case "inputFIO":  // добавить проверки на пустую строку


                        //users_list[chatId].User_Record.FIO = update.Message.Text;
                        //users_list[chatId].State = "inputSchool";

                        //sentMessage = await botClient.SendTextMessageAsync(
                        //    chatId: update.Message.Chat.Id,
                        //     text: $"<i><b>Ваши данные</b>\n" +
                        //   $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                        //   $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                        //   $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n" +
                        //   $"ФИО: {users_list[chatId].User_Record.FIO}\n</i>" +
                        //   $"\nВведите школу, в которой обучается ребенок",
                        //    replyMarkup: submenu_school,
                        //    cancellationToken: cancellationToken,
                        //    parseMode: ParseMode.Html);


                        //проверка на 3 слова
                        string[] textArray = update.Message.Text.Split(new char[] { ' ' });

                        if (textArray.Length > 2)
                        {
                            users_list[chatId].User_Record.FIO = update.Message.Text;
                            users_list[chatId].State = "inputSchool";

                            sentMessage = await botClient.SendTextMessageAsync(
                                chatId: update.Message.Chat.Id,
                                 text: $"<i><b>Ваши данные</b>\n" +
                               $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                               $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                               $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n" +
                               $"ФИО: {users_list[chatId].User_Record.FIO}\n</i>" +
                               $"\nВведите школу, в которой обучается ребенок",
                                replyMarkup: submenu_school,
                                cancellationToken: cancellationToken,
                                parseMode: ParseMode.Html);
                        }
                        else
                        {
                            sentMessage = await botClient.SendTextMessageAsync(
                              chatId: update.Message.Chat.Id,
                               text: "Сообщение должно содержать 3 слова, если у вас двойное имя - напишите его через дефис,\n" +
                               "если нет отчества поставьте \"-\"\n" +
                               "\nВведите ФИО ребенка",
                              replyMarkup: submenu_fio,
                              cancellationToken: cancellationToken,
                              parseMode: ParseMode.Html);


                        }
                        return;

                    case "inputSchool":  // добавить проверки на пустую строку
                        users_list[chatId].User_Record.School = update.Message.Text;
                        users_list[chatId].State = "inputClass";

                        sentMessage = await botClient.SendTextMessageAsync(
                          chatId: update.Message.Chat.Id,
                          text: $"<i><b>Ваши данные</b>\n" +
                           $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                           $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                           $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n" +
                           $"ФИО: {users_list[chatId].User_Record.FIO}\n" +
                           $"Школа: {users_list[chatId].User_Record.School}\n</i>" +
                           "\nВведите класс, в котором обучается ребенок",
                          replyMarkup: submenu_class,
                          cancellationToken: cancellationToken,
                          parseMode: ParseMode.Html);
                        return;


                    case "inputClass":  // добавить проверки на пустую строку
                        users_list[chatId].User_Record.Class = update.Message.Text;
                        users_list[chatId].State = "inputPhone";

                        sentMessage = await botClient.SendTextMessageAsync(
                          chatId: update.Message.Chat.Id,
                          text: $"<i><b>Ваши данные</b>\n" +
                           $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                           $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                           $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n" +
                           $"ФИО: {users_list[chatId].User_Record.FIO}\n" +
                           $"Школа: {users_list[chatId].User_Record.School}\n" +
                           $"Класс: {users_list[chatId].User_Record.Class}\n</i>" +
                           "\nВведите ваш номер телефона, к которому привязан WhatsApp",
                          replyMarkup: submenu_phone,
                          cancellationToken: cancellationToken,
                          parseMode: ParseMode.Html);
                        return;


                    case "inputPhone":  // добавить проверки на пустую строку
                        if (update.Message.Text.Length >= 11)
                        {
                            users_list[chatId].User_Record.Phone_Number = update.Message.Text;
                            //  users_list[chatId].State = "theEndRecord";

                            sentMessage = await botClient.SendTextMessageAsync(
                              chatId: update.Message.Chat.Id,
                              text: $"<i><b>Ваши данные</b>\n" +
                               $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                               $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                               $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n" +
                               $"ФИО: {users_list[chatId].User_Record.FIO}\n" +
                               $"Школа: {users_list[chatId].User_Record.School}\n" +
                               $"Класс: {users_list[chatId].User_Record.Class}\n" +
                               $"Телефон: {users_list[chatId].User_Record.Phone_Number}\n</i>",
                              replyMarkup: submenu_proverka,
                              cancellationToken: cancellationToken,
                              parseMode: ParseMode.Html);
                        }
                        else
                        {
                            sentMessage = await botClient.SendTextMessageAsync(
                             chatId: update.Message.Chat.Id,
                              text: "Номер телефона должен содержать не меньше 11 знаков\n" +
                              "\nВведите ваш номер телефона, к которому привязан WhatsApp",
                             replyMarkup: submenu_phone,
                             cancellationToken: cancellationToken,
                             parseMode: ParseMode.Html);
                        }
                        return;
                }
            }
            else // Если произошла ошибка в программе и польщователь пытается дальше работать со старым меню
            {
                sentMessage = await botClient.SendTextMessageAsync(
                          chatId: update.Message.Chat.Id,
                         text: "Произошла ошибка, попробуйте начать с начала набрав команду \"/start\".\n" +
                       "Если ошибка повторяется, свяжитесь с администратором , набрав команду \"/help\", данные для связи будут внизу",
                          cancellationToken: cancellationToken);
            }
        }

        //РАБОТА ПОДМЕНЮ
        if (update.CallbackQuery != null)
        {
            if (users_list.Count > 0)
            {
                chatId = update.CallbackQuery.Message.Chat.Id;
                users_list[chatId].Countdown = 0;

                // ПЕРЕХОДЫ МЕНЮ В ОРАТНОМ НАПРАВЛЕНИИ 

                if (update.CallbackQuery.Data == "назад в глав меню")
                {
                    mainmenu_list = new Dictionary<string, string>();

                    if (SQL.IsUserExists(update.CallbackQuery.From.Id))// проверка на добавление в БД
                    {
                        users_list[chatId].IsEdit = true;
                        mainmenu_list.Add("запись в группе", "Редактирование записи");
                        mainmenu_list.Add("информация о записи", "Информация о записи");
                    }
                    else
                    {
                        mainmenu_list.Add("записаться на занятия", "Записаться на занятия");
                    }

                    mainmenu = GenerateButtons(mainmenu_list, 1);
                    sentMessage = await botClient.EditMessageTextAsync(
                     messageId: update.CallbackQuery.Message.MessageId,
                     chatId: update.CallbackQuery.Message.Chat.Id,
                     text: "Главное меню",
                     replyMarkup: mainmenu,
                     cancellationToken: cancellationToken);
                    return;


                }

                if (update.CallbackQuery.Data == "назад в направления")
                {
                    users_list[chatId].User_Record.SubmenuDataOutput.Remove(users_list[chatId].User_Record.Direction);

                    //if (users_list[chatId].User_Record.Filial == "Бердск")
                    //    submenu_direction = GenerateButtons(direction_list_Berdsk, 1);
                    //else
                    //    submenu_direction = GenerateButtons(direction_list, 1);
                    submenu_direction = GenerateButtons(dic_filial_direction[users_list[chatId].User_Record.Filial], 1);

                    sentMessage = await botClient.EditMessageTextAsync(
                          messageId: update.CallbackQuery.Message.MessageId,
                          chatId: update.CallbackQuery.Message.Chat.Id,
                         text: $"<i><b>Ваши данные</b>\n" +
                            $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n</i>" +
                            $"\nВыберите направление",
                          replyMarkup: submenu_direction,
                          cancellationToken: cancellationToken,
                          parseMode: ParseMode.Html);
                    return;
                }

                if (update.CallbackQuery.Data == "назад в филиалы")
                {
                    users_list[chatId].User_Record.SubmenuDataOutput.Remove(users_list[chatId].User_Record.Filial);

                    Dictionary<string, string> current_filial_list = new Dictionary<string, string>(filial_list);
                    if (users_list[chatId].IsEdit)
                        current_filial_list.Add("запись в группе", "< Назад");
                    else
                        current_filial_list.Add("назад в глав меню", "< Назад");
                    submenu_filial = GenerateButtons(current_filial_list, 1);

                    sentMessage = await botClient.EditMessageTextAsync(
                    messageId: update.CallbackQuery.Message.MessageId,
                    chatId: update.CallbackQuery.Message.Chat.Id,
                    text: "Выберите филиал",
                    replyMarkup: submenu_filial,
                    cancellationToken: cancellationToken);
                    return;
                }

                if (update.CallbackQuery.Data == "назад в группы")
                {
                    users_list[chatId].User_Record.SubmenuDataOutput.Remove(users_list[chatId].User_Record.Group);

                    sentMessage = await botClient.EditMessageTextAsync(
                       parseMode: ParseMode.Html,
                       messageId: update.CallbackQuery.Message.MessageId,
                       chatId: update.CallbackQuery.Message.Chat.Id,
                       text: "<i>Поиск групп...</i>",
                       cancellationToken: cancellationToken);

                    group_list = new Dictionary<string, string>();


                    if (users_list[chatId].InformationOutput())
                    {
                        int num = 0;
                        foreach (var t in users_list[chatId].Helper.records)
                        {
                            string group_str = t.DayOfClasses + " " + t.TimeRecord;
                            group_list.Add(num.ToString(), group_str);
                            num++;
                        }
                    }

                    // проверка на редактирование записи(добавление группы, в которую уже записались)
                    if (users_list[chatId].IsEdit)
                    {
                        string table_info = SQL.GetTable_info(update.CallbackQuery.From.Id);
                        string[] tableText = table_info.Split(new char[] { ' ' });
                        string sheetName = tableText[0];
                        if (SQL.GetDirection(update.CallbackQuery.From.Id) == users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction] &&
                            sheetName == users_list[chatId].User_Record.Filial)
                        {
                            string group = SQL.GetGroup(update.CallbackQuery.From.Id);
                            if (!group_list.ContainsValue(group))
                            {
                                group_list.Add(group_list.Count.ToString(), group);
                            }
                        }
                    }

                    if (group_list.Count > 0)
                    {
                        group_list.Add("назад в направления", "< Назад");
                        submenu_group = GenerateButtons(group_list, 1);
                        sentMessage = await botClient.EditMessageTextAsync(
                        messageId: update.CallbackQuery.Message.MessageId,
                        chatId: update.CallbackQuery.Message.Chat.Id,
                        text: $"<i><b>Ваши данные</b>\n" +
                            $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                            $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n</i>" +
                            $"\nВыберите группу",
                        replyMarkup: submenu_group,
                        cancellationToken: cancellationToken,
                        parseMode: ParseMode.Html);
                    }
                    else
                    {
                        group_list = new Dictionary<string, string>();
                        group_list.Add("назад в направления", "< Назад");
                        submenu_group = GenerateButtons(group_list, 1);

                        sentMessage = await botClient.EditMessageTextAsync(
                        messageId: update.CallbackQuery.Message.MessageId,
                        chatId: update.CallbackQuery.Message.Chat.Id,
                        text: "К сожалению, места закончились",
                        replyMarkup: submenu_group,
                        cancellationToken: cancellationToken);
                    }
                    return;
                }

                if (update.CallbackQuery.Data == "назад в фио")
                {
                    users_list[chatId].State = "inputFIO";

                    sentMessage = await botClient.EditMessageTextAsync(
                      messageId: update.CallbackQuery.Message.MessageId,
                      chatId: update.CallbackQuery.Message.Chat.Id,
                      text: $"<i><b>Ваши данные</b>\n" +
                           $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                           $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                           $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n</i>" +
                           $"\nВведите ФИО ребенка",
                      replyMarkup: submenu_fio,
                      cancellationToken: cancellationToken,
                        parseMode: ParseMode.Html);
                    return;
                }

                if (update.CallbackQuery.Data == "назад в школу")
                {

                    users_list[chatId].State = "inputSchool";

                    sentMessage = await botClient.EditMessageTextAsync(
                      messageId: update.CallbackQuery.Message.MessageId,
                      chatId: update.CallbackQuery.Message.Chat.Id,
                       text: $"<b>Ваши данные</b>\n" +
                         $"<i>Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                         $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                         $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n" +
                         $"ФИО: {users_list[chatId].User_Record.FIO}\n</i>" +
                         $"\nВведите школу, в которой обучается ребенок",
                      replyMarkup: submenu_school,
                      cancellationToken: cancellationToken,
                      parseMode: ParseMode.Html);
                    return;
                }

                if (update.CallbackQuery.Data == "назад в класс")
                {

                    users_list[chatId].State = "inputClass";

                    sentMessage = await botClient.EditMessageTextAsync(
                      messageId: update.CallbackQuery.Message.MessageId,
                      chatId: update.CallbackQuery.Message.Chat.Id,
                       text: $"<i><b>Ваши данные</b>\n" +
                           $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                           $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                           $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n" +
                           $"ФИО: {users_list[chatId].User_Record.FIO}\n" +
                           $"Школа: {users_list[chatId].User_Record.School}\n</i>" +
                           "\nВведите класс, в котором обучается ребенок",
                      replyMarkup: submenu_class,
                      cancellationToken: cancellationToken,
                      parseMode: ParseMode.Html);
                    return;
                }

                if (update.CallbackQuery.Data == "назад в телефон")
                {
                    users_list[chatId].State = "inputPhone";

                    sentMessage = await botClient.EditMessageTextAsync(
                      messageId: update.CallbackQuery.Message.MessageId,
                      chatId: update.CallbackQuery.Message.Chat.Id,
                       text: $"<i><b>Ваши данные</b>\n" +
                           $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                           $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                           $"Группа: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Group]}\n" +
                           $"ФИО: {users_list[chatId].User_Record.FIO}\n" +
                           $"Школа: {users_list[chatId].User_Record.School}\n" +
                           $"Класс: {users_list[chatId].User_Record.Class}\n</i>" +
                           "\nВведите ваш номер телефона, к которому привязан WhatsApp",
                      replyMarkup: submenu_phone,
                      cancellationToken: cancellationToken,
                      parseMode: ParseMode.Html);
                    return;
                }


                // РАБОТА МЕНЮ В ОБЫЧНОМ НАПРАВЛЕНИИ

                //начальное подменю записи в группу, запись или редактирование
                if (update.CallbackQuery.Data == "запись в группе")
                {
                    users_list[chatId].User_Record.SubmenuDataOutput = new Dictionary<string, string>();
                    recordMenu_list = new Dictionary<string, string>();
                    string text;

                    recordMenu_list.Add("изменить запись", "Изменить запись");
                    recordMenu_list.Add("удалить запись", "Удалить запись");
                    recordMenu_list.Add("назад в глав меню", "< Назад");
                    text = SQL.GetInfoUser(update.CallbackQuery.From.Id);

                    submenu_startRecord = GenerateButtons(recordMenu_list, 1);

                    sentMessage = await botClient.EditMessageTextAsync(
                    messageId: update.CallbackQuery.Message.MessageId,
                    chatId: chatId,
                    text: text,
                    replyMarkup: submenu_startRecord,
                    cancellationToken: cancellationToken,
                    parseMode: ParseMode.Html);
                    return;

                }


                //вывод информации о записи
                if (update.CallbackQuery.Data == "информация о записи")
                {
                    string text = SQL.GetInfoUser(update.CallbackQuery.From.Id);
                    sentMessage = await botClient.EditMessageTextAsync(
                    messageId: update.CallbackQuery.Message.MessageId,
                    chatId: update.CallbackQuery.Message.Chat.Id,
                    text: text,
                    replyMarkup: submenu_info,
                    cancellationToken: cancellationToken,
                    parseMode: ParseMode.Html);
                    return;
                }

                //редактирование записи
                if (update.CallbackQuery.Data == "изменить запись")
                {
                    Dictionary<string, string> current_filial_list = new Dictionary<string, string>(filial_list);
                    if (users_list[chatId].IsEdit)
                        current_filial_list.Add("запись в группе", "< Назад");
                    else
                        current_filial_list.Add("назад в глав меню", "< Назад");
                    submenu_filial = GenerateButtons(current_filial_list, 1);

                    sentMessage = await botClient.EditMessageTextAsync(
                    messageId: update.CallbackQuery.Message.MessageId,
                    chatId: update.CallbackQuery.Message.Chat.Id,
                    text: "Выберите филиал",
                    replyMarkup: submenu_filial,
                    cancellationToken: cancellationToken);
                    return;
                }

                //подтверждение удаления записи
                if (update.CallbackQuery.Data == "удалить запись")
                {
                    sentMessage = await botClient.EditMessageTextAsync(
                    messageId: update.CallbackQuery.Message.MessageId,
                    chatId: update.CallbackQuery.Message.Chat.Id,
                    text: "Вы действительно хотите удалить запись?",
                    replyMarkup: submenu_remove,
                    cancellationToken: cancellationToken);
                    return;
                }
                // удалениие записи
                if (update.CallbackQuery.Data == "удалить")
                {
                    sentMessage = await botClient.EditMessageTextAsync(
                    messageId: update.CallbackQuery.Message.MessageId,
                    chatId: update.CallbackQuery.Message.Chat.Id,
                    text: "<i>Удаление записи...</i>",
                    cancellationToken: cancellationToken,
                    parseMode: ParseMode.Html);

                    string text = "";
                    if (users_list[chatId].DeleteRecord(update.CallbackQuery.From.Id))
                    {
                        text = "Запись удалена";
                        users_list[chatId].IsEdit = false;
                    }
                    else
                    {
                        text = "Не удалось удалить запись";
                    }
                    Dictionary<string, string>  backmenu_main_menu = new Dictionary<string, string>();
                    backmenu_main_menu.Add("назад в глав меню", "< В главное меню");
                    submenu_endRecord = GenerateButtons(backmenu_main_menu, 1);

                    sentMessage = await botClient.EditMessageTextAsync(
                    messageId: update.CallbackQuery.Message.MessageId,
                    chatId: update.CallbackQuery.Message.Chat.Id,
                    text: text,
                    replyMarkup: submenu_endRecord,
                    cancellationToken: cancellationToken);
                    return;
                }

                //подтверждение записи пользователем
                if (update.CallbackQuery.Data == "проверка записи")
                {
                    sentMessage = await botClient.EditMessageTextAsync(
                    chatId: update.CallbackQuery.Message.Chat.Id,
                    messageId: update.CallbackQuery.Message.MessageId,
                    text: "<i>Запись в группу...</i>",
                    cancellationToken: cancellationToken,
                     parseMode: ParseMode.Html);


                    Dictionary<string, string> backmenu_main_menu = new Dictionary<string, string>();
                    string answer = "";

                    if (users_list[chatId].WorkWithRecord(update.CallbackQuery.From.Id))
                    {
                        if (users_list[chatId].IsEdit)
                            answer = "Запись обновлена!\n";
                        else
                            answer = "Запись прошла успешно!\n";
                    }
                    else
                    {
                        answer = "Не удалось сделать запись\n" +
                            "Вернитесь в меню выбора групп или попробуйте начать с начала";
                        backmenu_main_menu.Add("назад в группы", "< Назад в группы");

                    }

                    backmenu_main_menu.Add("назад в глав меню", "< В главное меню");

                    submenu_endRecord = GenerateButtons(backmenu_main_menu, 1);

                    sentMessage = await botClient.EditMessageTextAsync(
                     chatId: update.CallbackQuery.Message.Chat.Id,
                     messageId: update.CallbackQuery.Message.MessageId,
                     text: answer,
                     replyMarkup: submenu_endRecord,
                     cancellationToken: cancellationToken);
                    return;

                }

                // Вывод направлений
                foreach (var x in filial_list)
                {
                    if (update.CallbackQuery.Data == x.Key)
                    {
                        //if (x.Key == "Бердск")
                        //    submenu_direction = GenerateButtons(direction_list_Berdsk, 1);
                        //else
                        //    submenu_direction = GenerateButtons(direction_list[x.Key], 1);


                        submenu_direction = GenerateButtons(dic_filial_direction[x.Key], 1);

                        sentMessage = await botClient.EditMessageTextAsync(
                        messageId: update.CallbackQuery.Message.MessageId,
                        chatId: update.CallbackQuery.Message.Chat.Id,
                        text: $"<i><b>Ваши данные</b>\n" +
                        $"Филиал: {x.Value}\n</i>" +
                        $"\nВыберите направление",
                        replyMarkup: submenu_direction,
                        cancellationToken: cancellationToken,
                        parseMode: ParseMode.Html);

                        if (!users_list[chatId].User_Record.SubmenuDataOutput.ContainsKey(x.Key))
                            users_list[chatId].User_Record.SubmenuDataOutput.Add(x.Key, x.Value);

                        users_list[chatId].User_Record.Filial = x.Key;

                        return;
                    }
                }

                //вывод филиалов
                if (update.CallbackQuery.Data == "записаться на занятия")
                {
                    Dictionary<string, string> current_filial_list = new Dictionary<string, string>(filial_list);
                    if (users_list[chatId].IsEdit)
                        current_filial_list.Add("запись в группе", "< Назад");
                    else
                        current_filial_list.Add("назад в глав меню", "< Назад");
                    submenu_filial = GenerateButtons(current_filial_list, 1);

                    sentMessage = await botClient.EditMessageTextAsync(
                    messageId: update.CallbackQuery.Message.MessageId,
                    chatId: update.CallbackQuery.Message.Chat.Id,
                    text: "Выберите филиал",
                    replyMarkup: submenu_filial,
                    cancellationToken: cancellationToken);
                    return;
                }



                //вывод доступных групп

                foreach (var x in dic_filial_direction[users_list[chatId].User_Record.Filial])
                {
                    if (update.CallbackQuery.Data == x.Key)
                    {
                        users_list[chatId].User_Record.Direction = x.Key;

                        sentMessage = await botClient.EditMessageTextAsync(
                           parseMode: ParseMode.Html,
                           messageId: update.CallbackQuery.Message.MessageId,
                           chatId: update.CallbackQuery.Message.Chat.Id,
                           text: "<i>Поиск групп...</i>",
                           cancellationToken: cancellationToken);

                        group_list = new Dictionary<string, string>();

                        if (users_list[chatId].InformationOutput())
                        {
                            int num = 0;
                            foreach (var t in users_list[chatId].Helper.records)
                            {
                                string group_str = t.DayOfClasses + " " + t.TimeRecord;
                                group_list.Add(num.ToString(), group_str);
                                num++;
                            }
                        }

                        if (users_list[chatId].IsEdit)
                        {
                            string table_info = SQL.GetTable_info(update.CallbackQuery.From.Id);
                            string[] tableText = table_info.Split(new char[] { ' ' });
                            string sheetName = tableText[0];
                            if (SQL.GetDirection(update.CallbackQuery.From.Id).ToLower() == x.Key &&
                                sheetName == users_list[chatId].User_Record.Filial)
                            {
                                string group = SQL.GetGroup(update.CallbackQuery.From.Id);
                                if (!group_list.ContainsValue(group))
                                {
                                    group_list.Add(group_list.Count.ToString(), group);
                                }
                            }
                        }

                        if (group_list.Count > 0)
                        {
                            group_list.Add("назад в направления", "< Назад");
                            submenu_group = GenerateButtons(group_list, 1);
                            sentMessage = await botClient.EditMessageTextAsync(
                            messageId: update.CallbackQuery.Message.MessageId,
                            chatId: update.CallbackQuery.Message.Chat.Id,
                            text: $"<i><b>Ваши данные</b>\n" +
                            $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]} \n" +
                            $"Направление: {x.Value}\n</i>" +
                            $"\nВыберите группу",
                            replyMarkup: submenu_group,
                            cancellationToken: cancellationToken,
                            parseMode: ParseMode.Html);

                            if (!users_list[chatId].User_Record.SubmenuDataOutput.ContainsKey(x.Key))
                                users_list[chatId].User_Record.SubmenuDataOutput.Add(x.Key, x.Value);
                        }
                        else
                        {
                            group_list = new Dictionary<string, string>();
                            group_list.Add("назад в направления", "< Назад");
                            submenu_group = GenerateButtons(group_list, 1);

                            sentMessage = await botClient.EditMessageTextAsync(
                            messageId: update.CallbackQuery.Message.MessageId,
                            chatId: update.CallbackQuery.Message.Chat.Id,
                            text: "К сожалению, места закончились. Можете выбрать другую группу или связаться с администратором, набрав команду \"/help\"," +
                            " данные для связи будут внизу",
                            replyMarkup: submenu_group,
                            cancellationToken: cancellationToken);
                        }

                        return;

                    }

                }




                // переход на ввод фамилии
                foreach (var x in group_list)
                {
                    if (update.CallbackQuery.Data == x.Key)
                    {
                        int num_group = Convert.ToInt32(x.Key);

                        if (!users_list[chatId].User_Record.SubmenuDataOutput.ContainsKey(x.Key))
                            users_list[chatId].User_Record.SubmenuDataOutput.Add(x.Key, x.Value);

                        //if()
                        users_list[chatId].MakeRecordTimeAndDay(num_group, update.CallbackQuery.From.Id);
                        users_list[chatId].User_Record.Group = x.Key;

                        sentMessage = await botClient.EditMessageTextAsync(
                       messageId: update.CallbackQuery.Message.MessageId,
                       chatId: update.CallbackQuery.Message.Chat.Id,
                       text: $"<i><b>Ваши данные</b>\n" +
                           $"Направление: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Direction]}\n" +
                           $"Филиал: {users_list[chatId].User_Record.SubmenuDataOutput[users_list[chatId].User_Record.Filial]}\n" +
                           $"Группа: {x.Value}\n</i>" +
                           $"\nВведите ФИО ребенка, если нет отчества поставьте \"-\"",
                       replyMarkup: submenu_fio,
                       cancellationToken: cancellationToken,
                       parseMode: ParseMode.Html);

                        return;

                    }
                }
            }

            // Если произошла ошибка в программе и пользователь пытается дальше работать со старым меню
            else
            {
                chatId = 0;
                if (update.Type == UpdateType.Message && update.Message!.Type == MessageType.Text)
                {
                    chatId = update.Message.Chat.Id;
                    Console.WriteLine($"Received a 'работа со старым меню' in chat {chatId}.");
                }
                else if (update.CallbackQuery != null)
                {
                    chatId = update.CallbackQuery.Message.Chat.Id;
                    Console.WriteLine($"Received a 'работа со старым меню' in chat {chatId}.");
                }


                if (!users_list.ContainsKey(chatId))
                    users_list.Add(chatId, new UserData());

                mainmenu_list = new Dictionary<string, string>();

                if (SQL.IsUserExists(chatId))// проверка на добавление в БД
                {
                    users_list[chatId].IsEdit = true;
                    mainmenu_list.Add("запись в группе", "Редактирование записи");
                    mainmenu_list.Add("информация о записи", "Информация о записи");
                }
                else
                {
                    mainmenu_list.Add("записаться на занятия", "Записаться на занятия");
                }

                mainmenu = GenerateButtons(mainmenu_list, 1);


                sentMessage = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: $"Бот не смог отследить, на каком этапе записи вы были. Пожалуйста, продолжите работать с последним сообщением.\n\n" +
                $"Главное меню",
                replyMarkup: mainmenu,
                cancellationToken: cancellationToken);
                return;

                //sentMessage = await botClient.SendTextMessageAsync(
                //          chatId: update.CallbackQuery.Message.Chat.Id,
                //           text: "Произошла ошибка, попробуйте начать с начала набрав команду \"/start\".\n" +
                //       "Если ошибка повторяется, свяжитесь с администратором , набрав команду \"/help\", данные для связи будут внизу",
                //          cancellationToken: cancellationToken);
            }
        }
    }

    catch (Exception ex)
    {
        var ErrorMessage = ex switch
        {
            ApiRequestException apiRequestException
                => $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
            _ => ex.ToString()
        };
        Console.WriteLine(ErrorMessage);

       
           
        long chatId = 0;
        if (update.Message != null)
        {
            Console.WriteLine(update.Message.Text);
            await botClient.SendTextMessageAsync(
                           chatId: 1295972374,
                           text: $"Произошла ошибка, от {update.Message.From.Username}",
                           cancellationToken: cancellationToken);
            chatId = update.Message.Chat.Id; 
            Console.WriteLine($"Received a {update.Message.Text} in chat {chatId}.");
        }
        else if (update.CallbackQuery != null)
        {
        await botClient.SendTextMessageAsync(
                  chatId: 1295972374,
                  text: $"Произошла ошибка, от {update.CallbackQuery.From.Username}",
                  cancellationToken: cancellationToken);
        chatId = update.CallbackQuery.Message.Chat.Id;
            Console.WriteLine($"Received a data-{update.CallbackQuery.Data}, text-{update.CallbackQuery.Message.Text} in chat {chatId}.");
        }
        else
        {
            await botClient.SendTextMessageAsync(
                 chatId: 1295972374,
                 text: $"Произошла ошибка",
                 cancellationToken: cancellationToken);
            chatId = update.CallbackQuery.Message.Chat.Id;
            Console.WriteLine($"Received a 'пустое сообщение'.");
        }


        if (!users_list.ContainsKey(chatId))
            users_list.Add(chatId, new UserData());

        mainmenu_list = new Dictionary<string, string>();

        if (SQL.IsUserExists(chatId))// проверка на добавление в БД
        {
            users_list[chatId].IsEdit = true;
            mainmenu_list.Add("запись в группе", "Редактирование записи");
            mainmenu_list.Add("информация о записи", "Информация о записи");
        }
        else
        {
            mainmenu_list.Add("записаться на занятия", "Записаться на занятия");
        }

        mainmenu = GenerateButtons(mainmenu_list, 1);


        await botClient.SendTextMessageAsync(
        chatId: chatId,
        text: $"Бот не смог отследить, на каком этапе записи вы были. Пожалуйста, продолжите работать с последним сообщением.\n\n" +
        $"Главное меню",
        replyMarkup: mainmenu,
        cancellationToken: cancellationToken);
        return;


        //if (update.CallbackQuery != null)
        //{

        //    Message sentMessage = await botClient.SendTextMessageAsync(
        //               chatId: update.CallbackQuery.Message.Chat.Id,
        //                text: "Произошла ошибка, попробуйте начать с начала набрав команду \"/start\".\n" +
        //               "Если ошибка повторяется, свяжитесь с администратором , набрав команду \"/help\", данные для связи будут внизу",
        //               cancellationToken: cancellationToken);
        //}
        //else if (update.Message != null)
        //{
        //    Message sentMessage = await botClient.SendTextMessageAsync(
        //                    chatId: update.Message.Chat.Id,
        //                     text: "Произошла ошибка, попробуйте начать с начала набрав команду \"/start\".\n" +
        //               "Если ошибка повторяется, свяжитесь с администратором , набрав команду \"/help\", данные для связи будут внизу",
        //                    cancellationToken: cancellationToken);
        //}
        Console.WriteLine(ErrorMessage);
    }
}

Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
{
    var ErrorMessage = exception switch
    {
        ApiRequestException apiRequestException
            => $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
        _ => exception.ToString()
    };

    Console.WriteLine(ErrorMessage);
    return Task.CompletedTask;
}
