using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Telegram.Constants;
using Tonarchy.MiniGame.Api.Telegram.DTO;
using UnityEngine;

namespace Tonarchy.MiniGame.Api.Telegram
{
	internal class WebGLCommunicationProtocol
	{
		public event EventHandler<WebGLEventDTO> OnEvent;
		
		private readonly Dictionary<string, UniTaskCompletionSource<WebGLMessageDTO>> _completionSources = new();

		private CancellationTokenSource _cancellationTokenSource;

		public async UniTaskVoid StartReceiveCycle()
		{
			_cancellationTokenSource = new CancellationTokenSource();
			var token = _cancellationTokenSource.Token;
			while (!token.IsCancellationRequested)
			{
				ReceiveMessages();

				await UniTask.Yield(PlayerLoopTiming.Update);
			}
		}

		public string GenerateId()
		{
			var id = Guid.NewGuid().ToString();

			var completionTask = new UniTaskCompletionSource<WebGLMessageDTO>();
			_completionSources.Add(id, completionTask);

			return id;
		}

		public async UniTask<WebGLMessageDTO> WaitForAnswer(string id)
		{
			var completionTask = _completionSources[id];
			var answer = await completionTask.Task;
			_completionSources.Remove(id);

			return answer;
		}

		public void Disconnect()
		{
			_cancellationTokenSource.Cancel();
			if (_completionSources.Count > 0)
			{
				CompleteAllSources();
			}
		}

		private void ReceiveMessages()
		{
			var json = WebGLInterlayer.GetResponses();
			if (String.IsNullOrEmpty(json))
			{
				return;
			}

			var response = JsonConvert.DeserializeObject<WebGLResponseDTO>(json);

			foreach (var message in response.Messages)
			{
				if (_completionSources.ContainsKey(message.Id))
				{
					var completionSource = _completionSources[message.Id];
					completionSource.TrySetResult(message);
				}
			}

			foreach (var eventDto in response.Events)
			{
				OnEvent?.Invoke(this, eventDto);
			}
		}

		private void CompleteAllSources()
		{
			foreach (var entry in _completionSources)
			{
				var answer = new WebGLMessageDTO
				{
					Id = entry.Key,
					Status = WebGLMessageStatus.Error,
					Payload = "Answer was not received before protocol disconnected"
				};
				entry.Value.TrySetResult(answer);
			}

			_completionSources.Clear();
		}
	}
}