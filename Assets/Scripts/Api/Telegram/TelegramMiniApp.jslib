mergeInto(LibraryManager.library, {
    GetInitData: function () {
        const initData = window.Telegram.WebApp.initData;
        return this.EncodeString(initData);
    },
    EncodeString: function (str) {
        const bufferSize = lengthBytesUTF8(str) + 1;
        let buffer = _malloc(bufferSize);
        stringToUTF8(str, buffer, bufferSize);
        return buffer;
    }
});