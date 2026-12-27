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

namespace go.k8s.io.client_go.kubernetes.typed.apps;

using context = context_package;
using fmt = fmt_package;
using appsv1 = global::go.k8s.io.api.apps.v1_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsappsv1 = global::go.k8s.io.client_go.applyconfigurations.apps.v1_package;
using applyconfigurationsautoscalingv1 = global::go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using apply = global::go.k8s.io.client_go.util.apply_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface DeploymentsGetter {
    DeploymentInterface Deployments(@string @namespace);
}

partial interface DeploymentInterface {
    (ж<appsv1.Deployment>, error) Create(context.Context ctx, ж<appsv1.Deployment> deployment, metav1.CreateOptions opts);
    (ж<appsv1.Deployment>, error) Update(context.Context ctx, ж<appsv1.Deployment> deployment, metav1.UpdateOptions opts);
    (ж<appsv1.Deployment>, error) UpdateStatus(context.Context ctx, ж<appsv1.Deployment> deployment, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<appsv1.Deployment>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<appsv1.DeploymentList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<appsv1.Deployment> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<appsv1.Deployment> result, error err) Apply(context.Context ctx, ж<applyconfigurationsappsv1.DeploymentApplyConfiguration> deployment, metav1.ApplyOptions opts);
    (ж<appsv1.Deployment> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsappsv1.DeploymentApplyConfiguration> deployment, metav1.ApplyOptions opts);
    (ж<autoscalingv1.Scale>, error) GetScale(context.Context ctx, @string deploymentName, metav1.GetOptions options);
    (ж<autoscalingv1.Scale>, error) UpdateScale(context.Context ctx, @string deploymentName, ж<autoscalingv1.Scale> scale, metav1.UpdateOptions opts);
    (ж<autoscalingv1.Scale>, error) ApplyScale(context.Context ctx, @string deploymentName, ж<applyconfigurationsautoscalingv1.ScaleApplyConfiguration> scale, metav1.ApplyOptions opts);
}

partial struct deployments {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.apps.v1_package.Deployment>, ж<k8s.io.api.apps.v1_package.DeploymentList>, ж<k8s.io.client_go.applyconfigurations.apps.v1_package.DeploymentApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1_package.Deployment>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1_package.DeploymentList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1_package.DeploymentApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<deployments> newDeployments(ж<AppsV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<appsv1.Deployment>, gentype.objectWithMetaΔshapeDyn<ж<appsv1.Deployment>>>();
    return Ꮡ(new deployments(
        gentype.NewClientWithListAndApply<ж<appsv1.Deployment>, ж<appsv1.DeploymentList>, ж<applyconfigurationsappsv1.DeploymentApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<appsv1.Deployment>>, gentype.runtimeꓸObjectΔshapeDyn<ж<appsv1.DeploymentList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsappsv1.DeploymentApplyConfiguration>>>(
            "deployments",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newDeployments.func1")] () => Ꮡ(new appsv1.Deployment()),
            [GoFunc("newDeployments.func2")] () => Ꮡ(new appsv1.DeploymentList()),
            evalᴛ2)
    ));
}

internal static partial (ж<autoscalingv1.Scale> result, error err) GetScale⁔(/*this*/ ref deployments c, context.Context ctx, @string deploymentName, metav1.GetOptions optionsʗp) {
    ж<autoscalingv1.Scale> result = default;
    error err = default;
    ref var options = ref heap(optionsʗp, out var Ꮡoptions);

    result = Ꮡ(new autoscalingv1.Scale());
    err = c.GetClient().Get().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("deployments").Name(deploymentName).SubResource("scale").VersionedParams(new metav1.GetOptionsжObject(Ꮡoptions), scheme.ParameterCodec).Do(ctx).Into(new autoscalingv1.ScaleжObject(result));
    return (result, err);
}

internal static partial (ж<autoscalingv1.Scale> result, error err) UpdateScale⁔(/*this*/ ref deployments c, context.Context ctx, @string deploymentName, ж<autoscalingv1.Scale> scale, metav1.UpdateOptions optsʗp) {
    ж<autoscalingv1.Scale> result = default;
    error err = default;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new autoscalingv1.Scale());
    err = c.GetClient().Put().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("deployments").Name(deploymentName).SubResource("scale").VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(scale.OrTypedNil()).Do(ctx).Into(new autoscalingv1.ScaleжObject(result));
    return (result, err);
}

internal static (ж<autoscalingv1.Scale> result, error err) ApplyScale⁔(/*this*/ ref deployments c, context.Context ctx, @string deploymentName, ж<applyconfigurationsautoscalingv1.ScaleApplyConfiguration> scale, metav1.ApplyOptions opts) {
    ж<autoscalingv1.Scale> result = default;
    error err = default;

    if (scale == nil) {
        return (default, fmt.Errorf("scale provided to ApplyScale must not be nil"u8));
    }
    ref var patchOpts = ref heap<metav1.PatchOptions>(opts.ToPatchOptions(), out var ᏑpatchOpts);
    (var request, err) = apply.NewRequest(c.GetClient(), scale.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }

    result = Ꮡ(new autoscalingv1.Scale());
    err = request.UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("deployments").Name(deploymentName).SubResource("scale").VersionedParams(new metav1.PatchOptionsжObject(ᏑpatchOpts), scheme.ParameterCodec).Do(ctx).Into(new autoscalingv1.ScaleжObject(result));
    return (result, err);
}

} // end v1_package
