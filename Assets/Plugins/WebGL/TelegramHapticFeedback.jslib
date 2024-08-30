mergeInto(LibraryManager.library, {
    Telegram_HapticFeedback_NotificationOccurred: function(type) {
        // Преобразуем тип из целочисленного значения в строку
        let typeStr;
        switch (type) {
            case 0:
                typeStr = "error";
                break;
            case 1:
                typeStr = "success";
                break;
            case 2:
                typeStr = "warning";
                break;
            default:
                return;
        }
        
        if (window.Telegram && window.Telegram.WebApp) {
            window.Telegram.WebApp.HapticFeedback.notificationOccurred(typeStr);
        }
    }
});
