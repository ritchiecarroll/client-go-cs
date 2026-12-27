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

namespace go.k8s.io.client_go.kubernetes.typed.extensions;

using context = context_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using global::go.k8s.io.api.extensions;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial interface DeploymentExpansion {
    error Rollback(context.Context _Δp0, ж<v1beta1.DeploymentRollback> _Δp1, metav1.CreateOptions _Δp2);
}

internal static partial error Rollback⁔(/*this*/ ref deployments c, context.Context ctx, ж<v1beta1.DeploymentRollback> ᏑdeploymentRollback, metav1.CreateOptions optsʗp) {
    ref var deploymentRollback = ref ᏑdeploymentRollback.DerefOrNull();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    return c.GetClient().Post().Namespace(c.GetNamespace()).Resource("deployments").Name(deploymentRollback.Name).VersionedParams(new metav1.CreateOptionsжObject(Ꮡopts), scheme.ParameterCodec).SubResource("rollback").Body(ᏑdeploymentRollback.OrTypedNil()).Do(ctx).Error();
}

} // end v1beta1_package
