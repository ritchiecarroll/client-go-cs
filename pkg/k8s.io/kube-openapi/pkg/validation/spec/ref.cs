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
using jsonreference = github.com.go_openapi.jsonreference_package;
using @internal = global::go.k8s.io.kube_openapi.pkg.internal_package;
using encoding;
using github.com.go_openapi;
using global::go.k8s.io.kube_openapi.pkg;
using net;
using url = net.url_package;

partial class spec_package {

partial struct Refable {
    public Ref Ref;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Refable r) {
    return r.Ref.MarshalJSON();
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Refable> Ꮡr, slice<byte> d) {
    return json.Unmarshal(d, Ꮡr.ᏑRef);
}

partial struct Ref {
    /*embed*/ public github.com.go_openapi.jsonreference_package.Ref ΔRef;
}

internal static @string RemoteURI⁔(/*this*/ ref Ref r) {
    if (r.ΔRef.String() == ""u8) {
        return r.ΔRef.String();
    }

    var u = r.ΔRef.GetURL().Value;
    u.Fragment = "";
    return u.String();
}

internal static (ж<Ref>, error) Inherits⁔(/*this*/ ref Ref r, Ref child) {
    var (@ref, err) = r.ΔRef.Inherits(child.ΔRef);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new Ref(ΔRef: @ref.Value)), default);
}

public static (Ref, error) NewRef(@string refURI) {
    var (@ref, err) = jsonreference.New(refURI);
    if (err != nil) {
        return (new Ref(), err);
    }
    return (new Ref(ΔRef: @ref), default);
}

public static Ref MustCreateRef(@string refURI) {
    return new Ref(ΔRef: jsonreference.MustCreateRef(refURI));
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Ref r) {
    @string str = r.ΔRef.String();
    if (str == ""u8) {
        if (r.ΔRef.IsRoot()) {
            return (slice<byte>(@"{""$ref"":""""}"u8), default);
        }
        return (slice<byte>("{}"u8), default);
    }
    var v = new map<@string, any>{["$ref"] = str};
    return json.Marshal(v);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Ref> Ꮡr, slice<byte> d) {
    ref var v = ref heap<map<@string, any>>(out var Ꮡv);
    var err = json.Unmarshal(d, Ꮡv); if (err != nil) {
        return err;
    }
    return Ꮡr.fromMap(v);
}

internal static error fromMap⁔(/*this*/ ж<Ref> Ꮡr, map<@string, any> v) {
    return @internal.JSONRefFromMap(Ꮡr.ᏑΔRef, v);
}

} // end spec_package
