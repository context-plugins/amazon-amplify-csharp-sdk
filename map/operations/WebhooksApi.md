<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksApi — operations

Accessor: `client.WebhooksApi` · Source: `src/AmazonAmplify/Api/WebhooksApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebhook

- **Auth**: `options.Sigv4`
- **Signature**: `CreateWebhook(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `CreateWebhookResult`
- **Result**: `Task<ApiResult<CreateWebhookResult, CreateWebhookError>> CreateWebhookAsResult(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWebhookRequest` | `src/AmazonAmplify/Requests/WebhooksApi/CreateWebhookRequest.cs` |
| `AppsWebhooksRequest` | `src/AmazonAmplify/Models/AppsWebhooksRequest.cs` |
| `CreateWebhookResult` | `src/AmazonAmplify/Models/CreateWebhookResult.cs` |
| `CreateWebhookError` | `src/AmazonAmplify/Errors/CreateWebhookError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

### DeleteWebhook

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookId`
- **Returns**: `DeleteWebhookResult`
- **Result**: `Task<ApiResult<DeleteWebhookResult, DeleteWebhookError>> DeleteWebhookAsResult(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebhookRequest` | `src/AmazonAmplify/Requests/WebhooksApi/DeleteWebhookRequest.cs` |
| `DeleteWebhookResult` | `src/AmazonAmplify/Models/DeleteWebhookResult.cs` |
| `DeleteWebhookError` | `src/AmazonAmplify/Errors/DeleteWebhookError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### GetWebhook

- **Auth**: `options.Sigv4`
- **Signature**: `GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookId`
- **Returns**: `GetWebhookResult`
- **Result**: `Task<ApiResult<GetWebhookResult, GetWebhookError>> GetWebhookAsResult(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebhookRequest` | `src/AmazonAmplify/Requests/WebhooksApi/GetWebhookRequest.cs` |
| `GetWebhookResult` | `src/AmazonAmplify/Models/GetWebhookResult.cs` |
| `GetWebhookError` | `src/AmazonAmplify/Errors/GetWebhookError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### ListWebhooks

- **Auth**: `options.Sigv4`
- **Signature**: `ListWebhooks(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListWebhooksResult`
- **Result**: `Task<ApiResult<ListWebhooksResult, ListWebhooksError>> ListWebhooksAsResult(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWebhooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhooksRequest` | `src/AmazonAmplify/Requests/WebhooksApi/ListWebhooksRequest.cs` |
| `ListWebhooksResult` | `src/AmazonAmplify/Models/ListWebhooksResult.cs` |
| `ListWebhooksError` | `src/AmazonAmplify/Errors/ListWebhooksError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `LimitExceededException` | `src/AmazonAmplify/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### UpdateWebhook

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWebhook(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookId`
- **Returns**: `UpdateWebhookResult`
- **Result**: `Task<ApiResult<UpdateWebhookResult, UpdateWebhookError>> UpdateWebhookAsResult(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetDependentServiceFailureException([NotNullWhen(true)] out DependentServiceFailureException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWebhookRequest` | `src/AmazonAmplify/Requests/WebhooksApi/UpdateWebhookRequest.cs` |
| `WebhooksRequest` | `src/AmazonAmplify/Models/WebhooksRequest.cs` |
| `UpdateWebhookResult` | `src/AmazonAmplify/Models/UpdateWebhookResult.cs` |
| `UpdateWebhookError` | `src/AmazonAmplify/Errors/UpdateWebhookError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonAmplify/Models/UnauthorizedException.cs` |
| `NotFoundException` | `src/AmazonAmplify/Models/NotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |
| `DependentServiceFailureException` | `src/AmazonAmplify/Models/DependentServiceFailureException.cs` |

