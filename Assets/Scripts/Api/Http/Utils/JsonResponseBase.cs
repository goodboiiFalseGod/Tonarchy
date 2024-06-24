using System;
using Newtonsoft.Json;

namespace Requests.DTO
{
	[Serializable]
	public class JsonResponseBase<TResultType>
	{
		[JsonProperty(PropertyName = "error", NullValueHandling = NullValueHandling.Ignore)]
		public bool Error;
		
		[JsonProperty(PropertyName = "message", NullValueHandling = NullValueHandling.Ignore)]
		public string Message;

		[JsonProperty(PropertyName = "code", NullValueHandling = NullValueHandling.Ignore)]
		public long Code;
		
		[JsonProperty(PropertyName = "success", NullValueHandling = NullValueHandling.Ignore)]
		public bool Success;
		
		[JsonProperty(PropertyName = "payload", NullValueHandling = NullValueHandling.Ignore)]
		public TResultType Payload;
	}
}