mergeInto(LibraryManager.library, {
    ApiIsAvailable: function() {
        let isAvailable = false;
        if (window.Telegram && window.Telegram.WebApp) {
            const webApp = window.Telegram.WebApp;
            isAvailable = webApp.initData !== "";
        }

        const bufferSize = lengthBytesUTF8(isAvailable.toString()) + 1;
        let buffer = _malloc(bufferSize);
        stringToUTF8(isAvailable.toString(), buffer, bufferSize);
        return buffer;
    },

    ApiIsAvailableAsync: function(id) {
        window.TelegramProvider.apiIsAvailable(UTF8ToString(id));
    },
    
    GetInitData: function () {
        return unityInstance.Module.ToCsStr(window.TelegramProvider.getInitData());
    },
    SetReady: function () {
        window.TelegramProvider.setReady();
    },
    ExpandApp: function () {
        window.TelegramProvider.expandApp();
    },
    CloseApp: function () {
        window.TelegramProvider.closeApp();
    },
    SetHeaderColor: function (color) {
        window.TelegramProvider.setHeaderColor(UTF8ToString(color));
    },
    SendMessageToBot: function (message) {
        window.TelegramProvider.sendMessageToBot(UTF8ToString(message));
    },
    SettingsButton_IsVisible: function () {
        window.TelegramProvider.settingsButton.isVisible();
    },
    SettingsButton_OnEvent: function () {
        window.TelegramProvider.settingsButton.onEvent();
    },
    SettingsButton_OffEvent: function () {
        window.TelegramProvider.settingsButton.offEvent();
    },
    SettingsButton_Show: function () {
        window.TelegramProvider.settingsButton.show();
    },
    SettingsButton_Hide: function () {
        window.TelegramProvider.settingsButton.hide();
    },
    
    GetResponses: function () {
        var responses = window.MQ.messages;
        var bufferSize = lengthBytesUTF8(responses) + 1;
        var buffer = _malloc(bufferSize);
        stringToUTF8(responses, buffer, bufferSize);
        return buffer;
    }
});