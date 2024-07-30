import {MessagesQueue} from "./MessagesQueue";
import {TelegramProvider} from "./providers/TelegramProvider";

const messageQueue = new MessagesQueue();
const telegramProvider = new TelegramProvider();

window.MQ = messageQueue;
window.TelegramProvider = telegramProvider;
