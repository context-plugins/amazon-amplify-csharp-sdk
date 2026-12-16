# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonAmplifyClient](src/AmazonAmplify/AmazonAmplifyClient.cs)

## Apps

> Source: [Apps](src/AmazonAmplify/Api/Apps.cs)

<details>
<summary><code>Task&lt;CreateAppResult&gt; CreateApp(CreateAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.CreateApp(new CreateAppRequest());
    // TODO: Handle 'response' of type CreateAppResult
}
catch (ApiException<CreateAppError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.CreateAppAsResult(new CreateAppRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAppResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAppRequest](src/AmazonAmplify/Requests/Apps/CreateAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAppResult](src/AmazonAmplify/Models/CreateAppResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[CreateAppError](src/AmazonAmplify/Errors/CreateAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAppResult, CreateAppError&gt;&gt; CreateAppAsResult(CreateAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateBranchResult&gt; CreateBranch(CreateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new branch for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.CreateBranch(new CreateBranchRequest { AppId = "some example string" });
    // TODO: Handle 'response' of type CreateBranchResult
}
catch (ApiException<CreateBranchError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.CreateBranchAsResult(new CreateBranchRequest { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateBranchResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBranchRequest](src/AmazonAmplify/Requests/Apps/CreateBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBranchResult](src/AmazonAmplify/Models/CreateBranchResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[CreateBranchError](src/AmazonAmplify/Errors/CreateBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateBranchResult, CreateBranchError&gt;&gt; CreateBranchAsResult(CreateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDomainAssociationResult&gt; CreateDomainAssociation(CreateDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new domain association for an Amplify app. This action associates a custom domain with the Amplify app

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.CreateDomainAssociation(new CreateDomainAssociationRequest
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDomainAssociationResult
}
catch (ApiException<CreateDomainAssociationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.CreateDomainAssociationAsResult(new CreateDomainAssociationRequest
{
    AppId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDomainAssociationResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainAssociationRequest](src/AmazonAmplify/Requests/Apps/CreateDomainAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDomainAssociationResult](src/AmazonAmplify/Models/CreateDomainAssociationResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[CreateDomainAssociationError](src/AmazonAmplify/Errors/CreateDomainAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDomainAssociationResult, CreateDomainAssociationError&gt;&gt; CreateDomainAssociationAsResult(CreateDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAppResult&gt; DeleteApp(DeleteAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing Amplify app specified by an app ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.DeleteApp(new DeleteAppRequest { AppId = "some example string" });
    // TODO: Handle 'response' of type DeleteAppResult
}
catch (ApiException<DeleteAppError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.DeleteAppAsResult(new DeleteAppRequest { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteAppResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAppRequest](src/AmazonAmplify/Requests/Apps/DeleteAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAppResult](src/AmazonAmplify/Models/DeleteAppResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[DeleteAppError](src/AmazonAmplify/Errors/DeleteAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteAppResult, DeleteAppError&gt;&gt; DeleteAppAsResult(DeleteAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAppResult&gt; GetApp(GetAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an existing Amplify app specified by an app ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.GetApp(new GetAppRequest { AppId = "some example string" });
    // TODO: Handle 'response' of type GetAppResult
}
catch (ApiException<GetAppError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.GetAppAsResult(new GetAppRequest { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAppResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAppRequest](src/AmazonAmplify/Requests/Apps/GetAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAppResult](src/AmazonAmplify/Models/GetAppResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[GetAppError](src/AmazonAmplify/Errors/GetAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAppResult, GetAppError&gt;&gt; GetAppAsResult(GetAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAppsResult&gt; ListApps(ListAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the existing Amplify apps.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.ListApps(new ListAppsRequest());
    // TODO: Handle 'response' of type ListAppsResult
}
catch (ApiException<ListAppsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.ListAppsAsResult(new ListAppsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAppsResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAppsRequest](src/AmazonAmplify/Requests/Apps/ListAppsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAppsResult](src/AmazonAmplify/Models/ListAppsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListAppsError](src/AmazonAmplify/Errors/ListAppsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAppsResult, ListAppsError&gt;&gt; ListAppsAsResult(ListAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBranchesResult&gt; ListBranches(ListBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the branches of an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.ListBranches(new ListBranchesRequest { AppId = "some example string" });
    // TODO: Handle 'response' of type ListBranchesResult
}
catch (ApiException<ListBranchesError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.ListBranchesAsResult(new ListBranchesRequest { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBranchesResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBranchesRequest](src/AmazonAmplify/Requests/Apps/ListBranchesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBranchesResult](src/AmazonAmplify/Models/ListBranchesResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListBranchesError](src/AmazonAmplify/Errors/ListBranchesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBranchesResult, ListBranchesError&gt;&gt; ListBranchesAsResult(ListBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainAssociationsResult&gt; ListDomainAssociations(ListDomainAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the domain associations for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.ListDomainAssociations(new ListDomainAssociationsRequest
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type ListDomainAssociationsResult
}
catch (ApiException<ListDomainAssociationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.ListDomainAssociationsAsResult(new ListDomainAssociationsRequest
{
    AppId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDomainAssociationsResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainAssociationsRequest](src/AmazonAmplify/Requests/Apps/ListDomainAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainAssociationsResult](src/AmazonAmplify/Models/ListDomainAssociationsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListDomainAssociationsError](src/AmazonAmplify/Errors/ListDomainAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDomainAssociationsResult, ListDomainAssociationsError&gt;&gt; ListDomainAssociationsAsResult(ListDomainAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAppResult&gt; UpdateApp(UpdateAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Apps.UpdateApp(new UpdateAppRequest { AppId = "some example string" });
    // TODO: Handle 'response' of type UpdateAppResult
}
catch (ApiException<UpdateAppError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Apps.UpdateAppAsResult(new UpdateAppRequest { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAppResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAppRequest](src/AmazonAmplify/Requests/Apps/UpdateAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAppResult](src/AmazonAmplify/Models/UpdateAppResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[UpdateAppError](src/AmazonAmplify/Errors/UpdateAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAppResult, UpdateAppError&gt;&gt; UpdateAppAsResult(UpdateAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Backendenvironments

> Source: [Backendenvironments](src/AmazonAmplify/Api/Backendenvironments.cs)

<details>
<summary><code>Task&lt;CreateBackendEnvironmentResult&gt; CreateBackendEnvironment(CreateBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Backendenvironments.CreateBackendEnvironment(new CreateBackendEnvironmentRequest
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type CreateBackendEnvironmentResult
}
catch (ApiException<CreateBackendEnvironmentError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Backendenvironments.CreateBackendEnvironmentAsResult(new CreateBackendEnvironmentRequest
{
    AppId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateBackendEnvironmentResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBackendEnvironmentRequest](src/AmazonAmplify/Requests/Backendenvironments/CreateBackendEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBackendEnvironmentResult](src/AmazonAmplify/Models/CreateBackendEnvironmentResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[CreateBackendEnvironmentError](src/AmazonAmplify/Errors/CreateBackendEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateBackendEnvironmentResult, CreateBackendEnvironmentError&gt;&gt; CreateBackendEnvironmentAsResult(CreateBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteBackendEnvironmentResult&gt; DeleteBackendEnvironment(DeleteBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Backendenvironments.DeleteBackendEnvironment(new DeleteBackendEnvironmentRequest
    {
        AppId = "some example string",
        EnvironmentName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteBackendEnvironmentResult
}
catch (ApiException<DeleteBackendEnvironmentError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Backendenvironments.DeleteBackendEnvironmentAsResult(new DeleteBackendEnvironmentRequest
{
    AppId = "some example string",
    EnvironmentName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteBackendEnvironmentResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBackendEnvironmentRequest](src/AmazonAmplify/Requests/Backendenvironments/DeleteBackendEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteBackendEnvironmentResult](src/AmazonAmplify/Models/DeleteBackendEnvironmentResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[DeleteBackendEnvironmentError](src/AmazonAmplify/Errors/DeleteBackendEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteBackendEnvironmentResult, DeleteBackendEnvironmentError&gt;&gt; DeleteBackendEnvironmentAsResult(DeleteBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBackendEnvironmentResult&gt; GetBackendEnvironment(GetBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a backend environment for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Backendenvironments.GetBackendEnvironment(new GetBackendEnvironmentRequest
    {
        AppId = "some example string",
        EnvironmentName = "some example string",
    });
    // TODO: Handle 'response' of type GetBackendEnvironmentResult
}
catch (ApiException<GetBackendEnvironmentError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Backendenvironments.GetBackendEnvironmentAsResult(new GetBackendEnvironmentRequest
{
    AppId = "some example string",
    EnvironmentName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBackendEnvironmentResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBackendEnvironmentRequest](src/AmazonAmplify/Requests/Backendenvironments/GetBackendEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBackendEnvironmentResult](src/AmazonAmplify/Models/GetBackendEnvironmentResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[GetBackendEnvironmentError](src/AmazonAmplify/Errors/GetBackendEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBackendEnvironmentResult, GetBackendEnvironmentError&gt;&gt; GetBackendEnvironmentAsResult(GetBackendEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBackendEnvironmentsResult&gt; ListBackendEnvironments(ListBackendEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the backend environments for an Amplify app. This API is available only to Amplify Gen 1 applications where the backend is created using Amplify Studio or the Amplify command line interface (CLI). This API isn’t available to Amplify Gen 2 applications. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Backendenvironments.ListBackendEnvironments(new ListBackendEnvironmentsRequest
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type ListBackendEnvironmentsResult
}
catch (ApiException<ListBackendEnvironmentsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Backendenvironments.ListBackendEnvironmentsAsResult(new ListBackendEnvironmentsRequest
{
    AppId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBackendEnvironmentsResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBackendEnvironmentsRequest](src/AmazonAmplify/Requests/Backendenvironments/ListBackendEnvironmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBackendEnvironmentsResult](src/AmazonAmplify/Models/ListBackendEnvironmentsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListBackendEnvironmentsError](src/AmazonAmplify/Errors/ListBackendEnvironmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBackendEnvironmentsResult, ListBackendEnvironmentsError&gt;&gt; ListBackendEnvironmentsAsResult(ListBackendEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Branches

> Source: [Branches](src/AmazonAmplify/Api/Branches.cs)

<details>
<summary><code>Task&lt;CreateBranchResult&gt; CreateBranch2(CreateBranch2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new branch for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Branches.CreateBranch2(new CreateBranch2Request { AppId = "some example string" });
    // TODO: Handle 'response' of type CreateBranchResult
}
catch (ApiException<CreateBranch2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branches.CreateBranch2AsResult(new CreateBranch2Request { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateBranchResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBranch2Request](src/AmazonAmplify/Requests/Branches/CreateBranch2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBranchResult](src/AmazonAmplify/Models/CreateBranchResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[CreateBranch2Error](src/AmazonAmplify/Errors/CreateBranch2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateBranchResult, CreateBranch2Error&gt;&gt; CreateBranch2AsResult(CreateBranch2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteBranchResult&gt; DeleteBranch(DeleteBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a branch for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Branches.DeleteBranch(new DeleteBranchRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteBranchResult
}
catch (ApiException<DeleteBranchError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branches.DeleteBranchAsResult(new DeleteBranchRequest
{
    AppId = "some example string",
    BranchName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteBranchResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBranchRequest](src/AmazonAmplify/Requests/Branches/DeleteBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteBranchResult](src/AmazonAmplify/Models/DeleteBranchResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[DeleteBranchError](src/AmazonAmplify/Errors/DeleteBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteBranchResult, DeleteBranchError&gt;&gt; DeleteBranchAsResult(DeleteBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBranchResult&gt; GetBranch(GetBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a branch for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Branches.GetBranch(new GetBranchRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
    });
    // TODO: Handle 'response' of type GetBranchResult
}
catch (ApiException<GetBranchError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branches.GetBranchAsResult(new GetBranchRequest
{
    AppId = "some example string",
    BranchName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBranchResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBranchRequest](src/AmazonAmplify/Requests/Branches/GetBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBranchResult](src/AmazonAmplify/Models/GetBranchResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[GetBranchError](src/AmazonAmplify/Errors/GetBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBranchResult, GetBranchError&gt;&gt; GetBranchAsResult(GetBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBranchesResult&gt; ListBranches2(ListBranches2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the branches of an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Branches.ListBranches2(new ListBranches2Request { AppId = "some example string" });
    // TODO: Handle 'response' of type ListBranchesResult
}
catch (ApiException<ListBranches2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branches.ListBranches2AsResult(new ListBranches2Request { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBranchesResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBranches2Request](src/AmazonAmplify/Requests/Branches/ListBranches2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBranchesResult](src/AmazonAmplify/Models/ListBranchesResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListBranches2Error](src/AmazonAmplify/Errors/ListBranches2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBranchesResult, ListBranches2Error&gt;&gt; ListBranches2AsResult(ListBranches2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBranchResult&gt; UpdateBranch(UpdateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a branch for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Branches.UpdateBranch(new UpdateBranchRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBranchResult
}
catch (ApiException<UpdateBranchError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branches.UpdateBranchAsResult(new UpdateBranchRequest
{
    AppId = "some example string",
    BranchName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBranchResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBranchRequest](src/AmazonAmplify/Requests/Branches/UpdateBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBranchResult](src/AmazonAmplify/Models/UpdateBranchResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[UpdateBranchError](src/AmazonAmplify/Errors/UpdateBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBranchResult, UpdateBranchError&gt;&gt; UpdateBranchAsResult(UpdateBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Domains

> Source: [Domains](src/AmazonAmplify/Api/Domains.cs)

<details>
<summary><code>Task&lt;CreateDomainAssociationResult&gt; CreateDomainAssociation2(CreateDomainAssociation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new domain association for an Amplify app. This action associates a custom domain with the Amplify app

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.CreateDomainAssociation2(new CreateDomainAssociation2Request
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDomainAssociationResult
}
catch (ApiException<CreateDomainAssociation2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.CreateDomainAssociation2AsResult(new CreateDomainAssociation2Request
{
    AppId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDomainAssociationResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainAssociation2Request](src/AmazonAmplify/Requests/Domains/CreateDomainAssociation2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDomainAssociationResult](src/AmazonAmplify/Models/CreateDomainAssociationResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[CreateDomainAssociation2Error](src/AmazonAmplify/Errors/CreateDomainAssociation2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDomainAssociationResult, CreateDomainAssociation2Error&gt;&gt; CreateDomainAssociation2AsResult(CreateDomainAssociation2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDomainAssociationResult&gt; DeleteDomainAssociation(DeleteDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a domain association for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.DeleteDomainAssociation(new DeleteDomainAssociationRequest
    {
        AppId = "some example string",
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDomainAssociationResult
}
catch (ApiException<DeleteDomainAssociationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.DeleteDomainAssociationAsResult(new DeleteDomainAssociationRequest
{
    AppId = "some example string",
    DomainName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteDomainAssociationResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDomainAssociationRequest](src/AmazonAmplify/Requests/Domains/DeleteDomainAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDomainAssociationResult](src/AmazonAmplify/Models/DeleteDomainAssociationResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[DeleteDomainAssociationError](src/AmazonAmplify/Errors/DeleteDomainAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteDomainAssociationResult, DeleteDomainAssociationError&gt;&gt; DeleteDomainAssociationAsResult(DeleteDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDomainAssociationResult&gt; GetDomainAssociation(GetDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the domain information for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.GetDomainAssociation(new GetDomainAssociationRequest
    {
        AppId = "some example string",
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type GetDomainAssociationResult
}
catch (ApiException<GetDomainAssociationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.GetDomainAssociationAsResult(new GetDomainAssociationRequest
{
    AppId = "some example string",
    DomainName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDomainAssociationResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDomainAssociationRequest](src/AmazonAmplify/Requests/Domains/GetDomainAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDomainAssociationResult](src/AmazonAmplify/Models/GetDomainAssociationResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[GetDomainAssociationError](src/AmazonAmplify/Errors/GetDomainAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDomainAssociationResult, GetDomainAssociationError&gt;&gt; GetDomainAssociationAsResult(GetDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainAssociationsResult&gt; ListDomainAssociations2(ListDomainAssociations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the domain associations for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.ListDomainAssociations2(new ListDomainAssociations2Request
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type ListDomainAssociationsResult
}
catch (ApiException<ListDomainAssociations2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.ListDomainAssociations2AsResult(new ListDomainAssociations2Request
{
    AppId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDomainAssociationsResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainAssociations2Request](src/AmazonAmplify/Requests/Domains/ListDomainAssociations2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainAssociationsResult](src/AmazonAmplify/Models/ListDomainAssociationsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListDomainAssociations2Error](src/AmazonAmplify/Errors/ListDomainAssociations2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDomainAssociationsResult, ListDomainAssociations2Error&gt;&gt; ListDomainAssociations2AsResult(ListDomainAssociations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDomainAssociationResult&gt; UpdateDomainAssociation(UpdateDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new domain association for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.UpdateDomainAssociation(new UpdateDomainAssociationRequest
    {
        AppId = "some example string",
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDomainAssociationResult
}
catch (ApiException<UpdateDomainAssociationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.UpdateDomainAssociationAsResult(new UpdateDomainAssociationRequest
{
    AppId = "some example string",
    DomainName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateDomainAssociationResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDomainAssociationRequest](src/AmazonAmplify/Requests/Domains/UpdateDomainAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDomainAssociationResult](src/AmazonAmplify/Models/UpdateDomainAssociationResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[UpdateDomainAssociationError](src/AmazonAmplify/Errors/UpdateDomainAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateDomainAssociationResult, UpdateDomainAssociationError&gt;&gt; UpdateDomainAssociationAsResult(UpdateDomainAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonAmplify/Api/Jobs.cs)

<details>
<summary><code>Task&lt;DeleteJobResult&gt; DeleteJob(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a job for a branch of an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DeleteJob(new DeleteJobRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteJobResult
}
catch (ApiException<DeleteJobError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.DeleteJobAsResult(new DeleteJobRequest
{
    AppId = "some example string",
    BranchName = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteJobResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobRequest](src/AmazonAmplify/Requests/Jobs/DeleteJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteJobResult](src/AmazonAmplify/Models/DeleteJobResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[DeleteJobError](src/AmazonAmplify/Errors/DeleteJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteJobResult, DeleteJobError&gt;&gt; DeleteJobAsResult(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobResult&gt; GetJob(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a job for a branch of an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetJob(new GetJobRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetJobResult
}
catch (ApiException<GetJobError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.GetJobAsResult(new GetJobRequest
{
    AppId = "some example string",
    BranchName = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetJobResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobRequest](src/AmazonAmplify/Requests/Jobs/GetJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobResult](src/AmazonAmplify/Models/GetJobResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[GetJobError](src/AmazonAmplify/Errors/GetJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetJobResult, GetJobError&gt;&gt; GetJobAsResult(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobsResult&gt; ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the jobs for a branch of an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobs(new ListJobsRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
    });
    // TODO: Handle 'response' of type ListJobsResult
}
catch (ApiException<ListJobsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.ListJobsAsResult(new ListJobsRequest
{
    AppId = "some example string",
    BranchName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobsResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobsRequest](src/AmazonAmplify/Requests/Jobs/ListJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobsResult](src/AmazonAmplify/Models/ListJobsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListJobsError](src/AmazonAmplify/Errors/ListJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobsResult, ListJobsError&gt;&gt; ListJobsAsResult(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartJobResult&gt; StartJob(StartJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a new job for a branch of an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StartJob(new StartJobRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
    });
    // TODO: Handle 'response' of type StartJobResult
}
catch (ApiException<StartJobError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.StartJobAsResult(new StartJobRequest
{
    AppId = "some example string",
    BranchName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartJobResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartJobRequest](src/AmazonAmplify/Requests/Jobs/StartJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartJobResult](src/AmazonAmplify/Models/StartJobResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[StartJobError](src/AmazonAmplify/Errors/StartJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartJobResult, StartJobError&gt;&gt; StartJobAsResult(StartJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonAmplify/Api/Operations.cs)

<details>
<summary><code>Task&lt;CreateDeploymentResult&gt; CreateDeployment(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a deployment for a manually deployed Amplify app. Manually deployed apps are not connected to a Git repository. The maximum duration between the CreateDeployment call and the StartDeployment call cannot exceed 8 hours. If the duration exceeds 8 hours, the StartDeployment call and the associated Job will fail.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateDeployment(new CreateDeploymentRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
    });
    // TODO: Handle 'response' of type CreateDeploymentResult
}
catch (ApiException<CreateDeploymentError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateDeploymentAsResult(new CreateDeploymentRequest
{
    AppId = "some example string",
    BranchName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDeploymentResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeploymentRequest](src/AmazonAmplify/Requests/Operations/CreateDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDeploymentResult](src/AmazonAmplify/Models/CreateDeploymentResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[CreateDeploymentError](src/AmazonAmplify/Errors/CreateDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDeploymentResult, CreateDeploymentError&gt;&gt; CreateDeploymentAsResult(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GenerateAccessLogsResult&gt; GenerateAccessLogs(GenerateAccessLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the website access logs for a specific time range using a presigned URL.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GenerateAccessLogs(new GenerateAccessLogsRequest
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type GenerateAccessLogsResult
}
catch (ApiException<GenerateAccessLogsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GenerateAccessLogsAsResult(new GenerateAccessLogsRequest
{
    AppId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GenerateAccessLogsResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateAccessLogsRequest](src/AmazonAmplify/Requests/Operations/GenerateAccessLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenerateAccessLogsResult](src/AmazonAmplify/Models/GenerateAccessLogsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[GenerateAccessLogsError](src/AmazonAmplify/Errors/GenerateAccessLogsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GenerateAccessLogsResult, GenerateAccessLogsError&gt;&gt; GenerateAccessLogsAsResult(GenerateAccessLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetArtifactUrlResult&gt; GetArtifactUrl(GetArtifactUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the artifact info that corresponds to an artifact id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetArtifactUrl(new GetArtifactUrlRequest
    {
        ArtifactId = "some example string",
    });
    // TODO: Handle 'response' of type GetArtifactUrlResult
}
catch (ApiException<GetArtifactUrlError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetArtifactUrlAsResult(new GetArtifactUrlRequest
{
    ArtifactId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetArtifactUrlResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetArtifactUrlRequest](src/AmazonAmplify/Requests/Operations/GetArtifactUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetArtifactUrlResult](src/AmazonAmplify/Models/GetArtifactUrlResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[GetArtifactUrlError](src/AmazonAmplify/Errors/GetArtifactUrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetArtifactUrlResult, GetArtifactUrlError&gt;&gt; GetArtifactUrlAsResult(GetArtifactUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListArtifactsResult&gt; ListArtifacts(ListArtifactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of end-to-end testing artifacts for a specified app, branch, and job. To return the build artifacts, use the GetJob API. For more information about Amplify testing support, see Setting up end-to-end Cypress tests for your Amplify application in the Amplify Hosting User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListArtifacts(new ListArtifactsRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListArtifactsResult
}
catch (ApiException<ListArtifactsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListArtifactsAsResult(new ListArtifactsRequest
{
    AppId = "some example string",
    BranchName = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListArtifactsResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListArtifactsRequest](src/AmazonAmplify/Requests/Operations/ListArtifactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListArtifactsResult](src/AmazonAmplify/Models/ListArtifactsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListArtifactsError](src/AmazonAmplify/Errors/ListArtifactsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListArtifactsResult, ListArtifactsError&gt;&gt; ListArtifactsAsResult(ListArtifactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDeploymentResult&gt; StartDeployment(StartDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a deployment for a manually deployed app. Manually deployed apps are not connected to a Git repository. The maximum duration between the CreateDeployment call and the StartDeployment call cannot exceed 8 hours. If the duration exceeds 8 hours, the StartDeployment call and the associated Job will fail.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartDeployment(new StartDeploymentRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
    });
    // TODO: Handle 'response' of type StartDeploymentResult
}
catch (ApiException<StartDeploymentError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartDeploymentAsResult(new StartDeploymentRequest
{
    AppId = "some example string",
    BranchName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartDeploymentResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDeploymentRequest](src/AmazonAmplify/Requests/Operations/StartDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDeploymentResult](src/AmazonAmplify/Models/StartDeploymentResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[StartDeploymentError](src/AmazonAmplify/Errors/StartDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartDeploymentResult, StartDeploymentError&gt;&gt; StartDeploymentAsResult(StartDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopJobResult&gt; StopJob(StopJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a job that is in progress for a branch of an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopJob(new StopJobRequest
    {
        AppId = "some example string",
        BranchName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type StopJobResult
}
catch (ApiException<StopJobError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopJobAsResult(new StopJobRequest
{
    AppId = "some example string",
    BranchName = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopJobResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopJobRequest](src/AmazonAmplify/Requests/Operations/StopJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopJobResult](src/AmazonAmplify/Models/StopJobResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[StopJobError](src/AmazonAmplify/Errors/StopJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopJobResult, StopJobError&gt;&gt; StopJobAsResult(StopJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonAmplify/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of tags for a specified Amazon Resource Name (ARN).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonAmplify/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonAmplify/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonAmplify/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags the resource with a tag key and value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonAmplify/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonAmplify/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Untags a resource with a specified Amazon Resource Name (ARN).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonAmplify/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonAmplify/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksApi

> Source: [WebhooksApi](src/AmazonAmplify/Api/WebhooksApi.cs)

<details>
<summary><code>Task&lt;CreateWebhookResult&gt; CreateWebhook(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new webhook on an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.CreateWebhook(new CreateWebhookRequest { AppId = "some example string" });
    // TODO: Handle 'response' of type CreateWebhookResult
}
catch (ApiException<CreateWebhookError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.CreateWebhookAsResult(new CreateWebhookRequest { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateWebhookResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWebhookRequest](src/AmazonAmplify/Requests/WebhooksApi/CreateWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWebhookResult](src/AmazonAmplify/Models/CreateWebhookResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[CreateWebhookError](src/AmazonAmplify/Errors/CreateWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateWebhookResult, CreateWebhookError&gt;&gt; CreateWebhookAsResult(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteWebhookResult&gt; DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a webhook.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.DeleteWebhook(new DeleteWebhookRequest
    {
        WebhookId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteWebhookResult
}
catch (ApiException<DeleteWebhookError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.DeleteWebhookAsResult(new DeleteWebhookRequest
{
    WebhookId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteWebhookResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebhookRequest](src/AmazonAmplify/Requests/WebhooksApi/DeleteWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteWebhookResult](src/AmazonAmplify/Models/DeleteWebhookResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[DeleteWebhookError](src/AmazonAmplify/Errors/DeleteWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteWebhookResult, DeleteWebhookError&gt;&gt; DeleteWebhookAsResult(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWebhookResult&gt; GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the webhook information that corresponds to a specified webhook ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetWebhook(new GetWebhookRequest { WebhookId = "some example string" });
    // TODO: Handle 'response' of type GetWebhookResult
}
catch (ApiException<GetWebhookError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.GetWebhookAsResult(new GetWebhookRequest { WebhookId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetWebhookResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhookRequest](src/AmazonAmplify/Requests/WebhooksApi/GetWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWebhookResult](src/AmazonAmplify/Models/GetWebhookResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[GetWebhookError](src/AmazonAmplify/Errors/GetWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetWebhookResult, GetWebhookError&gt;&gt; GetWebhookAsResult(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWebhooksResult&gt; ListWebhooks(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of webhooks for an Amplify app.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.ListWebhooks(new ListWebhooksRequest { AppId = "some example string" });
    // TODO: Handle 'response' of type ListWebhooksResult
}
catch (ApiException<ListWebhooksError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.ListWebhooksAsResult(new ListWebhooksRequest { AppId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListWebhooksResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhooksRequest](src/AmazonAmplify/Requests/WebhooksApi/ListWebhooksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWebhooksResult](src/AmazonAmplify/Models/ListWebhooksResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[ListWebhooksError](src/AmazonAmplify/Errors/ListWebhooksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListWebhooksResult, ListWebhooksError&gt;&gt; ListWebhooksAsResult(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateWebhookResult&gt; UpdateWebhook(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a webhook.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.UpdateWebhook(new UpdateWebhookRequest
    {
        WebhookId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateWebhookResult
}
catch (ApiException<UpdateWebhookError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.UpdateWebhookAsResult(new UpdateWebhookRequest
{
    WebhookId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateWebhookResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWebhookRequest](src/AmazonAmplify/Requests/WebhooksApi/UpdateWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateWebhookResult](src/AmazonAmplify/Models/UpdateWebhookResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAmplify/Core/Exceptions/ApiException.cs)&lt;[UpdateWebhookError](src/AmazonAmplify/Errors/UpdateWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateWebhookResult, UpdateWebhookError&gt;&gt; UpdateWebhookAsResult(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

