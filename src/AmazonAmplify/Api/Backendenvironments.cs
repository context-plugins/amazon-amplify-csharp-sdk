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
using AmazonAmplify.Requests.Backendenvironments;

namespace AmazonAmplify.Api;

public sealed class Backendenvironments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Backendenvironments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Backend Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateBackendEnvironmentResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBackendEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </remarks>
    public Task<CreateBackendEnvironmentResult> CreateBackendEnvironment(CreateBackendEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/backendenvironments"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBackendEnvironmentResult>(),
            CreateBackendEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Backend Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateBackendEnvironmentResult"/> of <see cref="CreateBackendEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Creates a new backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </remarks>
    public Task<ApiResult<CreateBackendEnvironmentResult, CreateBackendEnvironmentError>> CreateBackendEnvironmentAsResult(CreateBackendEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/backendenvironments"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBackendEnvironmentResult>(),
            CreateBackendEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Backend Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteBackendEnvironmentResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBackendEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </remarks>
    public Task<DeleteBackendEnvironmentResult> DeleteBackendEnvironment(DeleteBackendEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/backendenvironments/{environmentName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("environmentName", request.EnvironmentName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteBackendEnvironmentResult>(),
            DeleteBackendEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Backend Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteBackendEnvironmentResult"/> of <see cref="DeleteBackendEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Deletes a backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </remarks>
    public Task<ApiResult<DeleteBackendEnvironmentResult, DeleteBackendEnvironmentError>> DeleteBackendEnvironmentAsResult(DeleteBackendEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/backendenvironments/{environmentName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("environmentName", request.EnvironmentName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteBackendEnvironmentResult>(),
            DeleteBackendEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Backend Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBackendEnvironmentResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBackendEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </remarks>
    public Task<GetBackendEnvironmentResult> GetBackendEnvironment(GetBackendEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/backendenvironments/{environmentName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("environmentName", request.EnvironmentName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBackendEnvironmentResult>(),
            GetBackendEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Backend Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetBackendEnvironmentResult"/> of <see cref="GetBackendEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Returns a backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </remarks>
    public Task<ApiResult<GetBackendEnvironmentResult, GetBackendEnvironmentError>> GetBackendEnvironmentAsResult(GetBackendEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/backendenvironments/{environmentName}"),
            [new TemplateParam("appId", request.AppId), new TemplateParam("environmentName", request.EnvironmentName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBackendEnvironmentResult>(),
            GetBackendEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Backend Environments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBackendEnvironmentsResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBackendEnvironmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the backend environments for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </remarks>
    public Task<ListBackendEnvironmentsResult> ListBackendEnvironments(ListBackendEnvironmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apps/{appId}/backendenvironments"),
            [new TemplateParam("appId", request.AppId)],
            [
                new Param("environmentName", request.EnvironmentName),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBackendEnvironmentsResult>(),
            ListBackendEnvironmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Backend Environments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBackendEnvironmentsResult"/> of <see cref="ListBackendEnvironmentsError"/> instance.</returns>
    /// <remarks>
    /// Lists the backend environments for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </remarks>
    public Task<ApiResult<ListBackendEnvironmentsResult, ListBackendEnvironmentsError>> ListBackendEnvironmentsAsResult(ListBackendEnvironmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apps/{appId}/backendenvironments"),
            [new TemplateParam("appId", request.AppId)],
            [
                new Param("environmentName", request.EnvironmentName),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBackendEnvironmentsResult>(),
            ListBackendEnvironmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
