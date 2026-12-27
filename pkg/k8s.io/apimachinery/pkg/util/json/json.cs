/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using json = encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using kjson = sigs.k8s.io.json_package;
using encoding;

partial class json_package {

public static ж<json.Encoder> NewEncoder(io.Writer w) {
    return json.NewEncoder(w);
}

public static (slice<byte>, error) Marshal(any v) {
    return json.Marshal(v);
}

internal static UntypedInt maxDepth => 10000;

public static error Unmarshal(slice<byte> data, any v) {
    return kjson.UnmarshalCaseSensitivePreserveInts(data, v);
}

public static error ConvertInterfaceNumbers(ж<any> Ꮡv, nint depth) {
    ref var v = ref Ꮡv.DerefOrNull();

    error err = default;
    switch ((v).type()) {
    case json.Number v2: {
        (v, err) = convertNumber(v2);
        break;
    }
    case map<@string, any> v2: {
        err = ConvertMapNumbers(v2, depth + 1);
        break;
    }
    case slice<any> v2: {
        err = ConvertSliceNumbers(v2, depth + 1);
        break;
    }}
    return err;
}

public static error ConvertMapNumbers(map<@string, any> m, nint depth) {
    if (depth > maxDepth) {
        return fmt.Errorf("exceeded max depth of %d"u8, (nint)(maxDepth));
    }

    error err = default;
    foreach (var (k, v) in m) {
        switch (v.type()) {
        case json.Number vΔ1: {
            (m[k], err) = convertNumber(vΔ1);
            break;
        }
        case map<@string, any> vΔ1: {
            err = ConvertMapNumbers(vΔ1, depth + 1);
            break;
        }
        case slice<any> vΔ1: {
            err = ConvertSliceNumbers(vΔ1, depth + 1);
            break;
        }}
        if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error ConvertSliceNumbers(slice<any> s, nint depth) {
    if (depth > maxDepth) {
        return fmt.Errorf("exceeded max depth of %d"u8, (nint)(maxDepth));
    }

    error err = default;
    foreach (var (i, v) in range(s)) {
        switch (v.type()) {
        case json.Number vΔ1: {
            (s[i], err) = convertNumber(vΔ1);
            break;
        }
        case map<@string, any> vΔ1: {
            err = ConvertMapNumbers(vΔ1, depth + 1);
            break;
        }
        case slice<any> vΔ1: {
            err = ConvertSliceNumbers(vΔ1, depth + 1);
            break;
        }}
        if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static (any, error) convertNumber(json.Number n) {
    var (i, err) = n.Int64(); if (err == nil) {
        return (i, default);
    }
    var (ᴛ1, ᴛ2) = n.Float64();
    return (ᴛ1, ᴛ2);
}

} // end json_package
