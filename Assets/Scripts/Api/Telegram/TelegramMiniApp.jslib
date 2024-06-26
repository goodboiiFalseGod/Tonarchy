mergeInto(LibraryManager.library, {
    GetInitData: function () {
        const initData = window.Telegram.WebApp.initData;
        return this.EncodeString(initData);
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
    EncodeString: function (str) {
        const bufferSize = lengthBytesUTF8(str) + 1;
        let buffer = _malloc(bufferSize);
        stringToUTF8(str, buffer, bufferSize);
        return buffer;
    }
});