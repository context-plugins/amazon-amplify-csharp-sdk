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
using AmazonAmplify.Requests.Operations;

namespace AmazonAmplify.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDeploymentResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDeploymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a deployment for a manually deployed Amplify app. Manually deployed apps are not connected to a Git repository. The maximum duration between the CreateDeployment call and the StartDeployment call cannot exceed 8 hours. If the duration exceeds 8 hours, the StartDeployment call and the associated Job will fail.
    /// </remarks>
    public Task<CreateDeploymentResult> CreateDeployment(CreateDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}/deployments"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDeploymentResult>(),
            CreateDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDeploymentResult"/> of <see cref="CreateDeploymentError"/> instance.</returns>
    /// <remarks>
    /// Creates a deployment for a manually deployed Amplify app. Manually deployed apps are not connected to a Git repository. The maximum duration between the CreateDeployment call and the StartDeployment call cannot exceed 8 hours. If the duration exceeds 8 hours, the StartDeployment call and the associated Job will fail.
    /// </remarks>
    public Task<ApiResult<CreateDeploymentResult, CreateDeploymentError>> CreateDeploymentAsResult(CreateDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}/deployments"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDeploymentResult>(),
            CreateDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate Access Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenerateAccessLogsResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GenerateAccessLogsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the website access logs for a specific time range using a presigned URL.
    /// </remarks>
    public Task<GenerateAccessLogsResult> GenerateAccessLogs(GenerateAccessLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/accesslogs"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenerateAccessLogsResult>(),
            GenerateAccessLogsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate Access Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenerateAccessLogsResult"/> of <see cref="GenerateAccessLogsError"/> instance.</returns>
    /// <remarks>
    /// Returns the website access logs for a specific time range using a presigned URL.
    /// </remarks>
    public Task<ApiResult<GenerateAccessLogsResult, GenerateAccessLogsError>> GenerateAccessLogsAsResult(GenerateAccessLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/accesslogs"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenerateAccessLogsResult>(),
            GenerateAccessLogsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Artifact Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetArtifactUrlResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetArtifactUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the artifact info that corresponds to an artifact id.
    /// </remarks>
    public Task<GetArtifactUrlResult> GetArtifactUrl(GetArtifactUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/artifacts/{artifactId}"),
            [new TemplateParam("artifactId", request.ArtifactId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetArtifactUrlResult>(),
            GetArtifactUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Artifact Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetArtifactUrlResult"/> of <see cref="GetArtifactUrlError"/> instance.</returns>
    /// <remarks>
    /// Returns the artifact info that corresponds to an artifact id.
    /// </remarks>
    public Task<ApiResult<GetArtifactUrlResult, GetArtifactUrlError>> GetArtifactUrlAsResult(GetArtifactUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/artifacts/{artifactId}"),
            [new TemplateParam("artifactId", request.ArtifactId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetArtifactUrlResult>(),
            GetArtifactUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Artifacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListArtifactsResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListArtifactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of end-to-end testing artifacts for a specified app, branch, and job. To return the build artifacts, use the GetJob API. For more information about Amplify testing support, see Setting up end-to-end Cypress tests for your Amplify application in the Amplify Hosting User Guide.
    /// </remarks>
    public Task<ListArtifactsResult> ListArtifacts(ListArtifactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs/{jobId}/artifacts"),
            [
                new TemplateParam("appId", request.AppId),
                new TemplateParam("branchName", request.BranchName),
                new TemplateParam("jobId", request.JobId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListArtifactsResult>(),
            ListArtifactsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Artifacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListArtifactsResult"/> of <see cref="ListArtifactsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of end-to-end testing artifacts for a specified app, branch, and job. To return the build artifacts, use the GetJob API. For more information about Amplify testing support, see Setting up end-to-end Cypress tests for your Amplify application in the Amplify Hosting User Guide.
    /// </remarks>
    public Task<ApiResult<ListArtifactsResult, ListArtifactsError>> ListArtifactsAsResult(ListArtifactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs/{jobId}/artifacts"),
            [
                new TemplateParam("appId", request.AppId),
                new TemplateParam("branchName", request.BranchName),
                new TemplateParam("jobId", request.JobId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListArtifactsResult>(),
            ListArtifactsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartDeploymentResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartDeploymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a deployment for a manually deployed app. Manually deployed apps are not connected to a Git repository. The maximum duration between the CreateDeployment call and the StartDeployment call cannot exceed 8 hours. If the duration exceeds 8 hours, the StartDeployment call and the associated Job will fail.
    /// </remarks>
    public Task<StartDeploymentResult> StartDeployment(StartDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}/deployments/start"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDeploymentResult>(),
            StartDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartDeploymentResult"/> of <see cref="StartDeploymentError"/> instance.</returns>
    /// <remarks>
    /// Starts a deployment for a manually deployed app. Manually deployed apps are not connected to a Git repository. The maximum duration between the CreateDeployment call and the StartDeployment call cannot exceed 8 hours. If the duration exceeds 8 hours, the StartDeployment call and the associated Job will fail.
    /// </remarks>
    public Task<ApiResult<StartDeploymentResult, StartDeploymentError>> StartDeploymentAsResult(StartDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}/deployments/start"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("branchName", request.BranchName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDeploymentResult>(),
            StartDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopJobResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a job that is in progress for a branch of an Amplify app.
    /// </remarks>
    public Task<StopJobResult> StopJob(StopJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs/{jobId}/stop"),
            [
                new TemplateParam("appId", request.AppId),
                new TemplateParam("branchName", request.BranchName),
                new TemplateParam("jobId", request.JobId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<StopJobResult>(),
            StopJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StopJobResult"/> of <see cref="StopJobError"/> instance.</returns>
    /// <remarks>
    /// Stops a job that is in progress for a branch of an Amplify app.
    /// </remarks>
    public Task<ApiResult<StopJobResult, StopJobError>> StopJobAsResult(StopJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/branches/{branchName}/jobs/{jobId}/stop"),
            [
                new TemplateParam("appId", request.AppId),
                new TemplateParam("branchName", request.BranchName),
                new TemplateParam("jobId", request.JobId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<StopJobResult>(),
            StopJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
