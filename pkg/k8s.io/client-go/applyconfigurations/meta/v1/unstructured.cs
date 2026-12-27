/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.applyconfigurations.meta;

using fmt = fmt_package;
using sync = sync_package;
using time = time_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using proto = global::go.k8s.io.kube_openapi.pkg.util.proto_package;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.kube_openapi.pkg.util;
using openapi_v2 = github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;

partial class v1_package {

internal static time.Duration openAPISchemaTTL => /* time.Minute */ 60000000000;

partial interface UnstructuredExtractor {
    (ж<unstructured.Unstructured>, error) Extract(ж<unstructured.Unstructured> @object, @string fieldManager);
    (ж<unstructured.Unstructured>, error) ExtractStatus(ж<unstructured.Unstructured> @object, @string fieldManager);
}

partial struct gvkParserCache {
    internal discovery.DiscoveryInterface discoveryClient;
    internal sync.Mutex mu;
    internal ж<managedfields.GvkParser> gvkParser;
    internal time.Time lastChecked;
}

internal static partial (ж<managedfields.GvkParser>, error) regenerateGVKParser(discovery.DiscoveryInterface dc) {
    var (doc, err) = dc.OpenAPISchema();
    if (err != nil) {
        return (default, err);
    }

    (var models, err) = proto.NewOpenAPIData(doc);
    if (err != nil) {
        return (default, err);
    }

    return managedfields.NewGVKParser(models, false);
}

internal static (ж<typed.ParseableType>, error) objectTypeForGVK⁔(/*this*/ ж<gvkParserCache> Ꮡc, schema.GroupVersionKind gvk) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    if (time.Since(c.lastChecked) > openAPISchemaTTL) {
        c.lastChecked = time.Now();
        var (parser, err) = regenerateGVKParser(c.discoveryClient);
        if (err != nil) {
            return (default, err);
        }
        c.gvkParser = parser;
    }
    return (c.gvkParser.Type(gvk), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

partial struct extractor {
    internal ж<gvkParserCache> cache;
}

public static (UnstructuredExtractor, error) NewUnstructuredExtractor(discovery.DiscoveryInterface dc) {
    var (parser, err) = regenerateGVKParser(dc);
    if (err != nil) {
        return (default, fmt.Errorf("failed generating initial GVK Parser: %v"u8, err));
    }
    return (new extractorжUnstructuredExtractor(Ꮡ(new extractor(
        cache: Ꮡ(new gvkParserCache(
            gvkParser: parser,
            discoveryClient: dc
        ))
    ))), default);
}

internal static partial (ж<unstructured.Unstructured>, error) Extract⁔(/*this*/ ref extractor e, ж<unstructured.Unstructured> @object, @string fieldManager) {
    return e.extractUnstructured(@object, fieldManager, "");
}

internal static partial (ж<unstructured.Unstructured>, error) ExtractStatus⁔(/*this*/ ref extractor e, ж<unstructured.Unstructured> @object, @string fieldManager) {
    return e.extractUnstructured(@object, fieldManager, "status");
}

internal static partial (ж<unstructured.Unstructured>, error) extractUnstructured⁔(/*this*/ ref extractor e, ж<unstructured.Unstructured> Ꮡobject, @string fieldManager, @string subresource) {
    ref var @object = ref Ꮡobject.DerefOrNull();

    var gvk = Ꮡobject.GetObjectKind().GroupVersionKind();
    var (objectType, err) = e.cache.objectTypeForGVK(gvk);
    if (err != nil) {
        return (default, fmt.Errorf("failed to fetch the objectType: %v"u8, err));
    }
    var result = Ꮡ(new unstructured.Unstructured());
    err = managedfields.ExtractInto(new unstructured.Unstructuredжruntime_Object(Ꮡobject), objectType.Value, fieldManager, result.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, fmt.Errorf("failed calling ExtractInto for unstructured: %v"u8, err));
    }
    result.SetName(@object.GetName());
    result.SetNamespace(@object.GetNamespace());
    result.SetKind(@object.GetKind());
    result.SetAPIVersion(@object.GetAPIVersion());
    return (result, default);
}

} // end v1_package
