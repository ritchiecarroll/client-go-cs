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

partial struct fakeIngressClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.networking.v1beta1_package.IngressClass>, ж<k8s.io.api.networking.v1beta1_package.IngressClassList>, ж<k8s.io.client_go.applyconfigurations.networking.v1beta1_package.IngressClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.networking.v1beta1_package.IngressClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.networking.v1beta1_package.IngressClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.networking.v1beta1_package.IngressClassApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeNetworkingV1beta1> Fake;
}

internal static typednetworkingv1beta1.IngressClassInterface newFakeIngressClasses(ж<FakeNetworkingV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("ingressclasses");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("IngressClass");
    return new fakeIngressClassesжIngressClassInterface(Ꮡ(new fakeIngressClasses(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.IngressClass>, ж<v1beta1.IngressClassList>, ж<networkingv1beta1.IngressClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.IngressClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.IngressClassList>>, gentype.namedObjectΔshapeDyn<ж<networkingv1beta1.IngressClassApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeIngressClasses.func1")] () => Ꮡ(new v1beta1.IngressClass()),
            [GoFunc("newFakeIngressClasses.func2")] () => Ꮡ(new v1beta1.IngressClassList()),
            [GoFunc("newFakeIngressClasses.func3")] (ж<v1beta1.IngressClassList> dst, ж<v1beta1.IngressClassList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeIngressClasses.func4")] (ж<v1beta1.IngressClassList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeIngressClasses.func5")] (ж<v1beta1.IngressClassList> list, slice<ж<v1beta1.IngressClass>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
