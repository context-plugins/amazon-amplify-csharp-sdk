<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonAmplify/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonAmplify/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonAmplify/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonAmplify/Errors/ListTagsForResourceError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonAmplify/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonAmplify/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonAmplify/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonAmplify/Errors/TagResourceError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonAmplify/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonAmplify/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonAmplify/Errors/UntagResourceError.cs` |
| `BadRequestException` | `src/AmazonAmplify/Models/BadRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonAmplify/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonAmplify/Models/InternalFailureException.cs` |

