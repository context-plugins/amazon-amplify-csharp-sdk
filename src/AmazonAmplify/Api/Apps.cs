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
using AmazonAmplify.Requests.Apps;

namespace AmazonAmplify.Api;

public sealed class Apps
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Apps(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create App
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAppResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new Amplify app.
    /// </remarks>
    public Task<CreateAppResult> CreateApp(CreateAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAppResult>(),
            CreateAppError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create App
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAppResult"/> of <see cref="CreateAppError"/> instance.</returns>
    /// <remarks>
    /// Creates a new Amplify app.
    /// </remarks>
    public Task<ApiResult<CreateAppResult, CreateAppError>> CreateAppAsResult(CreateAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAppResult>(),
            CreateAppError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateBranchResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBranchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new branch for an Amplify app.
    /// </remarks>
    public Task<CreateBranchResult> CreateBranch(CreateBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBranchResult>(),
            CreateBranchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateBranchResult"/> of <see cref="CreateBranchError"/> instance.</returns>
    /// <remarks>
    /// Creates a new branch for an Amplify app.
    /// </remarks>
    public Task<ApiResult<CreateBranchResult, CreateBranchError>> CreateBranchAsResult(CreateBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBranchResult>(),
            CreateBranchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDomainAssociationResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDomainAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new domain association for an Amplify app. This action associates a custom domain with the Amplify app
    /// </remarks>
    public Task<CreateDomainAssociationResult> CreateDomainAssociation(CreateDomainAssociationRequest request,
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
            CreateDomainAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Domain Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDomainAssociationResult"/> of <see cref="CreateDomainAssociationError"/> instance.</returns>
    /// <remarks>
    /// Creates a new domain association for an Amplify app. This action associates a custom domain with the Amplify app
    /// </remarks>
    public Task<ApiResult<CreateDomainAssociationResult, CreateDomainAssociationError>> CreateDomainAssociationAsResult(CreateDomainAssociationRequest request,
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
            CreateDomainAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete App
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAppResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an existing Amplify app specified by an app ID.
    /// </remarks>
    public Task<DeleteAppResult> DeleteApp(DeleteAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAppResult>(),
            DeleteAppError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete App
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAppResult"/> of <see cref="DeleteAppError"/> instance.</returns>
    /// <remarks>
    /// Deletes an existing Amplify app specified by an app ID.
    /// </remarks>
    public Task<ApiResult<DeleteAppResult, DeleteAppError>> DeleteAppAsResult(DeleteAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAppResult>(),
            DeleteAppError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get App
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAppResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns an existing Amplify app specified by an app ID.
    /// </remarks>
    public Task<GetAppResult> GetApp(GetAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAppResult>(),
            GetAppError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get App
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAppResult"/> of <see cref="GetAppError"/> instance.</returns>
    /// <remarks>
    /// Returns an existing Amplify app specified by an app ID.
    /// </remarks>
    public Task<ApiResult<GetAppResult, GetAppError>> GetAppAsResult(GetAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAppResult>(),
            GetAppError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Apps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAppsResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAppsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the existing Amplify apps.
    /// </remarks>
    public Task<ListAppsResult> ListApps(ListAppsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAppsResult>(),
            ListAppsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Apps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAppsResult"/> of <see cref="ListAppsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of the existing Amplify apps.
    /// </remarks>
    public Task<ApiResult<ListAppsResult, ListAppsError>> ListAppsAsResult(ListAppsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAppsResult>(),
            ListAppsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Branches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBranchesResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBranchesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the branches of an Amplify app.
    /// </remarks>
    public Task<ListBranchesResult> ListBranches(ListBranchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches"),
            [new TemplateParam("appId", request.AppId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBranchesResult>(),
            ListBranchesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Branches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBranchesResult"/> of <see cref="ListBranchesError"/> instance.</returns>
    /// <remarks>
    /// Lists the branches of an Amplify app.
    /// </remarks>
    public Task<ApiResult<ListBranchesResult, ListBranchesError>> ListBranchesAsResult(ListBranchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches"),
            [new TemplateParam("appId", request.AppId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBranchesResult>(),
            ListBranchesError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the domain associations for an Amplify app.
    /// </remarks>
    public Task<ListDomainAssociationsResult> ListDomainAssociations(ListDomainAssociationsRequest request,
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
            ListDomainAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDomainAssociationsResult"/> of <see cref="ListDomainAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Returns the domain associations for an Amplify app.
    /// </remarks>
    public Task<ApiResult<ListDomainAssociationsResult, ListDomainAssociationsError>> ListDomainAssociationsAsResult(ListDomainAssociationsRequest request,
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
            ListDomainAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update App
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAppResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Amplify app.
    /// </remarks>
    public Task<UpdateAppResult> UpdateApp(UpdateAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAppResult>(),
            UpdateAppError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update App
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAppResult"/> of <see cref="UpdateAppError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing Amplify app.
    /// </remarks>
    public Task<ApiResult<UpdateAppResult, UpdateAppError>> UpdateAppAsResult(UpdateAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAppResult>(),
            UpdateAppError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
