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
using sort = sort_package;
using strings = strings_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using spec3 = global::go.k8s.io.kube_openapi.pkg.spec3_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.kube_openapi.pkg;

partial class openapi3_package {

partial interface Root {
    (slice<schema.GroupVersion>, error) GroupVersions();
    (ж<spec3.OpenAPI>, error) GVSpec(schema.GroupVersion gv);
    (map<@string, any>, error) GVSpecAsMap(schema.GroupVersion gv);
}

partial struct root {
    internal openapi.Client client;
}

internal static Root _ᴛ1ʗ = new rootжRoot(Ꮡ(new root()));

public static Root NewRoot(openapi.Client client) {
    return new rootжRoot(Ꮡ(new root(client: client)));
}

internal static (slice<schema.GroupVersion>, error) GroupVersions⁔(/*this*/ ref root r) {
    var (paths, err) = r.client.Paths();
    if (err != nil) {
        return (default, err);
    }
    var gvs = new slice<schema.GroupVersion>(0, len(paths));
    foreach (var (gvAPIPath, _) in paths) {
        var (gv, errΔ1) = pathToGroupVersion(gvAPIPath);
        if (errΔ1 != nil) {
            continue;
        }
        gvs = append(gvs, gv);
    }
    var gvsʗ1 = gvs;
    sort.Slice(gvs, [GoFunc("(*root).GroupVersions.func1")] (nint i, nint j) => gvsʗ1[i].String() < gvsʗ1[j].String());
    return (gvs, default);
}

internal static (ж<spec3.OpenAPI>, error) GVSpec⁔(/*this*/ ref root r, schema.GroupVersion gv) {
    var (openAPISchemaBytes, err) = r.retrieveGVBytes(gv);
    if (err != nil) {
        return (default, err);
    }
    ref var parsedV3Schema = ref heap(new spec3.OpenAPI(), out var ᏑparsedV3Schema);
    err = json.Unmarshal(openAPISchemaBytes, ᏑparsedV3Schema);
    return (ᏑparsedV3Schema, err);
}

internal static (map<@string, any>, error) GVSpecAsMap⁔(/*this*/ ref root r, schema.GroupVersion gv) {
    var (gvOpenAPIBytes, err) = r.retrieveGVBytes(gv);
    if (err != nil) {
        return (default, err);
    }
    ref var gvMap = ref heap<map<@string, any>>(out var ᏑgvMap);
    err = json.Unmarshal(gvOpenAPIBytes, ᏑgvMap);
    return (gvMap, err);
}

internal static partial (slice<byte>, error) retrieveGVBytes⁔(/*this*/ ref root r, schema.GroupVersion gv) {
    var (paths, err) = r.client.Paths();
    if (err != nil) {
        return (default, err);
    }
    @string apiPath = gvToAPIPath(gv);
    var (gvOpenAPI, found) = paths[apiPath, ꟷ];
    if (!found) {
        return (default, new GroupVersionNotFoundErrorжerror(Ꮡ(new GroupVersionNotFoundError(gv: gv))));
    }
    return gvOpenAPI.Schema(runtime.ContentTypeJSON);
}

internal static @string gvToAPIPath(schema.GroupVersion gv) {
    @string resourcePath = default;
    if (len(gv.Group) == 0) {
        resourcePath = fmt.Sprintf("api/%s"u8, gv.Version);
    } else {
        resourcePath = fmt.Sprintf("apis/%s/%s"u8, gv.Group, gv.Version);
    }
    return resourcePath;
}

internal static (schema.GroupVersion, error) pathToGroupVersion(@string path) {
    schema.GroupVersion gv = default;
    var parts = strings.Split(path, "/");
    if (len(parts) < 2) {
        return (gv, fmt.Errorf("Unable to parse api relative path: %s"u8, path));
    }
    @string apiPrefix = parts[0];
    if (apiPrefix == "apis"u8) {
        if (len(parts) < 3) {
            return (gv, fmt.Errorf("Group without Version not allowed"u8));
        }
        gv.Group = parts[1];
        gv.Version = parts[2];
    } else if (apiPrefix == "api"u8) {
        gv.Version = parts[1];
    } else {
        return (gv, fmt.Errorf("Unable to parse api relative path: %s"u8, path));
    }
    return (gv, default);
}

partial struct GroupVersionNotFoundError {
    internal schema.GroupVersion gv;
}

internal static @string Error⁔(/*this*/ ref GroupVersionNotFoundError r) {
    return fmt.Sprintf("GroupVersion (%v) not found as OpenAPI V3 path"u8, r.gv);
}

} // end openapi3_package
