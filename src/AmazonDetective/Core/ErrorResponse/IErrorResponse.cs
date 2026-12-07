using System.Threading;
using System.Threading.Tasks;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
