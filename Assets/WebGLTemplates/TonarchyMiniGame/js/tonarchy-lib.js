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
var MessagesQueue = /** @class */ (function () {
    function MessagesQueue() {
        this.messagesQueue = [];
        this.eventsQueue = [];
    }
    Object.defineProperty(MessagesQueue.prototype, "messages", {
        get: function () {
            if (this.messagesQueue.length > 0 || this.eventsQueue.length > 0) {
                var temp = {
                    messages: this.messagesQueue,
                    events: this.eventsQueue
                };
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
    function TelegramButton(buttonApi, clicEvent) {
        this.buttonApi = buttonApi;
        this.clicEvent = clicEvent;
    }
    TelegramButton.prototype.isVisible = function () {
        return this.buttonApi.isVisible;
    };
    TelegramButton.prototype.show = function () {
        return this.buttonApi.show();
    };
    TelegramButton.prototype.hide = function () {
        return this.buttonApi.hide();
    };
    TelegramButton.prototype.onClick = function () {
        return this.buttonApi.onClick(this.handleClickEvent);
    };
    TelegramButton.prototype.offClick = function () {
        return this.buttonApi.offClick(this.handleClickEvent);
    };
    TelegramButton.prototype.handleClickEvent = function (event) {
        window.MQ.addEvent(this.clicEvent, {});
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
var providerFabric = new _providers_TelegramProvider__WEBPACK_IMPORTED_MODULE_1__.TelegramProvider();
window.MQ = messageQueue;
window.TelegramProvider = _providers_TelegramProvider__WEBPACK_IMPORTED_MODULE_1__.TelegramProvider;

/******/ })()
;
//# sourceMappingURL=data:application/json;charset=utf-8;base64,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QUFDO0lBQ3hCLENBQUM7SUFFTSx5Q0FBYyxHQUFyQixVQUFzQixLQUFhO1FBQ2pDLElBQUksQ0FBQyxNQUFNLEVBQUUsQ0FBQyxjQUFjLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDdEMsQ0FBQztJQUVNLDJDQUFnQixHQUF2QixVQUF3QixPQUFlO1FBQ3JDLElBQUksQ0FBQyxNQUFNLEVBQUUsQ0FBQyxRQUFRLENBQUMsT0FBTyxDQUFDLENBQUM7SUFDbEMsQ0FBQztJQS9CRDtRQURDLHdFQUFjLEVBQUU7dURBUWhCO0lBeUJILHVCQUFDO0NBQUE7QUEvQzRCOzs7Ozs7O1VDTDdCO1VBQ0E7O1VBRUE7VUFDQTtVQUNBO1VBQ0E7VUFDQTtVQUNBO1VBQ0E7VUFDQTtVQUNBO1VBQ0E7VUFDQTtVQUNBO1VBQ0E7O1VBRUE7VUFDQTs7VUFFQTtVQUNBO1VBQ0E7Ozs7O1dDdEJBO1dBQ0E7V0FDQTtXQUNBO1dBQ0EseUNBQXlDLHdDQUF3QztXQUNqRjtXQUNBO1dBQ0E7Ozs7O1dDUEE7Ozs7O1dDQUE7V0FDQTtXQUNBO1dBQ0EsdURBQXVELGlCQUFpQjtXQUN4RTtXQUNBLGdEQUFnRCxhQUFhO1dBQzdEOzs7Ozs7Ozs7OztBQ044QztBQUNnQjtBQUU5RCxJQUFNLFlBQVksR0FBRyxJQUFJLHlEQUFhLEVBQUUsQ0FBQztBQUN6QyxJQUFNLGNBQWMsR0FBRyxJQUFJLHlFQUFnQixFQUFFLENBQUM7QUFFOUMsTUFBTSxDQUFDLEVBQUUsR0FBRyxZQUFZLENBQUM7QUFDekIsTUFBTSxDQUFDLGdCQUFnQixHQUFHLHlFQUFnQixDQUFDIiwic291cmNlcyI6WyJ3ZWJwYWNrOi8vdGVsZWdyYW0tbWluaWFwcC1pbnRlZ3JhdGlvbi8uL3NyYy9FeHRlcm5hbE1ldGhvZERlY29yYXRvci50cyIsIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uLy4vc3JjL01lc3NhZ2VzUXVldWUudHMiLCJ3ZWJwYWNrOi8vdGVsZWdyYW0tbWluaWFwcC1pbnRlZ3JhdGlvbi8uL3NyYy9jb25zdGFudHMvU3RhdHVzZXMudHMiLCJ3ZWJwYWNrOi8vdGVsZWdyYW0tbWluaWFwcC1pbnRlZ3JhdGlvbi8uL3NyYy9jb25zdGFudHMvVGVsZWdyYW1FdmVudHMudHMiLCJ3ZWJwYWNrOi8vdGVsZWdyYW0tbWluaWFwcC1pbnRlZ3JhdGlvbi8uL3NyYy9wcm92aWRlcnMvVGVsZWdyYW1CdXR0b24udHMiLCJ3ZWJwYWNrOi8vdGVsZWdyYW0tbWluaWFwcC1pbnRlZ3JhdGlvbi8uL3NyYy9wcm92aWRlcnMvVGVsZWdyYW1Qcm92aWRlci50cyIsIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uL3dlYnBhY2svYm9vdHN0cmFwIiwid2VicGFjazovL3RlbGVncmFtLW1pbmlhcHAtaW50ZWdyYXRpb24vd2VicGFjay9ydW50aW1lL2RlZmluZSBwcm9wZXJ0eSBnZXR0ZXJzIiwid2VicGFjazovL3RlbGVncmFtLW1pbmlhcHAtaW50ZWdyYXRpb24vd2VicGFjay9ydW50aW1lL2hhc093blByb3BlcnR5IHNob3J0aGFuZCIsIndlYnBhY2s6Ly90ZWxlZ3JhbS1taW5pYXBwLWludGVncmF0aW9uL3dlYnBhY2svcnVudGltZS9tYWtlIG5hbWVzcGFjZSBvYmplY3QiLCJ3ZWJwYWNrOi8vdGVsZWdyYW0tbWluaWFwcC1pbnRlZ3JhdGlvbi8uL3NyYy9pbmRleC50cyJdLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1N0YXR1c30gZnJvbSBcIi4vY29uc3RhbnRzL1N0YXR1c2VzXCI7XG5cbmV4cG9ydCBmdW5jdGlvbiBFeHRlcm5hbE1ldGhvZCgpIHtcbiAgcmV0dXJuIGZ1bmN0aW9uICh0YXJnZXQ6IGFueSwgcHJvcGVydHlLZXk6IHN0cmluZywgZGVzY3JpcHRvcjogUHJvcGVydHlEZXNjcmlwdG9yKSB7XG4gICAgY29uc3Qgb3JpZ2luYWxNZXRob2QgPSBkZXNjcmlwdG9yLnZhbHVlITtcblxuICAgIGRlc2NyaXB0b3IudmFsdWUgPSBmdW5jdGlvbihpZDogc3RyaW5nLCBwYXlsb2FkOiBzdHJpbmcpIHtcbiAgICAgIGxldCBwcm9wID0gbnVsbDtcbiAgICAgIGlmKHBheWxvYWQpIHtcbiAgICAgICAgcHJvcCA9IHRyeVRvUGFyc2VPclJldHVyblN0cmluZyhwYXlsb2FkKTtcbiAgICAgIH1cblxuICAgICAgdHJ5IHtcbiAgICAgICAgY29uc3QgcmV0dXJuVmFsdWUgPSBvcmlnaW5hbE1ldGhvZC5hcHBseSh0aGlzLCBbcHJvcF0pO1xuICAgICAgICBpZihyZXR1cm5WYWx1ZSBpbnN0YW5jZW9mIFByb21pc2UpIHtcbiAgICAgICAgICByZXR1cm5WYWx1ZVxuICAgICAgICAgICAgLnRoZW4oKHZhbHVlOiBhbnkpID0+IHdpbmRvdy5NUS5hZGRNZXNzYWdlKGlkLCBTdGF0dXMuU3VjY2VzcywgdmFsdWUpKVxuICAgICAgICAgICAgLmNhdGNoKChlOiBFcnJvcikgPT4gd2luZG93Lk1RLmFkZE1lc3NhZ2UoaWQsIFN0YXR1cy5FcnJvciwgZS5tZXNzYWdlKSk7XG4gICAgICAgIH0gZWxzZSB7XG4gICAgICAgICAgd2luZG93Lk1RLmFkZE1lc3NhZ2UoaWQsIFN0YXR1cy5TdWNjZXNzLCByZXR1cm5WYWx1ZSk7XG4gICAgICAgIH1cbiAgICAgIH0gY2F0Y2ggKGUpIHtcbiAgICAgICAgd2luZG93Lk1RLmFkZE1lc3NhZ2UoaWQsIFN0YXR1cy5FcnJvciwgZS5tZXNzYWdlKTtcbiAgICAgIH1cbiAgICB9O1xuXG4gICAgcmV0dXJuIGRlc2NyaXB0b3IgYXMgdHlwZW9mIHRhcmdldDtcbiAgfTtcbn1cblxuY29uc3QgdHJ5VG9QYXJzZU9yUmV0dXJuU3RyaW5nID0gKHBheWxvYWQ6IHN0cmluZyk6IGFueSA9PiB7XG4gIHRyeSB7XG4gICAgcmV0dXJuIEpTT04ucGFyc2UocGF5bG9hZCk7XG4gIH0gY2F0Y2ggKGUpIHtcbiAgICByZXR1cm4gcGF5bG9hZDtcbiAgfVxufTtcbiIsImltcG9ydCB7U3RhdHVzfSBmcm9tIFwiLi9jb25zdGFudHMvU3RhdHVzZXNcIjtcblxuZXhwb3J0IGludGVyZmFjZSBJTWVzc2FnZXNRdWV1ZSB7XG4gIG1lc3NhZ2VzOiBzdHJpbmc7XG4gIGFkZE1lc3NhZ2U6IChpZDogc3RyaW5nLCBzdGF0dXM6IFN0YXR1cywgbWVzc2FnZTogYW55KSA9PiB2b2lkO1xuICBhZGRFdmVudDogKGlkOiBzdHJpbmcsIG1lc3NhZ2U6IGFueSkgPT4gdm9pZFxufVxuXG5leHBvcnQgaW50ZXJmYWNlIElNZXNzYWdlIHtcbiAgaWQ6IHN0cmluZztcbiAgc3RhdHVzOiBTdGF0dXM7XG4gIHBheWxvYWQ6IGFueTtcbn1cblxuZXhwb3J0IGludGVyZmFjZSBJRXZlbnQge1xuICBpZDogc3RyaW5nO1xuICBwYXlsb2FkOiBhbnk7XG59XG5cbmV4cG9ydCBpbnRlcmZhY2UgUmVzcG9uY2VzIHtcbiAgbWVzc2FnZXM6IElNZXNzYWdlW107XG4gIGV2ZW50czogSUV2ZW50W107XG59XG5cbmV4cG9ydCBjbGFzcyBNZXNzYWdlc1F1ZXVlIGltcGxlbWVudHMgSU1lc3NhZ2VzUXVldWUge1xuICBwcml2YXRlIG1lc3NhZ2VzUXVldWU6IElNZXNzYWdlW10gPSBbXTtcbiAgcHJpdmF0ZSBldmVudHNRdWV1ZTogSUV2ZW50W10gPSBbXTtcblxuICBwdWJsaWMgZ2V0IG1lc3NhZ2VzKCkge1xuICAgIGlmKHRoaXMubWVzc2FnZXNRdWV1ZS5sZW5ndGggPiAwIHx8IHRoaXMuZXZlbnRzUXVldWUubGVuZ3RoID4gMCkge1xuICAgICAgY29uc3QgdGVtcCA9IHtcbiAgICAgICAgbWVzc2FnZXM6IHRoaXMubWVzc2FnZXNRdWV1ZSxcbiAgICAgICAgZXZlbnRzOiB0aGlzLmV2ZW50c1F1ZXVlXG4gICAgICB9XG4gICAgICByZXR1cm4gSlNPTi5zdHJpbmdpZnkodGVtcCk7XG4gICAgfSBlbHNlIHtcbiAgICAgIHJldHVybiBcIlwiO1xuICAgIH1cbiAgfVxuXG4gIHB1YmxpYyBhZGRNZXNzYWdlKGlkOiBzdHJpbmcsIHN0YXR1czogU3RhdHVzLCBtZXNzYWdlOiBhbnkpIHtcbiAgICB0aGlzLm1lc3NhZ2VzUXVldWUucHVzaCh7aWQsIHN0YXR1cywgcGF5bG9hZDogdHlwZW9mIG1lc3NhZ2UgPT09ICdzdHJpbmcnID8gbWVzc2FnZSA6IEpTT04uc3RyaW5naWZ5KG1lc3NhZ2UpfSk7XG4gIH1cbiAgXG4gIHB1YmxpYyBhZGRFdmVudChpZDogc3RyaW5nLCBtZXNzYWdlOiBhbnkpIHtcbiAgICB0aGlzLmV2ZW50c1F1ZXVlLnB1c2goe2lkLCBwYXlsb2FkOiB0eXBlb2YgbWVzc2FnZSA9PT0gJ3N0cmluZycgPyBtZXNzYWdlIDogSlNPTi5zdHJpbmdpZnkobWVzc2FnZSl9KTtcbiAgfVxufVxuIiwiZXhwb3J0IGVudW0gU3RhdHVzIHtcbiAgU3VjY2VzcyA9IFwiU3VjY2Vzc1wiLFxuICBFcnJvciA9IFwiRXJyb3JcIlxufVxuIiwiZXhwb3J0IGNvbnN0IFRlbGVncmFtRXZlbnRzID0ge1xuICAgIFNldHRpbmdzQnV0dG9uQ2xpY2s6IFwiT25TZXR0aW5nc0J1dHRvbkNsaWNrXCJcbn0iLCJleHBvcnQgY2xhc3MgVGVsZWdyYW1CdXR0b25cbntcbiAgICBwcml2YXRlIGJ1dHRvbkFwaTogYW55O1xuICAgIHByaXZhdGUgY2xpY0V2ZW50OiBzdHJpbmdcbiAgICBcbiAgICBjb25zdHJ1Y3RvcihidXR0b25BcGk6IGFueSwgY2xpY0V2ZW50OiBzdHJpbmcpXG4gICAge1xuICAgICAgICB0aGlzLmJ1dHRvbkFwaSA9IGJ1dHRvbkFwaTtcbiAgICAgICAgdGhpcy5jbGljRXZlbnQgPSBjbGljRXZlbnQ7XG4gICAgfVxuICAgIFxuICAgIHB1YmxpYyBpc1Zpc2libGUoKSB7XG4gICAgICAgIHJldHVybiB0aGlzLmJ1dHRvbkFwaS5pc1Zpc2libGU7XG4gICAgfVxuXG4gICAgcHVibGljIHNob3coKSB7XG4gICAgICAgIHJldHVybiB0aGlzLmJ1dHRvbkFwaS5zaG93KCk7XG4gICAgfVxuXG4gICAgcHVibGljIGhpZGUoKSB7XG4gICAgICAgIHJldHVybiB0aGlzLmJ1dHRvbkFwaS5oaWRlKCk7XG4gICAgfVxuXG4gICAgcHVibGljIG9uQ2xpY2soKSB7XG4gICAgICAgIHJldHVybiB0aGlzLmJ1dHRvbkFwaS5vbkNsaWNrKHRoaXMuaGFuZGxlQ2xpY2tFdmVudCk7XG4gICAgfVxuXG4gICAgcHVibGljIG9mZkNsaWNrKCkge1xuICAgICAgICByZXR1cm4gdGhpcy5idXR0b25BcGkub2ZmQ2xpY2sodGhpcy5oYW5kbGVDbGlja0V2ZW50KTtcbiAgICB9XG4gICAgXG4gICAgcHJpdmF0ZSBoYW5kbGVDbGlja0V2ZW50KGV2ZW50OiBhbnkpXG4gICAge1xuICAgICAgICB3aW5kb3cuTVEuYWRkRXZlbnQodGhpcy5jbGljRXZlbnQsIHt9KTtcbiAgICB9XG59IiwiaW1wb3J0IHtFeHRlcm5hbE1ldGhvZH0gZnJvbSBcIi4uL0V4dGVybmFsTWV0aG9kRGVjb3JhdG9yXCI7XG5pbXBvcnQge0lNZXNzYWdlc1F1ZXVlfSBmcm9tIFwiLi4vTWVzc2FnZXNRdWV1ZVwiO1xuaW1wb3J0IHtUZWxlZ3JhbUJ1dHRvbn0gZnJvbSBcIi4vVGVsZWdyYW1CdXR0b25cIjtcbmltcG9ydCB7VGVsZWdyYW1FdmVudHN9IGZyb20gXCIuLi9jb25zdGFudHMvVGVsZWdyYW1FdmVudHNcIjtcblxuZXhwb3J0IGNsYXNzIFRlbGVncmFtUHJvdmlkZXIge1xuICBwdWJsaWMgc2V0dGluZ3NCdXR0b246IFRlbGVncmFtQnV0dG9uO1xuICBcbiAgY29uc3RydWN0b3IoKSB7XG4gICAgdGhpcy5zZXR0aW5nc0J1dHRvbiA9IG5ldyBUZWxlZ3JhbUJ1dHRvbihcbiAgICAgICAgdGhpcy5nZXRBcGkoKS5TZXR0aW5nc0J1dHRvbixcbiAgICAgICAgVGVsZWdyYW1FdmVudHMuU2V0dGluZ3NCdXR0b25DbGlja1xuICAgICk7XG4gIH1cbiAgXG4gIHB1YmxpYyBnZXRBcGkoKSB7XG4gICAgcmV0dXJuIHdpbmRvdz8uVGVsZWdyYW0/LldlYkFwcDtcbiAgfVxuICBcbiAgQEV4dGVybmFsTWV0aG9kKClcbiAgcHVibGljIGlzQXZhaWxhYmxlKCkgOiBzdHJpbmcge1xuICAgIGxldCBpc0F2YWlsYWJsZSA9IGZhbHNlO1xuICAgIGlmICh0aGlzLmdldEFwaSgpKSB7XG4gICAgICBjb25zdCB3ZWJBcHAgPSB3aW5kb3cuVGVsZWdyYW0uV2ViQXBwO1xuICAgICAgaXNBdmFpbGFibGUgPSB3ZWJBcHAuaW5pdERhdGEgIT09IFwiXCI7XG4gICAgfVxuICAgIHJldHVybiBpc0F2YWlsYWJsZS50b1N0cmluZygpO1xuICB9XG5cbiAgcHVibGljIGdldEluaXREYXRhKCkgOiBzdHJpbmcge1xuICAgIHJldHVybiB0aGlzLmdldEFwaSgpLmluaXREYXRhO1xuICB9XG5cbiAgcHVibGljIHNldFJlYWR5KCk6IHZvaWQge1xuICAgIHRoaXMuZ2V0QXBpKCkucmVhZHkoKTtcbiAgfVxuXG4gIHB1YmxpYyBleHBhbmRBcHAoKTogdm9pZCB7XG4gICAgdGhpcy5nZXRBcGkoKS5leHBhbmQoKTtcbiAgfVxuXG4gIHB1YmxpYyBjbG9zZUFwcCgpOiB2b2lkIHtcbiAgICB0aGlzLmdldEFwaSgpLmNsb3NlKCk7XG4gIH1cblxuICBwdWJsaWMgc2V0SGVhZGVyQ29sb3IoY29sb3I6IHN0cmluZyk6IHZvaWQge1xuICAgIHRoaXMuZ2V0QXBpKCkuc2V0SGVhZGVyQ29sb3IoY29sb3IpO1xuICB9XG5cbiAgcHVibGljIHNlbmRNZXNzYWdlVG9Cb3QobWVzc2FnZTogc3RyaW5nKTogdm9pZCB7XG4gICAgdGhpcy5nZXRBcGkoKS5zZW5kRGF0YShtZXNzYWdlKTtcbiAgfVxufVxuIiwiLy8gVGhlIG1vZHVsZSBjYWNoZVxudmFyIF9fd2VicGFja19tb2R1bGVfY2FjaGVfXyA9IHt9O1xuXG4vLyBUaGUgcmVxdWlyZSBmdW5jdGlvblxuZnVuY3Rpb24gX193ZWJwYWNrX3JlcXVpcmVfXyhtb2R1bGVJZCkge1xuXHQvLyBDaGVjayBpZiBtb2R1bGUgaXMgaW4gY2FjaGVcblx0dmFyIGNhY2hlZE1vZHVsZSA9IF9fd2VicGFja19tb2R1bGVfY2FjaGVfX1ttb2R1bGVJZF07XG5cdGlmIChjYWNoZWRNb2R1bGUgIT09IHVuZGVmaW5lZCkge1xuXHRcdHJldHVybiBjYWNoZWRNb2R1bGUuZXhwb3J0cztcblx0fVxuXHQvLyBDcmVhdGUgYSBuZXcgbW9kdWxlIChhbmQgcHV0IGl0IGludG8gdGhlIGNhY2hlKVxuXHR2YXIgbW9kdWxlID0gX193ZWJwYWNrX21vZHVsZV9jYWNoZV9fW21vZHVsZUlkXSA9IHtcblx0XHQvLyBubyBtb2R1bGUuaWQgbmVlZGVkXG5cdFx0Ly8gbm8gbW9kdWxlLmxvYWRlZCBuZWVkZWRcblx0XHRleHBvcnRzOiB7fVxuXHR9O1xuXG5cdC8vIEV4ZWN1dGUgdGhlIG1vZHVsZSBmdW5jdGlvblxuXHRfX3dlYnBhY2tfbW9kdWxlc19fW21vZHVsZUlkXShtb2R1bGUsIG1vZHVsZS5leHBvcnRzLCBfX3dlYnBhY2tfcmVxdWlyZV9fKTtcblxuXHQvLyBSZXR1cm4gdGhlIGV4cG9ydHMgb2YgdGhlIG1vZHVsZVxuXHRyZXR1cm4gbW9kdWxlLmV4cG9ydHM7XG59XG5cbiIsIi8vIGRlZmluZSBnZXR0ZXIgZnVuY3Rpb25zIGZvciBoYXJtb255IGV4cG9ydHNcbl9fd2VicGFja19yZXF1aXJlX18uZCA9IChleHBvcnRzLCBkZWZpbml0aW9uKSA9PiB7XG5cdGZvcih2YXIga2V5IGluIGRlZmluaXRpb24pIHtcblx0XHRpZihfX3dlYnBhY2tfcmVxdWlyZV9fLm8oZGVmaW5pdGlvbiwga2V5KSAmJiAhX193ZWJwYWNrX3JlcXVpcmVfXy5vKGV4cG9ydHMsIGtleSkpIHtcblx0XHRcdE9iamVjdC5kZWZpbmVQcm9wZXJ0eShleHBvcnRzLCBrZXksIHsgZW51bWVyYWJsZTogdHJ1ZSwgZ2V0OiBkZWZpbml0aW9uW2tleV0gfSk7XG5cdFx0fVxuXHR9XG59OyIsIl9fd2VicGFja19yZXF1aXJlX18ubyA9IChvYmosIHByb3ApID0+IChPYmplY3QucHJvdG90eXBlLmhhc093blByb3BlcnR5LmNhbGwob2JqLCBwcm9wKSkiLCIvLyBkZWZpbmUgX19lc01vZHVsZSBvbiBleHBvcnRzXG5fX3dlYnBhY2tfcmVxdWlyZV9fLnIgPSAoZXhwb3J0cykgPT4ge1xuXHRpZih0eXBlb2YgU3ltYm9sICE9PSAndW5kZWZpbmVkJyAmJiBTeW1ib2wudG9TdHJpbmdUYWcpIHtcblx0XHRPYmplY3QuZGVmaW5lUHJvcGVydHkoZXhwb3J0cywgU3ltYm9sLnRvU3RyaW5nVGFnLCB7IHZhbHVlOiAnTW9kdWxlJyB9KTtcblx0fVxuXHRPYmplY3QuZGVmaW5lUHJvcGVydHkoZXhwb3J0cywgJ19fZXNNb2R1bGUnLCB7IHZhbHVlOiB0cnVlIH0pO1xufTsiLCJpbXBvcnQge01lc3NhZ2VzUXVldWV9IGZyb20gXCIuL01lc3NhZ2VzUXVldWVcIjtcbmltcG9ydCB7VGVsZWdyYW1Qcm92aWRlcn0gZnJvbSBcIi4vcHJvdmlkZXJzL1RlbGVncmFtUHJvdmlkZXJcIjtcblxuY29uc3QgbWVzc2FnZVF1ZXVlID0gbmV3IE1lc3NhZ2VzUXVldWUoKTtcbmNvbnN0IHByb3ZpZGVyRmFicmljID0gbmV3IFRlbGVncmFtUHJvdmlkZXIoKTtcblxud2luZG93Lk1RID0gbWVzc2FnZVF1ZXVlO1xud2luZG93LlRlbGVncmFtUHJvdmlkZXIgPSBUZWxlZ3JhbVByb3ZpZGVyO1xuIl0sIm5hbWVzIjpbXSwic291cmNlUm9vdCI6IiJ9