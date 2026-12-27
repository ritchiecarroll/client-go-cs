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

namespace go.k8s.io.client_go.kubernetes.typed.admissionregistration;

using context = context_package;
using admissionregistrationv1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsadmissionregistrationv1beta1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface ValidatingWebhookConfigurationsGetter {
    ValidatingWebhookConfigurationInterface ValidatingWebhookConfigurations();
}

partial interface ValidatingWebhookConfigurationInterface {
    (ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration>, error) Create(context.Context ctx, ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration> validatingWebhookConfiguration, v1.CreateOptions opts);
    (ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration>, error) Update(context.Context ctx, ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration> validatingWebhookConfiguration, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<admissionregistrationv1beta1.ValidatingWebhookConfigurationList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration> result, error err) Apply(context.Context ctx, ж<applyconfigurationsadmissionregistrationv1beta1.ValidatingWebhookConfigurationApplyConfiguration> validatingWebhookConfiguration, v1.ApplyOptions opts);
}

partial struct validatingWebhookConfigurations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>, ж<k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfigurationList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package.ValidatingWebhookConfigurationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfigurationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package.ValidatingWebhookConfigurationApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<validatingWebhookConfigurations> newValidatingWebhookConfigurations(ж<AdmissionregistrationV1beta1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration>>>();
    return Ꮡ(new validatingWebhookConfigurations(
        gentype.NewClientWithListAndApply<ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration>, ж<admissionregistrationv1beta1.ValidatingWebhookConfigurationList>, ж<applyconfigurationsadmissionregistrationv1beta1.ValidatingWebhookConfigurationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<admissionregistrationv1beta1.ValidatingWebhookConfigurationList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsadmissionregistrationv1beta1.ValidatingWebhookConfigurationApplyConfiguration>>>(
            "validatingwebhookconfigurations",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newValidatingWebhookConfigurations.func1")] () => Ꮡ(new admissionregistrationv1beta1.ValidatingWebhookConfiguration()),
            [GoFunc("newValidatingWebhookConfigurations.func2")] () => Ꮡ(new admissionregistrationv1beta1.ValidatingWebhookConfigurationList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
