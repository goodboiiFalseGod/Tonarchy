export class TelegramButton
{
    private buttonApi: any;
    private clickEvent: string
    
    constructor(buttonApi: any, clickEvent: string)
    {
        this.buttonApi = buttonApi;
        this.clickEvent = clickEvent;
        this.handleClickEvent = this.handleClickEvent.bind(this);
    }
    
    public isVisible() {
        return this.buttonApi.isVisible;
    }

    public show() {
        this.buttonApi.show();
        this.subscribe();
    }

    public hide() {
        this.unsubscribe();
        this.buttonApi.hide();
    }

    public subscribe() {
        this.buttonApi.onClick(this.handleClickEvent);
    }

    public unsubscribe() {
        this.buttonApi.offClick(this.handleClickEvent);
    }
    
    private handleClickEvent(event: any)
    {
        window.MQ.addEvent(this.clickEvent, {});
    }
}