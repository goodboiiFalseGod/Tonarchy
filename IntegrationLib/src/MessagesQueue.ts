import {Status} from "./constants/Statuses";

export interface IMessagesQueue {
  messages: string;
  addMessage: (id: string, status: Status, message: any) => void;
  addEvent: (id: string, message: any) => void
}

export interface IMessage {
  id: string;
  status: Status;
  payload: any;
}

export interface IEvent {
  id: string;
  payload: any;
}

export interface Responces {
  messages: IMessage[];
  events: IEvent[];
}

export class MessagesQueue implements IMessagesQueue {
  private messagesQueue: IMessage[] = [];
  private eventsQueue: IEvent[] = [];

  public get messages() {
    if(this.messagesQueue.length > 0 || this.eventsQueue.length > 0) {
      const temp = {
        messages: [...this.messagesQueue],
        events: [...this.eventsQueue]
      }
      this.messagesQueue = [];
      this.eventsQueue = [];
      console.log(temp);
      return JSON.stringify(temp);
    } else {
      return "";
    }
  }

  public addMessage(id: string, status: Status, message: any) {
    this.messagesQueue.push({id, status, payload: typeof message === 'string' ? message : JSON.stringify(message)});
  }
  
  public addEvent(id: string, message: any) {
    this.eventsQueue.push({id, payload: typeof message === 'string' ? message : JSON.stringify(message)});
  }
}
