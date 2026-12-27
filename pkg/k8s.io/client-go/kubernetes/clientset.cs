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

namespace go.k8s.io.client_go;

using fmt = fmt_package;
using http = net.http_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using admissionregistrationv1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package;
using admissionregistrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;
using internalv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package;
using appsv1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package;
using appsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package;
using appsv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
using authenticationv1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1_package;
using authenticationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package;
using authenticationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package;
using authorizationv1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1_package;
using authorizationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package;
using autoscalingv1 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package;
using autoscalingv2 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package;
using batchv1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1_package;
using batchv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package;
using certificatesv1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1_package;
using certificatesv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package;
using certificatesv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;
using coordinationv1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package;
using coordinationv1alpha2 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package;
using coordinationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package;
using corev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using discoveryv1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1_package;
using discoveryv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package;
using eventsv1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1_package;
using eventsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using flowcontrolv1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package;
using flowcontrolv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package;
using flowcontrolv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package;
using flowcontrolv1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;
using lifecyclev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package;
using networkingv1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package;
using networkingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package;
using nodev1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1_package;
using nodev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package;
using nodev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1beta1_package;
using policyv1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1_package;
using policyv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package;
using rbacv1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1_package;
using rbacv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;
using rbacv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package;
using resourcev1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1_package;
using resourcev1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package;
using resourcev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package;
using resourcev1beta2 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package;
using schedulingv1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1_package;
using schedulingv1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package;
using schedulingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package;
using storagev1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1_package;
using storagev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package;
using storagev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package;
using storagemigrationv1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1_package;
using storagemigrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package;
using Δrest = global::go.k8s.io.client_go.rest_package;
using flowcontrol = global::go.k8s.io.client_go.util.flowcontrol_package;
using v1alpha2 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package;
using v1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;
using v2 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package;

partial class kubernetes_package {

partial interface Interface {
    discovery.DiscoveryInterfaces Discovery();
    admissionregistrationv1.AdmissionregistrationV1Interface AdmissionregistrationV1();
    admissionregistrationv1alpha1.AdmissionregistrationV1alpha1Interface AdmissionregistrationV1alpha1();
    admissionregistrationv1beta1.AdmissionregistrationV1beta1Interface AdmissionregistrationV1beta1();
    internalv1alpha1.InternalV1alpha1Interface InternalV1alpha1();
    appsv1.AppsV1Interface AppsV1();
    appsv1beta1.AppsV1beta1Interface AppsV1beta1();
    appsv1beta2.AppsV1beta2Interface AppsV1beta2();
    authenticationv1.AuthenticationV1Interface AuthenticationV1();
    authenticationv1alpha1.AuthenticationV1alpha1Interface AuthenticationV1alpha1();
    authenticationv1beta1.AuthenticationV1beta1Interface AuthenticationV1beta1();
    authorizationv1.AuthorizationV1Interface AuthorizationV1();
    authorizationv1beta1.AuthorizationV1beta1Interface AuthorizationV1beta1();
    autoscalingv1.AutoscalingV1Interface AutoscalingV1();
    autoscalingv2.AutoscalingV2Interface AutoscalingV2();
    batchv1.BatchV1Interface BatchV1();
    batchv1beta1.BatchV1beta1Interface BatchV1beta1();
    certificatesv1.CertificatesV1Interface CertificatesV1();
    certificatesv1beta1.CertificatesV1beta1Interface CertificatesV1beta1();
    certificatesv1alpha1.CertificatesV1alpha1Interface CertificatesV1alpha1();
    coordinationv1alpha2.CoordinationV1alpha2Interface CoordinationV1alpha2();
    coordinationv1beta1.CoordinationV1beta1Interface CoordinationV1beta1();
    coordinationv1.CoordinationV1Interface CoordinationV1();
    corev1.CoreV1Interface CoreV1();
    discoveryv1.DiscoveryV1Interface DiscoveryV1();
    discoveryv1beta1.DiscoveryV1beta1Interface DiscoveryV1beta1();
    eventsv1.EventsV1Interface EventsV1();
    eventsv1beta1.EventsV1beta1Interface EventsV1beta1();
    extensionsv1beta1.ExtensionsV1beta1Interface ExtensionsV1beta1();
    flowcontrolv1.FlowcontrolV1Interface FlowcontrolV1();
    flowcontrolv1beta1.FlowcontrolV1beta1Interface FlowcontrolV1beta1();
    flowcontrolv1beta2.FlowcontrolV1beta2Interface FlowcontrolV1beta2();
    flowcontrolv1beta3.FlowcontrolV1beta3Interface FlowcontrolV1beta3();
    lifecyclev1alpha1.LifecycleV1alpha1Interface LifecycleV1alpha1();
    networkingv1.NetworkingV1Interface NetworkingV1();
    networkingv1beta1.NetworkingV1beta1Interface NetworkingV1beta1();
    nodev1.NodeV1Interface NodeV1();
    nodev1alpha1.NodeV1alpha1Interface NodeV1alpha1();
    nodev1beta1.NodeV1beta1Interface NodeV1beta1();
    policyv1.PolicyV1Interface PolicyV1();
    policyv1beta1.PolicyV1beta1Interface PolicyV1beta1();
    rbacv1.RbacV1Interface RbacV1();
    rbacv1beta1.RbacV1beta1Interface RbacV1beta1();
    rbacv1alpha1.RbacV1alpha1Interface RbacV1alpha1();
    resourcev1.ResourceV1Interface ResourceV1();
    resourcev1beta2.ResourceV1beta2Interface ResourceV1beta2();
    resourcev1beta1.ResourceV1beta1Interface ResourceV1beta1();
    resourcev1alpha3.ResourceV1alpha3Interface ResourceV1alpha3();
    schedulingv1alpha3.SchedulingV1alpha3Interface SchedulingV1alpha3();
    schedulingv1beta1.SchedulingV1beta1Interface SchedulingV1beta1();
    schedulingv1.SchedulingV1Interface SchedulingV1();
    storagev1beta1.StorageV1beta1Interface StorageV1beta1();
    storagev1.StorageV1Interface StorageV1();
    storagev1alpha1.StorageV1alpha1Interface StorageV1alpha1();
    storagemigrationv1.StoragemigrationV1Interface StoragemigrationV1();
    storagemigrationv1beta1.StoragemigrationV1beta1Interface StoragemigrationV1beta1();
}

partial struct Clientset {
    /*embed*/ public ж<global::go.k8s.io.client_go.discovery_package.DiscoveryClient> DiscoveryClient;
    internal ж<admissionregistrationv1.AdmissionregistrationV1Client> admissionregistrationV1;
    internal ж<admissionregistrationv1alpha1.AdmissionregistrationV1alpha1Client> admissionregistrationV1alpha1;
    internal ж<admissionregistrationv1beta1.AdmissionregistrationV1beta1Client> admissionregistrationV1beta1;
    internal ж<internalv1alpha1.InternalV1alpha1Client> internalV1alpha1;
    internal ж<appsv1.AppsV1Client> appsV1;
    internal ж<appsv1beta1.AppsV1beta1Client> appsV1beta1;
    internal ж<appsv1beta2.AppsV1beta2Client> appsV1beta2;
    internal ж<authenticationv1.AuthenticationV1Client> authenticationV1;
    internal ж<authenticationv1alpha1.AuthenticationV1alpha1Client> authenticationV1alpha1;
    internal ж<authenticationv1beta1.AuthenticationV1beta1Client> authenticationV1beta1;
    internal ж<authorizationv1.AuthorizationV1Client> authorizationV1;
    internal ж<authorizationv1beta1.AuthorizationV1beta1Client> authorizationV1beta1;
    internal ж<autoscalingv1.AutoscalingV1Client> autoscalingV1;
    internal ж<autoscalingv2.AutoscalingV2Client> autoscalingV2;
    internal ж<batchv1.BatchV1Client> batchV1;
    internal ж<batchv1beta1.BatchV1beta1Client> batchV1beta1;
    internal ж<certificatesv1.CertificatesV1Client> certificatesV1;
    internal ж<certificatesv1beta1.CertificatesV1beta1Client> certificatesV1beta1;
    internal ж<certificatesv1alpha1.CertificatesV1alpha1Client> certificatesV1alpha1;
    internal ж<coordinationv1alpha2.CoordinationV1alpha2Client> coordinationV1alpha2;
    internal ж<coordinationv1beta1.CoordinationV1beta1Client> coordinationV1beta1;
    internal ж<coordinationv1.CoordinationV1Client> coordinationV1;
    internal ж<corev1.CoreV1Client> coreV1;
    internal ж<discoveryv1.DiscoveryV1Client> discoveryV1;
    internal ж<discoveryv1beta1.DiscoveryV1beta1Client> discoveryV1beta1;
    internal ж<eventsv1.EventsV1Client> eventsV1;
    internal ж<eventsv1beta1.EventsV1beta1Client> eventsV1beta1;
    internal ж<extensionsv1beta1.ExtensionsV1beta1Client> extensionsV1beta1;
    internal ж<flowcontrolv1.FlowcontrolV1Client> flowcontrolV1;
    internal ж<flowcontrolv1beta1.FlowcontrolV1beta1Client> flowcontrolV1beta1;
    internal ж<flowcontrolv1beta2.FlowcontrolV1beta2Client> flowcontrolV1beta2;
    internal ж<flowcontrolv1beta3.FlowcontrolV1beta3Client> flowcontrolV1beta3;
    internal ж<lifecyclev1alpha1.LifecycleV1alpha1Client> lifecycleV1alpha1;
    internal ж<networkingv1.NetworkingV1Client> networkingV1;
    internal ж<networkingv1beta1.NetworkingV1beta1Client> networkingV1beta1;
    internal ж<nodev1.NodeV1Client> nodeV1;
    internal ж<nodev1alpha1.NodeV1alpha1Client> nodeV1alpha1;
    internal ж<nodev1beta1.NodeV1beta1Client> nodeV1beta1;
    internal ж<policyv1.PolicyV1Client> policyV1;
    internal ж<policyv1beta1.PolicyV1beta1Client> policyV1beta1;
    internal ж<rbacv1.RbacV1Client> rbacV1;
    internal ж<rbacv1beta1.RbacV1beta1Client> rbacV1beta1;
    internal ж<rbacv1alpha1.RbacV1alpha1Client> rbacV1alpha1;
    internal ж<resourcev1.ResourceV1Client> resourceV1;
    internal ж<resourcev1beta2.ResourceV1beta2Client> resourceV1beta2;
    internal ж<resourcev1beta1.ResourceV1beta1Client> resourceV1beta1;
    internal ж<resourcev1alpha3.ResourceV1alpha3Client> resourceV1alpha3;
    internal ж<schedulingv1alpha3.SchedulingV1alpha3Client> schedulingV1alpha3;
    internal ж<schedulingv1beta1.SchedulingV1beta1Client> schedulingV1beta1;
    internal ж<schedulingv1.SchedulingV1Client> schedulingV1;
    internal ж<storagev1beta1.StorageV1beta1Client> storageV1beta1;
    internal ж<storagev1.StorageV1Client> storageV1;
    internal ж<storagev1alpha1.StorageV1alpha1Client> storageV1alpha1;
    internal ж<storagemigrationv1.StoragemigrationV1Client> storagemigrationV1;
    internal ж<storagemigrationv1beta1.StoragemigrationV1beta1Client> storagemigrationV1beta1;
}

internal static admissionregistrationv1.AdmissionregistrationV1Interface AdmissionregistrationV1⁔(/*this*/ ref Clientset c) {
    return new admissionregistrationv1.AdmissionregistrationV1ClientжAdmissionregistrationV1Interface(c.admissionregistrationV1);
}

internal static admissionregistrationv1alpha1.AdmissionregistrationV1alpha1Interface AdmissionregistrationV1alpha1⁔(/*this*/ ref Clientset c) {
    return new admissionregistrationv1alpha1.AdmissionregistrationV1alpha1ClientжAdmissionregistrationV1alpha1Interface(c.admissionregistrationV1alpha1);
}

internal static admissionregistrationv1beta1.AdmissionregistrationV1beta1Interface AdmissionregistrationV1beta1⁔(/*this*/ ref Clientset c) {
    return new admissionregistrationv1beta1.AdmissionregistrationV1beta1ClientжAdmissionregistrationV1beta1Interface(c.admissionregistrationV1beta1);
}

internal static internalv1alpha1.InternalV1alpha1Interface InternalV1alpha1⁔(/*this*/ ref Clientset c) {
    return new internalv1alpha1.InternalV1alpha1ClientжInternalV1alpha1Interface(c.internalV1alpha1);
}

internal static appsv1.AppsV1Interface AppsV1⁔(/*this*/ ref Clientset c) {
    return new appsv1.AppsV1ClientжAppsV1Interface(c.appsV1);
}

internal static appsv1beta1.AppsV1beta1Interface AppsV1beta1⁔(/*this*/ ref Clientset c) {
    return new appsv1beta1.AppsV1beta1ClientжAppsV1beta1Interface(c.appsV1beta1);
}

internal static appsv1beta2.AppsV1beta2Interface AppsV1beta2⁔(/*this*/ ref Clientset c) {
    return new appsv1beta2.AppsV1beta2ClientжAppsV1beta2Interface(c.appsV1beta2);
}

internal static authenticationv1.AuthenticationV1Interface AuthenticationV1⁔(/*this*/ ref Clientset c) {
    return new authenticationv1.AuthenticationV1ClientжAuthenticationV1Interface(c.authenticationV1);
}

internal static authenticationv1alpha1.AuthenticationV1alpha1Interface AuthenticationV1alpha1⁔(/*this*/ ref Clientset c) {
    return new authenticationv1alpha1.AuthenticationV1alpha1ClientжAuthenticationV1alpha1Interface(c.authenticationV1alpha1);
}

internal static authenticationv1beta1.AuthenticationV1beta1Interface AuthenticationV1beta1⁔(/*this*/ ref Clientset c) {
    return new authenticationv1beta1.AuthenticationV1beta1ClientжAuthenticationV1beta1Interface(c.authenticationV1beta1);
}

internal static authorizationv1.AuthorizationV1Interface AuthorizationV1⁔(/*this*/ ref Clientset c) {
    return new authorizationv1.AuthorizationV1ClientжAuthorizationV1Interface(c.authorizationV1);
}

internal static authorizationv1beta1.AuthorizationV1beta1Interface AuthorizationV1beta1⁔(/*this*/ ref Clientset c) {
    return new authorizationv1beta1.AuthorizationV1beta1ClientжAuthorizationV1beta1Interface(c.authorizationV1beta1);
}

internal static autoscalingv1.AutoscalingV1Interface AutoscalingV1⁔(/*this*/ ref Clientset c) {
    return new autoscalingv1.AutoscalingV1ClientжAutoscalingV1Interface(c.autoscalingV1);
}

internal static autoscalingv2.AutoscalingV2Interface AutoscalingV2⁔(/*this*/ ref Clientset c) {
    return new autoscalingv2.AutoscalingV2ClientжAutoscalingV2Interface(c.autoscalingV2);
}

internal static batchv1.BatchV1Interface BatchV1⁔(/*this*/ ref Clientset c) {
    return new batchv1.BatchV1ClientжBatchV1Interface(c.batchV1);
}

internal static batchv1beta1.BatchV1beta1Interface BatchV1beta1⁔(/*this*/ ref Clientset c) {
    return new batchv1beta1.BatchV1beta1ClientжBatchV1beta1Interface(c.batchV1beta1);
}

internal static certificatesv1.CertificatesV1Interface CertificatesV1⁔(/*this*/ ref Clientset c) {
    return new certificatesv1.CertificatesV1ClientжCertificatesV1Interface(c.certificatesV1);
}

internal static certificatesv1beta1.CertificatesV1beta1Interface CertificatesV1beta1⁔(/*this*/ ref Clientset c) {
    return new certificatesv1beta1.CertificatesV1beta1ClientжCertificatesV1beta1Interface(c.certificatesV1beta1);
}

internal static certificatesv1alpha1.CertificatesV1alpha1Interface CertificatesV1alpha1⁔(/*this*/ ref Clientset c) {
    return new certificatesv1alpha1.CertificatesV1alpha1ClientжCertificatesV1alpha1Interface(c.certificatesV1alpha1);
}

internal static coordinationv1alpha2.CoordinationV1alpha2Interface CoordinationV1alpha2⁔(/*this*/ ref Clientset c) {
    return new coordinationv1alpha2.CoordinationV1alpha2ClientжCoordinationV1alpha2Interface(c.coordinationV1alpha2);
}

internal static coordinationv1beta1.CoordinationV1beta1Interface CoordinationV1beta1⁔(/*this*/ ref Clientset c) {
    return new coordinationv1beta1.CoordinationV1beta1ClientжCoordinationV1beta1Interface(c.coordinationV1beta1);
}

internal static coordinationv1.CoordinationV1Interface CoordinationV1⁔(/*this*/ ref Clientset c) {
    return new coordinationv1.CoordinationV1ClientжCoordinationV1Interface(c.coordinationV1);
}

internal static corev1.CoreV1Interface CoreV1⁔(/*this*/ ref Clientset c) {
    return new corev1.CoreV1ClientжCoreV1Interface(c.coreV1);
}

internal static discoveryv1.DiscoveryV1Interface DiscoveryV1⁔(/*this*/ ref Clientset c) {
    return new discoveryv1.DiscoveryV1ClientжDiscoveryV1Interface(c.discoveryV1);
}

internal static discoveryv1beta1.DiscoveryV1beta1Interface DiscoveryV1beta1⁔(/*this*/ ref Clientset c) {
    return new discoveryv1beta1.DiscoveryV1beta1ClientжDiscoveryV1beta1Interface(c.discoveryV1beta1);
}

internal static eventsv1.EventsV1Interface EventsV1⁔(/*this*/ ref Clientset c) {
    return new eventsv1.EventsV1ClientжEventsV1Interface(c.eventsV1);
}

internal static eventsv1beta1.EventsV1beta1Interface EventsV1beta1⁔(/*this*/ ref Clientset c) {
    return new eventsv1beta1.EventsV1beta1ClientжEventsV1beta1Interface(c.eventsV1beta1);
}

internal static extensionsv1beta1.ExtensionsV1beta1Interface ExtensionsV1beta1⁔(/*this*/ ref Clientset c) {
    return new extensionsv1beta1.ExtensionsV1beta1ClientжExtensionsV1beta1Interface(c.extensionsV1beta1);
}

internal static flowcontrolv1.FlowcontrolV1Interface FlowcontrolV1⁔(/*this*/ ref Clientset c) {
    return new flowcontrolv1.FlowcontrolV1ClientжFlowcontrolV1Interface(c.flowcontrolV1);
}

internal static flowcontrolv1beta1.FlowcontrolV1beta1Interface FlowcontrolV1beta1⁔(/*this*/ ref Clientset c) {
    return new flowcontrolv1beta1.FlowcontrolV1beta1ClientжFlowcontrolV1beta1Interface(c.flowcontrolV1beta1);
}

internal static flowcontrolv1beta2.FlowcontrolV1beta2Interface FlowcontrolV1beta2⁔(/*this*/ ref Clientset c) {
    return new flowcontrolv1beta2.FlowcontrolV1beta2ClientжFlowcontrolV1beta2Interface(c.flowcontrolV1beta2);
}

internal static flowcontrolv1beta3.FlowcontrolV1beta3Interface FlowcontrolV1beta3⁔(/*this*/ ref Clientset c) {
    return new flowcontrolv1beta3.FlowcontrolV1beta3ClientжFlowcontrolV1beta3Interface(c.flowcontrolV1beta3);
}

internal static lifecyclev1alpha1.LifecycleV1alpha1Interface LifecycleV1alpha1⁔(/*this*/ ref Clientset c) {
    return new lifecyclev1alpha1.LifecycleV1alpha1ClientжLifecycleV1alpha1Interface(c.lifecycleV1alpha1);
}

internal static networkingv1.NetworkingV1Interface NetworkingV1⁔(/*this*/ ref Clientset c) {
    return new networkingv1.NetworkingV1ClientжNetworkingV1Interface(c.networkingV1);
}

internal static networkingv1beta1.NetworkingV1beta1Interface NetworkingV1beta1⁔(/*this*/ ref Clientset c) {
    return new networkingv1beta1.NetworkingV1beta1ClientжNetworkingV1beta1Interface(c.networkingV1beta1);
}

internal static nodev1.NodeV1Interface NodeV1⁔(/*this*/ ref Clientset c) {
    return new nodev1.NodeV1ClientжNodeV1Interface(c.nodeV1);
}

internal static nodev1alpha1.NodeV1alpha1Interface NodeV1alpha1⁔(/*this*/ ref Clientset c) {
    return new nodev1alpha1.NodeV1alpha1ClientжNodeV1alpha1Interface(c.nodeV1alpha1);
}

internal static nodev1beta1.NodeV1beta1Interface NodeV1beta1⁔(/*this*/ ref Clientset c) {
    return new nodev1beta1.NodeV1beta1ClientжNodeV1beta1Interface(c.nodeV1beta1);
}

internal static policyv1.PolicyV1Interface PolicyV1⁔(/*this*/ ref Clientset c) {
    return new policyv1.PolicyV1ClientжPolicyV1Interface(c.policyV1);
}

internal static policyv1beta1.PolicyV1beta1Interface PolicyV1beta1⁔(/*this*/ ref Clientset c) {
    return new policyv1beta1.PolicyV1beta1ClientжPolicyV1beta1Interface(c.policyV1beta1);
}

internal static rbacv1.RbacV1Interface RbacV1⁔(/*this*/ ref Clientset c) {
    return new rbacv1.RbacV1ClientжRbacV1Interface(c.rbacV1);
}

internal static rbacv1beta1.RbacV1beta1Interface RbacV1beta1⁔(/*this*/ ref Clientset c) {
    return new rbacv1beta1.RbacV1beta1ClientжRbacV1beta1Interface(c.rbacV1beta1);
}

internal static rbacv1alpha1.RbacV1alpha1Interface RbacV1alpha1⁔(/*this*/ ref Clientset c) {
    return new rbacv1alpha1.RbacV1alpha1ClientжRbacV1alpha1Interface(c.rbacV1alpha1);
}

internal static resourcev1.ResourceV1Interface ResourceV1⁔(/*this*/ ref Clientset c) {
    return new resourcev1.ResourceV1ClientжResourceV1Interface(c.resourceV1);
}

internal static resourcev1beta2.ResourceV1beta2Interface ResourceV1beta2⁔(/*this*/ ref Clientset c) {
    return new resourcev1beta2.ResourceV1beta2ClientжResourceV1beta2Interface(c.resourceV1beta2);
}

internal static resourcev1beta1.ResourceV1beta1Interface ResourceV1beta1⁔(/*this*/ ref Clientset c) {
    return new resourcev1beta1.ResourceV1beta1ClientжResourceV1beta1Interface(c.resourceV1beta1);
}

internal static resourcev1alpha3.ResourceV1alpha3Interface ResourceV1alpha3⁔(/*this*/ ref Clientset c) {
    return new resourcev1alpha3.ResourceV1alpha3ClientжResourceV1alpha3Interface(c.resourceV1alpha3);
}

internal static schedulingv1alpha3.SchedulingV1alpha3Interface SchedulingV1alpha3⁔(/*this*/ ref Clientset c) {
    return new schedulingv1alpha3.SchedulingV1alpha3ClientжSchedulingV1alpha3Interface(c.schedulingV1alpha3);
}

internal static schedulingv1beta1.SchedulingV1beta1Interface SchedulingV1beta1⁔(/*this*/ ref Clientset c) {
    return new schedulingv1beta1.SchedulingV1beta1ClientжSchedulingV1beta1Interface(c.schedulingV1beta1);
}

internal static schedulingv1.SchedulingV1Interface SchedulingV1⁔(/*this*/ ref Clientset c) {
    return new schedulingv1.SchedulingV1ClientжSchedulingV1Interface(c.schedulingV1);
}

internal static storagev1beta1.StorageV1beta1Interface StorageV1beta1⁔(/*this*/ ref Clientset c) {
    return new storagev1beta1.StorageV1beta1ClientжStorageV1beta1Interface(c.storageV1beta1);
}

internal static storagev1.StorageV1Interface StorageV1⁔(/*this*/ ref Clientset c) {
    return new storagev1.StorageV1ClientжStorageV1Interface(c.storageV1);
}

internal static storagev1alpha1.StorageV1alpha1Interface StorageV1alpha1⁔(/*this*/ ref Clientset c) {
    return new storagev1alpha1.StorageV1alpha1ClientжStorageV1alpha1Interface(c.storageV1alpha1);
}

internal static storagemigrationv1.StoragemigrationV1Interface StoragemigrationV1⁔(/*this*/ ref Clientset c) {
    return new storagemigrationv1.StoragemigrationV1ClientжStoragemigrationV1Interface(c.storagemigrationV1);
}

internal static storagemigrationv1beta1.StoragemigrationV1beta1Interface StoragemigrationV1beta1⁔(/*this*/ ref Clientset c) {
    return new storagemigrationv1beta1.StoragemigrationV1beta1ClientжStoragemigrationV1beta1Interface(c.storagemigrationV1beta1);
}

internal static discovery.DiscoveryInterfaces Discovery⁔(/*this*/ ж<Clientset> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return default;
    }
    return new discovery.DiscoveryClientжDiscoveryInterfaces(c.DiscoveryClient);
}

public static (ж<Clientset>, error) NewForConfig(ж<Δrest.Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var configShallowCopy = ref heap<Δrest.Config>(c, out var ᏑconfigShallowCopy);

    if (configShallowCopy.UserAgent == ""u8) {
        configShallowCopy.UserAgent = Δrest.DefaultKubernetesUserAgent();
    }

    var (httpClient, err) = Δrest.HTTPClientFor(ᏑconfigShallowCopy);
    if (err != nil) {
        return (default, err);
    }

    return NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
}

public static (ж<Clientset>, error) NewForConfigAndClient(ж<Δrest.Config> Ꮡc, ж<http.Client> httpClient) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var configShallowCopy = ref heap<Δrest.Config>(c, out var ᏑconfigShallowCopy);
    if (configShallowCopy.RateLimiter == nil && configShallowCopy.QPS > 0F) {
        if (configShallowCopy.Burst <= 0) {
            return (default, fmt.Errorf("burst is required to be greater than 0 when RateLimiter is not set and QPS is set to greater than 0"u8));
        }
        configShallowCopy.RateLimiter = flowcontrol.NewTokenBucketRateLimiter(configShallowCopy.QPS, configShallowCopy.Burst);
    }

    ref var cs = ref heap(new Clientset(), out var Ꮡcs);
    error err = default;
    (cs.admissionregistrationV1, err) = admissionregistrationv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.admissionregistrationV1alpha1, err) = admissionregistrationv1alpha1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.admissionregistrationV1beta1, err) = admissionregistrationv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.internalV1alpha1, err) = internalv1alpha1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.appsV1, err) = appsv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.appsV1beta1, err) = appsv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.appsV1beta2, err) = appsv1beta2.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.authenticationV1, err) = authenticationv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.authenticationV1alpha1, err) = authenticationv1alpha1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.authenticationV1beta1, err) = authenticationv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.authorizationV1, err) = authorizationv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.authorizationV1beta1, err) = authorizationv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.autoscalingV1, err) = autoscalingv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.autoscalingV2, err) = autoscalingv2.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.batchV1, err) = batchv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.batchV1beta1, err) = batchv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.certificatesV1, err) = certificatesv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.certificatesV1beta1, err) = certificatesv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.certificatesV1alpha1, err) = certificatesv1alpha1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.coordinationV1alpha2, err) = coordinationv1alpha2.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.coordinationV1beta1, err) = coordinationv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.coordinationV1, err) = coordinationv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.coreV1, err) = corev1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.discoveryV1, err) = discoveryv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.discoveryV1beta1, err) = discoveryv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.eventsV1, err) = eventsv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.eventsV1beta1, err) = eventsv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.extensionsV1beta1, err) = extensionsv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.flowcontrolV1, err) = flowcontrolv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.flowcontrolV1beta1, err) = flowcontrolv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.flowcontrolV1beta2, err) = flowcontrolv1beta2.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.flowcontrolV1beta3, err) = flowcontrolv1beta3.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.lifecycleV1alpha1, err) = lifecyclev1alpha1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.networkingV1, err) = networkingv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.networkingV1beta1, err) = networkingv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.nodeV1, err) = nodev1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.nodeV1alpha1, err) = nodev1alpha1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.nodeV1beta1, err) = nodev1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.policyV1, err) = policyv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.policyV1beta1, err) = policyv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.rbacV1, err) = rbacv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.rbacV1beta1, err) = rbacv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.rbacV1alpha1, err) = rbacv1alpha1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.resourceV1, err) = resourcev1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.resourceV1beta2, err) = resourcev1beta2.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.resourceV1beta1, err) = resourcev1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.resourceV1alpha3, err) = resourcev1alpha3.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.schedulingV1alpha3, err) = schedulingv1alpha3.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.schedulingV1beta1, err) = schedulingv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.schedulingV1, err) = schedulingv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.storageV1beta1, err) = storagev1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.storageV1, err) = storagev1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.storageV1alpha1, err) = storagev1alpha1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.storagemigrationV1, err) = storagemigrationv1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    (cs.storagemigrationV1beta1, err) = storagemigrationv1beta1.NewForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }

    (cs.DiscoveryClient, err) = discovery.NewDiscoveryClientForConfigAndClient(ᏑconfigShallowCopy, httpClient);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡcs, default);
}

public static ж<Clientset> NewForConfigOrDie(ж<Δrest.Config> c) {
    var (cs, err) = NewForConfig(c);
    if (err != nil) {
        throw panic(err);
    }
    return cs;
}

public static ж<Clientset> New(Δrest.Interface c) {
    ref var cs = ref heap(new Clientset(), out var Ꮡcs);
    cs.admissionregistrationV1 = admissionregistrationv1.New(c);
    cs.admissionregistrationV1alpha1 = admissionregistrationv1alpha1.New(c);
    cs.admissionregistrationV1beta1 = admissionregistrationv1beta1.New(c);
    cs.internalV1alpha1 = internalv1alpha1.New(c);
    cs.appsV1 = appsv1.New(c);
    cs.appsV1beta1 = appsv1beta1.New(c);
    cs.appsV1beta2 = appsv1beta2.New(c);
    cs.authenticationV1 = authenticationv1.New(c);
    cs.authenticationV1alpha1 = authenticationv1alpha1.New(c);
    cs.authenticationV1beta1 = authenticationv1beta1.New(c);
    cs.authorizationV1 = authorizationv1.New(c);
    cs.authorizationV1beta1 = authorizationv1beta1.New(c);
    cs.autoscalingV1 = autoscalingv1.New(c);
    cs.autoscalingV2 = autoscalingv2.New(c);
    cs.batchV1 = batchv1.New(c);
    cs.batchV1beta1 = batchv1beta1.New(c);
    cs.certificatesV1 = certificatesv1.New(c);
    cs.certificatesV1beta1 = certificatesv1beta1.New(c);
    cs.certificatesV1alpha1 = certificatesv1alpha1.New(c);
    cs.coordinationV1alpha2 = coordinationv1alpha2.New(c);
    cs.coordinationV1beta1 = coordinationv1beta1.New(c);
    cs.coordinationV1 = coordinationv1.New(c);
    cs.coreV1 = corev1.New(c);
    cs.discoveryV1 = discoveryv1.New(c);
    cs.discoveryV1beta1 = discoveryv1beta1.New(c);
    cs.eventsV1 = eventsv1.New(c);
    cs.eventsV1beta1 = eventsv1beta1.New(c);
    cs.extensionsV1beta1 = extensionsv1beta1.New(c);
    cs.flowcontrolV1 = flowcontrolv1.New(c);
    cs.flowcontrolV1beta1 = flowcontrolv1beta1.New(c);
    cs.flowcontrolV1beta2 = flowcontrolv1beta2.New(c);
    cs.flowcontrolV1beta3 = flowcontrolv1beta3.New(c);
    cs.lifecycleV1alpha1 = lifecyclev1alpha1.New(c);
    cs.networkingV1 = networkingv1.New(c);
    cs.networkingV1beta1 = networkingv1beta1.New(c);
    cs.nodeV1 = nodev1.New(c);
    cs.nodeV1alpha1 = nodev1alpha1.New(c);
    cs.nodeV1beta1 = nodev1beta1.New(c);
    cs.policyV1 = policyv1.New(c);
    cs.policyV1beta1 = policyv1beta1.New(c);
    cs.rbacV1 = rbacv1.New(c);
    cs.rbacV1beta1 = rbacv1beta1.New(c);
    cs.rbacV1alpha1 = rbacv1alpha1.New(c);
    cs.resourceV1 = resourcev1.New(c);
    cs.resourceV1beta2 = resourcev1beta2.New(c);
    cs.resourceV1beta1 = resourcev1beta1.New(c);
    cs.resourceV1alpha3 = resourcev1alpha3.New(c);
    cs.schedulingV1alpha3 = schedulingv1alpha3.New(c);
    cs.schedulingV1beta1 = schedulingv1beta1.New(c);
    cs.schedulingV1 = schedulingv1.New(c);
    cs.storageV1beta1 = storagev1beta1.New(c);
    cs.storageV1 = storagev1.New(c);
    cs.storageV1alpha1 = storagev1alpha1.New(c);
    cs.storagemigrationV1 = storagemigrationv1.New(c);
    cs.storagemigrationV1beta1 = storagemigrationv1beta1.New(c);

    cs.DiscoveryClient = discovery.NewDiscoveryClient(c);
    return Ꮡcs;
}

} // end kubernetes_package
