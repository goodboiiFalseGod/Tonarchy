using System;
using System.Collections.Generic;
using System.Text;
using Api.Http.Utils;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Requests.DTO;
using Tonarchy.MiniGame.UI;
using UnityEngine.Networking;

namespace Tonarchy.MiniGame.Api.Http.Utils
{
	public static class Request
	{
		private const string ContentType = "application/json";
		private const int WEB_REQUEST_TIMEOUT = 15;

		public static async UniTask<TResultType> Post<TPayloadType, TResultType>(
			string url,
			TPayloadType payload,
			ConnectionErrorView connectionErrorView,
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			var payloadJson = JsonConvert.SerializeObject(payload);
			return await Post<TResultType>(url, connectionErrorView, payloadJson, headers);
		}

		public static async UniTask<TResultType> Post<TResultType>(
			string url,
			ConnectionErrorView connectionErrorView,
			string payload = "",
			Dictionary<string, string> headers = null
		) where TResultType : new()
		{
			var webRequest = UnityWebRequest.Post(url, payload, ContentType);

			using (webRequest)
			{
				webRequest.disposeUploadHandlerOnDispose = true;
				if (headers != null)
				{
					webRequest.AddHeaders(headers);
				}

				webRequest.timeout = WEB_REQUEST_TIMEOUT;

				if (payload != null)
				{
					var webRequestUploadHandler = CreateUploadHandler(payload);
					webRequest.uploadHandler = webRequestUploadHandler;
				}

				var answer = await webRequest.SendWebRequest();
				var json = webRequest.downloadHandler.text;

				if (answer == UnityWebRequest.Result.Success)
					return ParseJsonResponse<TResultType>(answer, json, webRequest);

				StringBuilder errorStringBuilder = new StringBuilder()
					.AppendLine(answer.ToString())
					.AppendLine(webRequest.responseCode.ToString())
					.AppendLine(webRequest.error);

				await connectionErrorView.RequestRetry(errorStringBuilder.ToString());
				return await Post<TResultType>(url, connectionErrorView, payload, headers);
			}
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

			webRequest.timeout = WEB_REQUEST_TIMEOUT;

			var answer = await webRequest.SendWebRequest();

			var json = webRequest.downloadHandler.text;
			
			if (answer == UnityWebRequest.Result.Success)
				return ParseJsonResponse<TResultType>(answer, json, webRequest);

			StringBuilder errorStringBuilder = new StringBuilder()
				.AppendLine(answer.ToString())
				.AppendLine(webRequest.responseCode.ToString())
				.AppendLine(webRequest.error);

			await connectionErrorView.RequestRetry(errorStringBuilder.ToString());
			return await Get<TResultType>(url, connectionErrorView, headers);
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