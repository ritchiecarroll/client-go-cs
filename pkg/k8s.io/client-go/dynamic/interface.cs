/*
Copyright 2016 The Kubernetes Authors.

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

using context = context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class dynamic_package {

partial interface Interface {
    NamespaceableResourceInterface Resource(schema.GroupVersionResource resource);
}

partial interface ResourceInterface {
    (ж<unstructured.Unstructured>, error) Create(context.Context ctx, ж<unstructured.Unstructured> obj, metav1.CreateOptions options, params ꓸꓸꓸstring subresourcesʗp);
    (ж<unstructured.Unstructured>, error) Update(context.Context ctx, ж<unstructured.Unstructured> obj, metav1.UpdateOptions options, params ꓸꓸꓸstring subresourcesʗp);
    (ж<unstructured.Unstructured>, error) UpdateStatus(context.Context ctx, ж<unstructured.Unstructured> obj, metav1.UpdateOptions options);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions options, params ꓸꓸꓸstring subresourcesʗp);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions options, metav1.ListOptions listOptions);
    (ж<unstructured.Unstructured>, error) Get(context.Context ctx, @string name, metav1.GetOptions options, params ꓸꓸꓸstring subresourcesʗp);
    (ж<unstructured.UnstructuredList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<unstructured.Unstructured>, error) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions options, params ꓸꓸꓸstring subresourcesʗp);
    (ж<unstructured.Unstructured>, error) Apply(context.Context ctx, @string name, ж<unstructured.Unstructured> obj, metav1.ApplyOptions options, params ꓸꓸꓸstring subresourcesʗp);
    (ж<unstructured.Unstructured>, error) ApplyStatus(context.Context ctx, @string name, ж<unstructured.Unstructured> obj, metav1.ApplyOptions options);
}

partial interface NamespaceableResourceInterface :
    ResourceInterface
{
    ResourceInterface Namespace(@string _);
}

public delegate @string APIPathResolverFunc(schema.GroupVersionKind kind);

public static @string LegacyAPIPathResolverFunc(schema.GroupVersionKind kind) {
    if (len(kind.Group) == 0) {
        return "/api";
    }
    return "/apis";
}

} // end dynamic_package
