import {MessagesQueue} from "./MessagesQueue";
import {TelegramProvider} from "./providers/TelegramProvider";

const messageQueue = new MessagesQueue();
const providerFabric = new TelegramProvider();

window.MQ = messageQueue;
window.TelegramProvider = TelegramProvider;
