mergeInto(LibraryManager.library, {
    Telegram_HapticFeedback_ImpactOccurred: function(style) {
        // Преобразуем стиль из целочисленного значения в строку
        let styleStr;
        switch (style) {
            case 0:
                styleStr = "light";
                break;
            case 1:
                styleStr = "medium";
                break;
            case 2:
                styleStr = "heavy";
                break;
            case 3:
                styleStr = "rigid";
                break;
            case 4:
                styleStr = "soft";
                break;
            default:
                return;
        }
        
        if (window.Telegram && window.Telegram.WebApp) {
            window.Telegram.WebApp.HapticFeedback.impactOccurred(styleStr);
        }
    }
});
