/*
Copyright 2019 The logr Authors.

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

using ꓸꓸꓸany = variadic<any>;

partial class logr_package {

public static partial Logger New(LogSink sink) {
    var logger = new Logger();
    logger.setSink(sink);
    if (sink != nil) {
        sink.Init(runtimeInfo);
    }
    return logger;
}

internal static void setSink⁔(/*this*/ ref Logger l, LogSink sink) {
    l.sink = sink;
}

internal static LogSink GetSink⁔(/*this*/ Logger l) {
    return l.sink;
}

internal static Logger WithSink⁔(/*this*/ Logger l, LogSink sink) {
    l.setSink(sink);
    return l;
}

partial struct Logger {
    internal LogSink sink;
    internal nint level;
}

internal static partial bool Enabled⁔(/*this*/ Logger l) {
    return l.sink != nil && l.sink.Enabled(l.level);
}

internal static partial void Info⁔(/*this*/ Logger l, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    if (l.sink == nil) {
        return;
    }
    if (l.sink.Enabled(l.level)) {
        var (withHelper, ok) = l.sink._<CallStackHelperLogSink>(ᐧ); if (ok) {
            withHelper.GetCallStackHelper()();
        }
        l.sink.Info(l.level, msg, keysAndValues.ꓸꓸꓸ);
    }
}

internal static partial void Error⁔(/*this*/ Logger l, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    if (l.sink == nil) {
        return;
    }
    var (withHelper, ok) = l.sink._<CallStackHelperLogSink>(ᐧ); if (ok) {
        withHelper.GetCallStackHelper()();
    }
    l.sink.Error(err, msg, keysAndValues.ꓸꓸꓸ);
}

internal static Logger V⁔(/*this*/ Logger l, nint level) {
    if (l.sink == nil) {
        return l;
    }
    if (level < 0) {
        level = 0;
    }
    l.level += level;
    return l;
}

internal static nint GetV⁔(/*this*/ Logger l) {
    return l.level;
}

internal static partial Logger WithValues⁔(/*this*/ Logger l, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    if (l.sink == nil) {
        return l;
    }
    l.setSink(l.sink.WithValues(keysAndValues.ꓸꓸꓸ));
    return l;
}

internal static partial Logger WithName⁔(/*this*/ Logger l, @string name) {
    if (l.sink == nil) {
        return l;
    }
    l.setSink(l.sink.WithName(name));
    return l;
}

internal static partial Logger WithCallDepth⁔(/*this*/ Logger l, nint depth) {
    if (l.sink == nil) {
        return l;
    }
    var (withCallDepth, ok) = l.sink._<CallDepthLogSink>(ᐧ); if (ok) {
        l.setSink(withCallDepth.WithCallDepth(depth));
    }
    return l;
}

internal static (Action, Logger) WithCallStackHelper⁔(/*this*/ Logger l) {
    if (l.sink == nil) {
        return ([GoFunc("Logger.WithCallStackHelper.func1")] () => {
        }, l);
    }
    Action helper = default;
    if (l.sink._<CallDepthLogSink>(out var withCallDepth)) {
        l.setSink(withCallDepth.WithCallDepth(1));
    }
    {
        var (withHelper, ok) = l.sink._<CallStackHelperLogSink>(ᐧ); if (ok) {
            helper = withHelper.GetCallStackHelper();
        } else {
            helper = [GoFunc("Logger.WithCallStackHelper.func2")] () => {
            };
        }
    }
    return (helper, l);
}

internal static bool IsZero⁔(/*this*/ Logger l) {
    return l.sink == nil;
}

partial struct RuntimeInfo {
    public nint CallDepth;
}

internal static RuntimeInfo runtimeInfo = new RuntimeInfo(
    CallDepth: 1
);

partial interface LogSink {
    void Init(RuntimeInfo info);
    bool Enabled(nint level);
    void Info(nint level, @string msg, params ꓸꓸꓸany keysAndValuesʗp);
    void Error(error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp);
    LogSink WithValues(params ꓸꓸꓸany keysAndValuesʗp);
    LogSink WithName(@string name);
}

partial interface CallDepthLogSink {
    LogSink WithCallDepth(nint depth);
}

partial interface CallStackHelperLogSink {
    Action GetCallStackHelper();
}

partial interface Marshaler {
    any MarshalLog();
}

} // end logr_package
