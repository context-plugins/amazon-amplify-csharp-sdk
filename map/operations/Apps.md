<!-- Generated file — do not edit; regenerated with the SDK. -->

# Apps — operations

Accessor: `client.Apps` · Source: `src/AmazonAmplify/Api/Apps.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApp

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApp(CreateAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAppResult`
- **Result**: `Task<ApiResult<CreateAppResult, CreateAppError>> CreateAppAsResult(CreateAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAppRequest` | `src/AmazonAmplify/Requests/Apps/CreateAppRequest.cs` |
| `AppsRequest` | `src/AmazonAmplify/Models/AppsRequest.cs` |
| `CreateAppResult` | `src/AmazonAmplify/Models/CreateAppResult.cs` |
| `CreateAppError` | `src/AmazonAmplify/Errors/CreateAppError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### CreateBranch

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBranch(CreateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `CreateBranchResult`
- **Result**: `Task<ApiResult<CreateBranchResult, CreateBranchError>> CreateBranchAsResult(CreateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBranchRequest` | `src/AmazonAmplify/Requests/Apps/CreateBranchRequest.cs` |
| `AppsBranchesRequest` | `src/AmazonAmplify/Models/AppsBranchesRequest.cs` |
| `CreateBranchResult` | `src/AmazonAmplify/Models/CreateBranchResult.cs` |
| `CreateBranchError` | `src/AmazonAmplify/Errors/CreateBranchError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### CreateDomainAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomainAssociation(CreateDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `CreateDomainAssociationResult`
- **Result**: `Task<ApiResult<CreateDomainAssociationResult, CreateDomainAssociationError>> CreateDomainAssociationAsResult(CreateDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainAssociationRequest` | `src/AmazonAmplify/Requests/Apps/CreateDomainAssociationRequest.cs` |
| `AppsDomainsRequest` | `src/AmazonAmplify/Models/AppsDomainsRequest.cs` |
| `CreateDomainAssociationResult` | `src/AmazonAmplify/Models/CreateDomainAssociationResult.cs` |
| `CreateDomainAssociationError` | `src/AmazonAmplify/Errors/CreateDomainAssociationError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### DeleteApp

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApp(DeleteAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `DeleteAppResult`
- **Result**: `Task<ApiResult<DeleteAppResult, DeleteAppError>> DeleteAppAsResult(DeleteAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAppRequest` | `src/AmazonAmplify/Requests/Apps/DeleteAppRequest.cs` |
| `DeleteAppResult` | `src/AmazonAmplify/Models/DeleteAppResult.cs` |
| `DeleteAppError` | `src/AmazonAmplify/Errors/DeleteAppError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### GetApp

- **Auth**: `options.Sigv4`
- **Signature**: `GetApp(GetAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `GetAppResult`
- **Result**: `Task<ApiResult<GetAppResult, GetAppError>> GetAppAsResult(GetAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAppRequest` | `src/AmazonAmplify/Requests/Apps/GetAppRequest.cs` |
| `GetAppResult` | `src/AmazonAmplify/Models/GetAppResult.cs` |
| `GetAppError` | `src/AmazonAmplify/Errors/GetAppError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListApps

- **Auth**: `options.Sigv4`
- **Signature**: `ListApps(ListAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAppsResult`
- **Result**: `Task<ApiResult<ListAppsResult, ListAppsError>> ListAppsAsResult(ListAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAppsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAppsRequest` | `src/AmazonAmplify/Requests/Apps/ListAppsRequest.cs` |
| `ListAppsResult` | `src/AmazonAmplify/Models/ListAppsResult.cs` |
| `ListAppsError` | `src/AmazonAmplify/Errors/ListAppsError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListBranches

- **Auth**: `options.Sigv4`
- **Signature**: `ListBranches(ListBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListBranchesResult`
- **Result**: `Task<ApiResult<ListBranchesResult, ListBranchesError>> ListBranchesAsResult(ListBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBranchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBranchesRequest` | `src/AmazonAmplify/Requests/Apps/ListBranchesRequest.cs` |
| `ListBranchesResult` | `src/AmazonAmplify/Models/ListBranchesResult.cs` |
| `ListBranchesError` | `src/AmazonAmplify/Errors/ListBranchesError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListDomainAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainAssociations(ListDomainAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDomainAssociationsResult`
- **Result**: `Task<ApiResult<ListDomainAssociationsResult, ListDomainAssociationsError>> ListDomainAssociationsAsResult(ListDomainAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainAssociationsRequest` | `src/AmazonAmplify/Requests/Apps/ListDomainAssociationsRequest.cs` |
| `ListDomainAssociationsResult` | `src/AmazonAmplify/Models/ListDomainAssociationsResult.cs` |
| `ListDomainAssociationsError` | `src/AmazonAmplify/Errors/ListDomainAssociationsError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### UpdateApp

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApp(UpdateAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `UpdateAppResult`
- **Result**: `Task<ApiResult<UpdateAppResult, UpdateAppError>> UpdateAppAsResult(UpdateAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAppRequest` | `src/AmazonAmplify/Requests/Apps/UpdateAppRequest.cs` |
| `AppsRequestUpdateApp` | `src/AmazonAmplify/Models/AppsRequestUpdateApp.cs` |
| `UpdateAppResult` | `src/AmazonAmplify/Models/UpdateAppResult.cs` |
| `UpdateAppError` | `src/AmazonAmplify/Errors/UpdateAppError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

