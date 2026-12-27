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

namespace go.k8s.io.client_go;

using json = encoding.json_package;
using fmt = fmt_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using spec3 = global::go.k8s.io.kube_openapi.pkg.spec3_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using @internal = global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.validation;

partial class openapi_package {

public static (@internal.TypeConverter, error) NewTypeConverter(Client client, bool preserveUnknownFields) {
    var specΔ1 = new map<@string, ж<spec.Schema>>{};
    var (paths, err) = client.Paths();
    if (err != nil) {
        return (default, fmt.Errorf("failed to list paths: %w"u8, err));
    }
    foreach (var (_, gv) in paths) {
        var (s, errΔ1) = gv.Schema("application/json");
        if (errΔ1 != nil) {
            return (default, fmt.Errorf("failed to download schema: %w"u8, errΔ1));
        }
        ref var openapi = ref heap(new spec3.OpenAPI(), out var Ꮡopenapi);
        var errΔ2 = json.Unmarshal(s, Ꮡopenapi); if (errΔ2 != nil) {
            return (default, fmt.Errorf("failed to parse schema: %w"u8, errΔ2));
        }
        foreach (var (k, v) in openapi.Components.Schemas) {
            specΔ1[k] = v;
        }
    }
    return managedfields.NewTypeConverter(specΔ1, preserveUnknownFields);
}

} // end openapi_package
