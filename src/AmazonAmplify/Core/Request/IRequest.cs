using System.Net.Http;

namespace AmazonAmplify.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
