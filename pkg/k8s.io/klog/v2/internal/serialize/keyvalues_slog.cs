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

using bytes = bytes_package;
using fmt = fmt_package;
using slog = log.slog_package;
using strconv = strconv_package;
using logr = github.com.go_logr.logr_package;
using github.com.go_logr;
using log;

partial class serialize_package {

internal static @string KVFormat⁔(/*this*/ Formatter f, ж<bytes.Buffer> Ꮡb, any k, any v) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.WriteByte((byte)' ');
    @string key = default;
    var (sK, ok) = k._<@string>(ᐧ); if (ok) {
        key = sK;
    } else {
        key = fmt.Sprintf("%s"u8, k);
    }
    b.WriteString(key);

    switch (v.type()) {
    case {} ΔvΔ1 when ΔvΔ1._<textWriter>(out var vΔ1): {
        writeTextWriterValue(Ꮡb, vΔ1);
        break;
    }
    case slog.Value vΔ1: {
        b.WriteByte((byte)'=');
        generateJSON(Ꮡb, vΔ1);
        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<fmt.Stringer>(out var vΔ1): {
        writeStringValue(Ꮡb, StringerToString(vΔ1));
        break;
    }
    case @string vΔ1: {
        writeStringValue(Ꮡb, vΔ1);
        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<error>(out var vΔ1): {
        writeStringValue(Ꮡb, ErrorToString(vΔ1));
        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<logr.Marshaler>(out var vΔ1): {
        var value = MarshalerToValue(vΔ1);
        switch (value.type()) {
        case @string valueΔ1: {
            writeStringValue(Ꮡb, valueΔ1);
            break;
        }
        default: {
            var valueΔ1 = value;
            f.formatAny(Ꮡb, valueΔ1);
            break;
        }}
        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<slog.LogValuer>(out var vΔ1): {
        var value = slog.AnyValue(vΔ1).Resolve();
        if (value.Kind() == slog.KindString) {
            writeStringValue(Ꮡb, value.String());
        } else {
            b.WriteByte((byte)'=');
            generateJSON(Ꮡb, value);
        }
        break;
    }
    case slice<byte> vΔ1: {
        b.WriteByte((byte)'=');
        b.WriteString(fmt.Sprintf("%+q"u8, vΔ1));
        break;
    }
    default: {
        var vΔ1 = v;
        f.formatAny(Ꮡb, vΔ1);
        break;
    }}

    return key;
}

internal static void generateJSON(ж<bytes.Buffer> Ꮡb, any v) {
    ref var b = ref Ꮡb.DerefOrNull();

    switch (v.type()) {
    case slog.Value vΔ1: {
        switch (vΔ1.Kind()) {
        case var ᴛ when ᴛ == slog.KindGroup: {
            b.WriteByte((byte)'{');
            foreach (var (i, attr) in range(vΔ1.Group())) {
                if (i > 0) {
                    b.WriteByte((byte)',');
                }
                b.WriteString(strconv.Quote(attr.Key));
                b.WriteByte((byte)':');
                generateJSON(Ꮡb, attr.Value);
            }
            b.WriteByte((byte)'}');
            break;
        }
        case var ᴛ when ᴛ == slog.KindLogValuer: {
            generateJSON(Ꮡb, vΔ1.Resolve());
            break;
        }
        default: {
            generateJSON(Ꮡb, vΔ1.Any());
            break;
        }}

        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<fmt.Stringer>(out var vΔ1): {
        b.WriteString(strconv.Quote(StringerToString(vΔ1)));
        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<logr.Marshaler>(out var vΔ1): {
        generateJSON(Ꮡb, MarshalerToValue(vΔ1));
        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<slog.LogValuer>(out var vΔ1): {
        generateJSON(Ꮡb, slog.AnyValue(vΔ1).Resolve().Any());
        break;
    }
    case @string vΔ1: {
        b.WriteString(strconv.Quote(vΔ1));
        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<error>(out var vΔ1): {
        b.WriteString(strconv.Quote(vΔ1.Error()));
        break;
    }
    default: {
        var vΔ1 = v;
        formatAsJSON(Ꮡb, vΔ1);
        break;
    }}
}

} // end serialize_package
