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

namespace go.k8s.io.client_go.openapi;

using embed = embed_package;
using errors = errors_package;
using fs = global::go.io.fs_package;
using os = os_package;
using strings = strings_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using global::go.io;
using global::go.k8s.io.client_go;

partial class openapitest_package {

internal static embed.FS embedded = global::go.embed_package.ΔEmbedFS(typeof(openapitest_package).Assembly, "go.embed/k8s.io/client-go/openapi/openapitest/", ["testdata/", "testdata/api__v1_openapi.json", "testdata/apis__apps__v1_openapi.json", "testdata/apis__batch__v1_openapi.json", "testdata/apis__discovery.k8s.io__v1_openapi.json", "testdata/apis__networking.k8s.io__v1alpha1_openapi.json"]);

public static openapi.Client NewFileClient(@string path) {
    return new fileClientжClient(Ꮡ(new fileClient(f: os.DirFS(path))));
}

public static openapi.Client NewEmbeddedFileClient() {
    var (f, err) = fs.Sub(new embed_FSᴠFS(embedded), "testdata");
    if (err != nil) {
        throw panic(err);
    }
    return new fileClientжClient(Ꮡ(new fileClient(f: f)));
}

partial struct fileClient {
    internal fs.FS f;
}

internal static openapi.Client _ᴛ3ʗ = new fileClientжClient(Ꮡ(new fileClient()));

internal static (map<@string, openapi.GroupVersion>, error) Paths⁔(/*this*/ ref fileClient f) {
    var paths = new map<@string, openapi.GroupVersion>{};
    var (entries, err) = fs.ReadDir(f.f, ".");
    if (err != nil) {
        return (default, err);
    }
    foreach (var (_, e) in range(entries)) {
        @string path = strings.ReplaceAll(strings.TrimSuffix(e.Name(), "_openapi.json"), "__", "/");
        var evalᴛ1 = e.Name();
        paths[path] = new fileGroupVersionжGroupVersion(Ꮡ(new fileGroupVersion(f: f.f, filename: evalᴛ1)));
    }
    return (paths, default);
}

partial struct fileGroupVersion {
    internal fs.FS f;
    internal @string filename;
}

internal static openapi.GroupVersion _ᴛ4ʗ = new fileGroupVersionжGroupVersion(Ꮡ(new fileGroupVersion()));

internal static (slice<byte>, error) Schema⁔(/*this*/ ref fileGroupVersion f, @string contentType) {
    if (contentType != "application/json"u8) {
        return (default, errors.New("openapitest only supports 'application/json' contentType"));
    }
    return fs.ReadFile(f.f, f.filename);
}

internal static @string ServerRelativeURL⁔(/*this*/ ref fileGroupVersion f) {
    return f.filename;
}

} // end openapitest_package
