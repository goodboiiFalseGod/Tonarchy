import {IMessagesQueue} from "./src/MessagesQueue";
import {ProviderFabric} from "./src/ProviderFabric";
import {AbstractProvider} from "./src/providers/AbstractProvider";

declare global {
  interface Window {
    MQ: IMessagesQueue;
    TelegramProvider: any;
    Telegram: any;
  }
}
