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

namespace go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1;

using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedextensionsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeIngresses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.extensions.v1beta1_package.Ingress>, ж<k8s.io.api.extensions.v1beta1_package.IngressList>, ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.IngressApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.Ingress>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.IngressList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.IngressApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeExtensionsV1beta1> Fake;
}

internal static typedextensionsv1beta1.IngressInterface newFakeIngresses(ж<FakeExtensionsV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("ingresses");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("Ingress");
    return new fakeIngressesжIngressInterface(Ꮡ(new fakeIngresses(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.Ingress>, ж<v1beta1.IngressList>, ж<extensionsv1beta1.IngressApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.Ingress>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.IngressList>>, gentype.namedObjectΔshapeDyn<ж<extensionsv1beta1.IngressApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeIngresses.func1")] () => Ꮡ(new v1beta1.Ingress()),
            [GoFunc("newFakeIngresses.func2")] () => Ꮡ(new v1beta1.IngressList()),
            [GoFunc("newFakeIngresses.func3")] (ж<v1beta1.IngressList> dst, ж<v1beta1.IngressList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeIngresses.func4")] (ж<v1beta1.IngressList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeIngresses.func5")] (ж<v1beta1.IngressList> list, slice<ж<v1beta1.Ingress>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
