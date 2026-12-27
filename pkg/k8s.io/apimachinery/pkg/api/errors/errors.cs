/*
Copyright 2014 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.api;

using json = encoding.json_package;
using errors = global::go.errors_package;
using fmt = fmt_package;
using http = net.http_package;
using reflect = reflect_package;
using strings = strings_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using encoding;
using global::go;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using net;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class errors_package {

partial struct StatusError {
    public metav1.Status ErrStatus;
}

partial interface APIStatus {
    metav1.Status Status();
}

internal static error _ᴛ1ʗ = new StatusErrorжerror(Ꮡ(new StatusError()));

[GoLazy] partial class lazyᴛknownReasons { internal static map<metav1.StatusReason, EmptyStruct> knownReasons = new map<metav1.StatusReason, EmptyStruct>{
    [metav1.StatusReasonUnauthorized] = new(),
    [metav1.StatusReasonForbidden] = new(),
    [metav1.StatusReasonNotFound] = new(),
    [metav1.StatusReasonAlreadyExists] = new(),
    [metav1.StatusReasonConflict] = new(),
    [metav1.StatusReasonGone] = new(),
    [metav1.StatusReasonInvalid] = new(),
    [metav1.StatusReasonServerTimeout] = new(),
    [metav1.StatusReasonStoreReadError] = new(),
    [metav1.StatusReasonTimeout] = new(),
    [metav1.StatusReasonTooManyRequests] = new(),
    [metav1.StatusReasonBadRequest] = new(),
    [metav1.StatusReasonMethodNotAllowed] = new(),
    [metav1.StatusReasonNotAcceptable] = new(),
    [metav1.StatusReasonRequestEntityTooLarge] = new(),
    [metav1.StatusReasonUnsupportedMediaType] = new(),
    [metav1.StatusReasonInternalError] = new(),
    [metav1.StatusReasonExpired] = new(),
    [metav1.StatusReasonServiceUnavailable] = new()
}; }

internal static @string Error⁔(/*this*/ ref StatusError e) {
    return e.ErrStatus.Message;
}

internal static metav1.Status Status⁔(/*this*/ ref StatusError e) {
    return e.ErrStatus;
}

internal static (@string, slice<any>) DebugError⁔(/*this*/ ref StatusError e) {
    var (@out, err) = json.MarshalIndent(e.ErrStatus, "", "  "); if (err == nil) {
        return ("server response object: %s", slice<any>([(@string)@out]));
    }
    return ("server response object: %#v", slice<any>([e.ErrStatus]));
}

public static bool HasStatusCause(error err, metav1.CauseType name) {
    var (_, ok) = StatusCause(err, name);
    return ok;
}

public static (metav1.StatusCause, bool) StatusCause(error err, metav1.CauseType name) {
    ref var status = ref heap<APIStatus>(out var Ꮡstatus);
    (status, var ok) = err._<APIStatus>(ᐧ);
    if ((ok || errors.As(err, Ꮡstatus)) && status.Status().Details != nil) {
        foreach (var (_, cause) in range(status.Status().Details.Causes)) {
            if (cause.Type == name) {
                return (cause, true);
            }
        }
    }
    return (new metav1.StatusCause(), false);
}

partial struct UnexpectedObjectError {
    public runtime.Object Object;
}

internal static @string Error⁔(/*this*/ ref UnexpectedObjectError u) {
    return fmt.Sprintf("unexpected object: %v"u8, u.Object);
}

public static error FromObject(runtime.Object obj) {
    switch (obj.type()) {
    case ж<metav1.Status> t: {
        return new StatusErrorжerror(Ꮡ(new StatusError(ErrStatus: t.Value)));
    }
    case {} Δt when Δt._<runtime.Unstructured>(out var t): {
        ref var status = ref heap(new metav1.Status(), out var Ꮡstatus);
        var objΔ1 = t.UnstructuredContent();
        if (!reflect.DeepEqual(objΔ1["kind"], "Status")) {
            break;
        }
        var evalᴛ1 = t.UnstructuredContent();
        var err = runtime.DefaultUnstructuredConverter.FromUnstructured(evalᴛ1, Ꮡstatus); if (err != nil) {
            return err;
        }
        if (status.APIVersion != "v1"u8 && status.APIVersion != "meta.k8s.io/v1"u8) {
            break;
        }
        return new StatusErrorжerror(Ꮡ(new StatusError(ErrStatus: status)));
    }}
    return new UnexpectedObjectErrorжerror(Ꮡ(new UnexpectedObjectError(obj)));
}

public static ж<StatusError> NewNotFound(schema.GroupResource qualifiedResource, @string name) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusNotFound,
        Reason: metav1.StatusReasonNotFound,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedResource.Group,
            Kind: qualifiedResource.Resource,
            Name: name
        )),
        Message: fmt.Sprintf("%s %q not found"u8, qualifiedResource.String(), name)
    )
    ));
}

public static ж<StatusError> NewAlreadyExists(schema.GroupResource qualifiedResource, @string name) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusConflict,
        Reason: metav1.StatusReasonAlreadyExists,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedResource.Group,
            Kind: qualifiedResource.Resource,
            Name: name
        )),
        Message: fmt.Sprintf("%s %q already exists"u8, qualifiedResource.String(), name)
    )
    ));
}

public static ж<StatusError> NewGenerateNameConflict(schema.GroupResource qualifiedResource, @string name, nint retryAfterSeconds) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusConflict,
        Reason: metav1.StatusReasonAlreadyExists,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedResource.Group,
            Kind: qualifiedResource.Resource,
            Name: name,
            RetryAfterSeconds: (int32)retryAfterSeconds
        )),
        Message: fmt.Sprintf(
            "%s %q already exists, the server was not able to generate a unique name for the object"u8,
            qualifiedResource.String(), name)
    )
    ));
}

public static ж<StatusError> NewUnauthorized(@string reason) {
    @string message = reason;
    if (len(message) == 0) {
        message = "not authorized";
    }
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusUnauthorized,
        Reason: metav1.StatusReasonUnauthorized,
        Message: message
    )
    ));
}

public static ж<StatusError> NewForbidden(schema.GroupResource qualifiedResource, @string name, error err) {
    @string message = default;
    if (qualifiedResource.Empty()) {
        message = fmt.Sprintf("forbidden: %v"u8, err);
    } else if (name == ""u8) {
        message = fmt.Sprintf("%s is forbidden: %v"u8, qualifiedResource.String(), err);
    } else {
        message = fmt.Sprintf("%s %q is forbidden: %v"u8, qualifiedResource.String(), name, err);
    }
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusForbidden,
        Reason: metav1.StatusReasonForbidden,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedResource.Group,
            Kind: qualifiedResource.Resource,
            Name: name
        )),
        Message: message
    )
    ));
}

public static ж<StatusError> NewConflict(schema.GroupResource qualifiedResource, @string name, error err) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusConflict,
        Reason: metav1.StatusReasonConflict,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedResource.Group,
            Kind: qualifiedResource.Resource,
            Name: name
        )),
        Message: fmt.Sprintf("Operation cannot be fulfilled on %s %q: %v"u8, qualifiedResource.String(), name, err)
    )
    ));
}

public static ж<StatusError> NewApplyConflict(slice<metav1.StatusCause> causes, @string message) {
    return Ꮡ(new StatusError(ErrStatus: new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusConflict,
        Reason: metav1.StatusReasonConflict,
        Details: Ꮡ(new metav1.StatusDetails(
            Causes: causes
        )),
        Message: message
    )
    ));
}

public static ж<StatusError> NewGone(@string message) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusGone,
        Reason: metav1.StatusReasonGone,
        Message: message
    )
    ));
}

public static ж<StatusError> NewResourceExpired(@string message) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusGone,
        Reason: metav1.StatusReasonExpired,
        Message: message
    )
    ));
}

public static ж<StatusError> NewInvalid(schema.GroupKind qualifiedKind, @string name, field.ErrorList errs) {
    var causes = new slice<metav1.StatusCause>(0, len(errs));
    foreach (var i in range(len(errs))) {
        var errΔ1 = errs[i];
        var evalᴛ1 = errΔ1.ErrorBody();
        causes = append(causes, new metav1.StatusCause(
            Type: ((metav1.CauseType)(@string)errΔ1.Type),
            Message: evalᴛ1,
            Field: errΔ1.Field
        ));
    }
    var err = Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusUnprocessableEntity,
        Reason: metav1.StatusReasonInvalid,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedKind.Group,
            Kind: qualifiedKind.Kind,
            Name: name,
            Causes: causes
        ))
    )
    ));
    var aggregatedErrs = errs.ToAggregate();
    if (aggregatedErrs == nil) {
        err.ErrStatus.Message = fmt.Sprintf("%s %q is invalid"u8, qualifiedKind.String(), name);
    } else {
        err.ErrStatus.Message = fmt.Sprintf("%s %q is invalid: %v"u8, qualifiedKind.String(), name, aggregatedErrs);
    }
    return err;
}

public static ж<StatusError> NewBadRequest(@string reason) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusBadRequest,
        Reason: metav1.StatusReasonBadRequest,
        Message: reason
    )
    ));
}

public static ж<StatusError> NewTooManyRequests(@string message, nint retryAfterSeconds) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusTooManyRequests,
        Reason: metav1.StatusReasonTooManyRequests,
        Message: message,
        Details: Ꮡ(new metav1.StatusDetails(
            RetryAfterSeconds: (int32)retryAfterSeconds
        ))
    )
    ));
}

public static ж<StatusError> NewServiceUnavailable(@string reason) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusServiceUnavailable,
        Reason: metav1.StatusReasonServiceUnavailable,
        Message: reason
    )
    ));
}

public static ж<StatusError> NewMethodNotSupported(schema.GroupResource qualifiedResource, @string action) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusMethodNotAllowed,
        Reason: metav1.StatusReasonMethodNotAllowed,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedResource.Group,
            Kind: qualifiedResource.Resource
        )),
        Message: fmt.Sprintf("%s is not supported on resources of kind %q"u8, action, qualifiedResource.String())
    )
    ));
}

public static ж<StatusError> NewServerTimeout(schema.GroupResource qualifiedResource, @string operation, nint retryAfterSeconds) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusInternalServerError,
        Reason: metav1.StatusReasonServerTimeout,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedResource.Group,
            Kind: qualifiedResource.Resource,
            Name: operation,
            RetryAfterSeconds: (int32)retryAfterSeconds
        )),
        Message: fmt.Sprintf("The %s operation against %s could not be completed at this time, please try again."u8, operation, qualifiedResource.String())
    )
    ));
}

public static ж<StatusError> NewServerTimeoutForKind(schema.GroupKind qualifiedKind, @string operation, nint retryAfterSeconds) {
    return NewServerTimeout(new schema.GroupResource(Group: qualifiedKind.Group, Resource: qualifiedKind.Kind), operation, retryAfterSeconds);
}

public static partial ж<StatusError> NewInternalError(error err) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusInternalServerError,
        Reason: metav1.StatusReasonInternalError,
        Details: Ꮡ(new metav1.StatusDetails(
            Causes: slice<metav1.StatusCause>([new(Message: err.Error())])
        )),
        Message: fmt.Sprintf("Internal error occurred: %v"u8, err)
    )
    ));
}

public static ж<StatusError> NewTimeoutError(@string message, nint retryAfterSeconds) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusGatewayTimeout,
        Reason: metav1.StatusReasonTimeout,
        Message: fmt.Sprintf("Timeout: %s"u8, message),
        Details: Ꮡ(new metav1.StatusDetails(
            RetryAfterSeconds: (int32)retryAfterSeconds
        ))
    )
    ));
}

public static ж<StatusError> NewTooManyRequestsError(@string message) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusTooManyRequests,
        Reason: metav1.StatusReasonTooManyRequests,
        Message: fmt.Sprintf("Too many requests: %s"u8, message)
    )
    ));
}

public static ж<StatusError> NewRequestEntityTooLargeError(@string message) {
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusRequestEntityTooLarge,
        Reason: metav1.StatusReasonRequestEntityTooLarge,
        Message: fmt.Sprintf("Request entity too large: %s"u8, message)
    )
    ));
}

public static ж<StatusError> NewGenericServerResponse(nint code, @string verb, schema.GroupResource qualifiedResource, @string name, @string serverMessage, nint retryAfterSeconds, bool isUnexpectedResponse) {
    metav1.StatusReason reason = metav1.StatusReasonUnknown;
    @string message = fmt.Sprintf("the server responded with the status code %d but did not return more information"u8, code);
    switch (code) {
    case var ᴛ when ᴛ == http.StatusConflict: {
        if (verb == http.MethodPost) {
            reason = metav1.StatusReasonAlreadyExists;
        } else {
            reason = metav1.StatusReasonConflict;
        }
        message = "the server reported a conflict";
        break;
    }
    case var ᴛ when ᴛ == http.StatusNotFound: {
        reason = metav1.StatusReasonNotFound;
        message = "the server could not find the requested resource";
        break;
    }
    case var ᴛ when ᴛ == http.StatusBadRequest: {
        reason = metav1.StatusReasonBadRequest;
        message = "the server rejected our request for an unknown reason";
        break;
    }
    case var ᴛ when ᴛ == http.StatusUnauthorized: {
        reason = metav1.StatusReasonUnauthorized;
        message = "the server has asked for the client to provide credentials";
        break;
    }
    case var ᴛ when ᴛ == http.StatusForbidden: {
        reason = metav1.StatusReasonForbidden;
        message = serverMessage;
        break;
    }
    case var ᴛ when ᴛ == http.StatusNotAcceptable: {
        reason = metav1.StatusReasonNotAcceptable;
        if (len(serverMessage) == 0 || serverMessage == "unknown"u8) {
            message = "the server was unable to respond with a content type that the client supports";
        } else {
            message = serverMessage;
        }
        break;
    }
    case var ᴛ when ᴛ == http.StatusUnsupportedMediaType: {
        reason = metav1.StatusReasonUnsupportedMediaType;
        message = serverMessage;
        break;
    }
    case var ᴛ when ᴛ == http.StatusMethodNotAllowed: {
        reason = metav1.StatusReasonMethodNotAllowed;
        message = "the server does not allow this method on the requested resource";
        break;
    }
    case var ᴛ when ᴛ == http.StatusUnprocessableEntity: {
        reason = metav1.StatusReasonInvalid;
        message = "the server rejected our request due to an error in our request";
        break;
    }
    case var ᴛ when ᴛ == http.StatusServiceUnavailable: {
        reason = metav1.StatusReasonServiceUnavailable;
        message = "the server is currently unable to handle the request";
        break;
    }
    case var ᴛ when ᴛ == http.StatusGatewayTimeout: {
        reason = metav1.StatusReasonTimeout;
        message = "the server was unable to return a response in the time allotted, but may still be processing the request";
        break;
    }
    case var ᴛ when ᴛ == http.StatusTooManyRequests: {
        reason = metav1.StatusReasonTooManyRequests;
        message = "the server has received too many requests and has asked us to try again later";
        break;
    }
    default: {
        if (code >= 500) {
            reason = metav1.StatusReasonInternalError;
            message = fmt.Sprintf("an error on the server (%q) has prevented the request from succeeding"u8, serverMessage);
        }
        break;
    }}

    switch (ᐧ) {
    case {} when !qualifiedResource.Empty() && len(name) > 0: {
        message = fmt.Sprintf("%s (%s %s %s)"u8, message, strings.ToLower(verb), qualifiedResource.String(), name);
        break;
    }
    case {} when !qualifiedResource.Empty(): {
        message = fmt.Sprintf("%s (%s %s)"u8, message, strings.ToLower(verb), qualifiedResource.String());
        break;
    }}

    slice<metav1.StatusCause> causes = default;
    if (isUnexpectedResponse) {
        causes = [
            new(
                Type: metav1.CauseTypeUnexpectedServerResponse,
                Message: serverMessage
            )
        ];
    } else {
        causes = default;
    }
    return Ꮡ(new StatusError(new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: (int32)code,
        Reason: reason,
        Details: Ꮡ(new metav1.StatusDetails(
            Group: qualifiedResource.Group,
            Kind: qualifiedResource.Resource,
            Name: name,

            Causes: causes,
            RetryAfterSeconds: (int32)retryAfterSeconds
        )),
        Message: message
    )
    ));
}

public static bool IsNotFound(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonNotFound) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusNotFound) {
        return true;
    }
    return false;
}

public static bool IsAlreadyExists(error err) {
    return ReasonForError(err) == metav1.StatusReasonAlreadyExists;
}

public static bool IsConflict(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonConflict) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusConflict) {
        return true;
    }
    return false;
}

public static bool IsInvalid(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonInvalid) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusUnprocessableEntity) {
        return true;
    }
    return false;
}

public static bool IsGone(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonGone) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusGone) {
        return true;
    }
    return false;
}

public static bool IsResourceExpired(error err) {
    return ReasonForError(err) == metav1.StatusReasonExpired;
}

public static bool IsNotAcceptable(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonNotAcceptable) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusNotAcceptable) {
        return true;
    }
    return false;
}

public static bool IsUnsupportedMediaType(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonUnsupportedMediaType) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusUnsupportedMediaType) {
        return true;
    }
    return false;
}

public static bool IsMethodNotSupported(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonMethodNotAllowed) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusMethodNotAllowed) {
        return true;
    }
    return false;
}

public static bool IsServiceUnavailable(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonServiceUnavailable) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusServiceUnavailable) {
        return true;
    }
    return false;
}

public static bool IsBadRequest(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonBadRequest) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusBadRequest) {
        return true;
    }
    return false;
}

public static bool IsUnauthorized(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonUnauthorized) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusUnauthorized) {
        return true;
    }
    return false;
}

public static bool IsForbidden(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonForbidden) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusForbidden) {
        return true;
    }
    return false;
}

public static bool IsTimeout(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonTimeout) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusGatewayTimeout) {
        return true;
    }
    return false;
}

public static bool IsServerTimeout(error err) {
    return ReasonForError(err) == metav1.StatusReasonServerTimeout;
}

public static bool IsInternalError(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonInternalError) {
        return true;
    }
    var (_, ok) = knownReasons[reason, ꟷ]; if (!ok && code == http.StatusInternalServerError) {
        return true;
    }
    return false;
}

public static bool IsTooManyRequests(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonTooManyRequests) {
        return true;
    }

    if (code == http.StatusTooManyRequests) {
        return true;
    }
    return false;
}

public static bool IsRequestEntityTooLargeError(error err) {
    var (reason, code) = reasonAndCodeForError(err);
    if (reason == metav1.StatusReasonRequestEntityTooLarge) {
        return true;
    }

    if (code == http.StatusRequestEntityTooLarge) {
        return true;
    }
    return false;
}

public static bool IsUnexpectedServerError(error err) {
    ref var status = ref heap<APIStatus>(out var Ꮡstatus);
    (status, var ok) = err._<APIStatus>(ᐧ);
    if ((ok || errors.As(err, Ꮡstatus)) && status.Status().Details != nil) {
        foreach (var (_, cause) in range(status.Status().Details.Causes)) {
            if (cause.Type == metav1.CauseTypeUnexpectedServerResponse) {
                return true;
            }
        }
    }
    return false;
}

public static bool IsUnexpectedObjectError(error err) {
    ref var uoe = ref heap<ж<UnexpectedObjectError>>(out var Ꮡuoe);
    (uoe, var ok) = err._<ж<UnexpectedObjectError>>(ᐧ);
    return err != nil && (ok || errors.As(err, Ꮡuoe));
}

public static bool IsStoreReadError(error err) {
    return ReasonForError(err) == metav1.StatusReasonStoreReadError;
}

public static (nint, bool) SuggestsClientDelay(error err) {
    ref var t = ref heap<APIStatus>(out var Ꮡt);
    (t, var ok) = err._<APIStatus>(ᐧ);
    if ((ok || errors.As(err, Ꮡt)) && t.Status().Details != nil) {
        var exprᴛ1 = t.Status().Reason;
        switch (ᐧ) {
        case {} when exprᴛ1 == metav1.StatusReasonServerTimeout: {
            return ((nint)t.Status().Details.RetryAfterSeconds, true);
        }}

        if (t.Status().Details.RetryAfterSeconds > 0) {
            return ((nint)t.Status().Details.RetryAfterSeconds, true);
        }
    }
    return (0, false);
}

public static partial metav1.StatusReason ReasonForError(error err) {
    ref var status = ref heap<APIStatus>(out var Ꮡstatus);
    (status, var ok) = err._<APIStatus>(ᐧ); if (ok || errors.As(err, Ꮡstatus)) {
        return status.Status().Reason;
    }
    return metav1.StatusReasonUnknown;
}

internal static partial (metav1.StatusReason, int32) reasonAndCodeForError(error err) {
    ref var status = ref heap<APIStatus>(out var Ꮡstatus);
    (status, var ok) = err._<APIStatus>(ᐧ); if (ok || errors.As(err, Ꮡstatus)) {
        return (status.Status().Reason, status.Status().Code);
    }
    return (metav1.StatusReasonUnknown, 0);
}

partial struct ErrorReporter {
    internal nint code;
    internal @string verb;
    internal @string reason;
}

public static ж<ErrorReporter> NewClientErrorReporter(nint code, @string verb, @string reason) {
    return Ꮡ(new ErrorReporter(
        code: code,
        verb: verb,
        reason: reason
    ));
}

internal static partial runtime.Object AsObject⁔(/*this*/ ref ErrorReporter r, error err) {
    var evalᴛ1 = err.Error();
    var status = NewGenericServerResponse(r.code, r.verb, new schema.GroupResource(), "", evalᴛ1, 0, true);
    if (status.ErrStatus.Details == nil) {
        status.ErrStatus.Details = Ꮡ(new metav1.StatusDetails());
    }
    @string reason = r.reason;
    if (len(reason) == 0) {
        reason = "ClientError";
    }
    var evalᴛ2 = err.Error();
    status.ErrStatus.Details.Causes = append(status.ErrStatus.Details.Causes, new metav1.StatusCause(
        Type: ((metav1.CauseType)reason),
        Message: evalᴛ2
    ));
    return new metav1.StatusжObject(status.ᏑErrStatus);
}

} // end errors_package
