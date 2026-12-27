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
using slog = go.log.slog_package;
using strconv = strconv_package;
using time = time_package;
using logr = github.com.go_logr.logr_package;
using buffer = go.k8s.io.klog.v2.@internal.buffer_package;
using serialize = go.k8s.io.klog.v2.@internal.serialize_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using sloghandler = go.k8s.io.klog.v2.@internal.sloghandler_package;
using bytes = bytes_package;
using github.com.go_logr;
using go.k8s.io.klog.v2.@internal;
using go.log;

partial class klog_package {

internal static partial error Handle⁔(/*this*/ ref klogger l, context.Context ctx, slog.Record record) {
    record = record.ΔClone();

    if (logging.logger != nil) {
        var (slogSink, ok) = logging.logger.Value.Logger.GetSink()._<logr.SlogSink>(ᐧ); if (ok) {
            return slogSink.Handle(ctx, record);
        }
    }

    return sloghandler.Handle(ctx, record, l.groups, slogOutput);
}

internal static partial void slogOutput(@string @file, nint line, time.Time now, error err, severity.Severity s, @string msg, slice<any> kvList) {
    if (logging.logger != nil) {
        var logger = logging.logger.Value.Logger.WithCallDepth(2);
        if (s > severity.ErrorLog) {
            logger.Error(err, msg, kvList.ꓸꓸꓸ);
        } else {
            logger.Info(msg, kvList.ꓸꓸꓸ);
        }
        return;
    }

    var qMsg = new slice<byte>(0, 1024);
    qMsg = strconv.AppendQuote(qMsg, msg);

    var b = buffer.GetBuffer();
    b.of(buffer.Buffer.ᏑΔBuffer).Write(qMsg);

    slice<any> errKV = default;
    if (err != nil) {
        errKV = [errˢ, err];
    }
    serialize.FormatKVs(b.ᏑΔBuffer, errKV, kvList);

    var buf = logging.formatHeader(s, @file, line, now);
    Ꮡlogging.printWithInfos(buf, @file, line, s, nil, default, 0, b.ᏑΔBuffer);

    buffer.PutBuffer(b);
}

internal static logr.SlogSink WithAttrs⁔(/*this*/ ref klogger l, slice<slog.Attr> attrs) {
    ref var clone = ref heap<klogger>(l, out var Ꮡclone);
    var evalᴛ1 = sloghandler.Attrs2KVList(l.groups, attrs);
    clone.values = serialize.WithValues(l.values, evalᴛ1);
    return new kloggerжSlogSink(Ꮡclone);
}

internal static logr.SlogSink WithGroup⁔(/*this*/ ref klogger l, @string name) {
    ref var clone = ref heap<klogger>(l, out var Ꮡclone);
    if (clone.groups != ""u8) {
        clone.groups += "."u8 + name;
    } else {
        clone.groups = name;
    }
    return new kloggerжSlogSink(Ꮡclone);
}

internal static logr.SlogSink _ᴛ10ʗ = new kloggerжSlogSink(Ꮡ(new klogger()));

} // end klog_package
