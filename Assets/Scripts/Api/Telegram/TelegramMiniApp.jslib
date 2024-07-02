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
    GetInitData: function () {
        const initData = window.Telegram.WebApp.initData;

        const bufferSize = lengthBytesUTF8(initData) + 1;
        let buffer = _malloc(bufferSize);
        stringToUTF8(initData, buffer, bufferSize);
        return buffer;
    },
    SetReady: function () {
        window.Telegram.WebApp.ready();
    },
    ExpandApp: function () {
        window.Telegram.WebApp.expand();
    },
    CloseApp: function () {
        window.Telegram.WebApp.close();
    },
    SetHeaderColor: function (color) {
        const encodedColor = Pointer_stringify(color)
        window.Telegram.WebApp.setHeaderColor(encodedColor);
    },
    SendMessageToBot: function (message) {
        const encodedMessage = Pointer_stringify(message);
        window.Telegram.WebApp.sendData(encodedMessage);
    },
    EncodeString: function (str) {
        const bufferSize = lengthBytesUTF8(str) + 1;
        let buffer = _malloc(bufferSize);
        stringToUTF8(str, buffer, bufferSize);
        return buffer;
    }
});