<!-- Generated file — do not edit; regenerated with the SDK. -->

# Branches — operations

Accessor: `client.Branches` · Source: `src/AmazonAmplify/Api/Branches.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBranch2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBranch2(CreateBranch2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `CreateBranchResult`
- **Result**: `Task<ApiResult<CreateBranchResult, CreateBranch2Error>> CreateBranch2AsResult(CreateBranch2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBranch2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBranch2Request` | `src/AmazonAmplify/Requests/Branches/CreateBranch2Request.cs` |
| `AppsBranchesRequest` | `src/AmazonAmplify/Models/AppsBranchesRequest.cs` |
| `CreateBranchResult` | `src/AmazonAmplify/Models/CreateBranchResult.cs` |
| `CreateBranch2Error` | `src/AmazonAmplify/Errors/CreateBranch2Error.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### DeleteBranch

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBranch(DeleteBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`
- **Returns**: `DeleteBranchResult`
- **Result**: `Task<ApiResult<DeleteBranchResult, DeleteBranchError>> DeleteBranchAsResult(DeleteBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBranchRequest` | `src/AmazonAmplify/Requests/Branches/DeleteBranchRequest.cs` |
| `DeleteBranchResult` | `src/AmazonAmplify/Models/DeleteBranchResult.cs` |
| `DeleteBranchError` | `src/AmazonAmplify/Errors/DeleteBranchError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### GetBranch

- **Auth**: `options.Sigv4`
- **Signature**: `GetBranch(GetBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`
- **Returns**: `GetBranchResult`
- **Result**: `Task<ApiResult<GetBranchResult, GetBranchError>> GetBranchAsResult(GetBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBranchRequest` | `src/AmazonAmplify/Requests/Branches/GetBranchRequest.cs` |
| `GetBranchResult` | `src/AmazonAmplify/Models/GetBranchResult.cs` |
| `GetBranchError` | `src/AmazonAmplify/Errors/GetBranchError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListBranches2

- **Auth**: `options.Sigv4`
- **Signature**: `ListBranches2(ListBranches2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListBranchesResult`
- **Result**: `Task<ApiResult<ListBranchesResult, ListBranches2Error>> ListBranches2AsResult(ListBranches2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBranches2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBranches2Request` | `src/AmazonAmplify/Requests/Branches/ListBranches2Request.cs` |
| `ListBranchesResult` | `src/AmazonAmplify/Models/ListBranchesResult.cs` |
| `ListBranches2Error` | `src/AmazonAmplify/Errors/ListBranches2Error.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### UpdateBranch

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBranch(UpdateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `BranchName`
- **Returns**: `UpdateBranchResult`
- **Result**: `Task<ApiResult<UpdateBranchResult, UpdateBranchError>> UpdateBranchAsResult(UpdateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBranchRequest` | `src/AmazonAmplify/Requests/Branches/UpdateBranchRequest.cs` |
| `AppsBranchesRequestUpdateBranch` | `src/AmazonAmplify/Models/AppsBranchesRequestUpdateBranch.cs` |
| `UpdateBranchResult` | `src/AmazonAmplify/Models/UpdateBranchResult.cs` |
| `UpdateBranchError` | `src/AmazonAmplify/Errors/UpdateBranchError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

