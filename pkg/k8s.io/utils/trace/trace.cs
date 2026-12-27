/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.utils;

using bytes = bytes_package;
using context = context_package;
using fmt = fmt_package;
using rand = math.rand_package;
using sync = sync_package;
using time = time_package;
using klog = go.k8s.io.klog.v2.klog_package;
using go.k8s.io.klog.v2;
using math;
using ꓸꓸꓸField = variadic<trace_package.Field>;

partial class trace_package {

[GoLazy] partial class lazyᴛklogV { internal static Func<klog.Level, bool> klogV = [GoFunc("init.func1")] (klog.Level lvl) => klog.V(lvl).Enabled(); }

partial struct Field {
    public @string Key;
    public any Value;
}

internal static @string format⁔(/*this*/ Field f) {
    return fmt.Sprintf("%s:%v"u8, f.Key, f.Value);
}

internal static void writeFields(ж<bytes.Buffer> Ꮡb, slice<Field> l) {
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var (i, f) in range(l)) {
        b.WriteString(f.format());
        if (i < len(l) - 1) {
            b.WriteString(",");
        }
    }
}

internal static void writeTraceItemSummary(ж<bytes.Buffer> Ꮡb, @string msg, time.Duration totalTime, time.Time startTime, slice<Field> fields) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.WriteString(fmt.Sprintf("%q "u8, msg));
    if (len(fields) > 0) {
        writeFields(Ꮡb, fields);
        b.WriteString(" ");
    }

    b.WriteString(fmt.Sprintf("%vms (%v)"u8, durationToMilliseconds(totalTime), startTime.Format("15:04:05.000")));
}

internal static int64 durationToMilliseconds(time.Duration timeDuration) {
    return timeDuration.Nanoseconds() / 1000000;
}

partial interface traceItem {
    void rLock();
    void rUnlock();
    time.Time time();
    void writeItem(ж<bytes.Buffer> b, @string formatter, time.Time startTime, ж<time.Duration> stepThreshold);
}

partial struct traceStep {
    internal time.Time stepTime;
    internal @string msg;
    internal slice<Field> fields;
}

internal static void rLock⁔(/*this*/ traceStep s) { }
internal static void rUnlock⁔(/*this*/ traceStep s) { }

internal static time.Time time⁔(/*this*/ traceStep s) {
    return s.stepTime;
}

internal static partial void writeItem⁔(/*this*/ traceStep s, ж<bytes.Buffer> Ꮡb, @string formatter, time.Time startTime, ж<time.Duration> ᏑstepThreshold) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var stepThreshold = ref ᏑstepThreshold.DerefOrNull();

    var stepDuration = s.stepTime.Sub(startTime);
    if (ᏑstepThreshold == nil || stepThreshold == 0 || stepDuration >= stepThreshold || klogV(4)) {
        b.WriteString(fmt.Sprintf("%s---"u8, formatter));
        writeTraceItemSummary(Ꮡb, s.msg, stepDuration, s.stepTime, s.fields);
    }
}

partial struct Trace {
    internal @string name;
    internal slice<Field> fields;
    internal time.Time startTime;
    internal ж<Trace> parentTrace;
    internal sync.RWMutex @lock;
    internal ж<time.Duration> threshold;
    internal ж<time.Time> endTime;
    internal slice<traceItem> traceItems;
}

internal static void rLock⁔(/*this*/ ж<Trace> Ꮡt) {
    Ꮡt.Ꮡlock.RLock();
}

internal static void rUnlock⁔(/*this*/ ж<Trace> Ꮡt) {
    Ꮡt.Ꮡlock.RUnlock();
}

internal static time.Time time⁔(/*this*/ ref Trace t) {
    if (t.endTime != nil) {
        return t.endTime.Value;
    }
    return t.startTime;
}

internal static void writeItem⁔(/*this*/ ref Trace t, ж<bytes.Buffer> Ꮡb, @string formatter, time.Time startTime, ж<time.Duration> ᏑstepThreshold) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var stepThreshold = ref ᏑstepThreshold.DerefOrNull();

    if (t.durationIsWithinThreshold() || klogV(4)) {
        b.WriteString(fmt.Sprintf("%v["u8, formatter));
        var evalᴛ1 = t.TotalTime();
        writeTraceItemSummary(Ꮡb, t.name, evalᴛ1, t.startTime, t.fields);
        var st = t.calculateStepThreshold(); if (st != nil) {
            ᏑstepThreshold = st; stepThreshold = ref ᏑstepThreshold.DerefOrNull();
        }
        t.writeTraceSteps(Ꮡb, formatter + " "u8, ᏑstepThreshold);
        b.WriteString("]");
        return;
    }
    foreach (var (_, s) in range(t.traceItems)) {
        var (nestedTrace, ok) = s._<ж<Trace>>(ᐧ); if (ok) {
            nestedTrace.writeItem(Ꮡb, formatter, startTime, ᏑstepThreshold);
        }
    }
}

public static ж<Trace> New(@string name, params ꓸꓸꓸField fieldsʗp) {
    var fields = fieldsʗp.slice();

    return Ꮡ(new Trace(name: name, startTime: time.Now(), fields: fields));
}

internal static void Step⁔(/*this*/ ж<Trace> Ꮡt, @string msg, params ꓸꓸꓸField fieldsʗp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    var fields = fieldsʗp.slice();
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt.Ꮡlock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;
    if (t.traceItems == nil) {
        t.traceItems = new slice<traceItem>(0, 6);
    }
    var evalᴛ1 = time.Now();
    t.traceItems = append(t.traceItems, (traceItem)(new traceStep(stepTime: evalᴛ1, msg: msg, fields: fields)));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static ж<Trace> Nest⁔(/*this*/ ж<Trace> Ꮡt, @string msg, params ꓸꓸꓸField fieldsʗp) {
    var fields = fieldsʗp;
    ref var t = ref Ꮡt.DerefOrNull();

    var newTrace = New(msg, fields.ꓸꓸꓸ);
    if (Ꮡt != nil) {
        newTrace.parentTrace = Ꮡt;
        Ꮡt.Ꮡlock.Lock();
        t.traceItems = append(t.traceItems, (traceItem)(new TraceжtraceItem(newTrace)));
        Ꮡt.Ꮡlock.Unlock();
    }
    return newTrace;
}

internal static partial void Log⁔(/*this*/ ж<Trace> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    ref var endTime = ref heap<time.Time>(time.Now(), out var ᏑendTime);
    Ꮡt.Ꮡlock.Lock();
    t.endTime = ᏑendTime;
    Ꮡt.Ꮡlock.Unlock();
    if (t.parentTrace == nil && klogV(2)) {
        Ꮡt.logTrace();
    }
}

internal static void LogIfLong⁔(/*this*/ ж<Trace> Ꮡt, time.Duration thresholdʗp) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var threshold = ref heap(thresholdʗp, out var Ꮡthreshold);

    Ꮡt.Ꮡlock.Lock();
    t.threshold = Ꮡthreshold;
    Ꮡt.Ꮡlock.Unlock();
    Ꮡt.Log();
}

internal static void logTrace⁔(/*this*/ ж<Trace> Ꮡt) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt.Ꮡlock.RLock();
    /* defer t.lock.RUnlock() */ ᒐd1 = true;
    if (t.durationIsWithinThreshold()) {
        ref var buffer = ref heap(new bytes.Buffer(), out var Ꮡbuffer);
        var traceNum = rand.Int31();

        var totalTime = t.endTime.Sub(t.startTime);
        buffer.WriteString(fmt.Sprintf("Trace[%d]: %q "u8, traceNum, t.name));
        if (len(t.fields) > 0) {
            writeFields(Ꮡbuffer, t.fields);
            buffer.WriteString(" ");
        }

        buffer.WriteString(fmt.Sprintf("(%v) (total time: %vms):"u8, t.startTime.Format("02-Jan-2006 15:04:05.000"), totalTime.Milliseconds()));
        var stepThreshold = t.calculateStepThreshold();
        t.writeTraceSteps(Ꮡbuffer, fmt.Sprintf("\nTrace[%d]: "u8, traceNum), stepThreshold);
        buffer.WriteString(fmt.Sprintf("\nTrace[%d]: [%v] [%v] END\n"u8, traceNum, t.endTime.Sub(t.startTime), totalTime));

        klog.Info(Ꮡbuffer.String());
        return;
    }

    foreach (var (_, s) in range(t.traceItems)) {
        var (nestedTrace, ok) = s._<ж<Trace>>(ᐧ); if (ok) {
            nestedTrace.logTrace();
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static void writeTraceSteps⁔(/*this*/ ref Trace t, ж<bytes.Buffer> b, @string formatter, ж<time.Duration> stepThreshold) {
    var lastStepTime = t.startTime;
    foreach (var (_, stepOrTrace) in range(t.traceItems)) {
        stepOrTrace.rLock();
        stepOrTrace.writeItem(b, formatter, lastStepTime, stepThreshold);
        lastStepTime = stepOrTrace.time();
        stepOrTrace.rUnlock();
    }
}

internal static bool durationIsWithinThreshold⁔(/*this*/ ref Trace t) {
    if (t.endTime == nil) {
        return false;
    }
    return t.threshold == nil || t.threshold.Value == 0 || t.endTime.Sub(t.startTime) >= t.threshold.Value;
}

internal static time.Duration TotalTime⁔(/*this*/ ref Trace t) {
    return time.Since(t.startTime);
}

internal static ж<time.Duration> calculateStepThreshold⁔(/*this*/ ref Trace t) {
    if (t.threshold == nil) {
        return default;
    }
    nint lenTrace = len(t.traceItems) + 1;
    var traceThreshold = t.threshold.Value;
    foreach (var (_, s) in range(t.traceItems)) {
        var (nestedTrace, ok) = s._<ж<Trace>>(ᐧ);
        if (ok) {
            nestedTrace.Ꮡlock.RLock();
            if (nestedTrace.threshold != nil) {
                traceThreshold = traceThreshold - nestedTrace.threshold.Value;
                lenTrace--;
            }
            nestedTrace.Ꮡlock.RUnlock();
        }
    }

    var limitThreshold = t.threshold.Value / 4;
    if (traceThreshold < limitThreshold) {
        traceThreshold = limitThreshold;
        lenTrace = len(t.traceItems) + 1;
    }

    ref var stepThreshold = ref heap<time.Duration>(traceThreshold / ((time.Duration)(int64)lenTrace), out var ᏑstepThreshold);
    return ᏑstepThreshold;
}

partial struct ContextTraceKey {
}

public static partial ж<Trace> FromContext(context.Context ctx) {
    var (v, ok) = ctx.Value(new ContextTraceKey())._<ж<Trace>>(ᐧ); if (ok) {
        return v;
    }
    return default;
}

public static context.Context ContextWithTrace(context.Context ctx, ж<Trace> trace) {
    return context.WithValue(ctx, new ContextTraceKey(), trace.OrTypedNil());
}

} // end trace_package
