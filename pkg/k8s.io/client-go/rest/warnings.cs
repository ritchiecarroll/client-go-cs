/*
Copyright 2020 The Kubernetes Authors.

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
using sync = sync_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.net;
using logr = github.com.go_logr.logr_package;

partial class rest_package {

partial interface WarningHandler {
    void HandleWarningHeader(nint code, @string agent, @string text);
}

partial interface WarningHandlerWithContext {
    void HandleWarningHeaderWithContext(context.Context ctx, nint code, @string agent, @string text);
}

internal static WarningHandlerWithContext defaultWarningHandler = new WarningLogger();
internal static readonly ж<sync.RWMutex> ᏑdefaultWarningHandlerLock = new StaticBox<sync.RWMutex>(default(sync.RWMutex));
internal static ref sync.RWMutex defaultWarningHandlerLock => ref ((StaticBox<sync.RWMutex>)ᏑdefaultWarningHandlerLock).ValueSlot;

public static void SetDefaultWarningHandler(WarningHandler l) {
    if (l == nil) {
        SetDefaultWarningHandlerWithContext(default);
        return;
    }
    SetDefaultWarningHandlerWithContext(new warningLoggerNopContext(l: l));
}

public static void SetDefaultWarningHandlerWithContext(WarningHandlerWithContext l) { GoFrame ᒐ = default; try {
    ᏑdefaultWarningHandlerLock.Lock();
    defer(ᏑdefaultWarningHandlerLock.Unlock, ref ᒐ);
    defaultWarningHandler = l;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static WarningHandlerWithContext getDefaultWarningHandler() { GoFrame ᒐ = default; try {
    ᏑdefaultWarningHandlerLock.RLock();
    defer(ᏑdefaultWarningHandlerLock.RUnlock, ref ᒐ);
    var l = defaultWarningHandler;
    return l;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct warningLoggerNopContext {
    internal WarningHandler l;
}

internal static partial void HandleWarningHeaderWithContext⁔(/*this*/ warningLoggerNopContext w, context.Context _, nint code, @string agent, @string message) {
    w.l.HandleWarningHeader(code, agent, message);
}

partial struct NoWarnings {
}

internal static void HandleWarningHeader⁔(/*this*/ NoWarnings _, nint code, @string agent, @string message) { }
internal static void HandleWarningHeaderWithContext⁔(/*this*/ NoWarnings _, context.Context ctx, nint code, @string agent, @string message) {
}

internal static WarningHandler _ᴛ9ʗ = new NoWarnings();
internal static WarningHandlerWithContext _ᴛ10ʗ = new NoWarnings();

partial struct WarningLogger {
}

internal static void HandleWarningHeader⁔(/*this*/ WarningLogger w, nint code, @string agent, @string message) {
    w.HandleWarningHeaderWithContext(context.Background(), code, agent, message);
}

internal static void HandleWarningHeaderWithContext⁔(/*this*/ WarningLogger _, context.Context ctx, nint code, @string agent, @string message) {
    if (code != 299 || len(message) == 0) {
        return;
    }
    klog.FromContext(ctx).Info("Warning: "u8 + message);
}

internal static WarningHandler _ᴛ11ʗ = new WarningLogger();
internal static WarningHandlerWithContext _ᴛ12ʗ = new WarningLogger();

public partial struct warningWriter {
    internal io.Writer @out;
    internal WarningWriterOptions opts;
    internal sync.Mutex writtenLock;
    internal nint writtenCount;
    internal map<@string, EmptyStruct> written;
}

partial struct WarningWriterOptions {
    public bool Deduplicate;
    public bool Color;
}

public static ж<warningWriter> NewWarningWriter(io.Writer @out, WarningWriterOptions opts) {
    var h = Ꮡ(new warningWriter(@out: @out, opts: opts));
    if (opts.Deduplicate) {
        h.written = new map<@string, EmptyStruct>{};
    }
    return h;
}

internal static readonly @string yellowColor = "\u001b[33;1m"u8;
internal static readonly @string resetColor = "\u001b[0m"u8;

internal static void HandleWarningHeader⁔(/*this*/ ж<warningWriter> Ꮡw, nint code, @string agent, @string message) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var w = ref Ꮡw.DerefOrNull();

    if (code != 299 || len(message) == 0) {
        return;
    }

    w.writtenLock.Lock();
    /* defer w.writtenLock.Unlock() */ ᒐd1 = true;

    if (w.opts.Deduplicate) {
        var (_, alreadyWritten) = w.written[message, ꟷ]; if (alreadyWritten) {
            return;
        }
        w.written[message] = new EmptyStruct();
    }
    w.writtenCount++;

    if (w.opts.Color) {
        fmt.Fprintf(w.@out, "%sWarning:%s %s\n"u8, yellowColor, resetColor, message);
    } else {
        fmt.Fprintf(w.@out, "Warning: %s\n"u8, message);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡw.DerefOrNull().writtenLock.Unlock(); ᒐ.Run(); } }

internal static nint WarningCount⁔(/*this*/ ж<warningWriter> Ꮡw) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var w = ref Ꮡw.DerefOrNull();

    w.writtenLock.Lock();
    /* defer w.writtenLock.Unlock() */ ᒐd1 = true;
    return w.writtenCount;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡw.DerefOrNull().writtenLock.Unlock(); ᒐ.Run(); } }

internal static slice<net.WarningHeader> handleWarnings(context.Context ctx, http.Header headers, WarningHandlerWithContext handler) {
    if (handler == nil) {
        handler = getDefaultWarningHandler();
    }

    var (warnings, _) = net.ParseWarningHeaders(headers["Warning"]);
    foreach (var (_, warning) in range(warnings)) {
        handler.HandleWarningHeaderWithContext(ctx, warning.Code, warning.Agent, warning.Text);
    }
    return warnings;
}

} // end rest_package
