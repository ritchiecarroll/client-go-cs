/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.client_go.kubernetes.typed.apps.v1beta2;

using v1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using appsv1beta2 = global::go.k8s.io.client_go.applyconfigurations.apps.v1beta2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedappsv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeDeployments {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.apps.v1beta2_package.Deployment>, ж<k8s.io.api.apps.v1beta2_package.DeploymentList>, ж<k8s.io.client_go.applyconfigurations.apps.v1beta2_package.DeploymentApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1beta2_package.Deployment>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1beta2_package.DeploymentList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1beta2_package.DeploymentApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAppsV1beta2> Fake;
}

internal static typedappsv1beta2.DeploymentInterface newFakeDeployments(ж<FakeAppsV1beta2> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta2.SchemeGroupVersion.WithResource("deployments");
    var evalᴛ2 = v1beta2.SchemeGroupVersion.WithKind("Deployment");
    return new fakeDeploymentsжDeploymentInterface(Ꮡ(new fakeDeployments(
        gentype.NewFakeClientWithListAndApply<ж<v1beta2.Deployment>, ж<v1beta2.DeploymentList>, ж<appsv1beta2.DeploymentApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta2.Deployment>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta2.DeploymentList>>, gentype.namedObjectΔshapeDyn<ж<appsv1beta2.DeploymentApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeDeployments.func1")] () => Ꮡ(new v1beta2.Deployment()),
            [GoFunc("newFakeDeployments.func2")] () => Ꮡ(new v1beta2.DeploymentList()),
            [GoFunc("newFakeDeployments.func3")] (ж<v1beta2.DeploymentList> dst, ж<v1beta2.DeploymentList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeDeployments.func4")] (ж<v1beta2.DeploymentList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeDeployments.func5")] (ж<v1beta2.DeploymentList> list, slice<ж<v1beta2.Deployment>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
