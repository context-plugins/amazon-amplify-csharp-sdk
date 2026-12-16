<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AmazonAmplify/Api/Jobs.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteJob

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteJob(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`, `JobId`
- **Returns**: `DeleteJobResult`
- **Result**: `Task<ApiResult<DeleteJobResult, DeleteJobError>> DeleteJobAsResult(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobRequest` | `src/AmazonAmplify/Requests/Jobs/DeleteJobRequest.cs` |
| `DeleteJobResult` | `src/AmazonAmplify/Models/DeleteJobResult.cs` |
| `DeleteJobError` | `src/AmazonAmplify/Errors/DeleteJobError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### GetJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetJob(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`, `JobId`
- **Returns**: `GetJobResult`
- **Result**: `Task<ApiResult<GetJobResult, GetJobError>> GetJobAsResult(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobRequest` | `src/AmazonAmplify/Requests/Jobs/GetJobRequest.cs` |
| `GetJobResult` | `src/AmazonAmplify/Models/GetJobResult.cs` |
| `GetJobError` | `src/AmazonAmplify/Errors/GetJobError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListJobsResult`
- **Result**: `Task<ApiResult<ListJobsResult, ListJobsError>> ListJobsAsResult(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobsRequest` | `src/AmazonAmplify/Requests/Jobs/ListJobsRequest.cs` |
| `ListJobsResult` | `src/AmazonAmplify/Models/ListJobsResult.cs` |
| `ListJobsError` | `src/AmazonAmplify/Errors/ListJobsError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### StartJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartJob(StartJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`
- **Returns**: `StartJobResult`
- **Result**: `Task<ApiResult<StartJobResult, StartJobError>> StartJobAsResult(StartJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartJobRequest` | `src/AmazonAmplify/Requests/Jobs/StartJobRequest.cs` |
| `AppsBranchesJobsRequest` | `src/AmazonAmplify/Models/AppsBranchesJobsRequest.cs` |
| `StartJobResult` | `src/AmazonAmplify/Models/StartJobResult.cs` |
| `StartJobError` | `src/AmazonAmplify/Errors/StartJobError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

