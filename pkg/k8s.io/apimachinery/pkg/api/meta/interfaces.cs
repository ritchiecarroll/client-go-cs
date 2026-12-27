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

global using List = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListInterface;
global using Type = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Type;

namespace go.k8s.io.apimachinery.pkg.api;

using context = context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using ꓸꓸꓸstring = variadic<@string>;

partial class meta_package {

partial interface ListMetaAccessor {
    List GetListMeta();
}

partial interface MetadataAccessor :
    runtime.ResourceVersioner,
    runtime.Namer
{
    (@string, error) APIVersion(runtime.Object obj);
    error SetAPIVersion(runtime.Object obj, @string version);
    (@string, error) Kind(runtime.Object obj);
    error SetKind(runtime.Object obj, @string kind);
    error SetNamespace(runtime.Object obj, @string @namespace);
    error SetName(runtime.Object obj, @string name);
    (@string, error) GenerateName(runtime.Object obj);
    error SetGenerateName(runtime.Object obj, @string name);
    (types.UID, error) UID(runtime.Object obj);
    error SetUID(runtime.Object obj, types.UID uid);
    (@string, error) SelfLink(runtime.Object obj);
    error SetSelfLink(runtime.Object obj, @string selfLink);
    (map<@string, @string>, error) Labels(runtime.Object obj);
    error SetLabels(runtime.Object obj, map<@string, @string> labels);
    (map<@string, @string>, error) Annotations(runtime.Object obj);
    error SetAnnotations(runtime.Object obj, map<@string, @string> annotations);
    (@string, error) Continue(runtime.Object obj);
    error SetContinue(runtime.Object obj, @string c);
}

partial struct RESTScopeName /*@string*/;

public static readonly RESTScopeName RESTScopeNameNamespace = "namespace"u8;
public static readonly RESTScopeName RESTScopeNameRoot = "root"u8;

partial interface RESTScope {
    RESTScopeName Name();
}

partial struct RESTMapping {
    public schema.GroupVersionResource Resource;
    public schema.GroupVersionKind GroupVersionKind;
    public RESTScope Scope;
}

partial interface RESTMapper {
    (schema.GroupVersionKind, error) KindFor(schema.GroupVersionResource resource);
    (slice<schema.GroupVersionKind>, error) KindsFor(schema.GroupVersionResource resource);
    (schema.GroupVersionResource, error) ResourceFor(schema.GroupVersionResource input);
    (slice<schema.GroupVersionResource>, error) ResourcesFor(schema.GroupVersionResource input);
    (ж<RESTMapping>, error) RESTMapping(schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp);
    (slice<ж<RESTMapping>>, error) RESTMappings(schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp);
    (@string singular, error err) ResourceSingularizer(@string resource);
}

partial interface RESTMapperWithContext {
    (schema.GroupVersionKind, error) KindForWithContext(context.Context ctx, schema.GroupVersionResource resource);
    (slice<schema.GroupVersionKind>, error) KindsForWithContext(context.Context ctx, schema.GroupVersionResource resource);
    (schema.GroupVersionResource, error) ResourceForWithContext(context.Context ctx, schema.GroupVersionResource input);
    (slice<schema.GroupVersionResource>, error) ResourcesForWithContext(context.Context ctx, schema.GroupVersionResource input);
    (ж<RESTMapping>, error) RESTMappingWithContext(context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp);
    (slice<ж<RESTMapping>>, error) RESTMappingsWithContext(context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp);
    (@string singular, error err) ResourceSingularizerWithContext(context.Context ctx, @string resource);
}

public static RESTMapperWithContext ToRESTMapperWithContext(RESTMapper m) {
    if (m == nil) {
        return default;
    }
    var (mΔ1, ok) = m._<RESTMapperWithContext>(ᐧ); if (ok) {
        return mΔ1;
    }
    return new restMapperWrapperжRESTMapperWithContext(Ꮡ(new restMapperWrapper(
        @delegate: m
    )));
}

partial struct restMapperWrapper {
    internal RESTMapper @delegate;
}

internal static partial (schema.GroupVersionKind, error) KindForWithContext⁔(/*this*/ ref restMapperWrapper m, context.Context ctx, schema.GroupVersionResource resource) {
    return m.@delegate.KindFor(resource);
}
internal static partial (slice<schema.GroupVersionKind>, error) KindsForWithContext⁔(/*this*/ ref restMapperWrapper m, context.Context ctx, schema.GroupVersionResource resource) {
    return m.@delegate.KindsFor(resource);
}
internal static partial (schema.GroupVersionResource, error) ResourceForWithContext⁔(/*this*/ ref restMapperWrapper m, context.Context ctx, schema.GroupVersionResource input) {
    return m.@delegate.ResourceFor(input);
}
internal static partial (slice<schema.GroupVersionResource>, error) ResourcesForWithContext⁔(/*this*/ ref restMapperWrapper m, context.Context ctx, schema.GroupVersionResource input) {
    return m.@delegate.ResourcesFor(input);
}
internal static partial (ж<RESTMapping>, error) RESTMappingWithContext⁔(/*this*/ ref restMapperWrapper m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return m.@delegate.RESTMapping(gk, versions.ꓸꓸꓸ);
}
internal static partial (slice<ж<RESTMapping>>, error) RESTMappingsWithContext⁔(/*this*/ ref restMapperWrapper m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return m.@delegate.RESTMappings(gk, versions.ꓸꓸꓸ);
}
internal static partial (@string singular, error err) ResourceSingularizerWithContext⁔(/*this*/ ref restMapperWrapper m, context.Context ctx, @string resource) {
    return m.@delegate.ResourceSingularizer(resource);
}

partial interface ResettableRESTMapper :
    RESTMapper
{
    void Reset();
}

partial interface ResettableRESTMapperWithContext :
    RESTMapperWithContext
{
    void ResetWithContext(context.Context ctx);
}

public static ResettableRESTMapperWithContext ToResettableRESTMapperWithContext(ResettableRESTMapper m) {
    if (m == nil) {
        return default;
    }
    var (mΔ1, ok) = m._<ResettableRESTMapperWithContext>(ᐧ); if (ok) {
        return mΔ1;
    }
    return new resettableRESTMapperWrapperжResettableRESTMapperWithContext(Ꮡ(new resettableRESTMapperWrapper(
        RESTMapperWithContext: ToRESTMapperWithContext(m),
        @delegate: m
    )));
}

partial struct resettableRESTMapperWrapper {
    /*embed*/ public RESTMapperWithContext RESTMapperWithContext;
    internal ResettableRESTMapper @delegate;
}

internal static partial void ResetWithContext⁔(/*this*/ ref resettableRESTMapperWrapper m, context.Context ctx) {
    m.@delegate.Reset();
}

} // end meta_package
