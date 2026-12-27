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

namespace go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using lifecyclev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedlifecyclev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeEvictions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.lifecycle.v1alpha1_package.Eviction>, ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionList>, ж<k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package.EvictionApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.lifecycle.v1alpha1_package.Eviction>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package.EvictionApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeLifecycleV1alpha1> Fake;
}

internal static typedlifecyclev1alpha1.EvictionInterface newFakeEvictions(ж<FakeLifecycleV1alpha1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("evictions");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("Eviction");
    return new fakeEvictionsжEvictionInterface(Ꮡ(new fakeEvictions(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.Eviction>, ж<v1alpha1.EvictionList>, ж<lifecyclev1alpha1.EvictionApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.Eviction>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.EvictionList>>, gentype.namedObjectΔshapeDyn<ж<lifecyclev1alpha1.EvictionApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeEvictions.func1")] () => Ꮡ(new v1alpha1.Eviction()),
            [GoFunc("newFakeEvictions.func2")] () => Ꮡ(new v1alpha1.EvictionList()),
            [GoFunc("newFakeEvictions.func3")] (ж<v1alpha1.EvictionList> dst, ж<v1alpha1.EvictionList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeEvictions.func4")] (ж<v1alpha1.EvictionList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeEvictions.func5")] (ж<v1alpha1.EvictionList> list, slice<ж<v1alpha1.Eviction>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
