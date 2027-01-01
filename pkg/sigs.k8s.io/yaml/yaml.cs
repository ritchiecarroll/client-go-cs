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

namespace go.sigs.k8s.io;

using bytes = bytes_package;
using json = global::go.encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using reflect = reflect_package;
using strconv = strconv_package;
using yaml = global::go.go.yaml.@in.yaml.v2.yaml_package;
using encoding = encoding_package;
using global::go.encoding;
using global::go.go.yaml.@in.yaml.v2;
using ꓸꓸꓸJSONOpt = variadic<yaml_package.JSONOpt>;

partial class yaml_package {

public static (slice<byte>, error) Marshal(any obj) {
    var (jsonBytes, err) = json.Marshal(obj);
    if (err != nil) {
        return (default, fmt.Errorf("error marshaling into JSON: %w"u8, err));
    }

    return JSONToYAML(jsonBytes);
}

public delegate ж<json.Decoder> JSONOpt(ж<json.Decoder> _);

public static error Unmarshal(slice<byte> yamlBytes, any obj, params ꓸꓸꓸJSONOpt optsʗp) {
    var opts = optsʗp;

    return unmarshal(yamlBytes, obj, yaml.Unmarshal, opts.ꓸꓸꓸ);
}

public static error UnmarshalStrict(slice<byte> yamlBytes, any obj, params ꓸꓸꓸJSONOpt optsʗp) {
    var opts = optsʗp.slice();

    return unmarshal(yamlBytes, obj, yaml.UnmarshalStrict, append(opts, new JSONOpt(DisallowUnknownFields)).ꓸꓸꓸ);
}

internal static error unmarshal(slice<byte> yamlBytes, any obj, Func<slice<byte>, any, error> unmarshalFn, params ꓸꓸꓸJSONOpt optsʗp) {
    var opts = optsʗp;

    ref var jsonTarget = ref heap<reflect.Value>(reflect.ValueOf(obj), out var ᏑjsonTarget);

    var (jsonBytes, err) = yamlToJSONTarget(yamlBytes, ᏑjsonTarget, unmarshalFn);
    if (err != nil) {
        return fmt.Errorf("error converting YAML to JSON: %w"u8, err);
    }

    err = jsonUnmarshal(new bytes_ReaderжReader(bytes.NewReader(jsonBytes)), obj, opts.ꓸꓸꓸ);
    if (err != nil) {
        return fmt.Errorf("error unmarshaling JSON: %w"u8, err);
    }

    return default;
}

internal static error jsonUnmarshal(io.Reader reader, any objʗp, params ꓸꓸꓸJSONOpt optsʗp) {
    var opts = optsʗp.sslice();
    ref var obj = ref heap(objʗp, out var Ꮡobj);

    var d = json.NewDecoder(reader);
    foreach (var (_, opt) in range(opts)) {
        d = opt(d);
    }
    var err = d.Decode(Ꮡobj); if (err != nil) {
        return fmt.Errorf("while decoding JSON: %w"u8, err);
    }
    return default;
}

public static (slice<byte>, error) JSONToYAML(slice<byte> j) {
    ref var jsonObj = ref heap<any>(out var ᏑjsonObj);

    var err = yaml.Unmarshal(j, ᏑjsonObj);
    if (err != nil) {
        return (default, err);
    }

    (var yamlBytes, err) = yaml.Marshal(jsonObj);
    if (err != nil) {
        return (default, err);
    }

    return (yamlBytes, default);
}

public static partial (slice<byte>, error) YAMLToJSON(slice<byte> y) {
    return yamlToJSONTarget(y, nil, yaml.Unmarshal);
}

public static partial (slice<byte>, error) YAMLToJSONStrict(slice<byte> y) {
    return yamlToJSONTarget(y, nil, yaml.UnmarshalStrict);
}

internal static partial (slice<byte>, error) yamlToJSONTarget(slice<byte> yamlBytes, ж<reflect.Value> jsonTarget, Func<slice<byte>, any, error> unmarshalFn) {
    ref var yamlObj = ref heap<any>(out var ᏑyamlObj);
    var err = unmarshalFn(yamlBytes, ᏑyamlObj);
    if (err != nil) {
        return (default, err);
    }

    (var jsonObj, err) = convertToJSONableObject(yamlObj, jsonTarget);
    if (err != nil) {
        return (default, err);
    }

    (var jsonBytes, err) = json.Marshal(jsonObj);
    if (err != nil) {
        return (default, err);
    }
    return (jsonBytes, default);
}

internal static (any, error) convertToJSONableObject(any yamlObj, ж<reflect.Value> ᏑjsonTarget) {
    ref var jsonTarget = ref ᏑjsonTarget.DerefOrNull();

    error err = default;

    if (ᏑjsonTarget != nil) {
        ref var pointerValue = ref heap<reflect.Value>(out var ᏑpointerValue);
        (var jsonUnmarshaler, var textUnmarshaler, pointerValue) = indirect(jsonTarget, false);
        if (jsonUnmarshaler != nil || textUnmarshaler != nil) {
            ᏑjsonTarget = default; jsonTarget = ref ᏑjsonTarget.DerefOrNull();
        } else {
            ᏑjsonTarget = ᏑpointerValue; jsonTarget = ref ᏑjsonTarget.DerefOrNull();
        }
    }

    switch (yamlObj.type()) {
    case map<any, any> typedYAMLObj: {
        var strMap = new map<@string, any>();
        foreach (var (k, v) in typedYAMLObj) {
            @string keyString = default;
            switch (k.type()) {
            case @string typedKey: {
                keyString = typedKey;
                break;
            }
            case nint typedKey: {
                keyString = strconv.Itoa(typedKey);
                break;
            }
            case int64 typedKey: {
                keyString = strconv.FormatInt(typedKey, 10);
                break;
            }
            case float64 typedKey: {
                @string s = strconv.FormatFloat(typedKey, (byte)'g', -1, 32);
                switch (ᐧ) {
                case {} when s == "+Inf"u8: {
                    s = ".inf";
                    break;
                }
                case {} when s == "-Inf"u8: {
                    s = "-.inf";
                    break;
                }
                case {} when s == "NaN"u8: {
                    s = ".nan";
                    break;
                }}

                keyString = s;
                break;
            }
            case bool typedKey: {
                if (typedKey) {
                    keyString = "true";
                } else {
                    keyString = "false";
                }
                break;
            }
            default: {
                var typedKey = k;
                return (default, fmt.Errorf("unsupported map key of type: %s, key: %+#v, value: %+#v"u8,
                    reflect.TypeOf(k), k, v));
            }}

            if (ᏑjsonTarget != nil) {
                var t = jsonTarget;
                if (t.Kind() == reflect.Struct) {
                    var keyBytes = slice<byte>(keyString);
                    ж<field> f = default;
                    var fields = cachedTypeFields(t.Type());
                    foreach (var i in range(len(fields))) {
                        var ff = Ꮡ(fields, i);
                        if (bytes.Equal(ff.nameBytes, keyBytes)) {
                            f = ff;
                            break;
                        }
                        if (f == nil && ff.equalFold(ff.nameBytes, keyBytes)) {
                            f = ff;
                        }
                    }
                    if (f != nil) {
                        ref var jtf = ref heap<reflect.Value>(t.Field(f.index[0]), out var Ꮡjtf);
                        (strMap[keyString], err) = convertToJSONableObject(v, Ꮡjtf);
                        if (err != nil) {
                            return (default, err);
                        }
                        continue;
                    }
                } else if (t.Kind() == reflect.Map) {
                    ref var jtv = ref heap<reflect.Value>(reflect.Zero(t.Type().Elem()), out var Ꮡjtv);
                    (strMap[keyString], err) = convertToJSONableObject(v, Ꮡjtv);
                    if (err != nil) {
                        return (default, err);
                    }
                    continue;
                }
            }
            (strMap[keyString], err) = convertToJSONableObject(v, nil);
            if (err != nil) {
                return (default, err);
            }
        }
        return (strMap, default);
    }
    case slice<any> typedYAMLObj: {
        ж<reflect.Value> jsonSliceElemValue = default;
        if (ᏑjsonTarget != nil) {
            var t = jsonTarget;
            if (t.Kind() == reflect.Slice) {
                ref var ev = ref heap<reflect.Value>(reflect.Indirect(reflect.New(t.Type().Elem())), out var Ꮡev);
                jsonSliceElemValue = Ꮡev;
            }
        }

        var arr = new slice<any>(len(typedYAMLObj));
        foreach (var (i, v) in range(typedYAMLObj)) {
            (arr[i], err) = convertToJSONableObject(v, jsonSliceElemValue);
            if (err != nil) {
                return (default, err);
            }
        }
        return (arr, default);
    }
    default: {
        var typedYAMLObj = yamlObj;
        if (ᏑjsonTarget != nil && (jsonTarget).Kind() == reflect.String) {
            @string s = default;
            switch (typedYAMLObj.type()) {
            case nint typedVal: {
                s = strconv.FormatInt((int64)typedVal, 10);
                break;
            }
            case int64 typedVal: {
                s = strconv.FormatInt(typedVal, 10);
                break;
            }
            case float64 typedVal: {
                s = strconv.FormatFloat(typedVal, (byte)'g', -1, 32);
                break;
            }
            case uint64 typedVal: {
                s = strconv.FormatUint(typedVal, 10);
                break;
            }
            case bool typedVal: {
                if (typedVal) {
                    s = "true";
                } else {
                    s = "false";
                }
                break;
            }}
            if (len(s) > 0) {
                yamlObj = (any)(s);
            }
        }
        return (yamlObj, default);
    }}
}

public static yaml.MapSlice JSONObjectToYAMLObject(map<@string, any> j) {
    if (len(j) == 0) {
        return default;
    }
    var ret = new yaml.MapSlice(0, len(j));
    foreach (var (k, v) in j) {
        ret = append(ret, new yaml.MapItem(Key: k, Value: jsonToYAMLValue(v)));
    }
    return ret;
}

internal static any jsonToYAMLValue(any j) {
    switch (j.type()) {
    case map<@string, any> jΔ1: {
        if (jΔ1 == nil) {
            return (any)(default);
        }
        return JSONObjectToYAMLObject(jΔ1);
    }
    case slice<any> jΔ1: {
        if (jΔ1 == nil) {
            return (any)(default);
        }
        var ret = new slice<any>(len(jΔ1));
        foreach (var i in range(len(jΔ1))) {
            ret[i] = jsonToYAMLValue(jΔ1[i]);
        }
        return ret;
    }
    case float64 jΔ1: {
        var i64 = trunc<int64>(jΔ1); if (jΔ1 == (float64)i64) {
            nint i = (nint)i64; if (i64 == (int64)i) {
                return i;
            }
            return i64;
        }
        var ui64 = trunc<uint64>(jΔ1); if (jΔ1 == (float64)ui64) {
            return ui64;
        }
        return jΔ1;
    }
    case int64 jΔ1: {
        {
            nint i = (nint)jΔ1; if (jΔ1 == (int64)i) {
                return i;
            }
        }
        return jΔ1;
    }}
    return j;
}

public static ж<json.Decoder> DisallowUnknownFields(ж<json.Decoder> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    d.DisallowUnknownFields();
    return Ꮡd;
}

} // end yaml_package
