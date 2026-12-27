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

namespace go.k8s.io.apimachinery.pkg.util.strategicpatch;

using os = os_package;
using sync = sync_package;
using spec3 = global::go.k8s.io.kube_openapi.pkg.spec3_package;
using fs = global::go.io.fs_package;
using global::go.k8s.io.kube_openapi.pkg;

partial class testing_package {

partial struct OpenAPIV3Getter {
    public @string Path;
    internal sync.Once once;
    internal slice<byte> bytes;
    internal spec3.OpenAPI openapiv3;
}

internal static slice<byte> SchemaBytesOrDie⁔(/*this*/ ж<OpenAPIV3Getter> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡonce.Do([GoFunc("(*OpenAPIV3Getter).SchemaBytesOrDie.func1")] () => {
        var (_, err) = os.Stat(Ꮡf.Value.Path);
        if (err != nil) {
            throw panic(err);
        }
        (var spec, err) = os.ReadFile(Ꮡf.Value.Path);
        if (err != nil) {
            throw panic(err);
        }
        Ꮡf.Value.bytes = spec;
    });
    return f.bytes;
}

internal static ж<spec3.OpenAPI> SchemaOrDie⁔(/*this*/ ж<OpenAPIV3Getter> Ꮡf) {
    Ꮡf.Ꮡonce.Do([GoFunc("(*OpenAPIV3Getter).SchemaOrDie.func1")] () => {
        var (_, err) = os.Stat(Ꮡf.Value.Path);
        if (err != nil) {
            throw panic(err);
        }
        (var spec, err) = os.ReadFile(Ꮡf.Value.Path);
        if (err != nil) {
            throw panic(err);
        }

        err = Ꮡf.Ꮡopenapiv3.UnmarshalJSON(spec);
        if (err != nil) {
            throw panic(err);
        }
    });
    return Ꮡf.Ꮡopenapiv3;
}

} // end testing_package
