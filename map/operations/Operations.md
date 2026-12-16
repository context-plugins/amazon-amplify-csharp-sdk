<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonAmplify/Api/Operations.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeployment(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`
- **Returns**: `CreateDeploymentResult`
- **Result**: `Task<ApiResult<CreateDeploymentResult, CreateDeploymentError>> CreateDeploymentAsResult(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeploymentRequest` | `src/AmazonAmplify/Requests/Operations/CreateDeploymentRequest.cs` |
| `AppsBranchesDeploymentsRequest` | `src/AmazonAmplify/Models/AppsBranchesDeploymentsRequest.cs` |
| `CreateDeploymentResult` | `src/AmazonAmplify/Models/CreateDeploymentResult.cs` |
| `CreateDeploymentError` | `src/AmazonAmplify/Errors/CreateDeploymentError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### GenerateAccessLogs

- **Auth**: `options.Sigv4`
- **Signature**: `GenerateAccessLogs(GenerateAccessLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `GenerateAccessLogsResult`
- **Result**: `Task<ApiResult<GenerateAccessLogsResult, GenerateAccessLogsError>> GenerateAccessLogsAsResult(GenerateAccessLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GenerateAccessLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateAccessLogsRequest` | `src/AmazonAmplify/Requests/Operations/GenerateAccessLogsRequest.cs` |
| `AppsAccesslogsRequest` | `src/AmazonAmplify/Models/AppsAccesslogsRequest.cs` |
| `GenerateAccessLogsResult` | `src/AmazonAmplify/Models/GenerateAccessLogsResult.cs` |
| `GenerateAccessLogsError` | `src/AmazonAmplify/Errors/GenerateAccessLogsError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### GetArtifactUrl

- **Auth**: `options.Sigv4`
- **Signature**: `GetArtifactUrl(GetArtifactUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ArtifactId`
- **Returns**: `GetArtifactUrlResult`
- **Result**: `Task<ApiResult<GetArtifactUrlResult, GetArtifactUrlError>> GetArtifactUrlAsResult(GetArtifactUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetArtifactUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetArtifactUrlRequest` | `src/AmazonAmplify/Requests/Operations/GetArtifactUrlRequest.cs` |
| `GetArtifactUrlResult` | `src/AmazonAmplify/Models/GetArtifactUrlResult.cs` |
| `GetArtifactUrlError` | `src/AmazonAmplify/Errors/GetArtifactUrlError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListArtifacts

- **Auth**: `options.Sigv4`
- **Signature**: `ListArtifacts(ListArtifactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`, `JobId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListArtifactsResult`
- **Result**: `Task<ApiResult<ListArtifactsResult, ListArtifactsError>> ListArtifactsAsResult(ListArtifactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListArtifactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListArtifactsRequest` | `src/AmazonAmplify/Requests/Operations/ListArtifactsRequest.cs` |
| `ListArtifactsResult` | `src/AmazonAmplify/Models/ListArtifactsResult.cs` |
| `ListArtifactsError` | `src/AmazonAmplify/Errors/ListArtifactsError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### StartDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `StartDeployment(StartDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`
- **Returns**: `StartDeploymentResult`
- **Result**: `Task<ApiResult<StartDeploymentResult, StartDeploymentError>> StartDeploymentAsResult(StartDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDeploymentRequest` | `src/AmazonAmplify/Requests/Operations/StartDeploymentRequest.cs` |
| `AppsBranchesDeploymentsStartRequest` | `src/AmazonAmplify/Models/AppsBranchesDeploymentsStartRequest.cs` |
| `StartDeploymentResult` | `src/AmazonAmplify/Models/StartDeploymentResult.cs` |
| `StartDeploymentError` | `src/AmazonAmplify/Errors/StartDeploymentError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### StopJob

- **Auth**: `options.Sigv4`
- **Signature**: `StopJob(StopJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`, `JobId`
- **Returns**: `StopJobResult`
- **Result**: `Task<ApiResult<StopJobResult, StopJobError>> StopJobAsResult(StopJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopJobRequest` | `src/AmazonAmplify/Requests/Operations/StopJobRequest.cs` |
| `StopJobResult` | `src/AmazonAmplify/Models/StopJobResult.cs` |
| `StopJobError` | `src/AmazonAmplify/Errors/StopJobError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

