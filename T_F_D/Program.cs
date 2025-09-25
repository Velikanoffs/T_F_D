using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

using var cts = new CancellationTokenSource();
var bot = new TelegramBotClient("8489817277:AAHBrT44WZ250I9miCYO049kEXcuUSpF1XQ", cancellationToken: cts.Token);
var me = await bot.GetMe();
bot.OnError += OnError;
bot.OnMessage += OnMessage;
bot.OnUpdate += OnUpdate;

Console.WriteLine($"@{me.Username} is running... Press Enter to terminate");
Console.ReadLine();
cts.Cancel();

async Task OnError(Exception exception, HandleErrorSource source)
{
    Console.WriteLine(exception);
}

async Task OnMessage(Message msg, UpdateType type)
{
    string a = "Мышцы Рук";
    string b = "Отвердение пресса";
    string c = "Кардио";
    string d = "Поднятие МОТВАЦИИ";

    if (msg.Text == "/start")
    {
        await bot.SendMessage(msg.Chat, $"Здравствуйте, Зажравшийся {msg.From.FirstName}! Может сегодня чего-нибудь поделаешь?",
            replyMarkup: new InlineKeyboardButton[] { a, b, c, d }); 
    }
}

async Task OnUpdate(Update update)
{
    string a = "Мышцы Рук";
    string b = "Отвердение пресса";
    string c = "Кардио";
    string d = "Поднятие МОТВАЦИИ";

    if (update is { CallbackQuery: { } query })
    {
        await bot.AnswerCallbackQuery(query.Id, $"Вы выбрали {query.Data}");
        await bot.SendMessage(query.Message!.Chat, $"{query.From.FirstName} надавил пальцами на {query.Data}. Вот список упражениний:");

        if (query.Data == a)
        {
            await bot.SendMessage(query.Message!.Chat, "Сгибания рук с бутылками 1 подход, пока идет реклама 228 раз");
        }
        else if (query.Data == b)
        {
            await bot.SendMessage(query.Message!.Chat, "Пресс 3 тыщи раз");
        }
        else if (query.Data == c)
        {
            await bot.SendMessage(query.Message!.Chat, "Побег от ответственности от Евгения Михайловича");
        }
        else if (query.Data == d)
        {
            Console.WriteLine(AppDomain.CurrentDomain.BaseDirectory + "Войтенко.png");
            FileStream fstream = new FileStream(AppDomain.CurrentDomain.BaseDirectory + "/Войтенко.png", FileMode.OpenOrCreate);
            await bot.SendPhoto(query.Message!.Chat.Id, fstream);
            await bot.SendMessage(query.Message!.Chat, "Зачем тебе армия, когда есть мои тренировки? Здесь я и генерал, и рядовой. И дембель — по собственному желанию!");
        }
        await bot.SendMessage(query.Message!.Chat, $"Что-нибудь ещё, лежебокич {query.From.FirstName}?",
            replyMarkup: new InlineKeyboardButton[] { a, b, c, d });
    }
}
