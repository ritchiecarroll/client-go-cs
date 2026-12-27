/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using json = encoding.json_package;
using time = time_package;
using cbor = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package;
using encoding;

partial class v1_package {

partial struct Time {
    /*embed*/ public time_package.Time ΔTime; /*`protobuf:"-"`*/
}

internal static void DeepCopyInto⁔(/*this*/ ref Time t, ж<Time> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = t;
}

public static Time NewTime(time.Time timeΔ1) {
    return new Time(timeΔ1);
}

public static Time Date(nint year, time.Month month, nint day, nint hour, nint min, nint sec, nint nsec, ж<time.Location> loc) {
    return new Time(time.Date(year, month, day, hour, min, sec, nsec, loc));
}

public static Time Now() {
    return new Time(time.Now());
}

internal static bool IsZero⁔(/*this*/ ж<Time> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    if (Ꮡt == nil) {
        return true;
    }
    return t.ΔTime.IsZero();
}

internal static bool Before⁔(/*this*/ ж<Time> Ꮡt, ж<Time> Ꮡu) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var u = ref Ꮡu.DerefOrNull();

    if (Ꮡt != nil && Ꮡu != nil) {
        return t.ΔTime.Before(u.ΔTime);
    }
    return false;
}

internal static bool Equal⁔(/*this*/ ж<Time> Ꮡt, ж<Time> Ꮡu) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var u = ref Ꮡu.DerefOrNull();

    if (Ꮡt == nil && Ꮡu == nil) {
        return true;
    }
    if (Ꮡt != nil && Ꮡu != nil) {
        return t.ΔTime.Equal(u.ΔTime);
    }
    return false;
}

public static Time Unix(int64 sec, int64 nsec) {
    return new Time(time.Unix(sec, nsec));
}

internal static Time Rfc3339Copy⁔(/*this*/ Time t) {
    var (copied, _) = time.Parse(time.RFC3339, t.ΔTime.Format(time.RFC3339));
    return new Time(copied);
}

internal static error UnmarshalJSON⁔(/*this*/ ref Time t, slice<byte> b) {
    if (len(b) == 4 && ((sstring)b) == "null"u8) {
        t.ΔTime = new time.Time();
        return default;
    }

    ref var str = ref heap(new @string(), out var Ꮡstr);
    var err = json.Unmarshal(b, Ꮡstr);
    if (err != nil) {
        return err;
    }

    (var pt, err) = time.Parse(time.RFC3339, str);
    if (err != nil) {
        return err;
    }

    t.ΔTime = pt.Local();
    return default;
}

internal static error UnmarshalCBOR⁔(/*this*/ ref Time t, slice<byte> b) {
    ref var s = ref heap<ж<@string>>(out var Ꮡs);
    var errΔ1 = cbor.Unmarshal(b, Ꮡs); if (errΔ1 != nil) {
        return errΔ1;
    }
    if (s == nil) {
        t.ΔTime = new time.Time();
        return default;
    }

    var (parsed, err) = time.Parse(time.RFC3339, s.Value);
    if (err != nil) {
        return err;
    }

    t.ΔTime = parsed.Local();
    return default;
}

internal static error UnmarshalQueryParameter⁔(/*this*/ ref Time t, @string str) {
    if (len(str) == 0) {
        t.ΔTime = new time.Time();
        return default;
    }
    if (len(str) == 4 && str == "null"u8) {
        t.ΔTime = new time.Time();
        return default;
    }

    var (pt, err) = time.Parse(time.RFC3339, str);
    if (err != nil) {
        return err;
    }

    t.ΔTime = pt.Local();
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Time tʗp) {
    ref var t = ref heap(tʗp, out var Ꮡt);

    if (Ꮡt.IsZero()) {
        return (slice<byte>("null"u8), default);
    }
    var buf = new slice<byte>(0, len(time.RFC3339) + 2);
    buf = append(buf, (byte)'"');
    buf = t.ΔTime.UTC().AppendFormat(buf, time.RFC3339);
    buf = append(buf, (byte)'"');
    return (buf, default);
}

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ Time tʗp) {
    ref var t = ref heap(tʗp, out var Ꮡt);

    if (Ꮡt.IsZero()) {
        return cbor.Marshal(default);
    }

    return cbor.Marshal(t.ΔTime.UTC().Format(time.RFC3339));
}

internal static any ToUnstructured⁔(/*this*/ Time tʗp) {
    ref var t = ref heap(tʗp, out var Ꮡt);

    if (Ꮡt.IsZero()) {
        return default;
    }
    var buf = new slice<byte>(0, len(time.RFC3339));
    buf = t.ΔTime.UTC().AppendFormat(buf, time.RFC3339);
    return (@string)buf;
}

internal static slice<@string> OpenAPISchemaType⁔(/*this*/ Time _) { return ["string"]; }

internal static @string OpenAPISchemaFormat⁔(/*this*/ Time _) { return "date-time"; }

internal static (@string, error) MarshalQueryParameter⁔(/*this*/ Time tʗp) {
    ref var t = ref heap(tʗp, out var Ꮡt);

    if (Ꮡt.IsZero()) {
        return ("", default);
    }

    return (t.ΔTime.UTC().Format(time.RFC3339), default);
}

} // end v1_package
