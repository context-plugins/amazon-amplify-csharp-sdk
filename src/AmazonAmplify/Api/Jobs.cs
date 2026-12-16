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
using AmazonAmplify.Requests.Jobs;

namespace AmazonAmplify.Api;

public sealed class Jobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Jobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteJobResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a job for a branch of an Amplify app.
    /// </remarks>
    public Task<DeleteJobResult> DeleteJob(DeleteJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs/{jobId}"),
            [
                new TemplateParam("appId", request.AppId),
                new TemplateParam("branchName", request.BranchName),
                new TemplateParam("jobId", request.JobId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteJobResult>(),
            DeleteJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteJobResult"/> of <see cref="DeleteJobError"/> instance.</returns>
    /// <remarks>
    /// Deletes a job for a branch of an Amplify app.
    /// </remarks>
    public Task<ApiResult<DeleteJobResult, DeleteJobError>> DeleteJobAsResult(DeleteJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs/{jobId}"),
            [
                new TemplateParam("appId", request.AppId),
                new TemplateParam("branchName", request.BranchName),
                new TemplateParam("jobId", request.JobId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteJobResult>(),
            DeleteJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetJobResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a job for a branch of an Amplify app.
    /// </remarks>
    public Task<GetJobResult> GetJob(GetJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs/{jobId}"),
            [
                new TemplateParam("appId", request.AppId),
                new TemplateParam("branchName", request.BranchName),
                new TemplateParam("jobId", request.JobId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetJobResult>(),
            GetJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetJobResult"/> of <see cref="GetJobError"/> instance.</returns>
    /// <remarks>
    /// Returns a job for a branch of an Amplify app.
    /// </remarks>
    public Task<ApiResult<GetJobResult, GetJobError>> GetJobAsResult(GetJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs/{jobId}"),
            [
                new TemplateParam("appId", request.AppId),
                new TemplateParam("branchName", request.BranchName),
                new TemplateParam("jobId", request.JobId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetJobResult>(),
            GetJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobsResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the jobs for a branch of an Amplify app.
    /// </remarks>
    public Task<ListJobsResult> ListJobs(ListJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobsResult>(),
            ListJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobsResult"/> of <see cref="ListJobsError"/> instance.</returns>
    /// <remarks>
    /// Lists the jobs for a branch of an Amplify app.
    /// </remarks>
    public Task<ApiResult<ListJobsResult, ListJobsError>> ListJobsAsResult(ListJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobsResult>(),
            ListJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartJobResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a new job for a branch of an Amplify app.
    /// </remarks>
    public Task<StartJobResult> StartJob(StartJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartJobResult>(),
            StartJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartJobResult"/> of <see cref="StartJobError"/> instance.</returns>
    /// <remarks>
    /// Starts a new job for a branch of an Amplify app.
    /// </remarks>
    public Task<ApiResult<StartJobResult, StartJobError>> StartJobAsResult(StartJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartJobResult>(),
            StartJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
