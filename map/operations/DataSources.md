<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataSources — operations

Accessor: `client.DataSources` · Source: `src/AmazonDetective/Api/DataSources.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetGraphMemberDatasources

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetGraphMemberDatasources(BatchGetGraphMemberDatasourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetGraphMemberDatasourcesResponse`
- **Result**: `Task<ApiResult<BatchGetGraphMemberDatasourcesResponse, BatchGetGraphMemberDatasourcesError>> BatchGetGraphMemberDatasourcesAsResult(BatchGetGraphMemberDatasourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetGraphMemberDatasourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetGraphMemberDatasourcesRequest` | `src/AmazonDetective/Requests/DataSources/BatchGetGraphMemberDatasourcesRequest.cs` |
| `GraphDatasourcesGetRequest` | `src/AmazonDetective/Models/GraphDatasourcesGetRequest.cs` |
| `BatchGetGraphMemberDatasourcesResponse` | `src/AmazonDetective/Models/BatchGetGraphMemberDatasourcesResponse.cs` |
| `BatchGetGraphMemberDatasourcesError` | `src/AmazonDetective/Errors/BatchGetGraphMemberDatasourcesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### BatchGetMembershipDatasources

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetMembershipDatasources(BatchGetMembershipDatasourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetMembershipDatasourcesResponse`
- **Result**: `Task<ApiResult<BatchGetMembershipDatasourcesResponse, BatchGetMembershipDatasourcesError>> BatchGetMembershipDatasourcesAsResult(BatchGetMembershipDatasourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetMembershipDatasourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetMembershipDatasourcesRequest` | `src/AmazonDetective/Requests/DataSources/BatchGetMembershipDatasourcesRequest.cs` |
| `MembershipDatasourcesGetRequest` | `src/AmazonDetective/Models/MembershipDatasourcesGetRequest.cs` |
| `BatchGetMembershipDatasourcesResponse` | `src/AmazonDetective/Models/BatchGetMembershipDatasourcesResponse.cs` |
| `BatchGetMembershipDatasourcesError` | `src/AmazonDetective/Errors/BatchGetMembershipDatasourcesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListDatasourcePackages

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasourcePackages(ListDatasourcePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListDatasourcePackagesResponse`
- **Result**: `Task<ApiResult<ListDatasourcePackagesResponse, ListDatasourcePackagesError>> ListDatasourcePackagesAsResult(ListDatasourcePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDatasourcePackagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasourcePackagesRequest` | `src/AmazonDetective/Requests/DataSources/ListDatasourcePackagesRequest.cs` |
| `GraphDatasourcesListRequest` | `src/AmazonDetective/Models/GraphDatasourcesListRequest.cs` |
| `ListDatasourcePackagesResponse` | `src/AmazonDetective/Models/ListDatasourcePackagesResponse.cs` |
| `ListDatasourcePackagesError` | `src/AmazonDetective/Errors/ListDatasourcePackagesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### UpdateDatasourcePackages

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDatasourcePackages(UpdateDatasourcePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateDatasourcePackagesError>> UpdateDatasourcePackagesAsResult(UpdateDatasourcePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDatasourcePackagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDatasourcePackagesRequest` | `src/AmazonDetective/Requests/DataSources/UpdateDatasourcePackagesRequest.cs` |
| `GraphDatasourcesUpdateRequest` | `src/AmazonDetective/Models/GraphDatasourcesUpdateRequest.cs` |
| `UpdateDatasourcePackagesError` | `src/AmazonDetective/Errors/UpdateDatasourcePackagesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDetective/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

