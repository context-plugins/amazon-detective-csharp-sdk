<!-- Generated file — do not edit; regenerated with the SDK. -->

# Members — operations

Accessor: `client.Members` · Source: `src/AmazonDetective/Api/Members.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMembers2(CreateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateMembersResponse`
- **Result**: `Task<ApiResult<CreateMembersResponse, CreateMembers2Error>> CreateMembers2AsResult(CreateMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMembers2Request` | `src/AmazonDetective/Requests/Members/CreateMembers2Request.cs` |
| `GraphMembersRequest` | `src/AmazonDetective/Models/GraphMembersRequest.cs` |
| `CreateMembersResponse` | `src/AmazonDetective/Models/CreateMembersResponse.cs` |
| `CreateMembers2Error` | `src/AmazonDetective/Errors/CreateMembers2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDetective/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### DeleteMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMembers2(DeleteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteMembersResponse`
- **Result**: `Task<ApiResult<DeleteMembersResponse, DeleteMembers2Error>> DeleteMembers2AsResult(DeleteMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMembers2Request` | `src/AmazonDetective/Requests/Members/DeleteMembers2Request.cs` |
| `GraphMembersRemovalRequest` | `src/AmazonDetective/Models/GraphMembersRemovalRequest.cs` |
| `DeleteMembersResponse` | `src/AmazonDetective/Models/DeleteMembersResponse.cs` |
| `DeleteMembers2Error` | `src/AmazonDetective/Errors/DeleteMembers2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDetective/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### GetMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `GetMembers2(GetMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetMembersResponse`
- **Result**: `Task<ApiResult<GetMembersResponse, GetMembers2Error>> GetMembers2AsResult(GetMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMembers2Request` | `src/AmazonDetective/Requests/Members/GetMembers2Request.cs` |
| `GraphMembersGetRequest` | `src/AmazonDetective/Models/GraphMembersGetRequest.cs` |
| `GetMembersResponse` | `src/AmazonDetective/Models/GetMembersResponse.cs` |
| `GetMembers2Error` | `src/AmazonDetective/Errors/GetMembers2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListMembers2

- **Auth**: `options.Sigv4`
- **Signature**: `ListMembers2(ListMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListMembersResponse`
- **Result**: `Task<ApiResult<ListMembersResponse, ListMembers2Error>> ListMembers2AsResult(ListMembers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMembers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembers2Request` | `src/AmazonDetective/Requests/Members/ListMembers2Request.cs` |
| `GraphMembersListRequest` | `src/AmazonDetective/Models/GraphMembersListRequest.cs` |
| `ListMembersResponse` | `src/AmazonDetective/Models/ListMembersResponse.cs` |
| `ListMembers2Error` | `src/AmazonDetective/Errors/ListMembers2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### StartMonitoringMember2

- **Auth**: `options.Sigv4`
- **Signature**: `StartMonitoringMember2(StartMonitoringMember2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, StartMonitoringMember2Error>> StartMonitoringMember2AsResult(StartMonitoringMember2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMonitoringMember2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMonitoringMember2Request` | `src/AmazonDetective/Requests/Members/StartMonitoringMember2Request.cs` |
| `GraphMemberMonitoringstateRequest` | `src/AmazonDetective/Models/GraphMemberMonitoringstateRequest.cs` |
| `StartMonitoringMember2Error` | `src/AmazonDetective/Errors/StartMonitoringMember2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDetective/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDetective/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

