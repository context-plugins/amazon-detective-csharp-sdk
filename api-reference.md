# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDetectiveClient](src/AmazonDetective/AmazonDetectiveClient.cs)

## DataSources

> Source: [DataSources](src/AmazonDetective/Api/DataSources.cs)

<details>
<summary><code>Task&lt;BatchGetGraphMemberDatasourcesResponse&gt; BatchGetGraphMemberDatasources(BatchGetGraphMemberDatasourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets data source package information for the behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.BatchGetGraphMemberDatasources(new BatchGetGraphMemberDatasourcesRequest());
    // TODO: Handle 'response' of type BatchGetGraphMemberDatasourcesResponse
}
catch (ApiException<BatchGetGraphMemberDatasourcesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataSources.BatchGetGraphMemberDatasourcesAsResult(
    new BatchGetGraphMemberDatasourcesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetGraphMemberDatasourcesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetGraphMemberDatasourcesRequest](src/AmazonDetective/Requests/DataSources/BatchGetGraphMemberDatasourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetGraphMemberDatasourcesResponse](src/AmazonDetective/Models/BatchGetGraphMemberDatasourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[BatchGetGraphMemberDatasourcesError](src/AmazonDetective/Errors/BatchGetGraphMemberDatasourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetGraphMemberDatasourcesResponse, BatchGetGraphMemberDatasourcesError&gt;&gt; BatchGetGraphMemberDatasourcesAsResult(BatchGetGraphMemberDatasourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetMembershipDatasourcesResponse&gt; BatchGetMembershipDatasources(BatchGetMembershipDatasourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information on the data source package history for an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.BatchGetMembershipDatasources(new BatchGetMembershipDatasourcesRequest());
    // TODO: Handle 'response' of type BatchGetMembershipDatasourcesResponse
}
catch (ApiException<BatchGetMembershipDatasourcesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataSources.BatchGetMembershipDatasourcesAsResult(new BatchGetMembershipDatasourcesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetMembershipDatasourcesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetMembershipDatasourcesRequest](src/AmazonDetective/Requests/DataSources/BatchGetMembershipDatasourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetMembershipDatasourcesResponse](src/AmazonDetective/Models/BatchGetMembershipDatasourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[BatchGetMembershipDatasourcesError](src/AmazonDetective/Errors/BatchGetMembershipDatasourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetMembershipDatasourcesResponse, BatchGetMembershipDatasourcesError&gt;&gt; BatchGetMembershipDatasourcesAsResult(BatchGetMembershipDatasourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasourcePackagesResponse&gt; ListDatasourcePackages(ListDatasourcePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists data source packages in the behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.ListDatasourcePackages(new ListDatasourcePackagesRequest());
    // TODO: Handle 'response' of type ListDatasourcePackagesResponse
}
catch (ApiException<ListDatasourcePackagesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataSources.ListDatasourcePackagesAsResult(new ListDatasourcePackagesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDatasourcePackagesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasourcePackagesRequest](src/AmazonDetective/Requests/DataSources/ListDatasourcePackagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasourcePackagesResponse](src/AmazonDetective/Models/ListDatasourcePackagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListDatasourcePackagesError](src/AmazonDetective/Errors/ListDatasourcePackagesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDatasourcePackagesResponse, ListDatasourcePackagesError&gt;&gt; ListDatasourcePackagesAsResult(ListDatasourcePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateDatasourcePackages(UpdateDatasourcePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a data source package for the Detective behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.UpdateDatasourcePackages(new UpdateDatasourcePackagesRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateDatasourcePackagesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataSources.UpdateDatasourcePackagesAsResult(new UpdateDatasourcePackagesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDatasourcePackagesRequest](src/AmazonDetective/Requests/DataSources/UpdateDatasourcePackagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[UpdateDatasourcePackagesError](src/AmazonDetective/Errors/UpdateDatasourcePackagesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateDatasourcePackagesError&gt;&gt; UpdateDatasourcePackagesAsResult(UpdateDatasourcePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GraphApi

> Source: [GraphApi](src/AmazonDetective/Api/GraphApi.cs)

<details>
<summary><code>Task&lt;BatchGetGraphMemberDatasourcesResponse&gt; BatchGetGraphMemberDatasources2(BatchGetGraphMemberDatasources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets data source package information for the behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.BatchGetGraphMemberDatasources2(new BatchGetGraphMemberDatasources2Request());
    // TODO: Handle 'response' of type BatchGetGraphMemberDatasourcesResponse
}
catch (ApiException<BatchGetGraphMemberDatasources2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.BatchGetGraphMemberDatasources2AsResult(
    new BatchGetGraphMemberDatasources2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetGraphMemberDatasourcesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetGraphMemberDatasources2Request](src/AmazonDetective/Requests/GraphApi/BatchGetGraphMemberDatasources2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetGraphMemberDatasourcesResponse](src/AmazonDetective/Models/BatchGetGraphMemberDatasourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[BatchGetGraphMemberDatasources2Error](src/AmazonDetective/Errors/BatchGetGraphMemberDatasources2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetGraphMemberDatasourcesResponse, BatchGetGraphMemberDatasources2Error&gt;&gt; BatchGetGraphMemberDatasources2AsResult(BatchGetGraphMemberDatasources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateGraphResponse&gt; CreateGraph(CreateGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new behavior graph for the calling account, and sets that account as the administrator account. This operation is called by the account that is enabling Detective. The operation also enables Detective for the calling account in the currently selected Region. It returns the ARN of the new behavior graph. CreateGraph triggers a process to create the corresponding data tables for the new behavior graph. An account can only be the administrator account for one behavior graph within a Region. If the same account calls CreateGraph with the same administrator account, it always returns the same behavior graph ARN. It does not create a new behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.CreateGraph(new CreateGraphRequest());
    // TODO: Handle 'response' of type CreateGraphResponse
}
catch (ApiException<CreateGraphError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.CreateGraphAsResult(new CreateGraphRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateGraphResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetServiceQuotaExceededException(out var payload))
    {
        // TODO: Handle 'payload' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGraphRequest](src/AmazonDetective/Requests/GraphApi/CreateGraphRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGraphResponse](src/AmazonDetective/Models/CreateGraphResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[CreateGraphError](src/AmazonDetective/Errors/CreateGraphError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateGraphResponse, CreateGraphError&gt;&gt; CreateGraphAsResult(CreateGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateMembersResponse&gt; CreateMembers(CreateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CreateMembers is used to send invitations to accounts. For the organization behavior graph, the Detective administrator account uses CreateMembers to enable organization accounts as member accounts. For invited accounts, CreateMembers sends a request to invite the specified Amazon Web Services accounts to be member accounts in the behavior graph. This operation can only be called by the administrator account for a behavior graph. CreateMembers verifies the accounts and then invites the verified accounts. The administrator can optionally specify to not send invitation emails to the member accounts. This would be used when the administrator manages their member accounts centrally. For organization accounts in the organization behavior graph, CreateMembers attempts to enable the accounts. The organization accounts do not receive invitations. The request provides the behavior graph ARN and the list of accounts to invite or to enable. The response separates the requested accounts into two lists: The accounts that CreateMembers was able to process. For invited accounts, includes member accounts that are being verified, that have passed verification and are to be invited, and that have fa

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.CreateMembers(new CreateMembersRequest());
    // TODO: Handle 'response' of type CreateMembersResponse
}
catch (ApiException<CreateMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.CreateMembersAsResult(new CreateMembersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMembersRequest](src/AmazonDetective/Requests/GraphApi/CreateMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMembersResponse](src/AmazonDetective/Models/CreateMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[CreateMembersError](src/AmazonDetective/Errors/CreateMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMembersResponse, CreateMembersError&gt;&gt; CreateMembersAsResult(CreateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteGraph(DeleteGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the specified behavior graph and queues it to be deleted. This operation removes the behavior graph from each member account's list of behavior graphs. DeleteGraph can only be called by the administrator account for a behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.DeleteGraph(new DeleteGraphRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteGraphError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.DeleteGraphAsResult(new DeleteGraphRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGraphRequest](src/AmazonDetective/Requests/GraphApi/DeleteGraphRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[DeleteGraphError](src/AmazonDetective/Errors/DeleteGraphError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteGraphError&gt;&gt; DeleteGraphAsResult(DeleteGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteMembersResponse&gt; DeleteMembers(DeleteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified member accounts from the behavior graph. The removed accounts no longer contribute data to the behavior graph. This operation can only be called by the administrator account for the behavior graph. For invited accounts, the removed accounts are deleted from the list of accounts in the behavior graph. To restore the account, the administrator account must send another invitation. For organization accounts in the organization behavior graph, the Detective administrator account can always enable the organization account again. Organization accounts that are not enabled as member accounts are not included in the ListMembers results for the organization behavior graph. An administrator account cannot use DeleteMembers to remove their own account from the behavior graph. To disable a behavior graph, the administrator account uses the DeleteGraph API method.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.DeleteMembers(new DeleteMembersRequest());
    // TODO: Handle 'response' of type DeleteMembersResponse
}
catch (ApiException<DeleteMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.DeleteMembersAsResult(new DeleteMembersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMembersRequest](src/AmazonDetective/Requests/GraphApi/DeleteMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteMembersResponse](src/AmazonDetective/Models/DeleteMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[DeleteMembersError](src/AmazonDetective/Errors/DeleteMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteMembersResponse, DeleteMembersError&gt;&gt; DeleteMembersAsResult(DeleteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMembersResponse&gt; GetMembers(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the membership details for specified member accounts for a behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.GetMembers(new GetMembersRequest());
    // TODO: Handle 'response' of type GetMembersResponse
}
catch (ApiException<GetMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.GetMembersAsResult(new GetMembersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMembersRequest](src/AmazonDetective/Requests/GraphApi/GetMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMembersResponse](src/AmazonDetective/Models/GetMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[GetMembersError](src/AmazonDetective/Errors/GetMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMembersResponse, GetMembersError&gt;&gt; GetMembersAsResult(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasourcePackagesResponse&gt; ListDatasourcePackages2(ListDatasourcePackages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists data source packages in the behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.ListDatasourcePackages2(new ListDatasourcePackages2Request());
    // TODO: Handle 'response' of type ListDatasourcePackagesResponse
}
catch (ApiException<ListDatasourcePackages2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.ListDatasourcePackages2AsResult(new ListDatasourcePackages2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDatasourcePackagesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasourcePackages2Request](src/AmazonDetective/Requests/GraphApi/ListDatasourcePackages2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasourcePackagesResponse](src/AmazonDetective/Models/ListDatasourcePackagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListDatasourcePackages2Error](src/AmazonDetective/Errors/ListDatasourcePackages2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDatasourcePackagesResponse, ListDatasourcePackages2Error&gt;&gt; ListDatasourcePackages2AsResult(ListDatasourcePackages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGraphsResponse&gt; ListGraphs(ListGraphsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of behavior graphs that the calling account is an administrator account of. This operation can only be called by an administrator account. Because an account can currently only be the administrator of one behavior graph within a Region, the results always contain a single behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.ListGraphs(new ListGraphsRequest());
    // TODO: Handle 'response' of type ListGraphsResponse
}
catch (ApiException<ListGraphsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.ListGraphsAsResult(new ListGraphsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGraphsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGraphsRequest](src/AmazonDetective/Requests/GraphApi/ListGraphsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGraphsResponse](src/AmazonDetective/Models/ListGraphsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListGraphsError](src/AmazonDetective/Errors/ListGraphsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGraphsResponse, ListGraphsError&gt;&gt; ListGraphsAsResult(ListGraphsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembersResponse&gt; ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of member accounts for a behavior graph. For invited accounts, the results do not include member accounts that were removed from the behavior graph. For the organization behavior graph, the results do not include organization accounts that the Detective administrator account has not enabled as member accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.ListMembers(new ListMembersRequest());
    // TODO: Handle 'response' of type ListMembersResponse
}
catch (ApiException<ListMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.ListMembersAsResult(new ListMembersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembersRequest](src/AmazonDetective/Requests/GraphApi/ListMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembersResponse](src/AmazonDetective/Models/ListMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListMembersError](src/AmazonDetective/Errors/ListMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMembersResponse, ListMembersError&gt;&gt; ListMembersAsResult(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; StartMonitoringMember(StartMonitoringMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a request to enable data ingest for a member account that has a status of ACCEPTED_BUT_DISABLED. For valid member accounts, the status is updated as follows. If Detective enabled the member account, then the new status is ENABLED. If Detective cannot enable the member account, the status remains ACCEPTED_BUT_DISABLED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.StartMonitoringMember(new StartMonitoringMemberRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<StartMonitoringMemberError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.StartMonitoringMemberAsResult(new StartMonitoringMemberRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMonitoringMemberRequest](src/AmazonDetective/Requests/GraphApi/StartMonitoringMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[StartMonitoringMemberError](src/AmazonDetective/Errors/StartMonitoringMemberError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, StartMonitoringMemberError&gt;&gt; StartMonitoringMemberAsResult(StartMonitoringMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateDatasourcePackages2(UpdateDatasourcePackages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a data source package for the Detective behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GraphApi.UpdateDatasourcePackages2(new UpdateDatasourcePackages2Request());
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateDatasourcePackages2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GraphApi.UpdateDatasourcePackages2AsResult(new UpdateDatasourcePackages2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDatasourcePackages2Request](src/AmazonDetective/Requests/GraphApi/UpdateDatasourcePackages2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[UpdateDatasourcePackages2Error](src/AmazonDetective/Errors/UpdateDatasourcePackages2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateDatasourcePackages2Error&gt;&gt; UpdateDatasourcePackages2AsResult(UpdateDatasourcePackages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Investigations

> Source: [Investigations](src/AmazonDetective/Api/Investigations.cs)

<details>
<summary><code>Task&lt;GetInvestigationResponse&gt; GetInvestigation(GetInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detective investigations lets you investigate IAM users and IAM roles using indicators of compromise. An indicator of compromise (IOC) is an artifact observed in or on a network, system, or environment that can (with a high level of confidence) identify malicious activity or a security incident. GetInvestigation returns the investigation results of an investigation for a behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Investigations.GetInvestigation(new GetInvestigationRequest());
    // TODO: Handle 'response' of type GetInvestigationResponse
}
catch (ApiException<GetInvestigationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Investigations.GetInvestigationAsResult(new GetInvestigationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetInvestigationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInvestigationRequest](src/AmazonDetective/Requests/Investigations/GetInvestigationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInvestigationResponse](src/AmazonDetective/Models/GetInvestigationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[GetInvestigationError](src/AmazonDetective/Errors/GetInvestigationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetInvestigationResponse, GetInvestigationError&gt;&gt; GetInvestigationAsResult(GetInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIndicatorsResponse&gt; ListIndicators(ListIndicatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the indicators from an investigation. You can use the information from the indicators to determine if an IAM user and/or IAM role is involved in an unusual activity that could indicate malicious behavior and its impact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Investigations.ListIndicators(new ListIndicatorsRequest());
    // TODO: Handle 'response' of type ListIndicatorsResponse
}
catch (ApiException<ListIndicatorsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Investigations.ListIndicatorsAsResult(new ListIndicatorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIndicatorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIndicatorsRequest](src/AmazonDetective/Requests/Investigations/ListIndicatorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIndicatorsResponse](src/AmazonDetective/Models/ListIndicatorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListIndicatorsError](src/AmazonDetective/Errors/ListIndicatorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIndicatorsResponse, ListIndicatorsError&gt;&gt; ListIndicatorsAsResult(ListIndicatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInvestigationsResponse&gt; ListInvestigations(ListInvestigationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detective investigations lets you investigate IAM users and IAM roles using indicators of compromise. An indicator of compromise (IOC) is an artifact observed in or on a network, system, or environment that can (with a high level of confidence) identify malicious activity or a security incident. ListInvestigations lists all active Detective investigations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Investigations.ListInvestigations(new ListInvestigationsRequest());
    // TODO: Handle 'response' of type ListInvestigationsResponse
}
catch (ApiException<ListInvestigationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Investigations.ListInvestigationsAsResult(new ListInvestigationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListInvestigationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvestigationsRequest](src/AmazonDetective/Requests/Investigations/ListInvestigationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInvestigationsResponse](src/AmazonDetective/Models/ListInvestigationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListInvestigationsError](src/AmazonDetective/Errors/ListInvestigationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListInvestigationsResponse, ListInvestigationsError&gt;&gt; ListInvestigationsAsResult(ListInvestigationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartInvestigationResponse&gt; StartInvestigation(StartInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detective investigations lets you investigate IAM users and IAM roles using indicators of compromise. An indicator of compromise (IOC) is an artifact observed in or on a network, system, or environment that can (with a high level of confidence) identify malicious activity or a security incident. StartInvestigation initiates an investigation on an entity in a behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Investigations.StartInvestigation(new StartInvestigationRequest());
    // TODO: Handle 'response' of type StartInvestigationResponse
}
catch (ApiException<StartInvestigationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Investigations.StartInvestigationAsResult(new StartInvestigationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartInvestigationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartInvestigationRequest](src/AmazonDetective/Requests/Investigations/StartInvestigationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartInvestigationResponse](src/AmazonDetective/Models/StartInvestigationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[StartInvestigationError](src/AmazonDetective/Errors/StartInvestigationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartInvestigationResponse, StartInvestigationError&gt;&gt; StartInvestigationAsResult(StartInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateInvestigationState(UpdateInvestigationStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the state of an investigation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Investigations.UpdateInvestigationState(new UpdateInvestigationStateRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateInvestigationStateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Investigations.UpdateInvestigationStateAsResult(new UpdateInvestigationStateRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateInvestigationStateRequest](src/AmazonDetective/Requests/Investigations/UpdateInvestigationStateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[UpdateInvestigationStateError](src/AmazonDetective/Errors/UpdateInvestigationStateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateInvestigationStateError&gt;&gt; UpdateInvestigationStateAsResult(UpdateInvestigationStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Invitations

> Source: [Invitations](src/AmazonDetective/Api/Invitations.cs)

<details>
<summary><code>Task&lt;string&gt; AcceptInvitation(AcceptInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts an invitation for the member account to contribute data to a behavior graph. This operation can only be called by an invited member account. The request provides the ARN of behavior graph. The member account status in the graph must be INVITED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invitations.AcceptInvitation(new AcceptInvitationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<AcceptInvitationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invitations.AcceptInvitationAsResult(new AcceptInvitationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptInvitationRequest](src/AmazonDetective/Requests/Invitations/AcceptInvitationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[AcceptInvitationError](src/AmazonDetective/Errors/AcceptInvitationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, AcceptInvitationError&gt;&gt; AcceptInvitationAsResult(AcceptInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DisassociateMembership(DisassociateMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the member account from the specified behavior graph. This operation can only be called by an invited member account that has the ENABLED status. DisassociateMembership cannot be called by an organization account in the organization behavior graph. For the organization behavior graph, the Detective administrator account determines which organization accounts to enable or disable as member accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invitations.DisassociateMembership(new DisassociateMembershipRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DisassociateMembershipError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invitations.DisassociateMembershipAsResult(new DisassociateMembershipRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMembershipRequest](src/AmazonDetective/Requests/Invitations/DisassociateMembershipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[DisassociateMembershipError](src/AmazonDetective/Errors/DisassociateMembershipError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DisassociateMembershipError&gt;&gt; DisassociateMembershipAsResult(DisassociateMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInvitationsResponse&gt; ListInvitations(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of open and accepted behavior graph invitations for the member account. This operation can only be called by an invited member account. Open invitations are invitations that the member account has not responded to. The results do not include behavior graphs for which the member account declined the invitation. The results also do not include behavior graphs that the member account resigned from or was removed from.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invitations.ListInvitations(new ListInvitationsRequest());
    // TODO: Handle 'response' of type ListInvitationsResponse
}
catch (ApiException<ListInvitationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invitations.ListInvitationsAsResult(new ListInvitationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListInvitationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvitationsRequest](src/AmazonDetective/Requests/Invitations/ListInvitationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInvitationsResponse](src/AmazonDetective/Models/ListInvitationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListInvitationsError](src/AmazonDetective/Errors/ListInvitationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListInvitationsResponse, ListInvitationsError&gt;&gt; ListInvitationsAsResult(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; RejectInvitation(RejectInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects an invitation to contribute the account data to a behavior graph. This operation must be called by an invited member account that has the INVITED status. RejectInvitation cannot be called by an organization account in the organization behavior graph. In the organization behavior graph, organization accounts do not receive an invitation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invitations.RejectInvitation(new RejectInvitationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<RejectInvitationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invitations.RejectInvitationAsResult(new RejectInvitationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectInvitationRequest](src/AmazonDetective/Requests/Invitations/RejectInvitationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[RejectInvitationError](src/AmazonDetective/Errors/RejectInvitationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, RejectInvitationError&gt;&gt; RejectInvitationAsResult(RejectInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Members

> Source: [Members](src/AmazonDetective/Api/Members.cs)

<details>
<summary><code>Task&lt;CreateMembersResponse&gt; CreateMembers2(CreateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CreateMembers is used to send invitations to accounts. For the organization behavior graph, the Detective administrator account uses CreateMembers to enable organization accounts as member accounts. For invited accounts, CreateMembers sends a request to invite the specified Amazon Web Services accounts to be member accounts in the behavior graph. This operation can only be called by the administrator account for a behavior graph. CreateMembers verifies the accounts and then invites the verified accounts. The administrator can optionally specify to not send invitation emails to the member accounts. This would be used when the administrator manages their member accounts centrally. For organization accounts in the organization behavior graph, CreateMembers attempts to enable the accounts. The organization accounts do not receive invitations. The request provides the behavior graph ARN and the list of accounts to invite or to enable. The response separates the requested accounts into two lists: The accounts that CreateMembers was able to process. For invited accounts, includes member accounts that are being verified, that have passed verification and are to be invited, and that have fa

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.CreateMembers2(new CreateMembers2Request());
    // TODO: Handle 'response' of type CreateMembersResponse
}
catch (ApiException<CreateMembers2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.CreateMembers2AsResult(new CreateMembers2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMembers2Request](src/AmazonDetective/Requests/Members/CreateMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMembersResponse](src/AmazonDetective/Models/CreateMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[CreateMembers2Error](src/AmazonDetective/Errors/CreateMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMembersResponse, CreateMembers2Error&gt;&gt; CreateMembers2AsResult(CreateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteMembersResponse&gt; DeleteMembers2(DeleteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified member accounts from the behavior graph. The removed accounts no longer contribute data to the behavior graph. This operation can only be called by the administrator account for the behavior graph. For invited accounts, the removed accounts are deleted from the list of accounts in the behavior graph. To restore the account, the administrator account must send another invitation. For organization accounts in the organization behavior graph, the Detective administrator account can always enable the organization account again. Organization accounts that are not enabled as member accounts are not included in the ListMembers results for the organization behavior graph. An administrator account cannot use DeleteMembers to remove their own account from the behavior graph. To disable a behavior graph, the administrator account uses the DeleteGraph API method.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.DeleteMembers2(new DeleteMembers2Request());
    // TODO: Handle 'response' of type DeleteMembersResponse
}
catch (ApiException<DeleteMembers2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.DeleteMembers2AsResult(new DeleteMembers2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMembers2Request](src/AmazonDetective/Requests/Members/DeleteMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteMembersResponse](src/AmazonDetective/Models/DeleteMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[DeleteMembers2Error](src/AmazonDetective/Errors/DeleteMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteMembersResponse, DeleteMembers2Error&gt;&gt; DeleteMembers2AsResult(DeleteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMembersResponse&gt; GetMembers2(GetMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the membership details for specified member accounts for a behavior graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.GetMembers2(new GetMembers2Request());
    // TODO: Handle 'response' of type GetMembersResponse
}
catch (ApiException<GetMembers2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.GetMembers2AsResult(new GetMembers2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMembers2Request](src/AmazonDetective/Requests/Members/GetMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMembersResponse](src/AmazonDetective/Models/GetMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[GetMembers2Error](src/AmazonDetective/Errors/GetMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMembersResponse, GetMembers2Error&gt;&gt; GetMembers2AsResult(GetMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembersResponse&gt; ListMembers2(ListMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of member accounts for a behavior graph. For invited accounts, the results do not include member accounts that were removed from the behavior graph. For the organization behavior graph, the results do not include organization accounts that the Detective administrator account has not enabled as member accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.ListMembers2(new ListMembers2Request());
    // TODO: Handle 'response' of type ListMembersResponse
}
catch (ApiException<ListMembers2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.ListMembers2AsResult(new ListMembers2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembers2Request](src/AmazonDetective/Requests/Members/ListMembers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembersResponse](src/AmazonDetective/Models/ListMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListMembers2Error](src/AmazonDetective/Errors/ListMembers2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMembersResponse, ListMembers2Error&gt;&gt; ListMembers2AsResult(ListMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; StartMonitoringMember2(StartMonitoringMember2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a request to enable data ingest for a member account that has a status of ACCEPTED_BUT_DISABLED. For valid member accounts, the status is updated as follows. If Detective enabled the member account, then the new status is ENABLED. If Detective cannot enable the member account, the status remains ACCEPTED_BUT_DISABLED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.StartMonitoringMember2(new StartMonitoringMember2Request());
    // TODO: Handle 'response' of type string
}
catch (ApiException<StartMonitoringMember2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.StartMonitoringMember2AsResult(new StartMonitoringMember2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMonitoringMember2Request](src/AmazonDetective/Requests/Members/StartMonitoringMember2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[StartMonitoringMember2Error](src/AmazonDetective/Errors/StartMonitoringMember2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, StartMonitoringMember2Error&gt;&gt; StartMonitoringMember2AsResult(StartMonitoringMember2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Organizations

> Source: [Organizations](src/AmazonDetective/Api/Organizations.cs)

<details>
<summary><code>Task&lt;DescribeOrganizationConfigurationResponse&gt; DescribeOrganizationConfiguration(DescribeOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the configuration for the organization behavior graph. Currently indicates whether to automatically enable new organization accounts as member accounts. Can only be called by the Detective administrator account for the organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Organizations.DescribeOrganizationConfiguration(
        new DescribeOrganizationConfigurationRequest());
    // TODO: Handle 'response' of type DescribeOrganizationConfigurationResponse
}
catch (ApiException<DescribeOrganizationConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Organizations.DescribeOrganizationConfigurationAsResult(
    new DescribeOrganizationConfigurationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeOrganizationConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOrganizationConfigurationRequest](src/AmazonDetective/Requests/Organizations/DescribeOrganizationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeOrganizationConfigurationResponse](src/AmazonDetective/Models/DescribeOrganizationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[DescribeOrganizationConfigurationError](src/AmazonDetective/Errors/DescribeOrganizationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeOrganizationConfigurationResponse, DescribeOrganizationConfigurationError&gt;&gt; DescribeOrganizationConfigurationAsResult(DescribeOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DisableOrganizationAdminAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the Detective administrator account in the current Region. Deletes the organization behavior graph. Can only be called by the organization management account. Removing the Detective administrator account does not affect the delegated administrator account for Detective in Organizations. To remove the delegated administrator account in Organizations, use the Organizations API. Removing the delegated administrator account also removes the Detective administrator account in all Regions, except for Regions where the Detective administrator account is the organization management account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Organizations.DisableOrganizationAdminAccount();
    // TODO: Handle 'response' of type string
}
catch (ApiException<DisableOrganizationAdminAccountError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Organizations.DisableOrganizationAdminAccountAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[DisableOrganizationAdminAccountError](src/AmazonDetective/Errors/DisableOrganizationAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DisableOrganizationAdminAccountError&gt;&gt; DisableOrganizationAdminAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; EnableOrganizationAdminAccount(EnableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Designates the Detective administrator account for the organization in the current Region. If the account does not have Detective enabled, then enables Detective for that account and creates a new behavior graph. Can only be called by the organization management account. If the organization has a delegated administrator account in Organizations, then the Detective administrator account must be either the delegated administrator account or the organization management account. If the organization does not have a delegated administrator account in Organizations, then you can choose any account in the organization. If you choose an account other than the organization management account, Detective calls Organizations to make that account the delegated administrator account for Detective. The organization management account cannot be the delegated administrator account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Organizations.EnableOrganizationAdminAccount(
        new EnableOrganizationAdminAccountRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<EnableOrganizationAdminAccountError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Organizations.EnableOrganizationAdminAccountAsResult(
    new EnableOrganizationAdminAccountRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableOrganizationAdminAccountRequest](src/AmazonDetective/Requests/Organizations/EnableOrganizationAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[EnableOrganizationAdminAccountError](src/AmazonDetective/Errors/EnableOrganizationAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, EnableOrganizationAdminAccountError&gt;&gt; EnableOrganizationAdminAccountAsResult(EnableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOrganizationAdminAccountsResponse&gt; ListOrganizationAdminAccounts(ListOrganizationAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the Detective administrator account for an organization. Can only be called by the organization management account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Organizations.ListOrganizationAdminAccounts(new ListOrganizationAdminAccountsRequest());
    // TODO: Handle 'response' of type ListOrganizationAdminAccountsResponse
}
catch (ApiException<ListOrganizationAdminAccountsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Organizations.ListOrganizationAdminAccountsAsResult(
    new ListOrganizationAdminAccountsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListOrganizationAdminAccountsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOrganizationAdminAccountsRequest](src/AmazonDetective/Requests/Organizations/ListOrganizationAdminAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOrganizationAdminAccountsResponse](src/AmazonDetective/Models/ListOrganizationAdminAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListOrganizationAdminAccountsError](src/AmazonDetective/Errors/ListOrganizationAdminAccountsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListOrganizationAdminAccountsResponse, ListOrganizationAdminAccountsError&gt;&gt; ListOrganizationAdminAccountsAsResult(ListOrganizationAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateOrganizationConfiguration(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration for the Organizations integration in the current Region. Can only be called by the Detective administrator account for the organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Organizations.UpdateOrganizationConfiguration(
        new UpdateOrganizationConfigurationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateOrganizationConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Organizations.UpdateOrganizationConfigurationAsResult(
    new UpdateOrganizationConfigurationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOrganizationConfigurationRequest](src/AmazonDetective/Requests/Organizations/UpdateOrganizationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[UpdateOrganizationConfigurationError](src/AmazonDetective/Errors/UpdateOrganizationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateOrganizationConfigurationError&gt;&gt; UpdateOrganizationConfigurationAsResult(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonDetective/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the tag values that are assigned to a behavior graph.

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
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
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
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonDetective/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonDetective/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonDetective/Errors/ListTagsForResourceError.cs)&gt;</code>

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

Applies tag values to a behavior graph.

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
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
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
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonDetective/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonDetective/Errors/TagResourceError.cs)&gt;</code>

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

Removes tags from a behavior graph.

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
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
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
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonDetective/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDetective/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonDetective/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

