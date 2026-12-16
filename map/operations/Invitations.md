<!-- Generated file — do not edit; regenerated with the SDK. -->

# Invitations — operations

Accessor: `client.Invitations` · Source: `src/AmazonDetective/Api/Invitations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptInvitation

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptInvitation(AcceptInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AcceptInvitationError>> AcceptInvitationAsResult(AcceptInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptInvitationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptInvitationRequest` | `src/AmazonDetective/Requests/Invitations/AcceptInvitationRequest.cs` |
| `InvitationRequest` | `src/AmazonDetective/Models/InvitationRequest.cs` |
| `AcceptInvitationError` | `src/AmazonDetective/Errors/AcceptInvitationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDetective/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### DisassociateMembership

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateMembership(DisassociateMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateMembershipError>> DisassociateMembershipAsResult(DisassociateMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateMembershipRequest` | `src/AmazonDetective/Requests/Invitations/DisassociateMembershipRequest.cs` |
| `MembershipRemovalRequest` | `src/AmazonDetective/Models/MembershipRemovalRequest.cs` |
| `DisassociateMembershipError` | `src/AmazonDetective/Errors/DisassociateMembershipError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDetective/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### ListInvitations

- **Auth**: `options.Sigv4`
- **Signature**: `ListInvitations(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListInvitationsResponse`
- **Result**: `Task<ApiResult<ListInvitationsResponse, ListInvitationsError>> ListInvitationsAsResult(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInvitationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvitationsRequest` | `src/AmazonDetective/Requests/Invitations/ListInvitationsRequest.cs` |
| `InvitationsListRequest` | `src/AmazonDetective/Models/InvitationsListRequest.cs` |
| `ListInvitationsResponse` | `src/AmazonDetective/Models/ListInvitationsResponse.cs` |
| `ListInvitationsError` | `src/AmazonDetective/Errors/ListInvitationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

### RejectInvitation

- **Auth**: `options.Sigv4`
- **Signature**: `RejectInvitation(RejectInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, RejectInvitationError>> RejectInvitationAsResult(RejectInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RejectInvitationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectInvitationRequest` | `src/AmazonDetective/Requests/Invitations/RejectInvitationRequest.cs` |
| `InvitationRemovalRequest` | `src/AmazonDetective/Models/InvitationRemovalRequest.cs` |
| `RejectInvitationError` | `src/AmazonDetective/Errors/RejectInvitationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDetective/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDetective/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDetective/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDetective/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonDetective/Models/InternalServerException.cs` |

