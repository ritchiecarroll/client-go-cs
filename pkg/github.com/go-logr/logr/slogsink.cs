/*
Copyright 2023 The logr Authors.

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

namespace go.github.com.go_logr;

using context = context_package;
using slog = log.slog_package;
using runtime = runtime_package;
using time = time_package;
using log;
using ꓸꓸꓸany = variadic<any>;

partial class logr_package {

internal static LogSink _ᴛ2ʗ = new slogSinkжLogSink(Ꮡ(new slogSink()));
internal static CallDepthLogSink _ᴛ3ʗ = new slogSinkжCallDepthLogSink(Ꮡ(new slogSink()));
internal static Underlier _ᴛ4ʗ = new slogSinkжUnderlier(Ꮡ(new slogSink()));

partial interface Underlier {
    slog.Handler GetUnderlying();
}

internal static readonly @string nameKey = "logger"u8;
internal static readonly @string errKey = "err"u8;

partial struct slogSink {
    internal nint callDepth;
    internal @string name;
    internal slog.Handler handler;
}

internal static void Init⁔(/*this*/ ref slogSink l, RuntimeInfo info) {
    l.callDepth = info.CallDepth;
}

internal static slog.Handler GetUnderlying⁔(/*this*/ ref slogSink l) {
    return l.handler;
}

internal static LogSink WithCallDepth⁔(/*this*/ ref slogSink l, nint depth) {
    ref var newLogger = ref heap<slogSink>(l, out var ᏑnewLogger);
    newLogger.callDepth += depth;
    return new slogSinkжLogSink(ᏑnewLogger);
}

internal static partial bool Enabled⁔(/*this*/ ref slogSink l, nint level) {
    var evalᴛ1 = context.Background();
    return l.handler.Enabled(evalᴛ1, (slog.Level)(-level));
}

internal static partial void Info⁔(/*this*/ ref slogSink l, nint level, @string msg, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp;

    l.log(default, msg, (slog.Level)(-level), kvList.ꓸꓸꓸ);
}

internal static partial void Error⁔(/*this*/ ref slogSink l, error err, @string msg, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp;

    l.log(err, msg, slog.LevelError, kvList.ꓸꓸꓸ);
}

internal static partial void log⁔(/*this*/ ref slogSink l, error err, @string msg, slog.Level level, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp;

    array<uintptr> pcs = new(1);
    runtime.Callers(3 + l.callDepth, pcs[..]);

    var record = slog.NewRecord(time.Now(), level, msg, pcs[0]);
    if (l.name != ""u8) {
        record.AddAttrs(slog.String(nameKey, l.name));
    }
    if (err != nil) {
        record.AddAttrs(slog.Any(errKey, err));
    }
    record.Add(kvList.ꓸꓸꓸ);
    var evalᴛ1 = context.Background();
    _ = l.handler.Handle(evalᴛ1, record);
}

internal static LogSink WithName⁔(/*this*/ slogSink lʗp, @string name) {
    ref var l = ref heap(lʗp, out var Ꮡl);

    if (l.name != ""u8) {
        l.name += "/"u8;
    }
    l.name += name;
    return new slogSinkжLogSink(Ꮡl);
}

internal static partial LogSink WithValues⁔(/*this*/ slogSink lʗp, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp;
    ref var l = ref heap(lʗp, out var Ꮡl);

    var evalᴛ1 = kvListToAttrs(kvList.ꓸꓸꓸ);
    l.handler = l.handler.WithAttrs(evalᴛ1);
    return new slogSinkжLogSink(Ꮡl);
}

internal static slice<slog.Attr> kvListToAttrs(params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp;

    var record = slog.NewRecord(new time.Time(), 0, "", 0);
    record.Add(kvList.ꓸꓸꓸ);
    ref var attrs = ref heap<slice<slog.Attr>>(new slice<slog.Attr>(0, record.NumAttrs()), out var Ꮡattrs);
    record.Attrs([GoFunc("kvListToAttrs.func1")] (slog.Attr attr) => {
        Ꮡattrs.ValueSlot = append(Ꮡattrs.ValueSlot, attr);
        return true;
    });
    return attrs;
}

} // end logr_package
