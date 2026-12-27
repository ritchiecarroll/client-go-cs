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

using context = context_package;
using json = encoding.json_package;
using fmt = fmt_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedextensionsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using testing = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class fake_package {

partial struct fakeReplicaSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.extensions.v1beta1_package.ReplicaSet>, ж<k8s.io.api.extensions.v1beta1_package.ReplicaSetList>, ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.ReplicaSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.ReplicaSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.ReplicaSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.ReplicaSetApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeExtensionsV1beta1> Fake;
}

internal static typedextensionsv1beta1.ReplicaSetInterface newFakeReplicaSets(ж<FakeExtensionsV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("replicasets");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("ReplicaSet");
    return new fakeReplicaSetsжReplicaSetInterface(Ꮡ(new fakeReplicaSets(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.ReplicaSet>, ж<v1beta1.ReplicaSetList>, ж<extensionsv1beta1.ReplicaSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.ReplicaSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.ReplicaSetList>>, gentype.namedObjectΔshapeDyn<ж<extensionsv1beta1.ReplicaSetApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeReplicaSets.func1")] () => Ꮡ(new v1beta1.ReplicaSet()),
            [GoFunc("newFakeReplicaSets.func2")] () => Ꮡ(new v1beta1.ReplicaSetList()),
            [GoFunc("newFakeReplicaSets.func3")] (ж<v1beta1.ReplicaSetList> dst, ж<v1beta1.ReplicaSetList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeReplicaSets.func4")] (ж<v1beta1.ReplicaSetList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeReplicaSets.func5")] (ж<v1beta1.ReplicaSetList> list, slice<ж<v1beta1.ReplicaSet>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

internal static (ж<v1beta1.Scale> result, error err) GetScale⁔(/*this*/ ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, v1.GetOptions options) {
    error err = default;

    var emptyResult = Ꮡ(new v1beta1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewGetSubresourceActionWithOptions(evalᴛ1, evalᴛ2, "scale", replicaSetName, options);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_GetActionImplᴠAction(evalᴛ3), new v1beta1.ScaleжObject(emptyResult));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<v1beta1.Scale>>(), err);
}

internal static (ж<v1beta1.Scale> result, error err) UpdateScale⁔(/*this*/ ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, ж<v1beta1.Scale> scale, v1.UpdateOptions opts) {
    error err = default;

    var emptyResult = Ꮡ(new v1beta1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewUpdateSubresourceActionWithOptions(evalᴛ1, "scale", evalᴛ2, new v1beta1.ScaleжObject(scale), opts);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ3), new v1beta1.ScaleжObject(Ꮡ(new v1beta1.Scale())));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<v1beta1.Scale>>(), err);
}

internal static (ж<v1beta1.Scale> result, error err) ApplyScale⁔(/*this*/ ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, ж<extensionsv1beta1.ScaleApplyConfiguration> scale, v1.ApplyOptions opts) {
    error err = default;

    if (scale == nil) {
        return (default, fmt.Errorf("scale provided to ApplyScale must not be nil"u8));
    }
    (var data, err) = json.Marshal(scale.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    var emptyResult = Ꮡ(new v1beta1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = opts.ToPatchOptions();
    var evalᴛ4 = testing.NewPatchSubresourceActionWithOptions(evalᴛ1, evalᴛ2, replicaSetName, types.ApplyPatchType, data, evalᴛ3, "scale");
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ4), new v1beta1.ScaleжObject(emptyResult));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<v1beta1.Scale>>(), err);
}

} // end fake_package
