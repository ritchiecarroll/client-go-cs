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

namespace go.k8s.io.client_go.kubernetes;

using admissionregistrationv1 = global::go.k8s.io.api.admissionregistration.v1_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using admissionregistrationv1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using internalv1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;
using appsv1 = global::go.k8s.io.api.apps.v1_package;
using appsv1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using appsv1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using authenticationv1 = global::go.k8s.io.api.authentication.v1_package;
using authenticationv1alpha1 = global::go.k8s.io.api.authentication.v1alpha1_package;
using authenticationv1beta1 = global::go.k8s.io.api.authentication.v1beta1_package;
using authorizationv1 = global::go.k8s.io.api.authorization.v1_package;
using authorizationv1beta1 = global::go.k8s.io.api.authorization.v1beta1_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using autoscalingv2 = global::go.k8s.io.api.autoscaling.v2_package;
using batchv1 = global::go.k8s.io.api.batch.v1_package;
using batchv1beta1 = global::go.k8s.io.api.batch.v1beta1_package;
using certificatesv1 = global::go.k8s.io.api.certificates.v1_package;
using certificatesv1alpha1 = global::go.k8s.io.api.certificates.v1alpha1_package;
using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using coordinationv1 = global::go.k8s.io.api.coordination.v1_package;
using coordinationv1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
using coordinationv1beta1 = global::go.k8s.io.api.coordination.v1beta1_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using discoveryv1 = global::go.k8s.io.api.discovery.v1_package;
using discoveryv1beta1 = global::go.k8s.io.api.discovery.v1beta1_package;
using eventsv1 = global::go.k8s.io.api.events.v1_package;
using eventsv1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using flowcontrolv1 = global::go.k8s.io.api.flowcontrol.v1_package;
using flowcontrolv1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;
using flowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using flowcontrolv1beta3 = global::go.k8s.io.api.flowcontrol.v1beta3_package;
using lifecyclev1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using networkingv1 = global::go.k8s.io.api.networking.v1_package;
using networkingv1beta1 = global::go.k8s.io.api.networking.v1beta1_package;
using nodev1 = global::go.k8s.io.api.node.v1_package;
using nodev1alpha1 = global::go.k8s.io.api.node.v1alpha1_package;
using nodev1beta1 = global::go.k8s.io.api.node.v1beta1_package;
using policyv1 = global::go.k8s.io.api.policy.v1_package;
using policyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using rbacv1 = global::go.k8s.io.api.rbac.v1_package;
using rbacv1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using rbacv1beta1 = global::go.k8s.io.api.rbac.v1beta1_package;
using resourcev1 = global::go.k8s.io.api.resource.v1_package;
using resourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using resourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using schedulingv1 = global::go.k8s.io.api.scheduling.v1_package;
using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using schedulingv1beta1 = global::go.k8s.io.api.scheduling.v1beta1_package;
using storagev1 = global::go.k8s.io.api.storage.v1_package;
using storagev1alpha1 = global::go.k8s.io.api.storage.v1alpha1_package;
using storagev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using storagemigrationv1 = global::go.k8s.io.api.storagemigration.v1_package;
using storagemigrationv1beta1 = global::go.k8s.io.api.storagemigration.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class scheme_package {

public static ж<runtime.Scheme> Scheme = runtime.NewScheme();
public static readonly ж<serializer.CodecFactory> ᏑCodecs = new StaticBox<serializer.CodecFactory>(serializer.NewCodecFactory(Scheme));
public static ref serializer.CodecFactory Codecs => ref ((StaticBox<serializer.CodecFactory>)ᏑCodecs).ValueSlot;
public static runtime.ParameterCodec ParameterCodec = runtime.NewParameterCodec(Scheme);
internal static readonly ж<runtime.SchemeBuilder> ᏑlocalSchemeBuilder = new StaticBox<runtime.SchemeBuilder>(new runtime.SchemeBuilder(new Func<ж<runtime.Scheme>, error>[]{
    admissionregistrationv1.AddToScheme,
    admissionregistrationv1alpha1.AddToScheme,
    admissionregistrationv1beta1.AddToScheme,
    internalv1alpha1.AddToScheme,
    appsv1.AddToScheme,
    appsv1beta1.AddToScheme,
    appsv1beta2.AddToScheme,
    authenticationv1.AddToScheme,
    authenticationv1alpha1.AddToScheme,
    authenticationv1beta1.AddToScheme,
    authorizationv1.AddToScheme,
    authorizationv1beta1.AddToScheme,
    autoscalingv1.AddToScheme,
    autoscalingv2.AddToScheme,
    batchv1.AddToScheme,
    batchv1beta1.AddToScheme,
    certificatesv1.AddToScheme,
    certificatesv1beta1.AddToScheme,
    certificatesv1alpha1.AddToScheme,
    coordinationv1alpha2.AddToScheme,
    coordinationv1beta1.AddToScheme,
    coordinationv1.AddToScheme,
    corev1.AddToScheme,
    discoveryv1.AddToScheme,
    discoveryv1beta1.AddToScheme,
    eventsv1.AddToScheme,
    eventsv1beta1.AddToScheme,
    extensionsv1beta1.AddToScheme,
    flowcontrolv1.AddToScheme,
    flowcontrolv1beta1.AddToScheme,
    flowcontrolv1beta2.AddToScheme,
    flowcontrolv1beta3.AddToScheme,
    lifecyclev1alpha1.AddToScheme,
    networkingv1.AddToScheme,
    networkingv1beta1.AddToScheme,
    nodev1.AddToScheme,
    nodev1alpha1.AddToScheme,
    nodev1beta1.AddToScheme,
    policyv1.AddToScheme,
    policyv1beta1.AddToScheme,
    rbacv1.AddToScheme,
    rbacv1beta1.AddToScheme,
    rbacv1alpha1.AddToScheme,
    resourcev1.AddToScheme,
    resourcev1beta2.AddToScheme,
    resourcev1beta1.AddToScheme,
    resourcev1alpha3.AddToScheme,
    schedulingv1alpha3.AddToScheme,
    schedulingv1beta1.AddToScheme,
    schedulingv1.AddToScheme,
    storagev1beta1.AddToScheme,
    storagev1.AddToScheme,
    storagev1alpha1.AddToScheme,
    storagemigrationv1.AddToScheme,
    storagemigrationv1beta1.AddToScheme
}.slice()));
internal static ref runtime.SchemeBuilder localSchemeBuilder => ref ((StaticBox<runtime.SchemeBuilder>)ᏑlocalSchemeBuilder).ValueSlot;

public static readonly ж<Func<ж<runtime.Scheme>, error>> ᏑAddToScheme = new StaticBox<Func<ж<runtime.Scheme>, error>>(ᏑlocalSchemeBuilder.AddToScheme);
public static ref Func<ж<runtime.Scheme>, error> AddToScheme => ref ((StaticBox<Func<ж<runtime.Scheme>, error>>)ᏑAddToScheme).ValueSlot;

internal static void init() {
    v1.AddToGroupVersion(Scheme, new schema.GroupVersion(Version: "v1"));
    utilruntime.Must(AddToScheme(Scheme));
}

} // end scheme_package
