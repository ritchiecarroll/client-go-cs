/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util.strategicpatch;

using os = os_package;
using sync = sync_package;
using openapi_v2 = github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using openapi = global::go.k8s.io.kube_openapi.pkg.util.proto_package;
using fs = global::go.io.fs_package;
using global::go.k8s.io.kube_openapi.pkg.util;
using proto = global::go.k8s.io.kube_openapi.pkg.util.proto_package;

partial class testing_package {

partial struct Fake {
    public @string Path;
    internal sync.Once once;
    internal ж<openapi_v2.Document> document;
    internal error err;
}

internal static (ж<openapi_v2.Document>, error) OpenAPISchema⁔(/*this*/ ж<Fake> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡonce.Do([GoFunc("(*Fake).OpenAPISchema.func1")] () => {
        var (_, err) = os.Stat(Ꮡf.Value.Path);
        if (err != nil) {
            Ꮡf.Value.err = err;
            return;
        }
        (var spec, err) = os.ReadFile(Ꮡf.Value.Path);
        if (err != nil) {
            Ꮡf.Value.err = err;
            return;
        }
        (Ꮡf.Value.document, Ꮡf.Value.err) = openapi_v2.ParseDocument(spec);
    });
    return (f.document, f.err);
}

internal static partial (openapi.Schema, error) getSchema(ж<Fake> f, @string model) {
    var (s, err) = f.OpenAPISchema();
    if (err != nil) {
        return (default, err);
    }
    (var m, err) = openapi.NewOpenAPIData(s);
    if (err != nil) {
        return (default, err);
    }
    return (m.LookupModel(model), default);
}

public static openapi.Schema GetSchemaOrDie(ж<Fake> f, @string model) {
    var (s, err) = getSchema(f, model);
    if (err != nil) {
        throw panic(err);
    }
    return s;
}

} // end testing_package
