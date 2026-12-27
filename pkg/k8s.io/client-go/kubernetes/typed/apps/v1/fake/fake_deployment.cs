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

partial struct fakeDeployments {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.apps.v1_package.Deployment>, ж<k8s.io.api.apps.v1_package.DeploymentList>, ж<k8s.io.client_go.applyconfigurations.apps.v1_package.DeploymentApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1_package.Deployment>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1_package.DeploymentList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1_package.DeploymentApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAppsV1> Fake;
}

internal static typedappsv1.DeploymentInterface newFakeDeployments(ж<FakeAppsV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("deployments");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("Deployment");
    return new fakeDeploymentsжDeploymentInterface(Ꮡ(new fakeDeployments(
        gentype.NewFakeClientWithListAndApply<ж<v1.Deployment>, ж<v1.DeploymentList>, ж<appsv1.DeploymentApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.Deployment>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.DeploymentList>>, gentype.namedObjectΔshapeDyn<ж<appsv1.DeploymentApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeDeployments.func1")] () => Ꮡ(new v1.Deployment()),
            [GoFunc("newFakeDeployments.func2")] () => Ꮡ(new v1.DeploymentList()),
            [GoFunc("newFakeDeployments.func3")] (ж<v1.DeploymentList> dst, ж<v1.DeploymentList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeDeployments.func4")] (ж<v1.DeploymentList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeDeployments.func5")] (ж<v1.DeploymentList> list, slice<ж<v1.Deployment>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

internal static (ж<autoscalingv1.Scale> result, error err) GetScale⁔(/*this*/ ref fakeDeployments c, context.Context ctx, @string deploymentName, metav1.GetOptions options) {
    error err = default;

    var emptyResult = Ꮡ(new autoscalingv1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewGetSubresourceActionWithOptions(evalᴛ1, evalᴛ2, "scale", deploymentName, options);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_GetActionImplᴠAction(evalᴛ3), new autoscalingv1.ScaleжObject(emptyResult));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<autoscalingv1.Scale>>(), err);
}

internal static (ж<autoscalingv1.Scale> result, error err) UpdateScale⁔(/*this*/ ref fakeDeployments c, context.Context ctx, @string deploymentName, ж<autoscalingv1.Scale> scale, metav1.UpdateOptions opts) {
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

internal static (ж<autoscalingv1.Scale> result, error err) ApplyScale⁔(/*this*/ ref fakeDeployments c, context.Context ctx, @string deploymentName, ж<applyconfigurationsautoscalingv1.ScaleApplyConfiguration> scale, metav1.ApplyOptions opts) {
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
    var evalᴛ4 = testing.NewPatchSubresourceActionWithOptions(evalᴛ1, evalᴛ2, deploymentName, types.ApplyPatchType, data, evalᴛ3, "scale");
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ4), new autoscalingv1.ScaleжObject(emptyResult));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<autoscalingv1.Scale>>(), err);
}

} // end fake_package
