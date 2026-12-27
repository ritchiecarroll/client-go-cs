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
using appsv1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsappsv1beta2 = global::go.k8s.io.client_go.applyconfigurations.apps.v1beta2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta2_package {

partial interface ControllerRevisionsGetter {
    ControllerRevisionInterface ControllerRevisions(@string @namespace);
}

partial interface ControllerRevisionInterface {
    (ж<appsv1beta2.ControllerRevision>, error) Create(context.Context ctx, ж<appsv1beta2.ControllerRevision> controllerRevision, v1.CreateOptions opts);
    (ж<appsv1beta2.ControllerRevision>, error) Update(context.Context ctx, ж<appsv1beta2.ControllerRevision> controllerRevision, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<appsv1beta2.ControllerRevision>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<appsv1beta2.ControllerRevisionList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<appsv1beta2.ControllerRevision> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<appsv1beta2.ControllerRevision> result, error err) Apply(context.Context ctx, ж<applyconfigurationsappsv1beta2.ControllerRevisionApplyConfiguration> controllerRevision, v1.ApplyOptions opts);
}

partial struct controllerRevisions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.apps.v1beta2_package.ControllerRevision>, ж<k8s.io.api.apps.v1beta2_package.ControllerRevisionList>, ж<k8s.io.client_go.applyconfigurations.apps.v1beta2_package.ControllerRevisionApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1beta2_package.ControllerRevision>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1beta2_package.ControllerRevisionList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1beta2_package.ControllerRevisionApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<controllerRevisions> newControllerRevisions(ж<AppsV1beta2Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<appsv1beta2.ControllerRevision>, gentype.objectWithMetaΔshapeDyn<ж<appsv1beta2.ControllerRevision>>>();
    return Ꮡ(new controllerRevisions(
        gentype.NewClientWithListAndApply<ж<appsv1beta2.ControllerRevision>, ж<appsv1beta2.ControllerRevisionList>, ж<applyconfigurationsappsv1beta2.ControllerRevisionApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<appsv1beta2.ControllerRevision>>, gentype.runtimeꓸObjectΔshapeDyn<ж<appsv1beta2.ControllerRevisionList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsappsv1beta2.ControllerRevisionApplyConfiguration>>>(
            "controllerrevisions",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newControllerRevisions.func1")] () => Ꮡ(new appsv1beta2.ControllerRevision()),
            [GoFunc("newControllerRevisions.func2")] () => Ꮡ(new appsv1beta2.ControllerRevisionList()),
            evalᴛ2)
    ));
}

} // end v1beta2_package
