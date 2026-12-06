using System.Threading;
using System.Threading.Tasks;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
