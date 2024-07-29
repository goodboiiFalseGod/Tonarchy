export class TelegramButton
{
    private buttonApi: any;
    private clicEvent: string
    
    constructor(buttonApi: any, clicEvent: string)
    {
        this.buttonApi = buttonApi;
        this.clicEvent = clicEvent;
    }
    
    public isVisible() {
        return this.buttonApi.isVisible;
    }

    public show() {
        return this.buttonApi.show();
    }

    public hide() {
        return this.buttonApi.hide();
    }

    public onClick() {
        return this.buttonApi.onClick(this.handleClickEvent);
    }

    public offClick() {
        return this.buttonApi.offClick(this.handleClickEvent);
    }
    
    private handleClickEvent(event: any)
    {
        window.MQ.addEvent(this.clicEvent, {});
    }
}