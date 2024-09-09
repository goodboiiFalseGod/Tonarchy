using System;
using System.Collections.Generic;
using System.Text;
using Api.Http.Utils;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Requests.DTO;
using Tonarchy.MiniGame.UI;
using UnityEngine;
using UnityEngine.Networking;

namespace Tonarchy.MiniGame.Api.Http.Utils
{
	public static class Request
	{
		private const string ContentType = "application/json";
		
		public static UniTask<TResultType> Post<TPayloadType, TResultType>(
			string url,
			TPayloadType payload,
			ConnectionErrorView connectionErrorView,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			var payloadJson = JsonConvert.SerializeObject(payload);
			var webRequest = UnityWebRequest.Post(url, payloadJson, ContentType);
			return SendChangeRequest<TResultType>(webRequest, connectionErrorView, payloadJson, headers);
		}

		public static UniTask<TResultType> Post<TResultType>(
			string url,
			ConnectionErrorView connectionErrorView,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			var webRequest = UnityWebRequest.Post(url, string.Empty, ContentType);
			return SendChangeRequest<TResultType>(webRequest, connectionErrorView, headers: headers);
		}

		public static UniTask<TResultType> Put<TPayloadType, TResultType>(
			string url,
			TPayloadType payload,
			ConnectionErrorView connectionErrorView,
			Dictionary<string, string> headers = null
		)
		{
			var payloadJson = JsonConvert.SerializeObject(payload);
			var webRequest = UnityWebRequest.Put(url, payloadJson);
			return SendChangeRequest<TResultType>(webRequest, connectionErrorView, payloadJson, headers);
		}

		public static async UniTask<TResultType> Get<TResultType>(
			string url,
			ConnectionErrorView connectionErrorView,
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
			
			if (answer == UnityWebRequest.Result.Success)
				return ParseJsonResponse<TResultType>(answer, json, webRequest);

			StringBuilder errorStringBuilder = new StringBuilder()
				.AppendLine(answer.ToString())
				.AppendLine(webRequest.responseCode.ToString())
				.AppendLine(webRequest.error);

			await connectionErrorView.Show(errorStringBuilder.ToString());
			return await Get<TResultType>(url, connectionErrorView, headers);
		}

		private static async UniTask<TResultType> SendChangeRequest<TResultType>(
			UnityWebRequest request,
			ConnectionErrorView connectionErrorView,
			string payloadJson = null,
			Dictionary<string, string> headers = null
		)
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

				if (answer == UnityWebRequest.Result.Success)
					return ParseJsonResponse<TResultType>(answer, json, request);

				StringBuilder errorStringBuilder = new StringBuilder()
					.AppendLine(answer.ToString())
					.AppendLine(request.responseCode.ToString())
					.AppendLine(request.error);

				await connectionErrorView.Show(errorStringBuilder.ToString());
				return await SendChangeRequest<TResultType>(request, connectionErrorView, payloadJson, headers);
			}
		}

		private static TResultType ParseJsonResponse<TResultType>(UnityWebRequest.Result answer, string json,
			UnityWebRequest request)
		{
			switch (answer)
			{
				case UnityWebRequest.Result.Success:
					JsonResponseBase<TResultType> result = null;
					try
					{
						result = JsonConvert.DeserializeObject<JsonResponseBase<TResultType>>(json);
					}
					catch (Exception e)
					{
						throw new HttpApiException(e.Message);
					}

					if (result.Error)
					{
						throw new HttpApiException(result.Code, result.Message);
					}
				
					return result.Payload;
				default:
					throw new HttpApiException(request.responseCode, request.error);
			}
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