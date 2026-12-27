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

namespace go.k8s.io.client_go.kubernetes.typed.apps.v1;

using context = context_package;
using json = encoding.json_package;
using fmt = fmt_package;
using v1 = global::go.k8s.io.api.apps.v1_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using appsv1 = global::go.k8s.io.client_go.applyconfigurations.apps.v1_package;
using applyconfigurationsautoscalingv1 = global::go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedappsv1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package;
using testing = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class fake_package {

partial struct fakeStatefulSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.apps.v1_package.StatefulSet>, ж<k8s.io.api.apps.v1_package.StatefulSetList>, ж<k8s.io.client_go.applyconfigurations.apps.v1_package.StatefulSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1_package.StatefulSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1_package.StatefulSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1_package.StatefulSetApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAppsV1> Fake;
}

internal static typedappsv1.StatefulSetInterface newFakeStatefulSets(ж<FakeAppsV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("statefulsets");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("StatefulSet");
    return new fakeStatefulSetsжStatefulSetInterface(Ꮡ(new fakeStatefulSets(
        gentype.NewFakeClientWithListAndApply<ж<v1.StatefulSet>, ж<v1.StatefulSetList>, ж<appsv1.StatefulSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.StatefulSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.StatefulSetList>>, gentype.namedObjectΔshapeDyn<ж<appsv1.StatefulSetApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeStatefulSets.func1")] () => Ꮡ(new v1.StatefulSet()),
            [GoFunc("newFakeStatefulSets.func2")] () => Ꮡ(new v1.StatefulSetList()),
            [GoFunc("newFakeStatefulSets.func3")] (ж<v1.StatefulSetList> dst, ж<v1.StatefulSetList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeStatefulSets.func4")] (ж<v1.StatefulSetList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeStatefulSets.func5")] (ж<v1.StatefulSetList> list, slice<ж<v1.StatefulSet>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

internal static (ж<autoscalingv1.Scale> result, error err) GetScale⁔(/*this*/ ref fakeStatefulSets c, context.Context ctx, @string statefulSetName, metav1.GetOptions options) {
    error err = default;

    var emptyResult = Ꮡ(new autoscalingv1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewGetSubresourceActionWithOptions(evalᴛ1, evalᴛ2, "scale", statefulSetName, options);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_GetActionImplᴠAction(evalᴛ3), new autoscalingv1.ScaleжObject(emptyResult));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<autoscalingv1.Scale>>(), err);
}

internal static (ж<autoscalingv1.Scale> result, error err) UpdateScale⁔(/*this*/ ref fakeStatefulSets c, context.Context ctx, @string statefulSetName, ж<autoscalingv1.Scale> scale, metav1.UpdateOptions opts) {
    error err = default;

    var emptyResult = Ꮡ(new autoscalingv1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewUpdateSubresourceActionWithOptions(evalᴛ1, "scale", evalᴛ2, new autoscalingv1.ScaleжObject(scale), opts);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ3), new autoscalingv1.ScaleжObject(Ꮡ(new autoscalingv1.Scale())));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<autoscalingv1.Scale>>(), err);
}

internal static (ж<autoscalingv1.Scale> result, error err) ApplyScale⁔(/*this*/ ref fakeStatefulSets c, context.Context ctx, @string statefulSetName, ж<applyconfigurationsautoscalingv1.ScaleApplyConfiguration> scale, metav1.ApplyOptions opts) {
    error err = default;

    if (scale == nil) {
        return (default, fmt.Errorf("scale provided to ApplyScale must not be nil"u8));
    }
    (var data, err) = json.Marshal(scale.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    var emptyResult = Ꮡ(new autoscalingv1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = opts.ToPatchOptions();
    var evalᴛ4 = testing.NewPatchSubresourceActionWithOptions(evalᴛ1, evalᴛ2, statefulSetName, types.ApplyPatchType, data, evalᴛ3, "scale");
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ4), new autoscalingv1.ScaleжObject(emptyResult));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<autoscalingv1.Scale>>(), err);
}

} // end fake_package
