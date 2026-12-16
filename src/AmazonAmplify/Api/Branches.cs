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
using AmazonAmplify.Requests.Branches;

namespace AmazonAmplify.Api;

public sealed class Branches
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Branches(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateBranchResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBranch2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new branch for an Amplify app.
    /// </remarks>
    public Task<CreateBranchResult> CreateBranch2(CreateBranch2Request request,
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
            CreateBranch2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateBranchResult"/> of <see cref="CreateBranch2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a new branch for an Amplify app.
    /// </remarks>
    public Task<ApiResult<CreateBranchResult, CreateBranch2Error>> CreateBranch2AsResult(CreateBranch2Request request,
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
            CreateBranch2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteBranchResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBranchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a branch for an Amplify app.
    /// </remarks>
    public Task<DeleteBranchResult> DeleteBranch(DeleteBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteBranchResult>(),
            DeleteBranchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteBranchResult"/> of <see cref="DeleteBranchError"/> instance.</returns>
    /// <remarks>
    /// Deletes a branch for an Amplify app.
    /// </remarks>
    public Task<ApiResult<DeleteBranchResult, DeleteBranchError>> DeleteBranchAsResult(DeleteBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteBranchResult>(),
            DeleteBranchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBranchResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBranchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a branch for an Amplify app.
    /// </remarks>
    public Task<GetBranchResult> GetBranch(GetBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBranchResult>(),
            GetBranchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetBranchResult"/> of <see cref="GetBranchError"/> instance.</returns>
    /// <remarks>
    /// Returns a branch for an Amplify app.
    /// </remarks>
    public Task<ApiResult<GetBranchResult, GetBranchError>> GetBranchAsResult(GetBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBranchResult>(),
            GetBranchError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListBranches2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the branches of an Amplify app.
    /// </remarks>
    public Task<ListBranchesResult> ListBranches2(ListBranches2Request request,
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
            ListBranches2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Branches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBranchesResult"/> of <see cref="ListBranches2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the branches of an Amplify app.
    /// </remarks>
    public Task<ApiResult<ListBranchesResult, ListBranches2Error>> ListBranches2AsResult(ListBranches2Request request,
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
            ListBranches2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBranchResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBranchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a branch for an Amplify app.
    /// </remarks>
    public Task<UpdateBranchResult> UpdateBranch(UpdateBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBranchResult>(),
            UpdateBranchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBranchResult"/> of <see cref="UpdateBranchError"/> instance.</returns>
    /// <remarks>
    /// Updates a branch for an Amplify app.
    /// </remarks>
    public Task<ApiResult<UpdateBranchResult, UpdateBranchError>> UpdateBranchAsResult(UpdateBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBranchResult>(),
            UpdateBranchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
