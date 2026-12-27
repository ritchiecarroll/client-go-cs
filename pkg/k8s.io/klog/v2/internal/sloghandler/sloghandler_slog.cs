/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.klog.v2.@internal;

using context = context_package;
using slog = log.slog_package;
using runtime = runtime_package;
using strings = strings_package;
using time = time_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using go.k8s.io.klog.v2.@internal;
using log;

partial class sloghandler_package {

public static error Handle(context.Context _Δp0, slog.Record record, @string groups, Action<@string, nint, time.Time, error, severity.Severity, @string, slice<any>> printWithInfos) {
    record = record.ΔClone();

    var now = record.Time;
    if (now.IsZero()) {
        now = time.Now();
    }

    slog.Level level = record.Level;
    var s = severity.InfoLog;
    switch (ᐧ) {
    case {} when level >= slog.LevelError: {
        s = severity.ErrorLog;
        break;
    }
    case {} when level >= slog.LevelWarn: {
        s = severity.WarningLog;
        break;
    }}

    @string @file = default;
    nint line = default;
    if (record.PC != 0) {
        var fs = runtime.CallersFrames([record.PC]);
        var (f, _) = fs.Next();
        if (f.File != ""u8) {
            @file = f.File;
            nint slash = strings.LastIndex(@file, "/"); if (slash >= 0) {
                @file = @file.slice(slash + 1);
            }
            line = f.Line;
        }
    } else {
        @file = "???";
        line = 1;
    }

    ref var kvList = ref heap<slice<any>>(new slice<any>(0, 2 * record.NumAttrs()), out var ᏑkvList);
    record.Attrs([GoFunc("Handle.func1")] (slog.Attr attr) => {
        ᏑkvList.ValueSlot = appendAttr(groups, ᏑkvList.ValueSlot, attr);
        return true;
    });

    printWithInfos(@file, line, now, default, s, record.Message, kvList);
    return default;
}

public static slice<any> Attrs2KVList(@string groups, slice<slog.Attr> attrs) {
    var kvList = new slice<any>(0, 2 * len(attrs));
    foreach (var (_, attr) in range(attrs)) {
        kvList = appendAttr(groups, kvList, attr);
    }
    return kvList;
}

internal static slice<any> appendAttr(@string groups, slice<any> kvList, slog.Attr attr) {
    @string key = default;
    if (groups != ""u8) {
        key = groups + "."u8 + attr.Key;
    } else {
        key = attr.Key;
    }
    return append(kvList, (any)(key), (any)(attr.Value));
}

} // end sloghandler_package
