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

namespace go.k8s.io.klog.v2;

using context = context_package;
using slog = log.slog_package;
using logr = github.com.go_logr.logr_package;
using serialize = go.k8s.io.klog.v2.@internal.serialize_package;
using sloghandler = go.k8s.io.klog.v2.@internal.sloghandler_package;
using github.com.go_logr;
using go.k8s.io.klog.v2.@internal;
using log;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using time = time_package;

partial class textlogger_package {

internal static error Handle⁔(/*this*/ ж<tlogger> Ꮡl, context.Context ctx, slog.Record record) {
    record = record.ΔClone();
    ref var l = ref Ꮡl.DerefOrNull();

    return sloghandler.Handle(ctx, record, l.groups, Ꮡl.printWithInfos);
}

internal static logr.SlogSink WithAttrs⁔(/*this*/ ref tlogger l, slice<slog.Attr> attrs) {
    ref var clone = ref heap<tlogger>(l, out var Ꮡclone);
    var evalᴛ1 = sloghandler.Attrs2KVList(l.groups, attrs);
    clone.values = serialize.WithValues(l.values, evalᴛ1);
    return new tloggerжSlogSink(Ꮡclone);
}

internal static logr.SlogSink WithGroup⁔(/*this*/ ref tlogger l, @string name) {
    ref var clone = ref heap<tlogger>(l, out var Ꮡclone);
    if (clone.groups != ""u8) {
        clone.groups += "."u8 + name;
    } else {
        clone.groups = name;
    }
    return new tloggerжSlogSink(Ꮡclone);
}

internal static logr.SlogSink _ᴛ4ʗ = new tloggerжSlogSink(Ꮡ(new tlogger()));

} // end textlogger_package
