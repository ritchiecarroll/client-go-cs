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

namespace go.k8s.io.client_go.kubernetes.typed.core;

using context = context_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class v1_package {

partial interface NodeExpansion {
    (ж<v1.Node>, error) PatchStatus(context.Context ctx, @string nodeName, slice<byte> data);
}

internal static partial (ж<v1.Node>, error) PatchStatus⁔(/*this*/ ref nodes c, context.Context ctx, @string nodeName, slice<byte> data) {
    var result = Ꮡ(new v1.Node());
    var err = c.GetClient().Patch(types.StrategicMergePatchType).Resource("nodes").Name(nodeName).SubResource("status").Body(data).Do(ctx).Into(new v1.NodeжObject(result));
    return (result, err);
}

} // end v1_package
