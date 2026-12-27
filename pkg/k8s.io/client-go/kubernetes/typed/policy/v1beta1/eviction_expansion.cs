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

namespace go.k8s.io.client_go.kubernetes.typed.policy;

using context = context_package;
using policy = global::go.k8s.io.api.policy.v1beta1_package;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;

partial class v1beta1_package {

partial interface EvictionExpansion {
    error Evict(context.Context ctx, ж<policy.Eviction> eviction);
}

internal static partial error Evict⁔(/*this*/ ref evictions c, context.Context ctx, ж<policy.Eviction> Ꮡeviction) {
    ref var eviction = ref Ꮡeviction.DerefOrNull();

    return c.Client.GetClient().Post().AbsPath("/api/v1").Namespace(eviction.Namespace).Resource("pods").Name(eviction.Name).SubResource("eviction").Body(Ꮡeviction.OrTypedNil()).Do(ctx).Error();
}

} // end v1beta1_package
