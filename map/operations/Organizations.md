<!-- Generated file — do not edit; regenerated with the SDK. -->

# Organizations — operations

Accessor: `client.Organizations` · Source: `src/AmazonDetective/Api/Organizations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeOrganizationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganizationConfiguration(DescribeOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeOrganizationConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeOrganizationConfigurationResponse, DescribeOrganizationConfigurationError>> DescribeOrganizationConfigurationAsResult(DescribeOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeOrganizationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationConfigurationRequest` | `src/AmazonDetective/Requests/Organizations/DescribeOrganizationConfigurationRequest.cs` |
| `OrgsDescribeOrganizationConfigurationRequest` | `src/AmazonDetective/Models/OrgsDescribeOrganizationConfigurationRequest.cs` |
| `DescribeOrganizationConfigurationResponse` | `src/AmazonDetective/Models/DescribeOrganizationConfigurationResponse.cs` |
| `DescribeOrganizationConfigurationError` | `src/AmazonDetective/Errors/DescribeOrganizationConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### DisableOrganizationAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DisableOrganizationAdminAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisableOrganizationAdminAccountError>> DisableOrganizationAdminAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableOrganizationAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableOrganizationAdminAccountError` | `src/AmazonDetective/Errors/DisableOrganizationAdminAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### EnableOrganizationAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `EnableOrganizationAdminAccount(EnableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, EnableOrganizationAdminAccountError>> EnableOrganizationAdminAccountAsResult(EnableOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableOrganizationAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableOrganizationAdminAccountRequest` | `src/AmazonDetective/Requests/Organizations/EnableOrganizationAdminAccountRequest.cs` |
| `OrgsEnableAdminAccountRequest` | `src/AmazonDetective/Models/OrgsEnableAdminAccountRequest.cs` |
| `EnableOrganizationAdminAccountError` | `src/AmazonDetective/Errors/EnableOrganizationAdminAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListOrganizationAdminAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListOrganizationAdminAccounts(ListOrganizationAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListOrganizationAdminAccountsResponse`
- **Result**: `Task<ApiResult<ListOrganizationAdminAccountsResponse, ListOrganizationAdminAccountsError>> ListOrganizationAdminAccountsAsResult(ListOrganizationAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOrganizationAdminAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOrganizationAdminAccountsRequest` | `src/AmazonDetective/Requests/Organizations/ListOrganizationAdminAccountsRequest.cs` |
| `OrgsAdminAccountslistRequest` | `src/AmazonDetective/Models/OrgsAdminAccountslistRequest.cs` |
| `ListOrganizationAdminAccountsResponse` | `src/AmazonDetective/Models/ListOrganizationAdminAccountsResponse.cs` |
| `ListOrganizationAdminAccountsError` | `src/AmazonDetective/Errors/ListOrganizationAdminAccountsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### UpdateOrganizationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOrganizationConfiguration(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateOrganizationConfigurationError>> UpdateOrganizationConfigurationAsResult(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateOrganizationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOrganizationConfigurationRequest` | `src/AmazonDetective/Requests/Organizations/UpdateOrganizationConfigurationRequest.cs` |
| `OrgsUpdateOrganizationConfigurationRequest` | `src/AmazonDetective/Models/OrgsUpdateOrganizationConfigurationRequest.cs` |
| `UpdateOrganizationConfigurationError` | `src/AmazonDetective/Errors/UpdateOrganizationConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `TooManyRequestsException` | `src/AmazonDetective/Models/TooManyRequestsException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

