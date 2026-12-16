using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonAmplify.Core;
using AmazonAmplify.Core.Exceptions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Core.Request;
using AmazonAmplify.Core.Response;
using AmazonAmplify.Errors;
using AmazonAmplify.Models;
using AmazonAmplify.Requests.Domains;

namespace AmazonAmplify.Api;

public sealed class Domains
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Domains(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDomainAssociationResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDomainAssociation2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new domain association for an Amplify app. This action associates a custom domain with the Amplify app
    /// </remarks>
    public Task<CreateDomainAssociationResult> CreateDomainAssociation2(CreateDomainAssociation2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/domains"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDomainAssociationResult>(),
            CreateDomainAssociation2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDomainAssociationResult"/> of <see cref="CreateDomainAssociation2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a new domain association for an Amplify app. This action associates a custom domain with the Amplify app
    /// </remarks>
    public Task<ApiResult<CreateDomainAssociationResult, CreateDomainAssociation2Error>> CreateDomainAssociation2AsResult(CreateDomainAssociation2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/domains"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDomainAssociationResult>(),
            CreateDomainAssociation2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDomainAssociationResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDomainAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a domain association for an Amplify app.
    /// </remarks>
    public Task<DeleteDomainAssociationResult> DeleteDomainAssociation(DeleteDomainAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/domains/{domainName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("domainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDomainAssociationResult>(),
            DeleteDomainAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDomainAssociationResult"/> of <see cref="DeleteDomainAssociationError"/> instance.</returns>
    /// <remarks>
    /// Deletes a domain association for an Amplify app.
    /// </remarks>
    public Task<ApiResult<DeleteDomainAssociationResult, DeleteDomainAssociationError>> DeleteDomainAssociationAsResult(DeleteDomainAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/domains/{domainName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("domainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDomainAssociationResult>(),
            DeleteDomainAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDomainAssociationResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDomainAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the domain information for an Amplify app.
    /// </remarks>
    public Task<GetDomainAssociationResult> GetDomainAssociation(GetDomainAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/domains/{domainName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("domainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDomainAssociationResult>(),
            GetDomainAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDomainAssociationResult"/> of <see cref="GetDomainAssociationError"/> instance.</returns>
    /// <remarks>
    /// Returns the domain information for an Amplify app.
    /// </remarks>
    public Task<ApiResult<GetDomainAssociationResult, GetDomainAssociationError>> GetDomainAssociationAsResult(GetDomainAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/domains/{domainName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("domainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDomainAssociationResult>(),
            GetDomainAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDomainAssociationsResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainAssociations2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the domain associations for an Amplify app.
    /// </remarks>
    public Task<ListDomainAssociationsResult> ListDomainAssociations2(ListDomainAssociations2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/domains"),
            [new TemplateParam("appId", request.AppId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainAssociationsResult>(),
            ListDomainAssociations2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDomainAssociationsResult"/> of <see cref="ListDomainAssociations2Error"/> instance.</returns>
    /// <remarks>
    /// Returns the domain associations for an Amplify app.
    /// </remarks>
    public Task<ApiResult<ListDomainAssociationsResult, ListDomainAssociations2Error>> ListDomainAssociations2AsResult(ListDomainAssociations2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/domains"),
            [new TemplateParam("appId", request.AppId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainAssociationsResult>(),
            ListDomainAssociations2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDomainAssociationResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDomainAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new domain association for an Amplify app.
    /// </remarks>
    public Task<UpdateDomainAssociationResult> UpdateDomainAssociation(UpdateDomainAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/domains/{domainName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("domainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDomainAssociationResult>(),
            UpdateDomainAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDomainAssociationResult"/> of <see cref="UpdateDomainAssociationError"/> instance.</returns>
    /// <remarks>
    /// Creates a new domain association for an Amplify app.
    /// </remarks>
    public Task<ApiResult<UpdateDomainAssociationResult, UpdateDomainAssociationError>> UpdateDomainAssociationAsResult(UpdateDomainAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/domains/{domainName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("domainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDomainAssociationResult>(),
            UpdateDomainAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
