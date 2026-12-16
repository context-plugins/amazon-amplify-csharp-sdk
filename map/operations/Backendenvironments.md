<!-- Generated file — do not edit; regenerated with the SDK. -->

# Backendenvironments — operations

Accessor: `client.Backendenvironments` · Source: `src/AmazonAmplify/Api/Backendenvironments.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBackendEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBackendEnvironment(CreateBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `CreateBackendEnvironmentResult`
- **Result**: `Task<ApiResult<CreateBackendEnvironmentResult, CreateBackendEnvironmentError>> CreateBackendEnvironmentAsResult(CreateBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBackendEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBackendEnvironmentRequest` | `src/AmazonAmplify/Requests/Backendenvironments/CreateBackendEnvironmentRequest.cs` |
| `AppsBackendenvironmentsRequest` | `src/AmazonAmplify/Models/AppsBackendenvironmentsRequest.cs` |
| `CreateBackendEnvironmentResult` | `src/AmazonAmplify/Models/CreateBackendEnvironmentResult.cs` |
| `CreateBackendEnvironmentError` | `src/AmazonAmplify/Errors/CreateBackendEnvironmentError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### DeleteBackendEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBackendEnvironment(DeleteBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `EnvironmentName`
- **Returns**: `DeleteBackendEnvironmentResult`
- **Result**: `Task<ApiResult<DeleteBackendEnvironmentResult, DeleteBackendEnvironmentError>> DeleteBackendEnvironmentAsResult(DeleteBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBackendEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBackendEnvironmentRequest` | `src/AmazonAmplify/Requests/Backendenvironments/DeleteBackendEnvironmentRequest.cs` |
| `DeleteBackendEnvironmentResult` | `src/AmazonAmplify/Models/DeleteBackendEnvironmentResult.cs` |
| `DeleteBackendEnvironmentError` | `src/AmazonAmplify/Errors/DeleteBackendEnvironmentError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### GetBackendEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `GetBackendEnvironment(GetBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `EnvironmentName`
- **Returns**: `GetBackendEnvironmentResult`
- **Result**: `Task<ApiResult<GetBackendEnvironmentResult, GetBackendEnvironmentError>> GetBackendEnvironmentAsResult(GetBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBackendEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBackendEnvironmentRequest` | `src/AmazonAmplify/Requests/Backendenvironments/GetBackendEnvironmentRequest.cs` |
| `GetBackendEnvironmentResult` | `src/AmazonAmplify/Models/GetBackendEnvironmentResult.cs` |
| `GetBackendEnvironmentError` | `src/AmazonAmplify/Errors/GetBackendEnvironmentError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListBackendEnvironments

- **Auth**: `options.Sigv4`
- **Signature**: `ListBackendEnvironments(ListBackendEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Query params (wire ← C#)**: `environmentName` ← `EnvironmentName`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListBackendEnvironmentsResult`
- **Result**: `Task<ApiResult<ListBackendEnvironmentsResult, ListBackendEnvironmentsError>> ListBackendEnvironmentsAsResult(ListBackendEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBackendEnvironmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBackendEnvironmentsRequest` | `src/AmazonAmplify/Requests/Backendenvironments/ListBackendEnvironmentsRequest.cs` |
| `ListBackendEnvironmentsResult` | `src/AmazonAmplify/Models/ListBackendEnvironmentsResult.cs` |
| `ListBackendEnvironmentsError` | `src/AmazonAmplify/Errors/ListBackendEnvironmentsError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

