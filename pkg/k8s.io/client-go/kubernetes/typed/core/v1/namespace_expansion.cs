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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class v1_package {

partial interface NamespaceExpansion {
    (ж<v1.Namespace>, error) ΔFinalize(context.Context ctx, ж<v1.Namespace> item, metav1.UpdateOptions opts);
}

internal static partial (ж<v1.Namespace> result, error err) ΔFinalize⁔(/*this*/ ref namespaces c, context.Context ctx, ж<v1.Namespace> Ꮡnamespace, metav1.UpdateOptions optsʗp) {
    ж<v1.Namespace> result = default;
    error err = default;
    ref var @namespace = ref Ꮡnamespace.DerefOrNull();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new v1.Namespace());
    err = c.GetClient().Put().Resource("namespaces").Name(@namespace.Name).VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).SubResource("finalize").Body(Ꮡnamespace.OrTypedNil()).Do(ctx).Into(new v1.NamespaceжObject(result));
    return (result, err);
}

} // end v1_package
