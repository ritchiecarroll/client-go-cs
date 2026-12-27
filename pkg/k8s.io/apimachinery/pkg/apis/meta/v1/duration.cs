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
using encoding;

partial class v1_package {

partial struct Duration {
    /*embed*/ public time_package.Duration ΔDuration; /*`protobuf:"varint,1,opt,name=duration,casttype=time.Duration"`*/
}

internal static error UnmarshalJSON⁔(/*this*/ ref Duration d, slice<byte> b) {
    ref var str = ref heap(new @string(), out var Ꮡstr);
    var err = json.Unmarshal(b, Ꮡstr);
    if (err != nil) {
        return err;
    }

    (var pd, err) = time.ParseDuration(str);
    if (err != nil) {
        return err;
    }
    d.ΔDuration = pd;
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Duration d) {
    return json.Marshal(d.ΔDuration.String());
}

internal static any ToUnstructured⁔(/*this*/ Duration d) {
    return d.ΔDuration.String();
}

internal static slice<@string> OpenAPISchemaType⁔(/*this*/ Duration _) { return ["string"]; }

internal static @string OpenAPISchemaFormat⁔(/*this*/ Duration _) { return ""; }

} // end v1_package
