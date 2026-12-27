/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.client_go;

using context = context_package;
using fmt = fmt_package;
using io = io_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;
using time = time_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using global::go.k8s.io.klog.v2;
using global::go.net;
using logr = github.com.go_logr.logr_package;

partial class rest_package {

public delegate bool IsRetryableErrorFunc(ж<http.Request> request, error err);

internal static partial bool IsErrorRetryable⁔(/*this*/ IsRetryableErrorFunc r, ж<http.Request> request, error err) {
    return r(request, err);
}

[GoLazy] partial class lazyᴛneverRetryError { internal static IsRetryableErrorFunc neverRetryError = new IsRetryableErrorFunc([GoFunc("init.func1")] (ж<http.Request> _Δp0, error _Δp1) => false); }

partial interface WithRetry {
    bool IsNextRetry(context.Context ctx, ж<Request> restReq, ж<http.Request> httpReq, ж<http.Response> resp, error err, IsRetryableErrorFunc f);
    error Before(context.Context ctx, ж<Request> r);
    void After(context.Context ctx, ж<Request> r, ж<http.Response> resp, error err);
    error /*err*/ WrapPreviousError(error finalErr);
}

partial struct RetryAfter {
    public time.Duration Wait;
    public nint Attempt;
    public @string Reason;
}

partial struct withRetry {
    internal nint maxRetries;
    internal nint attempts;
    internal ж<RetryAfter> retryAfter;
    internal error previousErr, currentErr;
}

internal static void trackPreviousError⁔(/*this*/ ref withRetry r, error err) {
    if (r.currentErr != nil) {
        r.previousErr = r.currentErr;
    }
    r.currentErr = err;
}

internal static bool IsNextRetry⁔(/*this*/ ж<withRetry> Ꮡr, context.Context ctx, ж<Request> ᏑrestReq, ж<http.Request> httpReq, ж<http.Response> Ꮡresp, error err, IsRetryableErrorFunc f) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();
    ref var restReq = ref ᏑrestReq.DerefOrNull();
    ref var resp = ref Ꮡresp.DerefOrNull();

    defer(Ꮡr.trackPreviousError, err, ref ᒐ);

    if (httpReq == nil || (Ꮡresp == nil && err == nil)) {
        return false;
    }

    if (restReq.body != nil) {
        return false;
    }

    r.attempts++;
    r.retryAfter = Ꮡ(new RetryAfter(Attempt: r.attempts));
    if (r.attempts > r.maxRetries) {
        return false;
    }

    bool errIsRetryable = default;
    if (f != nil && err != nil && f.IsErrorRetryable(httpReq, err)) {
        errIsRetryable = true;
        Ꮡresp = retryAfterResponse(); resp = ref Ꮡresp.DerefOrNull();
    }
    if (err != nil && !errIsRetryable) {
        return false;
    }

    var (seconds, wait) = checkWait(ref (Ꮡresp).DerefOrNull());
    if (!wait) {
        return false;
    }

    r.retryAfter.Wait = ((time.Duration)(int64)seconds) * time.Second;
    var evalᴛ1 = getRetryReason(r.attempts, seconds, ref (Ꮡresp).DerefOrNull(), err);
    r.retryAfter.Reason = evalᴛ1;

    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object attemptˢ = (@string)"attempt"u8;
internal static readonly object urlˢ2 = (@string)"url"u8;

internal static partial error Before⁔(/*this*/ ref withRetry r, context.Context ctx, ж<Request> Ꮡrequest) {
    ref var request = ref Ꮡrequest.DerefOrNull();

    if (ctx.Err() != nil) {
        r.trackPreviousError(ctx.Err());
        return ctx.Err();
    }

    var url = request.URL();
    if (r.retryAfter == nil) {
        if (request.backoff != nil) {
            var evalᴛ1 = request.backoff.CalculateBackoffWithContext(ctx, url);
            request.backoff.SleepWithContext(ctx, evalᴛ1);
        }
        return default;
    }

    if (request.backoff != nil) {
        var delay = request.backoff.CalculateBackoffWithContext(ctx, url);
        if (r.retryAfter.Wait > delay) {
            delay = r.retryAfter.Wait;
        }
        request.backoff.SleepWithContext(ctx, delay);
    }

    var err = Ꮡrequest.tryThrottleWithInfo(ctx, r.retryAfter.Reason); if (err != nil) {
        r.trackPreviousError(ctx.Err());
        return err;
    }

    var evalᴛ2 = klog.FromContext(ctx);
    var evalᴛ3 = evalᴛ2.V(4);
    var evalᴛ4 = request.URL();
    evalᴛ3.Info("Got a Retry-After response", delayˢ, r.retryAfter.Wait, attemptˢ, r.retryAfter.Attempt, urlˢ2, evalᴛ4.OrTypedNil());
    return default;
}

internal static partial void After⁔(/*this*/ ref withRetry r, context.Context ctx, ж<Request> Ꮡrequest, ж<http.Response> Ꮡresp, error err) {
    ref var request = ref Ꮡrequest.DerefOrNull();
    ref var resp = ref Ꮡresp.DerefOrNull();

    var isRetry = r.retryAfter != nil;
    r.retryAfter = default;

    updateRequestResultMetric(ctx, ref (Ꮡrequest).DerefOrNull(), Ꮡresp, err);
    if (isRetry) {
        updateRequestRetryMetric(ctx, ref (Ꮡrequest).DerefOrNull(), Ꮡresp, err);
    }

    if (request.c.@base != nil) {
        if (err != nil) {
            var evalᴛ1 = request.URL();
            request.backoff.UpdateBackoffWithContext(ctx, evalᴛ1, err, 0);
        } else {
            var evalᴛ2 = request.URL();
            request.backoff.UpdateBackoffWithContext(ctx, evalᴛ2, err, resp.StatusCode);
        }
    }
}

internal static partial error WrapPreviousError⁔(/*this*/ ref withRetry r, error currentErr) {
    if (currentErr == nil || r.previousErr == nil) {
        return currentErr;
    }

    if (currentErr.Error() == r.previousErr.Error()) {
        return currentErr;
    }

    var previousErr = r.previousErr;
    var (urlErr, ok) = r.previousErr._<ж<url.Error>>(ᐧ); if (ok && urlErr != nil) {
        if (urlErr.Unwrap() != nil) {
            previousErr = urlErr.Unwrap();
        }
    }

    return new wrapPreviousErrorжerror(Ꮡ(new wrapPreviousError(
        currentErr: currentErr,
        previousError: previousErr
    )));
}

partial struct wrapPreviousError {
    internal error currentErr, previousError;
}

internal static error Unwrap⁔(/*this*/ ref wrapPreviousError w) { return w.currentErr; }
internal static partial @string Error⁔(/*this*/ ref wrapPreviousError w) {
    return fmt.Sprintf("%s - error from a previous attempt: %s"u8, w.currentErr.Error(), w.previousError.Error());
}

internal static (nint, bool) checkWait(ref http.Response resp) {
    nint r = resp.StatusCode;
    switch (ᐧ) {
    case {} when (r == http.StatusTooManyRequests) || (r >= 500): {
        break;
    }
    default: {
        return (0, false);
    }}

    var (i, ok) = retryAfterSeconds(ref resp);
    return (i, ok);
}

internal static @string getRetryReason(nint retries, nint seconds, ref http.Response resp, error err) {
    @string responseHeaderMatchedFlowSchemaUID = "X-Kubernetes-PF-FlowSchema-UID";

    @string message = fmt.Sprintf("retries: %d, retry-after: %ds"u8, retries, seconds);

    switch (ᐧ) {
    case {} when resp.StatusCode == http.StatusTooManyRequests: {
        @string flowSchemaUID = resp.Header.Get(responseHeaderMatchedFlowSchemaUID);
        return fmt.Sprintf("%s - retry-reason: due to server-side throttling, FlowSchema UID: %q"u8, message, flowSchemaUID);
    }
    case {} when err != nil: {
        return fmt.Sprintf("%s - retry-reason: due to retryable error, error: %v"u8, message, err);
    }
    default: {
        return fmt.Sprintf("%s - retry-reason: %d"u8, message, resp.StatusCode);
    }}

}

internal static void readAndCloseResponseBody(ж<http.Response> Ꮡresp) { GoFrame ᒐ = default; try {
    ref var resp = ref Ꮡresp.DerefOrNull();

    if (Ꮡresp == nil) {
        return;
    }

    const int64 maxBodySlurpSize = /* 2 << 10 */ 2048;
    deferᶠ(Ꮡresp.Value.Body.Close, ref ᒐ);

    if (resp.ContentLength <= maxBodySlurpSize) {
        io.Copy(io.Discard, new io.LimitedReaderжReader(Ꮡ(new io.LimitedReader(R: resp.Body, N: maxBodySlurpSize))));
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static ж<http.Response> retryAfterResponse() {
    return retryAfterResponseWithDelay("1");
}

internal static ж<http.Response> retryAfterResponseWithDelay(@string delay) {
    return retryAfterResponseWithCodeAndDelay(http.StatusInternalServerError, delay);
}

internal static ж<http.Response> retryAfterResponseWithCodeAndDelay(nint code, @string delay) {
    return Ꮡ(new http.Response(
        StatusCode: code,
        Header: new http.Header(new map<@string, slice<@string>>{["Retry-After"] = [delay]})
    ));
}

} // end rest_package
