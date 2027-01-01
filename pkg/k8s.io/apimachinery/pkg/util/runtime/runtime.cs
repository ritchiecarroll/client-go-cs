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

namespace go.k8s.io.apimachinery.pkg.util;

using bytes = bytes_package;
using context = context_package;
using fmt = fmt_package;
using http = net.http_package;
using runtime = go.runtime_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using klog = go.k8s.io.klog.v2.klog_package;
using textlogger = go.k8s.io.klog.v2.textlogger_package;
using github.com.go_logr;
using go;
using go.k8s.io.klog.v2;
using io = io_package;
using logr = github.com.go_logr.logr_package;
using net;
using ꓸꓸꓸany = variadic<any>;

partial class runtime_package {

public static readonly ж<bool> ᏑReallyCrash = new StaticBox<bool>(true);
public static ref bool ReallyCrash => ref ((StaticBox<bool>)ᏑReallyCrash).ValueSlot;

public static readonly ж<slice<Action<context.Context, any>>> ᏑPanicHandlers = new StaticBox<slice<Action<context.Context, any>>>([logPanic]);
public static ref slice<Action<context.Context, any>> PanicHandlers => ref ((StaticBox<slice<Action<context.Context, any>>>)ᏑPanicHandlers).ValueSlot;

public static partial void HandleCrash(params variadic<Action<any>> additionalHandlersʗp) { GoFrame ᒐ = default; try {
    var additionalHandlers = additionalHandlersʗp.sslice();

    {
        var r = recover(GoFrame.IsDeferredCall()); if (r != nil) {
            var additionalHandlersWithContext = new slice<Action<context.Context, any>>(len(additionalHandlers));
            foreach (var (i, handler) in range(additionalHandlers)) {
                var handlerʗ1 = handler;
                additionalHandlersWithContext[i] = [GoFunc("HandleCrash.func1")] (context.Context _, any rΔ1) => {
                    handlerʗ1(rΔ1);
                };
            }

            handleCrash(context.Background(), r, additionalHandlersWithContext.ꓸꓸꓸ);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static partial void HandleCrashWithContext(context.Context ctx, params variadic<Action<context.Context, any>> additionalHandlersʗp) { GoFrame ᒐ = default; try {
    var additionalHandlers = additionalHandlersʗp;

    var r = recover(GoFrame.IsDeferredCall()); if (r != nil) {
        handleCrash(ctx, r, additionalHandlers.ꓸꓸꓸ);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static partial void HandleCrashWithLogger(logr.Logger logger, params variadic<Action<context.Context, any>> additionalHandlersʗp) { GoFrame ᒐ = default; try {
    var additionalHandlers = additionalHandlersʗp;

    var r = recover(GoFrame.IsDeferredCall()); if (r != nil) {
        var ctx = klog.NewContext(context.Background(), logger);
        handleCrash(ctx, r, additionalHandlers.ꓸꓸꓸ);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void handleCrash(context.Context ctx, any r, params variadic<Action<context.Context, any>> additionalHandlersʗp) {
    var additionalHandlers = additionalHandlersʗp.sslice();

    var logger = klog.FromContext(ctx).WithCallDepth(4);
    ctx = klog.NewContext(ctx, logger);

    foreach (var (_, fn) in range(PanicHandlers)) {
        fn(ctx, r);
    }
    foreach (var (_, fn) in range(additionalHandlers)) {
        fn(ctx, r);
    }
    if (ReallyCrash) {
        throw panic(r);
    }
}

internal static partial void logPanic(context.Context ctx, any r) {
    if (AreEqual(r, http.ErrAbortHandler)) {
        return;
    }

    const nint size = /* 64 << 10 */ 65536;
    var stacktrace = new slice<byte>(size);
    stacktrace = stacktrace.slice(0, runtime.Stack(stacktrace, false));

    var logger = klog.FromContext(ctx);

    var (_, ok) = r._<@string>(ᐧ); if (ok) {
        logger.Error(default, "Observed a panic", "panic", r, "stacktrace", (@string)stacktrace);
    } else {
        logger.Error(default, "Observed a panic", "panic", fmt.Sprintf("%v"u8, r), "panicGoValue", fmt.Sprintf("%#v"u8, r), "stacktrace", (@string)stacktrace);
    }
}

public static readonly ж<slice<ErrorHandler>> ᏑErrorHandlers = new StaticBox<slice<ErrorHandler>>(slice<ErrorHandler>([
    logError,
    backoffError(1 * time.Millisecond)
]));
public static ref slice<ErrorHandler> ErrorHandlers => ref ((StaticBox<slice<ErrorHandler>>)ᏑErrorHandlers).ValueSlot;

public delegate void ErrorHandler(context.Context ctx, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp);

public static @string ErrorToString(error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    ref var buffer = ref heap(new bytes.Buffer(), out var Ꮡbuffer);
    var config = textlogger.NewConfig(
        textlogger.Output(new bytes_BufferжWriter(Ꮡbuffer)),
        textlogger.WithHeader(false));
    var logger = textlogger.NewLogger(config);
    logger.Error(err, msg, keysAndValues.ꓸꓸꓸ);
    @string result = Ꮡbuffer.String();
    result = strings.TrimSpace(result);
    return result;
}

public static partial void HandleError(error err) {
    if (err == nil) {
        return;
    }

    handleError(context.Background(), err, "Unhandled Error");
}

public static partial void HandleErrorWithContext(context.Context ctx, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    handleError(ctx, err, msg, keysAndValues.ꓸꓸꓸ);
}

public static partial void HandleErrorWithLogger(logr.Logger logger, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    handleError(klog.NewContext(context.Background(), logger), err, msg, keysAndValues.ꓸꓸꓸ);
}

internal static partial void handleError(context.Context ctx, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp.slice();

    foreach (var (_, fn) in range(ErrorHandlers)) {
        fn(ctx, err, msg, keysAndValues.ꓸꓸꓸ);
    }
}

internal static partial void logError(context.Context ctx, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    var logger = klog.FromContext(ctx).WithCallDepth(3);
    logger = klog.LoggerWithName(logger, "UnhandledError");
    logger.Error(err, msg, keysAndValues.ꓸꓸꓸ);
}

internal static ErrorHandler backoffError(time.Duration minPeriod) {
    var r = Ꮡ(new rudimentaryErrorBackoff(
        lastErrorTime: time.Now(),
        minPeriod: minPeriod
    ));

    var rʗ1 = r;
    return [GoFunc("backoffError.func1")] (context.Context ctx, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => {
        var keysAndValues = keysAndValuesʗp.sslice();
        rʗ1.OnError();
    };
}

partial struct rudimentaryErrorBackoff {
    internal time.Duration minPeriod;
    internal sync.Mutex lastErrorTimeLock;
    internal time.Time lastErrorTime;
}

internal static void OnError⁔(/*this*/ ж<rudimentaryErrorBackoff> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    var now = time.Now();
    r.lastErrorTimeLock.Lock();
    var d = now.Sub(r.lastErrorTime);
    r.lastErrorTime = time.Now();
    r.lastErrorTimeLock.Unlock();

    time.Sleep(r.minPeriod - d);
}

public static partial @string GetCaller() {
    array<uintptr> pc = new(1);
    runtime.Callers(3, pc[..]);
    var f = runtime.FuncForPC(pc[0]);
    if (f == nil) {
        return "Unable to find caller";
    }
    return f.Name();
}

public static partial void RecoverFromPanic(ж<error> Ꮡerr) { GoFrame ᒐ = default; try {
    ref var err = ref Ꮡerr.DerefOrNull();

    var r = recover(GoFrame.IsDeferredCall()); if (r != nil) {
        const nint size = /* 64 << 10 */ 65536;
        var stacktrace = new slice<byte>(size);
        stacktrace = stacktrace.slice(0, runtime.Stack(stacktrace, false));

        err = fmt.Errorf(
            "recovered from panic %q. (err=%v) Call stack:\n%s"u8,
            r,
            err,
            stacktrace);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void Must(error err) {
    if (err != nil) {
        throw panic(err);
    }
}

} // end runtime_package
