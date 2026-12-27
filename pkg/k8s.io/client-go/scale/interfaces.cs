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

namespace go.k8s.io.client_go;

using context = context_package;
using autoscalingapi = global::go.k8s.io.api.autoscaling.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class scale_package {

partial interface ScalesGetter {
    ScaleInterface Scales(@string @namespace);
}

partial interface ScaleInterface {
    (ж<autoscalingapi.Scale>, error) Get(context.Context ctx, schema.GroupResource resource, @string name, metav1.GetOptions opts);
    (ж<autoscalingapi.Scale>, error) Update(context.Context ctx, schema.GroupResource resource, ж<autoscalingapi.Scale> scale, metav1.UpdateOptions opts);
    (ж<autoscalingapi.Scale>, error) Patch(context.Context ctx, schema.GroupVersionResource gvr, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts);
}

} // end scale_package
