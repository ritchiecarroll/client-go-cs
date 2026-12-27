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
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class metadata_package {

partial interface Interface {
    Getter Resource(schema.GroupVersionResource resource);
}

partial interface ResourceInterface {
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions options, params ꓸꓸꓸstring subresourcesʗp);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions options, metav1.ListOptions listOptions);
    (ж<metav1.PartialObjectMetadata>, error) Get(context.Context ctx, @string name, metav1.GetOptions options, params ꓸꓸꓸstring subresourcesʗp);
    (ж<metav1.PartialObjectMetadataList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<metav1.PartialObjectMetadata>, error) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions options, params ꓸꓸꓸstring subresourcesʗp);
}

partial interface Getter :
    ResourceInterface
{
    ResourceInterface Namespace(@string _);
}

} // end metadata_package
