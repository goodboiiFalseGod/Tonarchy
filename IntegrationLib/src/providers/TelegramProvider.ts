import {ExternalMethod} from "../ExternalMethodDecorator";
import {IMessagesQueue} from "../MessagesQueue";
import {TelegramButton} from "./TelegramButton";
import {TelegramEvents} from "../constants/TelegramEvents";

export class TelegramProvider {
  public settingsButton: TelegramButton;
  
  constructor() {
    this.settingsButton = new TelegramButton(
        this.getApi().SettingsButton,
        TelegramEvents.SettingsButtonClick
    );
  }
  
  public getApi() {
    return window?.Telegram?.WebApp;
  }
  
  @ExternalMethod()
  public isAvailable() : string {
    let isAvailable = false;
    if (this.getApi()) {
      const webApp = window.Telegram.WebApp;
      isAvailable = webApp.initData !== "";
    }
    return isAvailable.toString();
  }

  public getInitData() : string {
    return this.getApi().initData;
  }

  public setReady(): void {
    this.getApi().ready();
  }

  public expandApp(): void {
    this.getApi().expand();
  }

  public closeApp(): void {
    this.getApi().close();
  }

  public setHeaderColor(color: string): void {
    this.getApi().setHeaderColor(color);
  }

  public sendMessageToBot(message: string): void {
    this.getApi().sendData(message);
  }
  
  public openTelegramLink(url: string): void {
    this.getApi().openTelegramLink(url);
  }

  public openLink(url: string): void {
    this.getApi().openLink(url);
  }
}
