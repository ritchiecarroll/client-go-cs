/*
Copyright 2021 The Kubernetes Authors.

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

using logr = github.com.go_logr.logr_package;
using serialize = go.k8s.io.klog.v2.@internal.serialize_package;
using github.com.go_logr;
using go.k8s.io.klog.v2.@internal;
using ꓸꓸꓸany = variadic<any>;

partial class klog_package {

internal static readonly @string nameKey = "logger"u8;

public static partial Logger NewKlogr() {
    return New(new kloggerжLogSink(Ꮡ(new klogger())));
}

partial struct klogger {
    internal nint callDepth;
    internal bool hasPrefix;
    internal slice<any> values;
    internal @string groups;
}

internal static void Init⁔(/*this*/ ref klogger l, logr.RuntimeInfo info) {
    l.callDepth += info.CallDepth;
}

internal static partial void Info⁔(/*this*/ ref klogger l, nint level, @string msg, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp.slice();

    var merged = serialize.WithValues(l.values, kvList);
    VDepth(l.callDepth + 1, (Level)(int32)level).InfoSDepth(l.callDepth + 1, msg, merged.ꓸꓸꓸ);
}

internal static bool Enabled⁔(/*this*/ ref klogger l, nint level) {
    return VDepth(l.callDepth + 1, (Level)(int32)level).Enabled();
}

internal static partial void Error⁔(/*this*/ ref klogger l, error err, @string msg, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp.slice();

    var merged = serialize.WithValues(l.values, kvList);
    ErrorSDepth(l.callDepth + 1, err, msg, merged.ꓸꓸꓸ);
}

internal static logr.LogSink WithName⁔(/*this*/ klogger lʗp, @string name) {
    ref var l = ref heap(lʗp, out var Ꮡl);

    if (l.hasPrefix) {
        var v = new slice<any>(0, len(l.values));
        v = appendꓸꓸꓸ(v, l.values);
        var (prefix, _) = v[1]._<@string>(ᐧ);
        v[1] = prefix + "." + name;
        l.values = v;
    } else {
        var v = new slice<any>(0, 2 + len(l.values));
        v = append(v, (any)(nameKey), (any)(name));
        v = appendꓸꓸꓸ(v, l.values);
        l.values = v;
        l.hasPrefix = true;
    }
    return new kloggerжLogSink(Ꮡl);
}

internal static logr.LogSink WithValues⁔(/*this*/ klogger lʗp, params ꓸꓸꓸany kvListʗp) {
    var kvList = kvListʗp.slice();
    ref var l = ref heap(lʗp, out var Ꮡl);

    l.values = serialize.WithValues(l.values, kvList);
    return new kloggerжLogSink(Ꮡl);
}

internal static logr.LogSink WithCallDepth⁔(/*this*/ klogger lʗp, nint depth) {
    ref var l = ref heap(lʗp, out var Ꮡl);

    l.callDepth += depth;
    return new kloggerжLogSink(Ꮡl);
}

internal static logr.LogSink _ᴛ8ʗ = new kloggerжLogSink(Ꮡ(new klogger()));
internal static logr.CallDepthLogSink _ᴛ9ʗ = new kloggerжCallDepthLogSink(Ꮡ(new klogger()));

} // end klog_package
