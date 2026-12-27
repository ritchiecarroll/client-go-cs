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

namespace go.k8s.io.client_go.kubernetes.typed.networking.v1;

using v1 = global::go.k8s.io.api.networking.v1_package;
using networkingv1 = global::go.k8s.io.client_go.applyconfigurations.networking.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typednetworkingv1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeIPAddresses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.networking.v1_package.IPAddress>, ж<k8s.io.api.networking.v1_package.IPAddressList>, ж<k8s.io.client_go.applyconfigurations.networking.v1_package.IPAddressApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.networking.v1_package.IPAddress>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.networking.v1_package.IPAddressList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.networking.v1_package.IPAddressApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeNetworkingV1> Fake;
}

internal static typednetworkingv1.IPAddressInterface newFakeIPAddresses(ж<FakeNetworkingV1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("ipaddresses");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("IPAddress");
    return new fakeIPAddressesжIPAddressInterface(Ꮡ(new fakeIPAddresses(
        gentype.NewFakeClientWithListAndApply<ж<v1.IPAddress>, ж<v1.IPAddressList>, ж<networkingv1.IPAddressApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.IPAddress>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.IPAddressList>>, gentype.namedObjectΔshapeDyn<ж<networkingv1.IPAddressApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeIPAddresses.func1")] () => Ꮡ(new v1.IPAddress()),
            [GoFunc("newFakeIPAddresses.func2")] () => Ꮡ(new v1.IPAddressList()),
            [GoFunc("newFakeIPAddresses.func3")] (ж<v1.IPAddressList> dst, ж<v1.IPAddressList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeIPAddresses.func4")] (ж<v1.IPAddressList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeIPAddresses.func5")] (ж<v1.IPAddressList> list, slice<ж<v1.IPAddress>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
