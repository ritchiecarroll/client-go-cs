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

namespace go.k8s.io.kube_openapi.pkg;

using jsonreference = github.com.go_openapi.jsonreference_package;
using jsonv2 = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package;
using github.com.go_openapi;
using jsonopts = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package;

partial class internal_package {

public static (slice<byte>, error) DeterministicMarshal(any @in) {
    return jsonv2.Marshal(@in, jsonv2.Deterministic(true));
}

public static error JSONRefFromMap(ж<jsonreference.Ref> ᏑjsonRef, map<@string, any> v) {
    ref var jsonRef = ref ᏑjsonRef.DerefOrNull();

    if (v == nil) {
        return default;
    }
    var (vv, ok) = v["$ref", ꟷ]; if (ok) {
        var (str, okΔ1) = vv._<@string>(ᐧ); if (okΔ1) {
            var (@ref, err) = jsonreference.New(str);
            if (err != nil) {
                return err;
            }
            jsonRef = @ref;
        }
    }
    return default;
}

public static map<@string, any> SanitizeExtensions(map<@string, any> e) {
    foreach (var (k, _) in e) {
        if (!IsExtensionKey(k)) {
            delete(e, k);
        }
    }
    if (len(e) == 0) {
        e = default;
    }
    return e;
}

public static bool IsExtensionKey(@string k) {
    return len(k) > 1 && (k[0] == 'x' || k[0] == 'X') && k[1] == '-';
}

} // end internal_package
