// Copyright 2015 go-swagger maintainers
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//    http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.k8s.io.kube_openapi.pkg.validation;

using json = encoding.json_package;
using strings = strings_package;
using swag = github.com.go_openapi.swag_package;
using @internal = global::go.k8s.io.kube_openapi.pkg.internal_package;
using jsonv2 = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package;
using jsontext = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;
using encoding;
using github.com.go_openapi;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json;
using jsonopts = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package;

partial class spec_package {

partial struct Extensions /*map[@string, any]*/;

internal static void Add⁔(/*this*/ Extensions e, @string key, any value) {
    @string realKey = strings.ToLower(key);
    e[realKey] = value;
}

internal static (@string, bool) GetString⁔(/*this*/ Extensions e, @string key) {
    var (v, ok) = e[strings.ToLower(key), ꟷ]; if (ok) {
        var (str, okΔ1) = v._<@string>(ᐧ);
        return (str, okΔ1);
    }
    return ("", false);
}

internal static (bool, bool) GetBool⁔(/*this*/ Extensions e, @string key) {
    var (v, ok) = e[strings.ToLower(key), ꟷ]; if (ok) {
        var (str, okΔ1) = v._<bool>(ᐧ);
        return (str, okΔ1);
    }
    return (false, false);
}

internal static (slice<@string>, bool) GetStringSlice⁔(/*this*/ Extensions e, @string key) {
    var (v, ok) = e[strings.ToLower(key), ꟷ]; if (ok) {
        var (arr, isSlice) = v._<slice<any>>(ᐧ);
        if (!isSlice) {
            return (default, false);
        }
        slice<@string> strs = default;
        foreach (var (_, iface) in range(arr)) {
            var (str, isString) = iface._<@string>(ᐧ);
            if (!isString) {
                return (default, false);
            }
            strs = append(strs, str);
        }
        return (strs, ok);
    }
    return (default, false);
}

internal static error GetObject⁔(/*this*/ Extensions e, @string key, any @out) {
    var (v, ok) = e[strings.ToLower(key), ꟷ]; if (ok) {
        var (b, err) = json.Marshal(v);
        if (err != nil) {
            return err;
        }
        err = json.Unmarshal(b, @out);
        if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static map<@string, any> /*extra*/ sanitizeWithExtra⁔(/*this*/ Extensions e) {
    map<@string, any> extra = default;

    foreach (var (k, v) in e) {
        if (!@internal.IsExtensionKey(k)) {
            if (extra == nil) {
                extra = new map<@string, any>();
            }
            extra[k] = v;
            delete(e, k);
        }
    }
    return extra;
}

partial struct VendorExtensible {
    public Extensions Extensions;
}

internal static void AddExtension⁔(/*this*/ ref VendorExtensible v, @string key, any value) {
    if (value == nil) {
        return;
    }
    if (v.Extensions == nil) {
        v.Extensions = new map<@string, any>();
    }
    v.Extensions.Add(key, value);
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ VendorExtensible v) {
    var toser = new map<@string, any>();
    foreach (var (k, vΔ1) in v.Extensions) {
        @string lk = strings.ToLower(k);
        if (strings.HasPrefix(lk, "x-")) {
            toser[k] = vΔ1;
        }
    }
    return json.Marshal(toser);
}

internal static error UnmarshalJSON⁔(/*this*/ ref VendorExtensible v, slice<byte> data) {
    ref var d = ref heap<map<@string, any>>(out var Ꮡd);
    var err = json.Unmarshal(data, Ꮡd); if (err != nil) {
        return err;
    }
    foreach (var (k, vv) in d) {
        @string lk = strings.ToLower(k);
        if (strings.HasPrefix(lk, "x-")) {
            if (v.Extensions == nil) {
                v.Extensions = new map<@string, any>{};
            }
            v.Extensions[k] = vv;
        }
    }
    return default;
}

partial struct InfoProps {
    public @string Description; /*`json:"description,omitempty"`*/
    public @string Title; /*`json:"title,omitempty"`*/
    public @string TermsOfService; /*`json:"termsOfService,omitempty"`*/
    public ж<ContactInfo> Contact; /*`json:"contact,omitempty"`*/
    public ж<License> License; /*`json:"license,omitempty"`*/
    public @string Version; /*`json:"version,omitempty"`*/
}

partial struct Info {
    /*embed*/ public VendorExtensible VendorExtensible;
    /*embed*/ public InfoProps InfoProps;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Info i) {
    if (@internal.UseOptimizedJSONMarshaling) {
        return @internal.DeterministicMarshal(i);
    }
    var (b1, err) = json.Marshal(i.InfoProps);
    if (err != nil) {
        return (default, err);
    }
    (var b2, err) = json.Marshal(i.VendorExtensible);
    if (err != nil) {
        return (default, err);
    }
    return (swag.ConcatJSON(b1, b2), default);
}

internal partial struct MarshalJSONTo_xᴛ1 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public InfoProps InfoProps;
}

internal static error MarshalJSONTo⁔(/*this*/ Info i, ж<jsontext.Encoder> enc) {
    MarshalJSONTo_xᴛ1 x = new(nil);
    x.Extensions = i.Extensions;
    x.InfoProps = i.InfoProps;
    return jsonv2.MarshalEncode(enc, x);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Info> Ꮡi, slice<byte> data) {
    if (@internal.UseOptimizedJSONUnmarshaling) {
        return jsonv2.Unmarshal(data, Ꮡi.OrTypedNil());
    }

    var err = json.Unmarshal(data, Ꮡi.ᏑInfoProps); if (err != nil) {
        return err;
    }
    return json.Unmarshal(data, Ꮡi.ᏑVendorExtensible);
}

internal partial struct UnmarshalJSONFrom_xᴛ1 /*dyn*/ {
    public Extensions Extensions; /*`json:",inline"`*/
    /*embed*/ public InfoProps InfoProps;
}

internal static error UnmarshalJSONFrom⁔(/*this*/ ref Info i, ж<jsontext.Decoder> dec) {
    ref var x = ref heap(new UnmarshalJSONFrom_xᴛ1(), out var Ꮡx);
    var err = jsonv2.UnmarshalDecode(dec, Ꮡx); if (err != nil) {
        return err;
    }
    i.Extensions = @internal.SanitizeExtensions(x.Extensions);
    i.InfoProps = x.InfoProps;
    return default;
}

} // end spec_package
