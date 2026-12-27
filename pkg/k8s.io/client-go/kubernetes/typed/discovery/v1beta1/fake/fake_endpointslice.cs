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

namespace go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1;

using v1beta1 = global::go.k8s.io.api.discovery.v1beta1_package;
using discoveryv1beta1 = global::go.k8s.io.client_go.applyconfigurations.discovery.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typeddiscoveryv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeEndpointSlices {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.discovery.v1beta1_package.EndpointSlice>, ж<k8s.io.api.discovery.v1beta1_package.EndpointSliceList>, ж<k8s.io.client_go.applyconfigurations.discovery.v1beta1_package.EndpointSliceApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.discovery.v1beta1_package.EndpointSlice>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.discovery.v1beta1_package.EndpointSliceList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.discovery.v1beta1_package.EndpointSliceApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeDiscoveryV1beta1> Fake;
}

internal static typeddiscoveryv1beta1.EndpointSliceInterface newFakeEndpointSlices(ж<FakeDiscoveryV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("endpointslices");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("EndpointSlice");
    return new fakeEndpointSlicesжEndpointSliceInterface(Ꮡ(new fakeEndpointSlices(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.EndpointSlice>, ж<v1beta1.EndpointSliceList>, ж<discoveryv1beta1.EndpointSliceApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.EndpointSlice>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.EndpointSliceList>>, gentype.namedObjectΔshapeDyn<ж<discoveryv1beta1.EndpointSliceApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeEndpointSlices.func1")] () => Ꮡ(new v1beta1.EndpointSlice()),
            [GoFunc("newFakeEndpointSlices.func2")] () => Ꮡ(new v1beta1.EndpointSliceList()),
            [GoFunc("newFakeEndpointSlices.func3")] (ж<v1beta1.EndpointSliceList> dst, ж<v1beta1.EndpointSliceList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeEndpointSlices.func4")] (ж<v1beta1.EndpointSliceList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeEndpointSlices.func5")] (ж<v1beta1.EndpointSliceList> list, slice<ж<v1beta1.EndpointSlice>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
