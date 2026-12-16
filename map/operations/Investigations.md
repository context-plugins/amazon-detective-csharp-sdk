<!-- Generated file — do not edit; regenerated with the SDK. -->

# Investigations — operations

Accessor: `client.Investigations` · Source: `src/AmazonDetective/Api/Investigations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetInvestigation

- **Auth**: `options.Sigv4`
- **Signature**: `GetInvestigation(GetInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetInvestigationResponse`
- **Result**: `Task<ApiResult<GetInvestigationResponse, GetInvestigationError>> GetInvestigationAsResult(GetInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInvestigationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInvestigationRequest` | `src/AmazonDetective/Requests/Investigations/GetInvestigationRequest.cs` |
| `InvestigationsGetInvestigationRequest` | `src/AmazonDetective/Models/InvestigationsGetInvestigationRequest.cs` |
| `GetInvestigationResponse` | `src/AmazonDetective/Models/GetInvestigationResponse.cs` |
| `GetInvestigationError` | `src/AmazonDetective/Errors/GetInvestigationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListIndicators

- **Auth**: `options.Sigv4`
- **Signature**: `ListIndicators(ListIndicatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListIndicatorsResponse`
- **Result**: `Task<ApiResult<ListIndicatorsResponse, ListIndicatorsError>> ListIndicatorsAsResult(ListIndicatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIndicatorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIndicatorsRequest` | `src/AmazonDetective/Requests/Investigations/ListIndicatorsRequest.cs` |
| `InvestigationsListIndicatorsRequest` | `src/AmazonDetective/Models/InvestigationsListIndicatorsRequest.cs` |
| `ListIndicatorsResponse` | `src/AmazonDetective/Models/ListIndicatorsResponse.cs` |
| `ListIndicatorsError` | `src/AmazonDetective/Errors/ListIndicatorsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListInvestigations

- **Auth**: `options.Sigv4`
- **Signature**: `ListInvestigations(ListInvestigationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListInvestigationsResponse`
- **Result**: `Task<ApiResult<ListInvestigationsResponse, ListInvestigationsError>> ListInvestigationsAsResult(ListInvestigationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInvestigationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvestigationsRequest` | `src/AmazonDetective/Requests/Investigations/ListInvestigationsRequest.cs` |
| `InvestigationsListInvestigationsRequest` | `src/AmazonDetective/Models/InvestigationsListInvestigationsRequest.cs` |
| `ListInvestigationsResponse` | `src/AmazonDetective/Models/ListInvestigationsResponse.cs` |
| `ListInvestigationsError` | `src/AmazonDetective/Errors/ListInvestigationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### StartInvestigation

- **Auth**: `options.Sigv4`
- **Signature**: `StartInvestigation(StartInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartInvestigationResponse`
- **Result**: `Task<ApiResult<StartInvestigationResponse, StartInvestigationError>> StartInvestigationAsResult(StartInvestigationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartInvestigationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartInvestigationRequest` | `src/AmazonDetective/Requests/Investigations/StartInvestigationRequest.cs` |
| `InvestigationsStartInvestigationRequest` | `src/AmazonDetective/Models/InvestigationsStartInvestigationRequest.cs` |
| `StartInvestigationResponse` | `src/AmazonDetective/Models/StartInvestigationResponse.cs` |
| `StartInvestigationError` | `src/AmazonDetective/Errors/StartInvestigationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### UpdateInvestigationState

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateInvestigationState(UpdateInvestigationStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateInvestigationStateError>> UpdateInvestigationStateAsResult(UpdateInvestigationStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateInvestigationStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInvestigationStateRequest` | `src/AmazonDetective/Requests/Investigations/UpdateInvestigationStateRequest.cs` |
| `InvestigationsUpdateInvestigationStateRequest` | `src/AmazonDetective/Models/InvestigationsUpdateInvestigationStateRequest.cs` |
| `UpdateInvestigationStateError` | `src/AmazonDetective/Errors/UpdateInvestigationStateError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

