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

using fmt = fmt_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go;

partial class openapitest_package {

partial struct FakeClient {
    public map<@string, openapi.GroupVersion> PathsMap;
    public error ForcedErr;
}

internal static openapi.Client _ᴛ1ʗ = new FakeClientжClient(Ꮡ(new FakeClient()));

public static ж<FakeClient> NewFakeClient() {
    return Ꮡ(new FakeClient(PathsMap: new map<@string, openapi.GroupVersion>()));
}

internal static (map<@string, openapi.GroupVersion>, error) Paths⁔(/*this*/ FakeClient f) {
    if (f.ForcedErr != nil) {
        return (default, f.ForcedErr);
    }
    return (f.PathsMap, default);
}

partial struct FakeGroupVersion {
    public slice<byte> GVSpec;
    public error ForcedErr;
}

internal static openapi.GroupVersion _ᴛ2ʗ = new FakeGroupVersionжGroupVersion(Ꮡ(new FakeGroupVersion()));

internal static (slice<byte>, error) Schema⁔(/*this*/ FakeGroupVersion f, @string contentType) {
    if (contentType != runtime.ContentTypeJSON) {
        return (default, fmt.Errorf("application/json is only content type supported: %s"u8, contentType));
    }
    if (f.ForcedErr != nil) {
        return (default, f.ForcedErr);
    }
    return (f.GVSpec, default);
}

internal static @string ServerRelativeURL⁔(/*this*/ FakeGroupVersion f) {
    throw panic("unimplemented");
}

} // end openapitest_package
