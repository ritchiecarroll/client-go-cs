/*
Copyright 2019 The Kubernetes Authors.
Copyright 2020 Intel Corporation.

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

namespace go.k8s.io.klog.v2;

using runtime = runtime_package;
using strconv = strconv_package;
using strings = strings_package;
using time = time_package;
using logr = github.com.go_logr.logr_package;
using buffer = go.k8s.io.klog.v2.@internal.buffer_package;
using serialize = go.k8s.io.klog.v2.@internal.serialize_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using verbosity = go.k8s.io.klog.v2.@internal.verbosity_package;
using bytes = bytes_package;
using github.com.go_logr;
using go.k8s.io.klog.v2.@internal;
using ꓸꓸꓸany = variadic<any>;

partial class textlogger_package {

public static readonly ж<Func<time.Time>> ᏑTimeNow = new StaticBox<Func<time.Time>>(time.Now);
public static ref Func<time.Time> TimeNow => ref ((StaticBox<Func<time.Time>>)ᏑTimeNow).ValueSlot;

internal static readonly @string nameKey = "logger"u8;

public static partial logr.Logger NewLogger(ж<Config> c) {
    return logr.New(new tloggerжLogSink(Ꮡ(new tlogger(
        values: default,
        config: c
    ))));
}

partial struct tlogger {
    internal nint callDepth;
    internal bool hasPrefix;
    internal slice<any> values;
    internal @string groups;
    internal ж<Config> config;
}

internal static void Init⁔(/*this*/ ref tlogger l, logr.RuntimeInfo info) {
    l.callDepth = info.CallDepth;
}

internal static logr.LogSink WithCallDepth⁔(/*this*/ ref tlogger l, nint depth) {
    ref var newLogger = ref heap<tlogger>(l, out var ᏑnewLogger);
    newLogger.callDepth += depth;
    return new tloggerжLogSink(ᏑnewLogger);
}

internal static partial bool Enabled⁔(/*this*/ ref tlogger l, nint level) {
    return l.config.vstate.Enabled((verbosity.Level)(int32)level, 1 + l.callDepth);
}

internal static partial void Info⁔(/*this*/ ж<tlogger> Ꮡl, nint _, @string msg, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp.slice();

    Ꮡl.print(default, severity.InfoLog, msg, kvList);
}

internal static partial void Error⁔(/*this*/ ж<tlogger> Ꮡl, error err, @string msg, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp.slice();

    Ꮡl.print(err, severity.ErrorLog, msg, kvList);
}

internal static partial void print⁔(/*this*/ ж<tlogger> Ꮡl, error err, severity.Severity s, @string msg, slice<any> kvList) {
    ref var l = ref Ꮡl.DerefOrNull();

    @string @file = default;
    nint line = default;
    time.Time now = default;
    if (l.config.co.withHeader) {
        nint skip = l.callDepth + 2;
        (@file, line) = l.config.co.unwind(skip);
        if (@file == ""u8) {
            @file = "???";
            line = 1;
        } else {
            nint slash = strings.LastIndex(@file, "/"); if (slash >= 0) {
                @file = @file.slice(slash + 1);
            }
        }
        now = time.Now();
    }
    Ꮡl.printWithInfos(@file, line, now, err, s, msg, kvList);
}

internal static partial (@string, nint) runtimeBacktrace(nint skip) {
    var (_, @file, line, ok) = runtime.Caller(skip + 1);
    if (!ok) {
        return ("", 0);
    }
    return (@file, line);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
private static readonly object errˢ = (@string)"err"u8;

internal static void printWithInfos⁔(/*this*/ ж<tlogger> Ꮡl, @string @file, nint line, time.Time now, error err, severity.Severity s, @string msg, slice<any> kvList) { GoFrame ᒐ = default; try {
    ref var l = ref Ꮡl.DerefOrNull();

    var qMsg = new slice<byte>(0, 1024);
    qMsg = strconv.AppendQuote(qMsg, msg);

    var b = buffer.GetBuffer();
    defer(buffer.PutBuffer, b, ref ᒐ);

    if (l.config.co.withHeader) {
        if (l.config.co.fixedTime != nil) {
            now = l.config.co.fixedTime.Value;
        }
        b.FormatHeader(s, @file, line, now);
    }

    b.of(buffer.Buffer.ᏑΔBuffer).Write(qMsg);

    slice<any> errKV = default;
    if (err != nil) {
        errKV = [errˢ, err];
    }
    serialize.FormatKVs(b.ᏑΔBuffer, errKV, l.values, kvList);
    if (b.of(buffer.Buffer.ᏑΔBuffer).Len() == 0 || b.of(buffer.Buffer.ᏑΔBuffer).Bytes()[b.of(buffer.Buffer.ᏑΔBuffer).Len() - 1] != '\n') {
        b.of(buffer.Buffer.ᏑΔBuffer).WriteByte((byte)'\n');
    }
    var evalᴛ1 = b.of(buffer.Buffer.ᏑΔBuffer).Bytes();
    (_, _) = l.config.co.output.Write(evalᴛ1);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void WriteKlogBuffer⁔(/*this*/ ref tlogger l, slice<byte> data) {
    (_, _) = l.config.co.output.Write(data);
}

internal static logr.LogSink WithName⁔(/*this*/ ref tlogger l, @string name) {
    ref var clone = ref heap<tlogger>(l, out var Ꮡclone);
    if (l.hasPrefix) {
        var v = new slice<any>(0, len(l.values));
        v = appendꓸꓸꓸ(v, l.values);
        var (prefix, _) = v[1]._<@string>(ᐧ);
        v[1] = prefix + "." + name;
        clone.values = v;
    } else {
        var v = new slice<any>(0, 2 + len(l.values));
        v = append(v, (any)(nameKey), (any)(name));
        v = appendꓸꓸꓸ(v, l.values);
        clone.values = v;
        clone.hasPrefix = true;
    }
    return new tloggerжLogSink(Ꮡclone);
}

internal static logr.LogSink WithValues⁔(/*this*/ ref tlogger l, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp.slice();

    ref var clone = ref heap<tlogger>(l, out var Ꮡclone);
    clone.values = serialize.WithValues(l.values, kvList);
    return new tloggerжLogSink(Ꮡclone);
}

partial interface KlogBufferWriter {
    void WriteKlogBuffer(slice<byte> _);
}

internal static logr.LogSink _ᴛ1ʗ = new tloggerжLogSink(Ꮡ(new tlogger()));
internal static logr.CallDepthLogSink _ᴛ2ʗ = new tloggerжCallDepthLogSink(Ꮡ(new tlogger()));
internal static KlogBufferWriter _ᴛ3ʗ = new tloggerжKlogBufferWriter(Ꮡ(new tlogger()));

} // end textlogger_package
