<!-- Generated file — do not edit; regenerated with the SDK. -->

# Domains — operations

Accessor: `client.Domains` · Source: `src/AmazonAmplify/Api/Domains.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDomainAssociation2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomainAssociation2(CreateDomainAssociation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `CreateDomainAssociationResult`
- **Result**: `Task<ApiResult<CreateDomainAssociationResult, CreateDomainAssociation2Error>> CreateDomainAssociation2AsResult(CreateDomainAssociation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainAssociation2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainAssociation2Request` | `src/AmazonAmplify/Requests/Domains/CreateDomainAssociation2Request.cs` |
| `AppsDomainsRequest` | `src/AmazonAmplify/Models/AppsDomainsRequest.cs` |
| `CreateDomainAssociationResult` | `src/AmazonAmplify/Models/CreateDomainAssociationResult.cs` |
| `CreateDomainAssociation2Error` | `src/AmazonAmplify/Errors/CreateDomainAssociation2Error.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### DeleteDomainAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomainAssociation(DeleteDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `DomainName`
- **Returns**: `DeleteDomainAssociationResult`
- **Result**: `Task<ApiResult<DeleteDomainAssociationResult, DeleteDomainAssociationError>> DeleteDomainAssociationAsResult(DeleteDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainAssociationRequest` | `src/AmazonAmplify/Requests/Domains/DeleteDomainAssociationRequest.cs` |
| `DeleteDomainAssociationResult` | `src/AmazonAmplify/Models/DeleteDomainAssociationResult.cs` |
| `DeleteDomainAssociationError` | `src/AmazonAmplify/Errors/DeleteDomainAssociationError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### GetDomainAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetDomainAssociation(GetDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `DomainName`
- **Returns**: `GetDomainAssociationResult`
- **Result**: `Task<ApiResult<GetDomainAssociationResult, GetDomainAssociationError>> GetDomainAssociationAsResult(GetDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDomainAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainAssociationRequest` | `src/AmazonAmplify/Requests/Domains/GetDomainAssociationRequest.cs` |
| `GetDomainAssociationResult` | `src/AmazonAmplify/Models/GetDomainAssociationResult.cs` |
| `GetDomainAssociationError` | `src/AmazonAmplify/Errors/GetDomainAssociationError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListDomainAssociations2

- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainAssociations2(ListDomainAssociations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDomainAssociationsResult`
- **Result**: `Task<ApiResult<ListDomainAssociationsResult, ListDomainAssociations2Error>> ListDomainAssociations2AsResult(ListDomainAssociations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainAssociations2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainAssociations2Request` | `src/AmazonAmplify/Requests/Domains/ListDomainAssociations2Request.cs` |
| `ListDomainAssociationsResult` | `src/AmazonAmplify/Models/ListDomainAssociationsResult.cs` |
| `ListDomainAssociations2Error` | `src/AmazonAmplify/Errors/ListDomainAssociations2Error.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### UpdateDomainAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDomainAssociation(UpdateDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`, `DomainName`
- **Returns**: `UpdateDomainAssociationResult`
- **Result**: `Task<ApiResult<UpdateDomainAssociationResult, UpdateDomainAssociationError>> UpdateDomainAssociationAsResult(UpdateDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDomainAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainAssociationRequest` | `src/AmazonAmplify/Requests/Domains/UpdateDomainAssociationRequest.cs` |
| `AppsDomainsRequestUpdateDomainAssociation` | `src/AmazonAmplify/Models/AppsDomainsRequestUpdateDomainAssociation.cs` |
| `UpdateDomainAssociationResult` | `src/AmazonAmplify/Models/UpdateDomainAssociationResult.cs` |
| `UpdateDomainAssociationError` | `src/AmazonAmplify/Errors/UpdateDomainAssociationError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

