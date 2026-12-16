<!-- Generated file — do not edit; regenerated with the SDK. -->

# GraphApi — operations

Accessor: `client.GraphApi` · Source: `src/AmazonDetective/Api/GraphApi.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetGraphMemberDatasources2

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetGraphMemberDatasources2(BatchGetGraphMemberDatasources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetGraphMemberDatasourcesResponse`
- **Result**: `Task<ApiResult<BatchGetGraphMemberDatasourcesResponse, BatchGetGraphMemberDatasources2Error>> BatchGetGraphMemberDatasources2AsResult(BatchGetGraphMemberDatasources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetGraphMemberDatasources2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetGraphMemberDatasources2Request` | `src/AmazonDetective/Requests/GraphApi/BatchGetGraphMemberDatasources2Request.cs` |
| `GraphDatasourcesGetRequest` | `src/AmazonDetective/Models/GraphDatasourcesGetRequest.cs` |
| `BatchGetGraphMemberDatasourcesResponse` | `src/AmazonDetective/Models/BatchGetGraphMemberDatasourcesResponse.cs` |
| `BatchGetGraphMemberDatasources2Error` | `src/AmazonDetective/Errors/BatchGetGraphMemberDatasources2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### CreateGraph

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGraph(CreateGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateGraphResponse`
- **Result**: `Task<ApiResult<CreateGraphResponse, CreateGraphError>> CreateGraphAsResult(CreateGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGraphError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGraphRequest` | `src/AmazonDetective/Requests/GraphApi/CreateGraphRequest.cs` |
| `GraphRequest` | `src/AmazonDetective/Models/GraphRequest.cs` |
| `CreateGraphResponse` | `src/AmazonDetective/Models/CreateGraphResponse.cs` |
| `CreateGraphError` | `src/AmazonDetective/Errors/CreateGraphError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDetective/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonDetective/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### CreateMembers

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMembers(CreateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateMembersResponse`
- **Result**: `Task<ApiResult<CreateMembersResponse, CreateMembersError>> CreateMembersAsResult(CreateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMembersRequest` | `src/AmazonDetective/Requests/GraphApi/CreateMembersRequest.cs` |
| `GraphMembersRequest` | `src/AmazonDetective/Models/GraphMembersRequest.cs` |
| `CreateMembersResponse` | `src/AmazonDetective/Models/CreateMembersResponse.cs` |
| `CreateMembersError` | `src/AmazonDetective/Errors/CreateMembersError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDetective/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### DeleteGraph

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGraph(DeleteGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteGraphError>> DeleteGraphAsResult(DeleteGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGraphError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGraphRequest` | `src/AmazonDetective/Requests/GraphApi/DeleteGraphRequest.cs` |
| `GraphRemovalRequest` | `src/AmazonDetective/Models/GraphRemovalRequest.cs` |
| `DeleteGraphError` | `src/AmazonDetective/Errors/DeleteGraphError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### DeleteMembers

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMembers(DeleteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteMembersResponse`
- **Result**: `Task<ApiResult<DeleteMembersResponse, DeleteMembersError>> DeleteMembersAsResult(DeleteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMembersRequest` | `src/AmazonDetective/Requests/GraphApi/DeleteMembersRequest.cs` |
| `GraphMembersRemovalRequest` | `src/AmazonDetective/Models/GraphMembersRemovalRequest.cs` |
| `DeleteMembersResponse` | `src/AmazonDetective/Models/DeleteMembersResponse.cs` |
| `DeleteMembersError` | `src/AmazonDetective/Errors/DeleteMembersError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDetective/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### GetMembers

- **Auth**: `options.Sigv4`
- **Signature**: `GetMembers(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetMembersResponse`
- **Result**: `Task<ApiResult<GetMembersResponse, GetMembersError>> GetMembersAsResult(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMembersRequest` | `src/AmazonDetective/Requests/GraphApi/GetMembersRequest.cs` |
| `GraphMembersGetRequest` | `src/AmazonDetective/Models/GraphMembersGetRequest.cs` |
| `GetMembersResponse` | `src/AmazonDetective/Models/GetMembersResponse.cs` |
| `GetMembersError` | `src/AmazonDetective/Errors/GetMembersError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListDatasourcePackages2

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasourcePackages2(ListDatasourcePackages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListDatasourcePackagesResponse`
- **Result**: `Task<ApiResult<ListDatasourcePackagesResponse, ListDatasourcePackages2Error>> ListDatasourcePackages2AsResult(ListDatasourcePackages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDatasourcePackages2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasourcePackages2Request` | `src/AmazonDetective/Requests/GraphApi/ListDatasourcePackages2Request.cs` |
| `GraphDatasourcesListRequest` | `src/AmazonDetective/Models/GraphDatasourcesListRequest.cs` |
| `ListDatasourcePackagesResponse` | `src/AmazonDetective/Models/ListDatasourcePackagesResponse.cs` |
| `ListDatasourcePackages2Error` | `src/AmazonDetective/Errors/ListDatasourcePackages2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListGraphs

- **Auth**: `options.Sigv4`
- **Signature**: `ListGraphs(ListGraphsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListGraphsResponse`
- **Result**: `Task<ApiResult<ListGraphsResponse, ListGraphsError>> ListGraphsAsResult(ListGraphsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGraphsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGraphsRequest` | `src/AmazonDetective/Requests/GraphApi/ListGraphsRequest.cs` |
| `GraphsListRequest` | `src/AmazonDetective/Models/GraphsListRequest.cs` |
| `ListGraphsResponse` | `src/AmazonDetective/Models/ListGraphsResponse.cs` |
| `ListGraphsError` | `src/AmazonDetective/Errors/ListGraphsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListMembers

- **Auth**: `options.Sigv4`
- **Signature**: `ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListMembersResponse`
- **Result**: `Task<ApiResult<ListMembersResponse, ListMembersError>> ListMembersAsResult(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembersRequest` | `src/AmazonDetective/Requests/GraphApi/ListMembersRequest.cs` |
| `GraphMembersListRequest` | `src/AmazonDetective/Models/GraphMembersListRequest.cs` |
| `ListMembersResponse` | `src/AmazonDetective/Models/ListMembersResponse.cs` |
| `ListMembersError` | `src/AmazonDetective/Errors/ListMembersError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### StartMonitoringMember

- **Auth**: `options.Sigv4`
- **Signature**: `StartMonitoringMember(StartMonitoringMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, StartMonitoringMemberError>> StartMonitoringMemberAsResult(StartMonitoringMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMonitoringMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMonitoringMemberRequest` | `src/AmazonDetective/Requests/GraphApi/StartMonitoringMemberRequest.cs` |
| `GraphMemberMonitoringstateRequest` | `src/AmazonDetective/Models/GraphMemberMonitoringstateRequest.cs` |
| `StartMonitoringMemberError` | `src/AmazonDetective/Errors/StartMonitoringMemberError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDetective/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDetective/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### UpdateDatasourcePackages2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDatasourcePackages2(UpdateDatasourcePackages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateDatasourcePackages2Error>> UpdateDatasourcePackages2AsResult(UpdateDatasourcePackages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDatasourcePackages2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDatasourcePackages2Request` | `src/AmazonDetective/Requests/GraphApi/UpdateDatasourcePackages2Request.cs` |
| `GraphDatasourcesUpdateRequest` | `src/AmazonDetective/Models/GraphDatasourcesUpdateRequest.cs` |
| `UpdateDatasourcePackages2Error` | `src/AmazonDetective/Errors/UpdateDatasourcePackages2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDetective/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

