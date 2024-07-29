import {ExternalMethod} from "../ExternalMethodDecorator";
import {IMessagesQueue} from "../MessagesQueue";

export class TelegramProvider {
  public getApi() {
    return window?.Telegram?.WebApp;
  }
  
  @ExternalMethod()
  public isAvailable() : boolean {
    let isAvailable = false;
    if (this.getApi()) {
      const webApp = window.Telegram.WebApp;
      isAvailable = webApp.initData !== "";
    }
    return isAvailable;
  }

  @ExternalMethod()
  public getInitData() : string {
    return this.getApi().initData;
  }

  @ExternalMethod()
  public setReady(): void {
    this.getApi().ready();
  }

  @ExternalMethod()
  public expandApp(): void {
    this.getApi().expand();
  }

  @ExternalMethod()
  public closeApp(): void {
    this.getApi().close();
  }

  @ExternalMethod()
  public setHeaderColor(color: string): void {
    this.getApi().setHeaderColor(color);
  }

  @ExternalMethod()
  public sendMessageToBot(message: string): void {
    this.getApi().sendData(message);
  }
}
