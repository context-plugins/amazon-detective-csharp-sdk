using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonDetective.Core;
using AmazonDetective.Core.Exceptions;
using AmazonDetective.Core.Models;
using AmazonDetective.Core.Request;
using AmazonDetective.Core.Response;
using AmazonDetective.Errors;
using AmazonDetective.Models;
using AmazonDetective.Requests.DataSources;

namespace AmazonDetective.Api;

public sealed class DataSources
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataSources(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Graph Member Datasources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetGraphMemberDatasourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetGraphMemberDatasourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets data source package information for the behavior graph.
    /// </remarks>
    public Task<BatchGetGraphMemberDatasourcesResponse> BatchGetGraphMemberDatasources(BatchGetGraphMemberDatasourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/graph/datasources/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetGraphMemberDatasourcesResponse>(),
            BatchGetGraphMemberDatasourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Membership Datasources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetMembershipDatasourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetMembershipDatasourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information on the data source package history for an account.
    /// </remarks>
    public Task<BatchGetMembershipDatasourcesResponse> BatchGetMembershipDatasources(BatchGetMembershipDatasourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/membership/datasources/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetMembershipDatasourcesResponse>(),
            BatchGetMembershipDatasourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Datasource Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDatasourcePackagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatasourcePackagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists data source packages in the behavior graph.
    /// </remarks>
    public Task<ListDatasourcePackagesResponse> ListDatasourcePackages(ListDatasourcePackagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/graph/datasources/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDatasourcePackagesResponse>(),
            ListDatasourcePackagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Datasource Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDatasourcePackagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a data source package for the Detective behavior graph.
    /// </remarks>
    public Task<string> UpdateDatasourcePackages(UpdateDatasourcePackagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/graph/datasources/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateDatasourcePackagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
