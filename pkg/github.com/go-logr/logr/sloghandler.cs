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
using log;

partial class logr_package {

partial struct slogHandler {
    internal LogSink sink;
    internal SlogSink slogSink;
    internal @string groupPrefix;
    internal slog.Level levelBias;
}

internal static slog.Handler _ᴛ1ʗ = new slogHandlerжHandler(Ꮡ(new slogHandler()));

internal static readonly @string groupSeparator = "."u8;

internal static slog.Level GetLevel⁔(/*this*/ ref slogHandler l) {
    return l.levelBias;
}

internal static partial bool Enabled⁔(/*this*/ ref slogHandler l, context.Context _, slog.Level level) {
    return l.sink != nil && (level >= slog.LevelError || ((l.levelFromSlog(level)) is var evalᴛ1 && l.sink.Enabled(evalᴛ1)));
}

internal static error Handle⁔(/*this*/ ж<slogHandler> Ꮡl, context.Context ctx, slog.Record record) {
    record = record.ΔClone();
    ref var l = ref Ꮡl.DerefOrNull();

    if (l.slogSink != nil) {
        if (record.Level < slog.LevelError) {
            record.Level -= l.levelBias;
        }
        return l.slogSink.Handle(ctx, record);
    }

    ref var kvList = ref heap<slice<any>>(new slice<any>(0, 2 * record.NumAttrs()), out var ᏑkvList);
    record.Attrs([GoFunc("(*slogHandler).Handle.func1")] (slog.Attr attr) => {
        ᏑkvList.ValueSlot = attrToKVs(attr, Ꮡl.Value.groupPrefix, ᏑkvList.ValueSlot);
        return true;
    });
    if (record.Level >= slog.LevelError) {
        l.sinkWithCallDepth().Error(default, record.Message, kvList.ꓸꓸꓸ);
    } else {
        nint level = l.levelFromSlog(record.Level);
        l.sinkWithCallDepth().Info(level, record.Message, kvList.ꓸꓸꓸ);
    }
    return default;
}

internal static partial LogSink sinkWithCallDepth⁔(/*this*/ ref slogHandler l) {
    var (sink, ok) = l.sink._<CallDepthLogSink>(ᐧ); if (ok) {
        return sink.WithCallDepth(2);
    }
    return l.sink;
}

internal static slog.Handler WithAttrs⁔(/*this*/ ж<slogHandler> Ꮡl, slice<slog.Attr> attrs) {
    ref var l = ref Ꮡl.DerefOrNull();

    if (l.sink == nil || len(attrs) == 0) {
        return new slogHandlerжHandler(Ꮡl);
    }

    ref var clone = ref heap<slogHandler>(l, out var Ꮡclone);
    if (l.slogSink != nil) {
        clone.slogSink = l.slogSink.WithAttrs(attrs);
        clone.sink = clone.slogSink;
    } else {
        var kvList = new slice<any>(0, 2 * len(attrs));
        foreach (var (_, attr) in range(attrs)) {
            kvList = attrToKVs(attr, l.groupPrefix, kvList);
        }
        clone.sink = l.sink.WithValues(kvList.ꓸꓸꓸ);
    }
    return new slogHandlerжHandler(Ꮡclone);
}

internal static partial slog.Handler WithGroup⁔(/*this*/ ж<slogHandler> Ꮡl, @string name) {
    ref var l = ref Ꮡl.DerefOrNull();

    if (l.sink == nil) {
        return new slogHandlerжHandler(Ꮡl);
    }
    if (name == ""u8) {
        return new slogHandlerжHandler(Ꮡl);
    }
    ref var clone = ref heap<slogHandler>(l, out var Ꮡclone);
    if (l.slogSink != nil) {
        clone.slogSink = l.slogSink.WithGroup(name);
        clone.sink = clone.slogSink;
    } else {
        clone.groupPrefix = addPrefix(clone.groupPrefix, name);
    }
    return new slogHandlerжHandler(Ꮡclone);
}

internal static slice<any> attrToKVs(slog.Attr attr, @string groupPrefix, slice<any> kvList) {
    var attrVal = attr.Value.Resolve();
    if (attrVal.Kind() == slog.KindGroup) {
        var groupVal = attrVal.Group();
        var grpKVs = new slice<any>(0, 2 * len(groupVal));
        @string prefix = groupPrefix;
        if (attr.Key != ""u8) {
            prefix = addPrefix(groupPrefix, attr.Key);
        }
        foreach (var (_, attrΔ1) in range(groupVal)) {
            grpKVs = attrToKVs(attrΔ1, prefix, grpKVs);
        }
        kvList = appendꓸꓸꓸ(kvList, grpKVs);
    } else if (attr.Key != ""u8) {
        kvList = append(kvList, (any)(addPrefix(groupPrefix, attr.Key)), attrVal.Any());
    }

    return kvList;
}

internal static @string addPrefix(@string prefix, @string name) {
    if (prefix == ""u8) {
        return name;
    }
    if (name == ""u8) {
        return prefix;
    }
    return prefix + groupSeparator + name;
}

internal static nint levelFromSlog⁔(/*this*/ ref slogHandler l, slog.Level level) {
    slog.Level result = -level;
    result += l.levelBias;
    if (result < 0) {
        result = 0;
    }
    return (nint)result;
}

} // end logr_package
