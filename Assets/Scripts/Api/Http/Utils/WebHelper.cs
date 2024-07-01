using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Requests.DTO;
using UnityEngine;
using UnityEngine.Networking;

namespace Tonarchy.MiniGame.Api.Http.Utils
{
	public static class Request
	{
		private const string ContentType = "application/json";
		
		public static UniTask<JsonResponseBase<TResultType>> Post<TPayloadType, TResultType>(
			string url,
			TPayloadType payload,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			var payloadJson = JsonConvert.SerializeObject(payload);
			var webRequest = UnityWebRequest.Post(url, payloadJson, ContentType);
			return SendChangeRequest<TResultType>(webRequest, payloadJson, headers);
		}

		public static UniTask<JsonResponseBase<TResultType>> Post<TResultType>(
			string url,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			var webRequest = UnityWebRequest.Post(url, string.Empty, ContentType);
			return SendChangeRequest<TResultType>(webRequest, headers: headers);
		}

		public static UniTask<JsonResponseBase<TResultType>> Put<TPayloadType, TResultType>(
			string url,
			TPayloadType payload,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			var payloadJson = JsonConvert.SerializeObject(payload);
			var webRequest = UnityWebRequest.Put(url, payloadJson);
			return SendChangeRequest<TResultType>(webRequest, payloadJson, headers);
		}
		
		public static UniTask<JsonResponseBase<TResultType>> Put<TResultType>(
			string url,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			var webRequest = UnityWebRequest.Put(url, String.Empty);
			return SendChangeRequest<TResultType>(webRequest, headers: headers);
		}

		public static async UniTask<JsonResponseBase<TResultType>> Get<TResultType>(
			string url,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			using var webRequest = UnityWebRequest.Get(url);
			if (headers != null)
			{
				webRequest.AddHeaders(headers);
			}

			webRequest.timeout = 60;

			var answer = await webRequest.SendWebRequest();

			var json = webRequest.downloadHandler.text;

			return ParseJsonResponse<TResultType>(answer, json, webRequest);
		}

		private static async UniTask<JsonResponseBase<TResultType>> SendChangeRequest<TResultType>(
			UnityWebRequest request,
			string payloadJson = null,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			using (request)
			{
				request.disposeUploadHandlerOnDispose = true;
				if (headers != null)
				{
					request.AddHeaders(headers);
				}

				request.timeout = 60;

				if (payloadJson != null)
				{
					var webRequestUploadHandler = CreateUploadHandler(payloadJson);
					request.uploadHandler = webRequestUploadHandler;
				}

				var answer = await request.SendWebRequest();
				var json = request.downloadHandler.text;

				return ParseJsonResponse<TResultType>(answer, json, request);
			}
		}

		private static JsonResponseBase<TResultType> ParseJsonResponse<TResultType>(UnityWebRequest.Result answer, string json,
			UnityWebRequest request) where TResultType : new()
		{
			var result = new JsonResponseBase<TResultType>();
			switch (answer)
			{
				case UnityWebRequest.Result.Success:
					try
					{
						var body = JsonConvert.DeserializeObject<TResultType>(json);
						result.Success = true;
						result.Payload = body;
					}
					catch (Exception e)
					{
						result.Error = true;
						result.Message = e.Message;
					}
					break;
				default:
					result.Error = true;
					result.Code = request.responseCode;
					result.Message = request.error;
					break;
			}

			return result;
		}

		private static void AddHeaders(this UnityWebRequest request, Dictionary<string, string> headers)
		{
			foreach (var entryHeader in headers)
			{
				request.SetRequestHeader(entryHeader.Key, entryHeader.Value);
			}
		}

		private static UploadHandler CreateUploadHandler(string payload)
		{
			var payloadBytes = Encoding.UTF8.GetBytes(payload);
			var uploadHandler = new UploadHandlerRaw(payloadBytes);
			uploadHandler.contentType = ContentType;
			return uploadHandler;
		}
	}
}