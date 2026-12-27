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

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using io = io_package;
using sync = sync_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using context = context_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;

partial class watch_package {

partial interface Decoder {
    (EventType action, Δruntime.Object @object, error err) Decode();
    void Close();
}

partial interface Reporter {
    Δruntime.Object AsObject(error err);
}

partial struct StreamWatcher {
    internal logr.Logger logger;
    /*embed*/ public sync_package.Mutex Mutex;
    internal Decoder source;
    internal Reporter reporter;
    internal channel<Event> result;
    internal channel<EmptyStruct> done;
}

public static ж<StreamWatcher> NewStreamWatcher(Decoder d, Reporter r) {
    return NewStreamWatcherWithLogger(klog.Background(), d, r);
}

public static partial ж<StreamWatcher> NewStreamWatcherWithLogger(logr.Logger logger, Decoder d, Reporter r) {
    var sw = Ꮡ(new StreamWatcher(
        logger: logger,
        source: d,
        reporter: r,
        result: new channel<Event>(0),
        done: new channel<EmptyStruct>(0)
    ));
    var swʗ1 = sw;
    goǃ(swʗ1.receive);
    return sw;
}

internal static /*<-*/channel<Event> ResultChan⁔(/*this*/ ref StreamWatcher sw) {
    return sw.result.AsRecvOnly();
}

internal static void Stop⁔(/*this*/ ж<StreamWatcher> Ꮡsw) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var sw = ref Ꮡsw.DerefOrNull();

    Ꮡsw.of(StreamWatcher.ᏑMutex).Lock();
    /* defer sw.Unlock() */ ᒐd1 = true;
    var selᴛ9 = sw.done;
    switch (builtin.trySelect(ᐸꟷ(selᴛ9, ꓸꓸꓸ))) {
    case 0 when selᴛ9.ꟷᐳ(out _): {
        break;
    }
    default: {
        close(sw.done);
        sw.source.Close();
        break;
    }}
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡsw.of(StreamWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

internal static void receive⁔(/*this*/ ж<StreamWatcher> Ꮡsw) { GoFrame ᒐ = default; try {
    ref var sw = ref Ꮡsw.DerefOrNull();

    defer(ᴛ1 => utilruntime.HandleCrashWithLogger(ᴛ1), Ꮡsw.Value.logger, ref ᒐ);
    defer(ᴛ1 => close(ᴛ1), Ꮡsw.Value.result, ref ᒐ);
    defer(Ꮡsw.Stop, ref ᒐ);
    for (;;) {
        var (action, obj, err) = sw.source.Decode();
        if (err != nil) {
            switch (err) {
            case var ᴛ when AreEqual(ᴛ, io.EOF): {
                break;
            }
            case var ᴛ when AreEqual(ᴛ, io.ErrUnexpectedEOF): {
                sw.logger.V(1).Info("Unexpected EOF during watch stream event decoding", errˢ, err);
                break;
            }
            default: {
                if (net.IsProbableEOF(err) || net.IsTimeout(err)) {
                    sw.logger.V(5).Info("Unable to decode an event from the watch stream", errˢ, err);
                } else {
                    var selᴛ10 = sw.done;
                    var evalᴛ1 = fmt.Errorf("unable to decode an event from the watch stream: %v"u8, err);
                    var evalᴛ2 = sw.reporter.AsObject(evalᴛ1);
                    var selᴛ11 = sw.result.ᐸꟷ(new Event(
                        Type: Error,
                        Object: evalᴛ2
                    ), ꓸꓸꓸ);
                    switch (select(ᐸꟷ(selᴛ10, ꓸꓸꓸ), selᴛ11)) {
                    case 0 when selᴛ10.ꟷᐳ(out _): {
                        break;
                    }
                    case 1: {
                        break;
                    }}
                }
                break;
            }}

            return;
        }
        var selᴛ12 = sw.done;
        var selᴛ13 = sw.result.ᐸꟷ(new Event(
            Type: action,
            Object: obj
        ), ꓸꓸꓸ);
        switch (select(ᐸꟷ(selᴛ12, ꓸꓸꓸ), selᴛ13)) {
        case 0 when selᴛ12.ꟷᐳ(out _): {
            return;
        }
        case 1: {
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end watch_package
