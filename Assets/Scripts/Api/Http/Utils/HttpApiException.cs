using System;

namespace Api.Http.Utils
{
	[Serializable]
	public class HttpApiException : Exception
	{
		public long code;

		public HttpApiException()
		{
		}
		
		public HttpApiException(string message) : base(message)
		{
		}
		
		public HttpApiException(long code, string message, Exception inner) : base(message, inner)
		{
			this.code = code;
		}
		
		public HttpApiException(long code, string message) : base(message)
		{
			this.code = code;
		}
	}
}