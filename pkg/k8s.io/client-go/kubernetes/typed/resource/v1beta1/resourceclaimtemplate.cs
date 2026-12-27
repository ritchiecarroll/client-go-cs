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

namespace go.k8s.io.client_go.kubernetes.typed.resource;

using context = context_package;
using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsresourcev1beta1 = global::go.k8s.io.client_go.applyconfigurations.resource.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface ResourceClaimTemplatesGetter {
    ResourceClaimTemplateInterface ResourceClaimTemplates(@string @namespace);
}

partial interface ResourceClaimTemplateInterface {
    (ж<resourcev1beta1.ResourceClaimTemplate>, error) Create(context.Context ctx, ж<resourcev1beta1.ResourceClaimTemplate> resourceClaimTemplate, v1.CreateOptions opts);
    (ж<resourcev1beta1.ResourceClaimTemplate>, error) Update(context.Context ctx, ж<resourcev1beta1.ResourceClaimTemplate> resourceClaimTemplate, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<resourcev1beta1.ResourceClaimTemplate>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<resourcev1beta1.ResourceClaimTemplateList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<resourcev1beta1.ResourceClaimTemplate> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<resourcev1beta1.ResourceClaimTemplate> result, error err) Apply(context.Context ctx, ж<applyconfigurationsresourcev1beta1.ResourceClaimTemplateApplyConfiguration> resourceClaimTemplate, v1.ApplyOptions opts);
}

partial struct resourceClaimTemplates {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.resource.v1beta1_package.ResourceClaimTemplate>, ж<k8s.io.api.resource.v1beta1_package.ResourceClaimTemplateList>, ж<k8s.io.client_go.applyconfigurations.resource.v1beta1_package.ResourceClaimTemplateApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1beta1_package.ResourceClaimTemplate>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1beta1_package.ResourceClaimTemplateList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1beta1_package.ResourceClaimTemplateApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<resourceClaimTemplates> newResourceClaimTemplates(ж<ResourceV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<resourcev1beta1.ResourceClaimTemplate>, gentype.objectWithMetaΔshapeDyn<ж<resourcev1beta1.ResourceClaimTemplate>>>();
    return Ꮡ(new resourceClaimTemplates(
        gentype.NewClientWithListAndApply<ж<resourcev1beta1.ResourceClaimTemplate>, ж<resourcev1beta1.ResourceClaimTemplateList>, ж<applyconfigurationsresourcev1beta1.ResourceClaimTemplateApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<resourcev1beta1.ResourceClaimTemplate>>, gentype.runtimeꓸObjectΔshapeDyn<ж<resourcev1beta1.ResourceClaimTemplateList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsresourcev1beta1.ResourceClaimTemplateApplyConfiguration>>>(
            "resourceclaimtemplates",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newResourceClaimTemplates.func1")] () => Ꮡ(new resourcev1beta1.ResourceClaimTemplate()),
            [GoFunc("newResourceClaimTemplates.func2")] () => Ꮡ(new resourcev1beta1.ResourceClaimTemplateList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
