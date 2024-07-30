/******/ (() => { // webpackBootstrap
/******/ 	"use strict";
/******/ 	var __webpack_modules__ = ({

/***/ "./src/ExternalMethodDecorator.ts":
/*!****************************************!*\
  !*** ./src/ExternalMethodDecorator.ts ***!
  \****************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   ExternalMethod: () => (/* binding */ ExternalMethod)
/* harmony export */ });
/* harmony import */ var _constants_Statuses__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./constants/Statuses */ "./src/constants/Statuses.ts");

function ExternalMethod() {
    return function (target, propertyKey, descriptor) {
        var originalMethod = descriptor.value;
        descriptor.value = function (id, payload) {
            var prop = null;
            if (payload) {
                prop = tryToParseOrReturnString(payload);
            }
            try {
                var returnValue = originalMethod.apply(this, [prop]);
                if (returnValue instanceof Promise) {
                    returnValue
                        .then(function (value) { return window.MQ.addMessage(id, _constants_Statuses__WEBPACK_IMPORTED_MODULE_0__.Status.Success, value); })
                        .catch(function (e) { return window.MQ.addMessage(id, _constants_Statuses__WEBPACK_IMPORTED_MODULE_0__.Status.Error, e.message); });
                }
                else {
                    window.MQ.addMessage(id, _constants_Statuses__WEBPACK_IMPORTED_MODULE_0__.Status.Success, returnValue);
                }
            }
            catch (e) {
                window.MQ.addMessage(id, _constants_Statuses__WEBPACK_IMPORTED_MODULE_0__.Status.Error, e.message);
            }
        };
        return descriptor;
    };
}
var tryToParseOrReturnString = function (payload) {
    try {
        return JSON.parse(payload);
    }
    catch (e) {
        return payload;
    }
};


/***/ }),

/***/ "./src/MessagesQueue.ts":
/*!******************************!*\
  !*** ./src/MessagesQueue.ts ***!
  \******************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   MessagesQueue: () => (/* binding */ MessagesQueue)
/* harmony export */ });
var __spreadArray = (undefined && undefined.__spreadArray) || function (to, from, pack) {
    if (pack || arguments.length === 2) for (var i = 0, l = from.length, ar; i < l; i++) {
        if (ar || !(i in from)) {
            if (!ar) ar = Array.prototype.slice.call(from, 0, i);
            ar[i] = from[i];
        }
    }
    return to.concat(ar || Array.prototype.slice.call(from));
};
var MessagesQueue = /** @class */ (function () {
    function MessagesQueue() {
        this.messagesQueue = [];
        this.eventsQueue = [];
    }
    Object.defineProperty(MessagesQueue.prototype, "messages", {
        get: function () {
            if (this.messagesQueue.length > 0 || this.eventsQueue.length > 0) {
                var temp = {
                    messages: __spreadArray([], this.messagesQueue, true),
                    events: __spreadArray([], this.eventsQueue, true)
                };
                this.messagesQueue = [];
                this.eventsQueue = [];
                console.log(temp);
                return JSON.stringify(temp);
            }
            else {
                return "";
            }
        },
        enumerable: false,
        configurable: true
    });
    MessagesQueue.prototype.addMessage = function (id, status, message) {
        this.messagesQueue.push({ id: id, status: status, payload: typeof message === 'string' ? message : JSON.stringify(message) });
    };
    MessagesQueue.prototype.addEvent = function (id, message) {
        this.eventsQueue.push({ id: id, payload: typeof message === 'string' ? message : JSON.stringify(message) });
    };
    return MessagesQueue;
}());



/***/ }),

/***/ "./src/constants/Statuses.ts":
/*!***********************************!*\
  !*** ./src/constants/Statuses.ts ***!
  \***********************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   Status: () => (/* binding */ Status)
/* harmony export */ });
var Status;
(function (Status) {
    Status["Success"] = "Success";
    Status["Error"] = "Error";
})(Status || (Status = {}));


/***/ }),

/***/ "./src/constants/TelegramEvents.ts":
/*!*****************************************!*\
  !*** ./src/constants/TelegramEvents.ts ***!
  \*****************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   TelegramEvents: () => (/* binding */ TelegramEvents)
/* harmony export */ });
var TelegramEvents = {
    SettingsButtonClick: "OnSettingsButtonClick"
};


/***/ }),

/***/ "./src/providers/TelegramButton.ts":
/*!*****************************************!*\
  !*** ./src/providers/TelegramButton.ts ***!
  \*****************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   TelegramButton: () => (/* binding */ TelegramButton)
/* harmony export */ });
var TelegramButton = /** @class */ (function () {
    function TelegramButton(buttonApi, clickEvent) {
        this.buttonApi = buttonApi;
        this.clickEvent = clickEvent;
        this.handleClickEvent = this.handleClickEvent.bind(this);
    }
    TelegramButton.prototype.isVisible = function () {
        return this.buttonApi.isVisible;
    };
    TelegramButton.prototype.show = function () {
        this.buttonApi.show();
        this.subscribe();
    };
    TelegramButton.prototype.hide = function () {
        this.unsubscribe();
        this.buttonApi.hide();
    };
    TelegramButton.prototype.subscribe = function () {
        this.buttonApi.onClick(this.handleClickEvent);
    };
    TelegramButton.prototype.unsubscribe = function () {
        this.buttonApi.offClick(this.handleClickEvent);
    };
    TelegramButton.prototype.handleClickEvent = function (event) {
        window.MQ.addEvent(this.clickEvent, {});
    };
    return TelegramButton;
}());



/***/ }),

/***/ "./src/providers/TelegramProvider.ts":
/*!*******************************************!*\
  !*** ./src/providers/TelegramProvider.ts ***!
  \*******************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   TelegramProvider: () => (/* binding */ TelegramProvider)
/* harmony export */ });
/* harmony import */ var _ExternalMethodDecorator__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../ExternalMethodDecorator */ "./src/ExternalMethodDecorator.ts");
/* harmony import */ var _TelegramButton__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./TelegramButton */ "./src/providers/TelegramButton.ts");
/* harmony import */ var _constants_TelegramEvents__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../constants/TelegramEvents */ "./src/constants/TelegramEvents.ts");
var __decorate = (undefined && undefined.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};



var TelegramProvider = /** @class */ (function () {
    function TelegramProvider() {
        this.settingsButton = new _TelegramButton__WEBPACK_IMPORTED_MODULE_1__.TelegramButton(this.getApi().SettingsButton, _constants_TelegramEvents__WEBPACK_IMPORTED_MODULE_2__.TelegramEvents.SettingsButtonClick);
    }
    TelegramProvider.prototype.getApi = function () {
        var _a;
        return (_a = window === null || window === void 0 ? void 0 : window.Telegram) === null || _a === void 0 ? void 0 : _a.WebApp;
    };
    TelegramProvider.prototype.isAvailable = function () {
        var isAvailable = false;
        if (this.getApi()) {
            var webApp = window.Telegram.WebApp;
            isAvailable = webApp.initData !== "";
        }
        return isAvailable.toString();
    };
    TelegramProvider.prototype.getInitData = function () {
        console.log(this.getApi());
        console.log(this.getApi().initData);
        return this.getApi().initData;
    };
    TelegramProvider.prototype.setReady = function () {
        this.getApi().ready();
    };
    TelegramProvider.prototype.expandApp = function () {
        this.getApi().expand();
    };
    TelegramProvider.prototype.closeApp = function () {
        this.getApi().close();
    };
    TelegramProvider.prototype.setHeaderColor = function (color) {
        this.getApi().setHeaderColor(color);
    };
    TelegramProvider.prototype.sendMessageToBot = function (message) {
        this.getApi().sendData(message);
    };
    __decorate([
        (0,_ExternalMethodDecorator__WEBPACK_IMPORTED_MODULE_0__.ExternalMethod)()
    ], TelegramProvider.prototype, "isAvailable", null);
    return TelegramProvider;
}());



/***/ })

/******/ 	});
/************************************************************************/
/******/ 	// The module cache
/******/ 	var __webpack_module_cache__ = {};
/******/ 	
/******/ 	// The require function
/******/ 	function __webpack_require__(moduleId) {
/******/ 		// Check if module is in cache
/******/ 		var cachedModule = __webpack_module_cache__[moduleId];
/******/ 		if (cachedModule !== undefined) {
/******/ 			return cachedModule.exports;
/******/ 		}
/******/ 		// Create a new module (and put it into the cache)
/******/ 		var module = __webpack_module_cache__[moduleId] = {
/******/ 			// no module.id needed
/******/ 			// no module.loaded needed
/******/ 			exports: {}
/******/ 		};
/******/ 	
/******/ 		// Execute the module function
/******/ 		__webpack_modules__[moduleId](module, module.exports, __webpack_require__);
/******/ 	
/******/ 		// Return the exports of the module
/******/ 		return module.exports;
/******/ 	}
/******/ 	
/************************************************************************/
/******/ 	/* webpack/runtime/define property getters */
/******/ 	(() => {
/******/ 		// define getter functions for harmony exports
/******/ 		__webpack_require__.d = (exports, definition) => {
/******/ 			for(var key in definition) {
/******/ 				if(__webpack_require__.o(definition, key) && !__webpack_require__.o(exports, key)) {
/******/ 					Object.defineProperty(exports, key, { enumerable: true, get: definition[key] });
/******/ 				}
/******/ 			}
/******/ 		};
/******/ 	})();
/******/ 	
/******/ 	/* webpack/runtime/hasOwnProperty shorthand */
/******/ 	(() => {
/******/ 		__webpack_require__.o = (obj, prop) => (Object.prototype.hasOwnProperty.call(obj, prop))
/******/ 	})();
/******/ 	
/******/ 	/* webpack/runtime/make namespace object */
/******/ 	(() => {
/******/ 		// define __esModule on exports
/******/ 		__webpack_require__.r = (exports) => {
/******/ 			if(typeof Symbol !== 'undefined' && Symbol.toStringTag) {
/******/ 				Object.defineProperty(exports, Symbol.toStringTag, { value: 'Module' });
/******/ 			}
/******/ 			Object.defineProperty(exports, '__esModule', { value: true });
/******/ 		};
/******/ 	})();
/******/ 	
/************************************************************************/
var __webpack_exports__ = {};
/*!**********************!*\
  !*** ./src/index.ts ***!
  \**********************/
__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _MessagesQueue__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./MessagesQueue */ "./src/MessagesQueue.ts");
/* harmony import */ var _providers_TelegramProvider__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./providers/TelegramProvider */ "./src/providers/TelegramProvider.ts");


var messageQueue = new _MessagesQueue__WEBPACK_IMPORTED_MODULE_0__.MessagesQueue();
var telegramProvider = new _providers_TelegramProvider__WEBPACK_IMPORTED_MODULE_1__.TelegramProvider();
window.MQ = messageQueue;
window.TelegramProvider = telegramProvider;

/******/ })()
;
//# sourceMappingURL=data:application/json;charset=utf-8;base64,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QUNnQjtBQUU5RCxJQUFNLFlBQVksR0FBRyxJQUFJLHlEQUFhLEVBQUUsQ0FBQztBQUN6QyxJQUFNLGdCQUFnQixHQUFHLElBQUkseUVBQWdCLEVBQUUsQ0FBQztBQUVoRCxNQUFNLENBQUMsRUFBRSxHQUFHLFlBQVksQ0FBQztBQUN6QixNQUFNLENBQUMsZ0JBQWdCLEdBQUcsZ0JBQWdCLENBQUMiLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uLy4vc3JjL0V4dGVybmFsTWV0aG9kRGVjb3JhdG9yLnRzIiwid2VicGFjazovL3RlbGVncmFtLW1pbmlhcHAtaW50ZWdyYXRpb24vLi9zcmMvTWVzc2FnZXNRdWV1ZS50cyIsIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uLy4vc3JjL2NvbnN0YW50cy9TdGF0dXNlcy50cyIsIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uLy4vc3JjL2NvbnN0YW50cy9UZWxlZ3JhbUV2ZW50cy50cyIsIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uLy4vc3JjL3Byb3ZpZGVycy9UZWxlZ3JhbUJ1dHRvbi50cyIsIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uLy4vc3JjL3Byb3ZpZGVycy9UZWxlZ3JhbVByb3ZpZGVyLnRzIiwid2VicGFjazovL3RlbGVncmFtLW1pbmlhcHAtaW50ZWdyYXRpb24vd2VicGFjay9ib290c3RyYXAiLCJ3ZWJwYWNrOi8vdGVsZWdyYW0tbWluaWFwcC1pbnRlZ3JhdGlvbi93ZWJwYWNrL3J1bnRpbWUvZGVmaW5lIHByb3BlcnR5IGdldHRlcnMiLCJ3ZWJwYWNrOi8vdGVsZWdyYW0tbWluaWFwcC1pbnRlZ3JhdGlvbi93ZWJwYWNrL3J1bnRpbWUvaGFzT3duUHJvcGVydHkgc2hvcnRoYW5kIiwid2VicGFjazovL3RlbGVncmFtLW1pbmlhcHAtaW50ZWdyYXRpb24vd2VicGFjay9ydW50aW1lL21ha2UgbmFtZXNwYWNlIG9iamVjdCIsIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uLy4vc3JjL2luZGV4LnRzIl0sInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7U3RhdHVzfSBmcm9tIFwiLi9jb25zdGFudHMvU3RhdHVzZXNcIjtcblxuZXhwb3J0IGZ1bmN0aW9uIEV4dGVybmFsTWV0aG9kKCkge1xuICByZXR1cm4gZnVuY3Rpb24gKHRhcmdldDogYW55LCBwcm9wZXJ0eUtleTogc3RyaW5nLCBkZXNjcmlwdG9yOiBQcm9wZXJ0eURlc2NyaXB0b3IpIHtcbiAgICBjb25zdCBvcmlnaW5hbE1ldGhvZCA9IGRlc2NyaXB0b3IudmFsdWUhO1xuXG4gICAgZGVzY3JpcHRvci52YWx1ZSA9IGZ1bmN0aW9uKGlkOiBzdHJpbmcsIHBheWxvYWQ6IHN0cmluZykge1xuICAgICAgbGV0IHByb3AgPSBudWxsO1xuICAgICAgaWYocGF5bG9hZCkge1xuICAgICAgICBwcm9wID0gdHJ5VG9QYXJzZU9yUmV0dXJuU3RyaW5nKHBheWxvYWQpO1xuICAgICAgfVxuXG4gICAgICB0cnkge1xuICAgICAgICBjb25zdCByZXR1cm5WYWx1ZSA9IG9yaWdpbmFsTWV0aG9kLmFwcGx5KHRoaXMsIFtwcm9wXSk7XG4gICAgICAgIGlmKHJldHVyblZhbHVlIGluc3RhbmNlb2YgUHJvbWlzZSkge1xuICAgICAgICAgIHJldHVyblZhbHVlXG4gICAgICAgICAgICAudGhlbigodmFsdWU6IGFueSkgPT4gd2luZG93Lk1RLmFkZE1lc3NhZ2UoaWQsIFN0YXR1cy5TdWNjZXNzLCB2YWx1ZSkpXG4gICAgICAgICAgICAuY2F0Y2goKGU6IEVycm9yKSA9PiB3aW5kb3cuTVEuYWRkTWVzc2FnZShpZCwgU3RhdHVzLkVycm9yLCBlLm1lc3NhZ2UpKTtcbiAgICAgICAgfSBlbHNlIHtcbiAgICAgICAgICB3aW5kb3cuTVEuYWRkTWVzc2FnZShpZCwgU3RhdHVzLlN1Y2Nlc3MsIHJldHVyblZhbHVlKTtcbiAgICAgICAgfVxuICAgICAgfSBjYXRjaCAoZSkge1xuICAgICAgICB3aW5kb3cuTVEuYWRkTWVzc2FnZShpZCwgU3RhdHVzLkVycm9yLCBlLm1lc3NhZ2UpO1xuICAgICAgfVxuICAgIH07XG5cbiAgICByZXR1cm4gZGVzY3JpcHRvciBhcyB0eXBlb2YgdGFyZ2V0O1xuICB9O1xufVxuXG5jb25zdCB0cnlUb1BhcnNlT3JSZXR1cm5TdHJpbmcgPSAocGF5bG9hZDogc3RyaW5nKTogYW55ID0+IHtcbiAgdHJ5IHtcbiAgICByZXR1cm4gSlNPTi5wYXJzZShwYXlsb2FkKTtcbiAgfSBjYXRjaCAoZSkge1xuICAgIHJldHVybiBwYXlsb2FkO1xuICB9XG59O1xuIiwiaW1wb3J0IHtTdGF0dXN9IGZyb20gXCIuL2NvbnN0YW50cy9TdGF0dXNlc1wiO1xuXG5leHBvcnQgaW50ZXJmYWNlIElNZXNzYWdlc1F1ZXVlIHtcbiAgbWVzc2FnZXM6IHN0cmluZztcbiAgYWRkTWVzc2FnZTogKGlkOiBzdHJpbmcsIHN0YXR1czogU3RhdHVzLCBtZXNzYWdlOiBhbnkpID0+IHZvaWQ7XG4gIGFkZEV2ZW50OiAoaWQ6IHN0cmluZywgbWVzc2FnZTogYW55KSA9PiB2b2lkXG59XG5cbmV4cG9ydCBpbnRlcmZhY2UgSU1lc3NhZ2Uge1xuICBpZDogc3RyaW5nO1xuICBzdGF0dXM6IFN0YXR1cztcbiAgcGF5bG9hZDogYW55O1xufVxuXG5leHBvcnQgaW50ZXJmYWNlIElFdmVudCB7XG4gIGlkOiBzdHJpbmc7XG4gIHBheWxvYWQ6IGFueTtcbn1cblxuZXhwb3J0IGludGVyZmFjZSBSZXNwb25jZXMge1xuICBtZXNzYWdlczogSU1lc3NhZ2VbXTtcbiAgZXZlbnRzOiBJRXZlbnRbXTtcbn1cblxuZXhwb3J0IGNsYXNzIE1lc3NhZ2VzUXVldWUgaW1wbGVtZW50cyBJTWVzc2FnZXNRdWV1ZSB7XG4gIHByaXZhdGUgbWVzc2FnZXNRdWV1ZTogSU1lc3NhZ2VbXSA9IFtdO1xuICBwcml2YXRlIGV2ZW50c1F1ZXVlOiBJRXZlbnRbXSA9IFtdO1xuXG4gIHB1YmxpYyBnZXQgbWVzc2FnZXMoKSB7XG4gICAgaWYodGhpcy5tZXNzYWdlc1F1ZXVlLmxlbmd0aCA+IDAgfHwgdGhpcy5ldmVudHNRdWV1ZS5sZW5ndGggPiAwKSB7XG4gICAgICBjb25zdCB0ZW1wID0ge1xuICAgICAgICBtZXNzYWdlczogWy4uLnRoaXMubWVzc2FnZXNRdWV1ZV0sXG4gICAgICAgIGV2ZW50czogWy4uLnRoaXMuZXZlbnRzUXVldWVdXG4gICAgICB9XG4gICAgICB0aGlzLm1lc3NhZ2VzUXVldWUgPSBbXTtcbiAgICAgIHRoaXMuZXZlbnRzUXVldWUgPSBbXTtcbiAgICAgIGNvbnNvbGUubG9nKHRlbXApO1xuICAgICAgcmV0dXJuIEpTT04uc3RyaW5naWZ5KHRlbXApO1xuICAgIH0gZWxzZSB7XG4gICAgICByZXR1cm4gXCJcIjtcbiAgICB9XG4gIH1cblxuICBwdWJsaWMgYWRkTWVzc2FnZShpZDogc3RyaW5nLCBzdGF0dXM6IFN0YXR1cywgbWVzc2FnZTogYW55KSB7XG4gICAgdGhpcy5tZXNzYWdlc1F1ZXVlLnB1c2goe2lkLCBzdGF0dXMsIHBheWxvYWQ6IHR5cGVvZiBtZXNzYWdlID09PSAnc3RyaW5nJyA/IG1lc3NhZ2UgOiBKU09OLnN0cmluZ2lmeShtZXNzYWdlKX0pO1xuICB9XG4gIFxuICBwdWJsaWMgYWRkRXZlbnQoaWQ6IHN0cmluZywgbWVzc2FnZTogYW55KSB7XG4gICAgdGhpcy5ldmVudHNRdWV1ZS5wdXNoKHtpZCwgcGF5bG9hZDogdHlwZW9mIG1lc3NhZ2UgPT09ICdzdHJpbmcnID8gbWVzc2FnZSA6IEpTT04uc3RyaW5naWZ5KG1lc3NhZ2UpfSk7XG4gIH1cbn1cbiIsImV4cG9ydCBlbnVtIFN0YXR1cyB7XG4gIFN1Y2Nlc3MgPSBcIlN1Y2Nlc3NcIixcbiAgRXJyb3IgPSBcIkVycm9yXCJcbn1cbiIsImV4cG9ydCBjb25zdCBUZWxlZ3JhbUV2ZW50cyA9IHtcbiAgICBTZXR0aW5nc0J1dHRvbkNsaWNrOiBcIk9uU2V0dGluZ3NCdXR0b25DbGlja1wiXG59IiwiZXhwb3J0IGNsYXNzIFRlbGVncmFtQnV0dG9uXG57XG4gICAgcHJpdmF0ZSBidXR0b25BcGk6IGFueTtcbiAgICBwcml2YXRlIGNsaWNrRXZlbnQ6IHN0cmluZ1xuICAgIFxuICAgIGNvbnN0cnVjdG9yKGJ1dHRvbkFwaTogYW55LCBjbGlja0V2ZW50OiBzdHJpbmcpXG4gICAge1xuICAgICAgICB0aGlzLmJ1dHRvbkFwaSA9IGJ1dHRvbkFwaTtcbiAgICAgICAgdGhpcy5jbGlja0V2ZW50ID0gY2xpY2tFdmVudDtcbiAgICAgICAgdGhpcy5oYW5kbGVDbGlja0V2ZW50ID0gdGhpcy5oYW5kbGVDbGlja0V2ZW50LmJpbmQodGhpcyk7XG4gICAgfVxuICAgIFxuICAgIHB1YmxpYyBpc1Zpc2libGUoKSB7XG4gICAgICAgIHJldHVybiB0aGlzLmJ1dHRvbkFwaS5pc1Zpc2libGU7XG4gICAgfVxuXG4gICAgcHVibGljIHNob3coKSB7XG4gICAgICAgIHRoaXMuYnV0dG9uQXBpLnNob3coKTtcbiAgICAgICAgdGhpcy5zdWJzY3JpYmUoKTtcbiAgICB9XG5cbiAgICBwdWJsaWMgaGlkZSgpIHtcbiAgICAgICAgdGhpcy51bnN1YnNjcmliZSgpO1xuICAgICAgICB0aGlzLmJ1dHRvbkFwaS5oaWRlKCk7XG4gICAgfVxuXG4gICAgcHVibGljIHN1YnNjcmliZSgpIHtcbiAgICAgICAgdGhpcy5idXR0b25BcGkub25DbGljayh0aGlzLmhhbmRsZUNsaWNrRXZlbnQpO1xuICAgIH1cblxuICAgIHB1YmxpYyB1bnN1YnNjcmliZSgpIHtcbiAgICAgICAgdGhpcy5idXR0b25BcGkub2ZmQ2xpY2sodGhpcy5oYW5kbGVDbGlja0V2ZW50KTtcbiAgICB9XG4gICAgXG4gICAgcHJpdmF0ZSBoYW5kbGVDbGlja0V2ZW50KGV2ZW50OiBhbnkpXG4gICAge1xuICAgICAgICB3aW5kb3cuTVEuYWRkRXZlbnQodGhpcy5jbGlja0V2ZW50LCB7fSk7XG4gICAgfVxufSIsImltcG9ydCB7RXh0ZXJuYWxNZXRob2R9IGZyb20gXCIuLi9FeHRlcm5hbE1ldGhvZERlY29yYXRvclwiO1xuaW1wb3J0IHtJTWVzc2FnZXNRdWV1ZX0gZnJvbSBcIi4uL01lc3NhZ2VzUXVldWVcIjtcbmltcG9ydCB7VGVsZWdyYW1CdXR0b259IGZyb20gXCIuL1RlbGVncmFtQnV0dG9uXCI7XG5pbXBvcnQge1RlbGVncmFtRXZlbnRzfSBmcm9tIFwiLi4vY29uc3RhbnRzL1RlbGVncmFtRXZlbnRzXCI7XG5cbmV4cG9ydCBjbGFzcyBUZWxlZ3JhbVByb3ZpZGVyIHtcbiAgcHVibGljIHNldHRpbmdzQnV0dG9uOiBUZWxlZ3JhbUJ1dHRvbjtcbiAgXG4gIGNvbnN0cnVjdG9yKCkge1xuICAgIHRoaXMuc2V0dGluZ3NCdXR0b24gPSBuZXcgVGVsZWdyYW1CdXR0b24oXG4gICAgICAgIHRoaXMuZ2V0QXBpKCkuU2V0dGluZ3NCdXR0b24sXG4gICAgICAgIFRlbGVncmFtRXZlbnRzLlNldHRpbmdzQnV0dG9uQ2xpY2tcbiAgICApO1xuICB9XG4gIFxuICBwdWJsaWMgZ2V0QXBpKCkge1xuICAgIHJldHVybiB3aW5kb3c/LlRlbGVncmFtPy5XZWJBcHA7XG4gIH1cbiAgXG4gIEBFeHRlcm5hbE1ldGhvZCgpXG4gIHB1YmxpYyBpc0F2YWlsYWJsZSgpIDogc3RyaW5nIHtcbiAgICBsZXQgaXNBdmFpbGFibGUgPSBmYWxzZTtcbiAgICBpZiAodGhpcy5nZXRBcGkoKSkge1xuICAgICAgY29uc3Qgd2ViQXBwID0gd2luZG93LlRlbGVncmFtLldlYkFwcDtcbiAgICAgIGlzQXZhaWxhYmxlID0gd2ViQXBwLmluaXREYXRhICE9PSBcIlwiO1xuICAgIH1cbiAgICByZXR1cm4gaXNBdmFpbGFibGUudG9TdHJpbmcoKTtcbiAgfVxuXG4gIHB1YmxpYyBnZXRJbml0RGF0YSgpIDogc3RyaW5nIHtcbiAgICBjb25zb2xlLmxvZyh0aGlzLmdldEFwaSgpKTtcbiAgICBjb25zb2xlLmxvZyh0aGlzLmdldEFwaSgpLmluaXREYXRhKTtcbiAgICByZXR1cm4gdGhpcy5nZXRBcGkoKS5pbml0RGF0YTtcbiAgfVxuXG4gIHB1YmxpYyBzZXRSZWFkeSgpOiB2b2lkIHtcbiAgICB0aGlzLmdldEFwaSgpLnJlYWR5KCk7XG4gIH1cblxuICBwdWJsaWMgZXhwYW5kQXBwKCk6IHZvaWQge1xuICAgIHRoaXMuZ2V0QXBpKCkuZXhwYW5kKCk7XG4gIH1cblxuICBwdWJsaWMgY2xvc2VBcHAoKTogdm9pZCB7XG4gICAgdGhpcy5nZXRBcGkoKS5jbG9zZSgpO1xuICB9XG5cbiAgcHVibGljIHNldEhlYWRlckNvbG9yKGNvbG9yOiBzdHJpbmcpOiB2b2lkIHtcbiAgICB0aGlzLmdldEFwaSgpLnNldEhlYWRlckNvbG9yKGNvbG9yKTtcbiAgfVxuXG4gIHB1YmxpYyBzZW5kTWVzc2FnZVRvQm90KG1lc3NhZ2U6IHN0cmluZyk6IHZvaWQge1xuICAgIHRoaXMuZ2V0QXBpKCkuc2VuZERhdGEobWVzc2FnZSk7XG4gIH1cbn1cbiIsIi8vIFRoZSBtb2R1bGUgY2FjaGVcbnZhciBfX3dlYnBhY2tfbW9kdWxlX2NhY2hlX18gPSB7fTtcblxuLy8gVGhlIHJlcXVpcmUgZnVuY3Rpb25cbmZ1bmN0aW9uIF9fd2VicGFja19yZXF1aXJlX18obW9kdWxlSWQpIHtcblx0Ly8gQ2hlY2sgaWYgbW9kdWxlIGlzIGluIGNhY2hlXG5cdHZhciBjYWNoZWRNb2R1bGUgPSBfX3dlYnBhY2tfbW9kdWxlX2NhY2hlX19bbW9kdWxlSWRdO1xuXHRpZiAoY2FjaGVkTW9kdWxlICE9PSB1bmRlZmluZWQpIHtcblx0XHRyZXR1cm4gY2FjaGVkTW9kdWxlLmV4cG9ydHM7XG5cdH1cblx0Ly8gQ3JlYXRlIGEgbmV3IG1vZHVsZSAoYW5kIHB1dCBpdCBpbnRvIHRoZSBjYWNoZSlcblx0dmFyIG1vZHVsZSA9IF9fd2VicGFja19tb2R1bGVfY2FjaGVfX1ttb2R1bGVJZF0gPSB7XG5cdFx0Ly8gbm8gbW9kdWxlLmlkIG5lZWRlZFxuXHRcdC8vIG5vIG1vZHVsZS5sb2FkZWQgbmVlZGVkXG5cdFx0ZXhwb3J0czoge31cblx0fTtcblxuXHQvLyBFeGVjdXRlIHRoZSBtb2R1bGUgZnVuY3Rpb25cblx0X193ZWJwYWNrX21vZHVsZXNfX1ttb2R1bGVJZF0obW9kdWxlLCBtb2R1bGUuZXhwb3J0cywgX193ZWJwYWNrX3JlcXVpcmVfXyk7XG5cblx0Ly8gUmV0dXJuIHRoZSBleHBvcnRzIG9mIHRoZSBtb2R1bGVcblx0cmV0dXJuIG1vZHVsZS5leHBvcnRzO1xufVxuXG4iLCIvLyBkZWZpbmUgZ2V0dGVyIGZ1bmN0aW9ucyBmb3IgaGFybW9ueSBleHBvcnRzXG5fX3dlYnBhY2tfcmVxdWlyZV9fLmQgPSAoZXhwb3J0cywgZGVmaW5pdGlvbikgPT4ge1xuXHRmb3IodmFyIGtleSBpbiBkZWZpbml0aW9uKSB7XG5cdFx0aWYoX193ZWJwYWNrX3JlcXVpcmVfXy5vKGRlZmluaXRpb24sIGtleSkgJiYgIV9fd2VicGFja19yZXF1aXJlX18ubyhleHBvcnRzLCBrZXkpKSB7XG5cdFx0XHRPYmplY3QuZGVmaW5lUHJvcGVydHkoZXhwb3J0cywga2V5LCB7IGVudW1lcmFibGU6IHRydWUsIGdldDogZGVmaW5pdGlvbltrZXldIH0pO1xuXHRcdH1cblx0fVxufTsiLCJfX3dlYnBhY2tfcmVxdWlyZV9fLm8gPSAob2JqLCBwcm9wKSA9PiAoT2JqZWN0LnByb3RvdHlwZS5oYXNPd25Qcm9wZXJ0eS5jYWxsKG9iaiwgcHJvcCkpIiwiLy8gZGVmaW5lIF9fZXNNb2R1bGUgb24gZXhwb3J0c1xuX193ZWJwYWNrX3JlcXVpcmVfXy5yID0gKGV4cG9ydHMpID0+IHtcblx0aWYodHlwZW9mIFN5bWJvbCAhPT0gJ3VuZGVmaW5lZCcgJiYgU3ltYm9sLnRvU3RyaW5nVGFnKSB7XG5cdFx0T2JqZWN0LmRlZmluZVByb3BlcnR5KGV4cG9ydHMsIFN5bWJvbC50b1N0cmluZ1RhZywgeyB2YWx1ZTogJ01vZHVsZScgfSk7XG5cdH1cblx0T2JqZWN0LmRlZmluZVByb3BlcnR5KGV4cG9ydHMsICdfX2VzTW9kdWxlJywgeyB2YWx1ZTogdHJ1ZSB9KTtcbn07IiwiaW1wb3J0IHtNZXNzYWdlc1F1ZXVlfSBmcm9tIFwiLi9NZXNzYWdlc1F1ZXVlXCI7XG5pbXBvcnQge1RlbGVncmFtUHJvdmlkZXJ9IGZyb20gXCIuL3Byb3ZpZGVycy9UZWxlZ3JhbVByb3ZpZGVyXCI7XG5cbmNvbnN0IG1lc3NhZ2VRdWV1ZSA9IG5ldyBNZXNzYWdlc1F1ZXVlKCk7XG5jb25zdCB0ZWxlZ3JhbVByb3ZpZGVyID0gbmV3IFRlbGVncmFtUHJvdmlkZXIoKTtcblxud2luZG93Lk1RID0gbWVzc2FnZVF1ZXVlO1xud2luZG93LlRlbGVncmFtUHJvdmlkZXIgPSB0ZWxlZ3JhbVByb3ZpZGVyO1xuIl0sIm5hbWVzIjpbXSwic291cmNlUm9vdCI6IiJ9