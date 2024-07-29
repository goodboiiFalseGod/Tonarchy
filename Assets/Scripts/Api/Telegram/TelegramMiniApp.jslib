mergeInto(LibraryManager.library, {
    ApiIsAvailable: function(id) {
        window.TelegramProvider.apiIsAvailable(UTF8ToString(id));
    },
    GetInitData: function (id) {
        const initData = window.Telegram.WebApp.initData;
        window.TelegramProvider.getInitData(UTF8ToString(id));
    },
    SetReady: function (id) {
        window.TelegramProvider.setReady(UTF8ToString(id));
    },
    ExpandApp: function (id) {
        window.TelegramProvider.expandApp(UTF8ToString(id));
    },
    CloseApp: function (id) {
        window.TelegramProvider.closeApp(UTF8ToString(id));
    },
    SetHeaderColor: function (id, color) {
        window.TelegramProvider.SetHeaderColor(
            UTF8ToString(id),
            UTF8ToString(color)
        );
    },
    SendMessageToBot: function (id, message) {
        window.TelegramProvider.sendMessageToBot(
            UTF8ToString(id),
            UTF8ToString(color)
        );
    },
    
    GetResponses: function () {
        var responses = window.MQ.messages;
        var bufferSize = lengthBytesUTF8(responses) + 1;
        var buffer = _malloc(bufferSize);
        stringToUTF8(responses, buffer, bufferSize);
        return buffer;
    }
});