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

namespace go.k8s.io.klog.v2.@internal;

using bytes = bytes_package;
using json = encoding.json_package;
using fmt = fmt_package;
using slices = slices_package;
using strconv = strconv_package;
using strings = strings_package;
using logr = github.com.go_logr.logr_package;
using encoding;
using github.com.go_logr;
using io = io_package;

partial class serialize_package {

partial interface textWriter {
    void WriteText(ж<bytes.Buffer> _);
}

public static slice<any> WithValues(slice<any> oldKV, slice<any> newKV) {
    if (len(newKV) == 0) {
        return oldKV;
    }
    nint newLen = len(oldKV) + len(newKV);
    var hasMissingValue = newLen % 2 != 0;
    if (hasMissingValue) {
        newLen++;
    }
    var kv = new slice<any>(0, newLen);
    kv = appendꓸꓸꓸ(kv, oldKV);
    kv = appendꓸꓸꓸ(kv, newKV);
    if (hasMissingValue) {
        kv = append(kv, (any)(missingValue));
    }
    return kv;
}

partial struct Formatter {
    public AnyToStringFunc AnyToStringHook;
}

public delegate @string AnyToStringFunc(any v);

internal static readonly @string missingValue = "(MISSING)"u8;

public static void FormatKVs(ж<bytes.Buffer> b, params variadic<slice<any>> kvsʗp) {
    var kvs = kvsʗp;

    new Formatter().FormatKVs(b, kvs.ꓸꓸꓸ);
}

internal static void FormatKVs⁔(/*this*/ Formatter f, ж<bytes.Buffer> Ꮡb, params variadic<slice<any>> kvsʗp) {
    var kvs = kvsʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    var existing = new slice<obsoleteKV>(0, () => new(nil), 32);
    var obsolete = new slice<interval>(0, 32);
    foreach (var (_, keysAndValues) in range(kvs)) {
        for (nint i = 0; i < len(keysAndValues); i += 2) {
            any v = default;
            var k = keysAndValues[i];
            if (i + 1 < len(keysAndValues)) {
                v = keysAndValues[i + 1];
            } else {
                v = missingValue;
            }
            obsoleteKV e = new(nil);
            e.start = b.Len();
            e.key = f.KVFormat(Ꮡb, k, v);
            e.end = b.Len();
            nint iΔ1 = findObsoleteEntry(existing, e.key);
            if (iΔ1 >= 0) {
                var data = b.Bytes();
                if (bytes.Compare(data.slice(existing[iΔ1].start, existing[iΔ1].end), data.slice(e.start, e.end)) == 0) {
                    obsolete = append(obsolete, e.interval);
                } else {
                    var (index, _) = slices.BinarySearchFunc(obsolete, existing[iΔ1].interval, [GoFunc("Formatter.FormatKVs.func1")] (interval a, interval bΔ1) => a.start - bΔ1.start);
                    obsolete = slices.Insert(obsolete, index, existing[iΔ1].interval);
                    existing[iΔ1].interval = e.interval;
                }
            } else {
                existing = append(existing, e);
            }
        }
    }

    if (len(obsolete) > 0) {
        nint from = obsolete[0].end;
        nint nextObsolete = 1;
        var all = b.Bytes();
        b.Truncate(obsolete[0].start);

        while (nextObsolete < len(obsolete)) {
            if (from == obsolete[nextObsolete].start) {
                from = obsolete[nextObsolete].end;
                nextObsolete++;
                continue;
            }

            var validΔ1 = all.slice(from, obsolete[nextObsolete].start);
            b.Write(validΔ1);
            from = obsolete[nextObsolete].end;
            nextObsolete++;
        }
        var valid = all.slice(from);
        b.Write(valid);
    }
}

partial struct obsoleteKV {
    internal @string key;
    /*embed*/ internal interval interval;
}

partial struct interval {
    internal nint start;
    internal nint end;
}

internal static nint findObsoleteEntry(slice<obsoleteKV> entries, @string key) {
    foreach (var (i, entry) in range(entries)) {
        if (entry.key == key) {
            return i;
        }
    }
    return -1;
}

internal static partial void formatAny⁔(/*this*/ Formatter f, ж<bytes.Buffer> Ꮡb, any v) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (f.AnyToStringHook != nil) {
        @string str = f.AnyToStringHook(v);
        if (strings.Contains(str, "\n")) {
            writeStringValue(Ꮡb, str);
            return;
        }
        b.WriteRune('=');
        b.WriteString(str);
        return;
    }
    b.WriteRune('=');
    formatAsJSON(Ꮡb, v);
}

internal static void formatAsJSON(ж<bytes.Buffer> Ꮡb, any v) {
    ref var b = ref Ꮡb.DerefOrNull();

    var encoder = json.NewEncoder(new bytes_BufferжWriter(Ꮡb));
    nint l = b.Len();
    var err = encoder.Encode(v); if (err != nil) {
        b.Truncate(l);
        b.WriteString(fmt.Sprintf(@"""<internal error: %v>"""u8, err));
        return;
    }
    b.Truncate(b.Len() - 1);
}

public static @string /*ret*/ StringerToString(fmt.Stringer s) { @string ret = default; GoFrame ᒐ = default; try {
    defer([GoFunc("StringerToString.func1")] () => {
        var err = recover(); if (err != nil) {
            ret = fmt.Sprintf("<panic: %s>"u8, err);
        }
    }, ref ᒐ);
    ret = s.String();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return ret; }

public static any /*ret*/ MarshalerToValue(logr.Marshaler m) { any ret = default; GoFrame ᒐ = default; try {
    defer([GoFunc("MarshalerToValue.func1")] () => {
        var err = recover(); if (err != nil) {
            ret = fmt.Sprintf("<panic: %s>"u8, err);
        }
    }, ref ᒐ);
    ret = m.MarshalLog();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return ret; }

public static @string /*ret*/ ErrorToString(error err) { @string ret = default; GoFrame ᒐ = default; try {
    defer([GoFunc("ErrorToString.func1")] () => {
        var errΔ1 = recover(); if (errΔ1 != nil) {
            ret = fmt.Sprintf("<panic: %s>"u8, errΔ1);
        }
    }, ref ᒐ);
    ret = err.Error();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return ret; }

internal static void writeTextWriterValue(ж<bytes.Buffer> Ꮡb, textWriter v) { GoFrame ᒐ = default; try {
    ref var b = ref Ꮡb.DerefOrNull();

    b.WriteByte((byte)'=');
    defer([GoFunc("writeTextWriterValue.func1")] () => {
        var err = recover(); if (err != nil) {
            fmt.Fprintf(new bytes_BufferжWriter(Ꮡb), @"""<panic: %s>"""u8, err);
        }
    }, ref ᒐ);
    v.WriteText(Ꮡb);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void writeStringValue(ж<bytes.Buffer> Ꮡb, @string v) {
    ref var b = ref Ꮡb.DerefOrNull();

    var data = slice<byte>(v);
    nint index = bytes.IndexByte(data, (byte)'\n');
    if (index == -1) {
        b.WriteByte((byte)'=');
        b.WriteString(strconv.Quote(v));
        return;
    }

    b.WriteString("=<\n");
    while (index != -1) {
        b.WriteByte((byte)'\t');
        b.Write(data.slice(0, index + 1));
        data = data.slice(index + 1);
        index = bytes.IndexByte(data, (byte)'\n');
    }
    if (len(data) == 0) {
        b.WriteString(" >");
    } else {
        b.WriteByte((byte)'\t');
        b.Write(data);
        b.WriteString("\n >");
    }
}

} // end serialize_package
