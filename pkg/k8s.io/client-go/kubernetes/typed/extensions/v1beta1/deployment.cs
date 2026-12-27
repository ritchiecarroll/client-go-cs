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

namespace go.k8s.io.client_go.kubernetes.typed.extensions;

using context = context_package;
using fmt = fmt_package;
using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsextensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using apply = global::go.k8s.io.client_go.util.apply_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface DeploymentsGetter {
    DeploymentInterface Deployments(@string @namespace);
}

partial interface DeploymentInterface :
    DeploymentExpansion
{
    (ж<extensionsv1beta1.Deployment>, error) Create(context.Context ctx, ж<extensionsv1beta1.Deployment> deployment, v1.CreateOptions opts);
    (ж<extensionsv1beta1.Deployment>, error) Update(context.Context ctx, ж<extensionsv1beta1.Deployment> deployment, v1.UpdateOptions opts);
    (ж<extensionsv1beta1.Deployment>, error) UpdateStatus(context.Context ctx, ж<extensionsv1beta1.Deployment> deployment, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<extensionsv1beta1.Deployment>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<extensionsv1beta1.DeploymentList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<extensionsv1beta1.Deployment> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<extensionsv1beta1.Deployment> result, error err) Apply(context.Context ctx, ж<applyconfigurationsextensionsv1beta1.DeploymentApplyConfiguration> deployment, v1.ApplyOptions opts);
    (ж<extensionsv1beta1.Deployment> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsextensionsv1beta1.DeploymentApplyConfiguration> deployment, v1.ApplyOptions opts);
    (ж<extensionsv1beta1.Scale>, error) GetScale(context.Context ctx, @string deploymentName, v1.GetOptions options);
    (ж<extensionsv1beta1.Scale>, error) UpdateScale(context.Context ctx, @string deploymentName, ж<extensionsv1beta1.Scale> scale, v1.UpdateOptions opts);
    (ж<extensionsv1beta1.Scale>, error) ApplyScale(context.Context ctx, @string deploymentName, ж<applyconfigurationsextensionsv1beta1.ScaleApplyConfiguration> scale, v1.ApplyOptions opts);
}

partial struct deployments {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.extensions.v1beta1_package.Deployment>, ж<k8s.io.api.extensions.v1beta1_package.DeploymentList>, ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.DeploymentApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.Deployment>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.DeploymentList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.DeploymentApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<deployments> newDeployments(ж<ExtensionsV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<extensionsv1beta1.Deployment>, gentype.objectWithMetaΔshapeDyn<ж<extensionsv1beta1.Deployment>>>();
    return Ꮡ(new deployments(
        gentype.NewClientWithListAndApply<ж<extensionsv1beta1.Deployment>, ж<extensionsv1beta1.DeploymentList>, ж<applyconfigurationsextensionsv1beta1.DeploymentApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<extensionsv1beta1.Deployment>>, gentype.runtimeꓸObjectΔshapeDyn<ж<extensionsv1beta1.DeploymentList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsextensionsv1beta1.DeploymentApplyConfiguration>>>(
            "deployments",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newDeployments.func1")] () => Ꮡ(new extensionsv1beta1.Deployment()),
            [GoFunc("newDeployments.func2")] () => Ꮡ(new extensionsv1beta1.DeploymentList()),
            evalᴛ2)
    ));
}

internal static partial (ж<extensionsv1beta1.Scale> result, error err) GetScale⁔(/*this*/ ref deployments c, context.Context ctx, @string deploymentName, v1.GetOptions optionsʗp) {
    ж<extensionsv1beta1.Scale> result = default;
    error err = default;
    ref var options = ref heap(optionsʗp, out var Ꮡoptions);

    result = Ꮡ(new extensionsv1beta1.Scale());
    err = c.GetClient().Get().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("deployments").Name(deploymentName).SubResource("scale").VersionedParams(new v1.GetOptionsжObject(Ꮡoptions), scheme.ParameterCodec).Do(ctx).Into(new extensionsv1beta1.ScaleжObject(result));
    return (result, err);
}

internal static partial (ж<extensionsv1beta1.Scale> result, error err) UpdateScale⁔(/*this*/ ref deployments c, context.Context ctx, @string deploymentName, ж<extensionsv1beta1.Scale> scale, v1.UpdateOptions optsʗp) {
    ж<extensionsv1beta1.Scale> result = default;
    error err = default;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new extensionsv1beta1.Scale());
    err = c.GetClient().Put().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("deployments").Name(deploymentName).SubResource("scale").VersionedParams(new v1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(scale.OrTypedNil()).Do(ctx).Into(new extensionsv1beta1.ScaleжObject(result));
    return (result, err);
}

internal static (ж<extensionsv1beta1.Scale> result, error err) ApplyScale⁔(/*this*/ ref deployments c, context.Context ctx, @string deploymentName, ж<applyconfigurationsextensionsv1beta1.ScaleApplyConfiguration> scale, v1.ApplyOptions opts) {
    ж<extensionsv1beta1.Scale> result = default;
    error err = default;

    if (scale == nil) {
        return (default, fmt.Errorf("scale provided to ApplyScale must not be nil"u8));
    }
    ref var patchOpts = ref heap<v1.PatchOptions>(opts.ToPatchOptions(), out var ᏑpatchOpts);
    (var request, err) = apply.NewRequest(c.GetClient(), scale.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }

    result = Ꮡ(new extensionsv1beta1.Scale());
    err = request.UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("deployments").Name(deploymentName).SubResource("scale").VersionedParams(new v1.PatchOptionsжObject(ᏑpatchOpts), scheme.ParameterCodec).Do(ctx).Into(new extensionsv1beta1.ScaleжObject(result));
    return (result, err);
}

} // end v1beta1_package
