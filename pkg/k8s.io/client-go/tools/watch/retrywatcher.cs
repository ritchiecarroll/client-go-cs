/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using context = context_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using http = global::go.net.http_package;
using time = time_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using Δcache = global::go.k8s.io.client_go.tools.cache_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using dump = global::go.k8s.io.utils.dump_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using global::go.net;
using logr = github.com.go_logr.logr_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class watch_package {

partial interface resourceVersionGetter {
    @string GetResourceVersion();
}

partial struct RetryWatcher {
    internal Action<error> cancel;
    internal @string lastResourceVersion;
    internal Δcache.WatcherWithContext watcherClient;
    internal channel<watch.Event> resultChan;
    internal channel<EmptyStruct> doneChan;
    internal time.Duration minRestartDelay;
}

public static (ж<RetryWatcher>, error) NewRetryWatcher(@string initialResourceVersion, Δcache.Watcher watcherClient) {
    return NewRetryWatcherWithContext(context.Background(), initialResourceVersion, Δcache.ToWatcherWithContext(watcherClient));
}

public static (ж<RetryWatcher>, error) NewRetryWatcherWithContext(context.Context ctx, @string initialResourceVersion, Δcache.WatcherWithContext watcherClient) {
    return newRetryWatcher(ctx, initialResourceVersion, watcherClient, 1 * time.Second);
}

internal static partial (ж<RetryWatcher>, error) newRetryWatcher(context.Context ctx, @string initialResourceVersion, Δcache.WatcherWithContext watcherClient, time.Duration minRestartDelay) {
    switch (ᐧ) {
    case {} when initialResourceVersion == ""u8 || initialResourceVersion == "0"u8: {
        return (default, fmt.Errorf("initial RV %q is not supported due to issues with underlying WATCH"u8, initialResourceVersion));
    }
    default: {
        break;
        break;
    }}

    (ctx, var cancel) = context.WithCancelCause(ctx);

    var rw = Ꮡ(new RetryWatcher(
        cancel: (cancel is {} fnᴛ1 ? new Action<error>(fnᴛ1) : null),
        lastResourceVersion: initialResourceVersion,
        watcherClient: watcherClient,
        doneChan: new channel<EmptyStruct>(0),
        resultChan: new channel<watch.Event>(0),
        minRestartDelay: minRestartDelay
    ));

    var rwʗ1 = rw;
    goǃ(rwʗ1.receive, ctx);
    return (rw, default);
}

internal static bool send⁔(/*this*/ ref RetryWatcher rw, context.Context ctx, watch.Event @event) {
    var selᴛ4 = rw.resultChan.ᐸꟷ(@event, ꓸꓸꓸ);
    var selᴛ5 = ctx.Done();
    switch (select(selᴛ4, ᐸꟷ(selᴛ5, ꓸꓸꓸ))) {
    case 0: {
        return true;
    }
    case 1 when selᴛ5.ꟷᐳ(out _): {
        return false;
    }}
    return default;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;
internal static readonly object resourceVersionˢ = (@string)"resourceVersion"u8;
internal static readonly object errorObjectˢ = (@string)"errorObject"u8;
internal static readonly object typeˢ = (@string)"type"u8;

internal static (bool, time.Duration) doReceive⁔(/*this*/ ж<RetryWatcher> Ꮡrw, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var rw = ref Ꮡrw.DerefOrNull();

    var (watcher, err) = rw.watcherClient.WatchWithContext(ctx, new metav1.ListOptions(
        ResourceVersion: rw.lastResourceVersion,
        AllowWatchBookmarks: true
    ));
    switch (err) {
    case var ᴛ when AreEqual(ᴛ, default): {
        break;
        break;
    }
    case var ᴛ when AreEqual(ᴛ, io.EOF): {
        return (false, 0);
    }
    case var ᴛ when AreEqual(ᴛ, io.ErrUnexpectedEOF): {
        klog.FromContext(ctx).V(1).Info("Watch closed with unexpected EOF", errˢ, err);
        return (false, 0);
    }
    default: {
        @string msg = "Watch failed";
        if (net.IsProbableEOF(err) || net.IsTimeout(err)) {
            klog.FromContext(ctx).V(5).Info(msg, errˢ, err);
            return (false, 0);
        }

        if (apierrors.IsForbidden(err) || apierrors.IsUnauthorized(err)) {
            klog.FromContext(ctx).Error(err, msg + ": ensure the client has valid credentials and watch permissions on the resource"u8);

            var (apiStatus, ok) = err._<apierrors.APIStatus>(ᐧ); if (ok) {
                ref var statusErr = ref heap<metav1.Status>(apiStatus.Status(), out var ᏑstatusErr);

                var sent = rw.send(ctx, new watch.Event(
                    Type: watch.Error,
                    Object: new metav1.StatusжObject(ᏑstatusErr)
                ));
                if (!sent) {
                    klog.FromContext(ctx).Error(default, "Failed to send the Unauthorized or Forbidden watch event");

                    return (false, 0);
                }
            } else {
                klog.FromContext(ctx).Error(err, msg + ": encountered an unexpected Unauthorized or Forbidden error type"u8);
            }

            return (true, 0);
        }

        if (apierrors.IsResourceExpired(err) || apierrors.IsGone(err)) {
            klog.FromContext(ctx).V(4).Info(msg, errˢ, err);
            return (false, 0);
        }

        klog.FromContext(ctx).Error(err, msg);
        return (false, 0);
    }}

    if (watcher == nil) {
        klog.FromContext(ctx).Error(default, "Watch returned nil watcher");
        return (false, 0);
    }

    var ch = watcher.ResultChan();
    defer(watcher.Stop, ref ᒐ);

    for (;;) {
        var selᴛ6 = ctx.Done();
        var chᴛ1 = ch;
        switch (select(ᐸꟷ(selᴛ6, ꓸꓸꓸ), ᐸꟷ(chᴛ1, ꓸꓸꓸ))) {
        case 0 when selᴛ6.ꟷᐳ(out _): {
            klog.FromContext(ctx).V(4).Info("Stopping RetryWatcher");
            return (true, 0);
        }
        case 1 when chᴛ1.ꟷᐳ(out var @event, out var ok): {
            if (!ok) {
                klog.FromContext(ctx).V(4).Info("Failed to get event - re-creating the watcher", resourceVersionˢ, rw.lastResourceVersion);
                return (false, 0);
            }

            var exprᴛ2 = @event.Type;
            switch (ᐧ) {
            case {} when exprᴛ2 == watch.Added || exprᴛ2 == watch.Modified || exprᴛ2 == watch.Deleted || exprᴛ2 == watch.Bookmark: {
                var (metaObject, okΔ2) = @event.Object._<resourceVersionGetter>(ᐧ);
                if (!okΔ2) {
                    _ = rw.send(ctx, new watch.Event(
                        Type: watch.Error,
                        Object: new metav1.StatusжObject(apierrors.NewInternalError(errors.New("retryWatcher: doesn't support resourceVersion")).ᏑErrStatus)
                    ));
                    return (true, 0);
                }

                @string resourceVersion = metaObject.GetResourceVersion();
                if (resourceVersion == ""u8) {
                    _ = rw.send(ctx, new watch.Event(
                        Type: watch.Error,
                        Object: new metav1.StatusжObject(apierrors.NewInternalError(fmt.Errorf("retryWatcher: object %#v doesn't support resourceVersion"u8, @event.Object)).ᏑErrStatus)
                    ));
                    return (true, 0);
                }

                if (@event.Type != watch.Bookmark) {
                    okΔ2 = rw.send(ctx, @event);
                    if (!okΔ2) {
                        return (true, 0);
                    }
                }
                rw.lastResourceVersion = resourceVersion;

                continue;
                break;
            }
            case {} when exprᴛ2 == watch.Error: {
                var errObject = apierrors.FromObject(@event.Object);
                var (statusErr, okΔ3) = errObject._<ж<apierrors.StatusError>>(ᐧ);
                if (!okΔ3) {
                    klog.FromContext(ctx).Error(default, "Received an error which is not *metav1.Status", errorObjectˢ, dump.Pretty(@event.Object));
                    return (false, 0);
                }

                var status = statusErr.ErrStatus;

                var statusDelay = (time.Duration)0;
                if (status.Details != nil) {
                    statusDelay = ((time.Duration)(int64)status.Details.RetryAfterSeconds) * time.Second;
                }

                switch (status.Code) {
                case var ᴛ when ᴛ == http.StatusGone: {
                    _ = rw.send(ctx, @event);
                    return (true, 0);
                }
                case var ᴛ when ᴛ == http.StatusGatewayTimeout || ᴛ == http.StatusInternalServerError: {
                    return (false, statusDelay);
                }
                default: {
                    klog.FromContext(ctx).V(5).Info("Retrying after unexpected error", errorObjectˢ, dump.Pretty(@event.Object));

                    return (false, statusDelay);
                }}

                break;
            }
            default: {
                klog.FromContext(ctx).Error(default, "Failed to recognize event", typeˢ, @event.Type);
                _ = rw.send(ctx, new watch.Event(
                    Type: watch.Error,
                    Object: new metav1.StatusжObject(apierrors.NewInternalError(fmt.Errorf("retryWatcher failed to recognize Event type %q"u8, @event.Type)).ᏑErrStatus)
                ));
                return (true, 0);
            }}

            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void receive⁔(/*this*/ ж<RetryWatcher> Ꮡrw, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var rw = ref Ꮡrw.DerefOrNull();

    defer(ᴛ1 => close(ᴛ1), Ꮡrw.Value.doneChan, ref ᒐ);
    defer(ᴛ1 => close(ᴛ1), Ꮡrw.Value.resultChan, ref ᒐ);

    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);
    logger.V(4).Info("Starting RetryWatcher");
    var loggerʗ1 = logger;
    defer((ᴛ0, ᴛ1) => ᴛ0.Info(ᴛ1), loggerʗ1.V(4), (@string)"Stopping RetryWatcher", ref ᒐ);

    (ctx, var cancel) = context.WithCancel(ctx);
    var cancelʗ1 = cancel;
    defer(() => cancelʗ1(), ref ᒐ);

    var cancelʗ2 = cancel;
    var loggerʗ2 = logger;
    wait.NonSlidingUntilWithContext(ctx, [GoFunc("(*RetryWatcher).receive.func1")] (context.Context ctxΔ1) => {
        var (done, retryAfter) = Ꮡrw.doReceive(ctxΔ1);
        if (done) {
            cancelʗ2();
            return;
        }

        var timer = time.NewTimer(retryAfter);
        var selᴛ8 = ctxΔ1.Done();
        var selᴛ9 = timer.C;
        switch (select(ᐸꟷ(selᴛ8, ꓸꓸꓸ), ᐸꟷ(selᴛ9, ꓸꓸꓸ))) {
        case 0 when selᴛ8.ꟷᐳ(out _): {
            timer.Stop();
            return;
        }
        case 1 when selᴛ9.ꟷᐳ(out _): {
            break;
        }}

        loggerʗ2.V(4).Info("Restarting RetryWatcher", resourceVersionˢ, Ꮡrw.Value.lastResourceVersion);
    }, rw.minRestartDelay);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static /*<-*/channel<watch.Event> ResultChan⁔(/*this*/ ref RetryWatcher rw) {
    return rw.resultChan.AsRecvOnly();
}

internal static partial void Stop⁔(/*this*/ ref RetryWatcher rw) {
    rw.cancel(errors.New("asked to stop"));
}

internal static /*<-*/channel<EmptyStruct> Done⁔(/*this*/ ref RetryWatcher rw) {
    return rw.doneChan.AsRecvOnly();
}

} // end watch_package
