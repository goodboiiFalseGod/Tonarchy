using Tonarchy.MiniGame.Api.Telegram;

namespace Tonarchy.MiniGame
{
    public static class HapticFeedback
    {
        public enum NotificationType
        {
            Error = 0,
            Success = 1,
            Warning = 2
        }
        
        public static void TriggerHapticFeedback(NotificationType type)
        {
            // Вызов импортированного метода с передачей типа уведомления
            WebGLInterlayer.Telegram_HapticFeedback_NotificationOccurred((int)type);
        }
    }
}