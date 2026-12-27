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
using appsv1 = global::go.k8s.io.api.apps.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsappsv1 = global::go.k8s.io.client_go.applyconfigurations.apps.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface ControllerRevisionsGetter {
    ControllerRevisionInterface ControllerRevisions(@string @namespace);
}

partial interface ControllerRevisionInterface {
    (ж<appsv1.ControllerRevision>, error) Create(context.Context ctx, ж<appsv1.ControllerRevision> controllerRevision, metav1.CreateOptions opts);
    (ж<appsv1.ControllerRevision>, error) Update(context.Context ctx, ж<appsv1.ControllerRevision> controllerRevision, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<appsv1.ControllerRevision>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<appsv1.ControllerRevisionList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<appsv1.ControllerRevision> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<appsv1.ControllerRevision> result, error err) Apply(context.Context ctx, ж<applyconfigurationsappsv1.ControllerRevisionApplyConfiguration> controllerRevision, metav1.ApplyOptions opts);
}

partial struct controllerRevisions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.apps.v1_package.ControllerRevision>, ж<k8s.io.api.apps.v1_package.ControllerRevisionList>, ж<k8s.io.client_go.applyconfigurations.apps.v1_package.ControllerRevisionApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1_package.ControllerRevision>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1_package.ControllerRevisionList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1_package.ControllerRevisionApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<controllerRevisions> newControllerRevisions(ж<AppsV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<appsv1.ControllerRevision>, gentype.objectWithMetaΔshapeDyn<ж<appsv1.ControllerRevision>>>();
    return Ꮡ(new controllerRevisions(
        gentype.NewClientWithListAndApply<ж<appsv1.ControllerRevision>, ж<appsv1.ControllerRevisionList>, ж<applyconfigurationsappsv1.ControllerRevisionApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<appsv1.ControllerRevision>>, gentype.runtimeꓸObjectΔshapeDyn<ж<appsv1.ControllerRevisionList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsappsv1.ControllerRevisionApplyConfiguration>>>(
            "controllerrevisions",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newControllerRevisions.func1")] () => Ꮡ(new appsv1.ControllerRevision()),
            [GoFunc("newControllerRevisions.func2")] () => Ꮡ(new appsv1.ControllerRevisionList()),
            evalᴛ2)
    ));
}

} // end v1_package
