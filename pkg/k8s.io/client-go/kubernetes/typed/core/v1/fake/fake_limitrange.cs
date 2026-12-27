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

namespace go.k8s.io.client_go.kubernetes.typed.core.v1;

using v1 = global::go.k8s.io.api.core.v1_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcorev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeLimitRanges {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.core.v1_package.LimitRange>, ж<k8s.io.api.core.v1_package.LimitRangeList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.LimitRangeApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.LimitRange>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.LimitRangeList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.LimitRangeApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoreV1> Fake;
}

internal static typedcorev1.LimitRangeInterface newFakeLimitRanges(ж<FakeCoreV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("limitranges");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("LimitRange");
    return new fakeLimitRangesжLimitRangeInterface(Ꮡ(new fakeLimitRanges(
        gentype.NewFakeClientWithListAndApply<ж<v1.LimitRange>, ж<v1.LimitRangeList>, ж<corev1.LimitRangeApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.LimitRange>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.LimitRangeList>>, gentype.namedObjectΔshapeDyn<ж<corev1.LimitRangeApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeLimitRanges.func1")] () => Ꮡ(new v1.LimitRange()),
            [GoFunc("newFakeLimitRanges.func2")] () => Ꮡ(new v1.LimitRangeList()),
            [GoFunc("newFakeLimitRanges.func3")] (ж<v1.LimitRangeList> dst, ж<v1.LimitRangeList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeLimitRanges.func4")] (ж<v1.LimitRangeList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeLimitRanges.func5")] (ж<v1.LimitRangeList> list, slice<ж<v1.LimitRange>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
