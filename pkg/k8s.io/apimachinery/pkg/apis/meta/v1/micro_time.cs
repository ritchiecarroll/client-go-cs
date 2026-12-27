/*
Copyright 2016 The Kubernetes Authors.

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

public static readonly @string RFC3339Micro = "2006-01-02T15:04:05.000000Z07:00"u8;

partial struct MicroTime {
    /*embed*/ public time_package.Time Time; /*`protobuf:"-"`*/
}

internal static void DeepCopyInto⁔(/*this*/ ref MicroTime t, ж<MicroTime> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = t;
}

public static MicroTime NewMicroTime(time.Time timeΔ1) {
    return new MicroTime(timeΔ1);
}

public static MicroTime DateMicro(nint year, time.Month month, nint day, nint hour, nint min, nint sec, nint nsec, ж<time.Location> loc) {
    return new MicroTime(time.Date(year, month, day, hour, min, sec, nsec, loc));
}

public static MicroTime NowMicro() {
    return new MicroTime(time.Now());
}

internal static bool IsZero⁔(/*this*/ ж<MicroTime> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    if (Ꮡt == nil) {
        return true;
    }
    return t.Time.IsZero();
}

internal static bool Before⁔(/*this*/ ж<MicroTime> Ꮡt, ж<MicroTime> Ꮡu) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var u = ref Ꮡu.DerefOrNull();

    if (Ꮡt != nil && Ꮡu != nil) {
        return t.Time.Before(u.Time);
    }
    return false;
}

internal static bool Equal⁔(/*this*/ ж<MicroTime> Ꮡt, ж<MicroTime> Ꮡu) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var u = ref Ꮡu.DerefOrNull();

    if (Ꮡt == nil && Ꮡu == nil) {
        return true;
    }
    if (Ꮡt != nil && Ꮡu != nil) {
        return t.Time.Equal(u.Time);
    }
    return false;
}

internal static bool BeforeTime⁔(/*this*/ ж<MicroTime> Ꮡt, ж<Time> Ꮡu) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var u = ref Ꮡu.DerefOrNull();

    if (Ꮡt != nil && Ꮡu != nil) {
        return t.Time.Before(u.ΔTime);
    }
    return false;
}

internal static bool EqualTime⁔(/*this*/ ж<MicroTime> Ꮡt, ж<Time> Ꮡu) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var u = ref Ꮡu.DerefOrNull();

    if (Ꮡt == nil && Ꮡu == nil) {
        return true;
    }
    if (Ꮡt != nil && Ꮡu != nil) {
        return t.Time.Equal(u.ΔTime);
    }
    return false;
}

public static MicroTime UnixMicro(int64 sec, int64 nsec) {
    return new MicroTime(time.Unix(sec, nsec));
}

internal static error UnmarshalJSON⁔(/*this*/ ref MicroTime t, slice<byte> b) {
    if (len(b) == 4 && ((sstring)b) == "null"u8) {
        t.Time = new time.Time();
        return default;
    }

    ref var str = ref heap(new @string(), out var Ꮡstr);
    var err = json.Unmarshal(b, Ꮡstr);
    if (err != nil) {
        return err;
    }

    (var pt, err) = time.Parse(RFC3339Micro, str);
    if (err != nil) {
        return err;
    }

    t.Time = pt.Local();
    return default;
}

internal static error UnmarshalCBOR⁔(/*this*/ ref MicroTime t, slice<byte> b) {
    ref var s = ref heap<ж<@string>>(out var Ꮡs);
    var errΔ1 = cbor.Unmarshal(b, Ꮡs); if (errΔ1 != nil) {
        return errΔ1;
    }
    if (s == nil) {
        t.Time = new time.Time();
        return default;
    }

    var (parsed, err) = time.Parse(RFC3339Micro, s.Value);
    if (err != nil) {
        return err;
    }

    t.Time = parsed.Local();
    return default;
}

internal static error UnmarshalQueryParameter⁔(/*this*/ ref MicroTime t, @string str) {
    if (len(str) == 0) {
        t.Time = new time.Time();
        return default;
    }
    if (len(str) == 4 && str == "null"u8) {
        t.Time = new time.Time();
        return default;
    }

    var (pt, err) = time.Parse(RFC3339Micro, str);
    if (err != nil) {
        return err;
    }

    t.Time = pt.Local();
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ MicroTime tʗp) {
    ref var t = ref heap(tʗp, out var Ꮡt);

    if (Ꮡt.IsZero()) {
        return (slice<byte>("null"u8), default);
    }

    return json.Marshal(t.Time.UTC().Format(RFC3339Micro));
}

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ MicroTime tʗp) {
    ref var t = ref heap(tʗp, out var Ꮡt);

    if (Ꮡt.IsZero()) {
        return cbor.Marshal(default);
    }
    return cbor.Marshal(t.Time.UTC().Format(RFC3339Micro));
}

internal static slice<@string> OpenAPISchemaType⁔(/*this*/ MicroTime _) { return ["string"]; }

internal static @string OpenAPISchemaFormat⁔(/*this*/ MicroTime _) { return "date-time"; }

internal static (@string, error) MarshalQueryParameter⁔(/*this*/ MicroTime tʗp) {
    ref var t = ref heap(tʗp, out var Ꮡt);

    if (Ꮡt.IsZero()) {
        return ("", default);
    }

    return (t.Time.UTC().Format(RFC3339Micro), default);
}

} // end v1_package
