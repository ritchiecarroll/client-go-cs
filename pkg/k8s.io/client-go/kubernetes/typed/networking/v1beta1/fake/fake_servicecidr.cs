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

namespace go.k8s.io.client_go.kubernetes.typed.networking.v1beta1;

using v1beta1 = global::go.k8s.io.api.networking.v1beta1_package;
using networkingv1beta1 = global::go.k8s.io.client_go.applyconfigurations.networking.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typednetworkingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeServiceCIDRs {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.networking.v1beta1_package.ServiceCIDR>, ж<k8s.io.api.networking.v1beta1_package.ServiceCIDRList>, ж<k8s.io.client_go.applyconfigurations.networking.v1beta1_package.ServiceCIDRApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.networking.v1beta1_package.ServiceCIDR>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.networking.v1beta1_package.ServiceCIDRList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.networking.v1beta1_package.ServiceCIDRApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeNetworkingV1beta1> Fake;
}

internal static typednetworkingv1beta1.ServiceCIDRInterface newFakeServiceCIDRs(ж<FakeNetworkingV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("servicecidrs");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("ServiceCIDR");
    return new fakeServiceCIDRsжServiceCIDRInterface(Ꮡ(new fakeServiceCIDRs(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.ServiceCIDR>, ж<v1beta1.ServiceCIDRList>, ж<networkingv1beta1.ServiceCIDRApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.ServiceCIDR>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.ServiceCIDRList>>, gentype.namedObjectΔshapeDyn<ж<networkingv1beta1.ServiceCIDRApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeServiceCIDRs.func1")] () => Ꮡ(new v1beta1.ServiceCIDR()),
            [GoFunc("newFakeServiceCIDRs.func2")] () => Ꮡ(new v1beta1.ServiceCIDRList()),
            [GoFunc("newFakeServiceCIDRs.func3")] (ж<v1beta1.ServiceCIDRList> dst, ж<v1beta1.ServiceCIDRList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeServiceCIDRs.func4")] (ж<v1beta1.ServiceCIDRList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeServiceCIDRs.func5")] (ж<v1beta1.ServiceCIDRList> list, slice<ж<v1beta1.ServiceCIDR>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
