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

partial interface ReplicaSetsGetter {
    ReplicaSetInterface ReplicaSets(@string @namespace);
}

partial interface ReplicaSetInterface {
    (ж<extensionsv1beta1.ReplicaSet>, error) Create(context.Context ctx, ж<extensionsv1beta1.ReplicaSet> replicaSet, v1.CreateOptions opts);
    (ж<extensionsv1beta1.ReplicaSet>, error) Update(context.Context ctx, ж<extensionsv1beta1.ReplicaSet> replicaSet, v1.UpdateOptions opts);
    (ж<extensionsv1beta1.ReplicaSet>, error) UpdateStatus(context.Context ctx, ж<extensionsv1beta1.ReplicaSet> replicaSet, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<extensionsv1beta1.ReplicaSet>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<extensionsv1beta1.ReplicaSetList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<extensionsv1beta1.ReplicaSet> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<extensionsv1beta1.ReplicaSet> result, error err) Apply(context.Context ctx, ж<applyconfigurationsextensionsv1beta1.ReplicaSetApplyConfiguration> replicaSet, v1.ApplyOptions opts);
    (ж<extensionsv1beta1.ReplicaSet> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsextensionsv1beta1.ReplicaSetApplyConfiguration> replicaSet, v1.ApplyOptions opts);
    (ж<extensionsv1beta1.Scale>, error) GetScale(context.Context ctx, @string replicaSetName, v1.GetOptions options);
    (ж<extensionsv1beta1.Scale>, error) UpdateScale(context.Context ctx, @string replicaSetName, ж<extensionsv1beta1.Scale> scale, v1.UpdateOptions opts);
    (ж<extensionsv1beta1.Scale>, error) ApplyScale(context.Context ctx, @string replicaSetName, ж<applyconfigurationsextensionsv1beta1.ScaleApplyConfiguration> scale, v1.ApplyOptions opts);
}

partial struct replicaSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.extensions.v1beta1_package.ReplicaSet>, ж<k8s.io.api.extensions.v1beta1_package.ReplicaSetList>, ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.ReplicaSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.ReplicaSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.ReplicaSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.ReplicaSetApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<replicaSets> newReplicaSets(ж<ExtensionsV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<extensionsv1beta1.ReplicaSet>, gentype.objectWithMetaΔshapeDyn<ж<extensionsv1beta1.ReplicaSet>>>();
    return Ꮡ(new replicaSets(
        gentype.NewClientWithListAndApply<ж<extensionsv1beta1.ReplicaSet>, ж<extensionsv1beta1.ReplicaSetList>, ж<applyconfigurationsextensionsv1beta1.ReplicaSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<extensionsv1beta1.ReplicaSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<extensionsv1beta1.ReplicaSetList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsextensionsv1beta1.ReplicaSetApplyConfiguration>>>(
            "replicasets",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newReplicaSets.func1")] () => Ꮡ(new extensionsv1beta1.ReplicaSet()),
            [GoFunc("newReplicaSets.func2")] () => Ꮡ(new extensionsv1beta1.ReplicaSetList()),
            evalᴛ2)
    ));
}

internal static partial (ж<extensionsv1beta1.Scale> result, error err) GetScale⁔(/*this*/ ref replicaSets c, context.Context ctx, @string replicaSetName, v1.GetOptions optionsʗp) {
    ж<extensionsv1beta1.Scale> result = default;
    error err = default;
    ref var options = ref heap(optionsʗp, out var Ꮡoptions);

    result = Ꮡ(new extensionsv1beta1.Scale());
    err = c.GetClient().Get().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("replicasets").Name(replicaSetName).SubResource("scale").VersionedParams(new v1.GetOptionsжObject(Ꮡoptions), scheme.ParameterCodec).Do(ctx).Into(new extensionsv1beta1.ScaleжObject(result));
    return (result, err);
}

internal static partial (ж<extensionsv1beta1.Scale> result, error err) UpdateScale⁔(/*this*/ ref replicaSets c, context.Context ctx, @string replicaSetName, ж<extensionsv1beta1.Scale> scale, v1.UpdateOptions optsʗp) {
    ж<extensionsv1beta1.Scale> result = default;
    error err = default;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new extensionsv1beta1.Scale());
    err = c.GetClient().Put().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("replicasets").Name(replicaSetName).SubResource("scale").VersionedParams(new v1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(scale.OrTypedNil()).Do(ctx).Into(new extensionsv1beta1.ScaleжObject(result));
    return (result, err);
}

internal static (ж<extensionsv1beta1.Scale> result, error err) ApplyScale⁔(/*this*/ ref replicaSets c, context.Context ctx, @string replicaSetName, ж<applyconfigurationsextensionsv1beta1.ScaleApplyConfiguration> scale, v1.ApplyOptions opts) {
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
    err = request.UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("replicasets").Name(replicaSetName).SubResource("scale").VersionedParams(new v1.PatchOptionsжObject(ᏑpatchOpts), scheme.ParameterCodec).Do(ctx).Into(new extensionsv1beta1.ScaleжObject(result));
    return (result, err);
}

} // end v1beta1_package
