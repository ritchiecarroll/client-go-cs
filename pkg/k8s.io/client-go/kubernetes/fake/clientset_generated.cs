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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurations = global::go.k8s.io.client_go.applyconfigurations_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using fakediscovery = global::go.k8s.io.client_go.discovery.fake_package;
using clientset = global::go.k8s.io.client_go.kubernetes_package;
using admissionregistrationv1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package;
using fakeadmissionregistrationv1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1.fake_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package;
using fakeadmissionregistrationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1.fake_package;
using admissionregistrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;
using fakeadmissionregistrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1.fake_package;
using internalv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package;
using fakeinternalv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1.fake_package;
using appsv1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package;
using fakeappsv1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1.fake_package;
using appsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package;
using fakeappsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1.fake_package;
using appsv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
using fakeappsv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2.fake_package;
using authenticationv1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1_package;
using fakeauthenticationv1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1.fake_package;
using authenticationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package;
using fakeauthenticationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1.fake_package;
using authenticationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package;
using fakeauthenticationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1.fake_package;
using authorizationv1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1_package;
using fakeauthorizationv1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1.fake_package;
using authorizationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package;
using fakeauthorizationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1.fake_package;
using autoscalingv1 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package;
using fakeautoscalingv1 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1.fake_package;
using autoscalingv2 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package;
using fakeautoscalingv2 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2.fake_package;
using batchv1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1_package;
using fakebatchv1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1.fake_package;
using batchv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package;
using fakebatchv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1.fake_package;
using certificatesv1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1_package;
using fakecertificatesv1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1.fake_package;
using certificatesv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package;
using fakecertificatesv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1.fake_package;
using certificatesv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;
using fakecertificatesv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1.fake_package;
using coordinationv1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package;
using fakecoordinationv1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1.fake_package;
using coordinationv1alpha2 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package;
using fakecoordinationv1alpha2 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2.fake_package;
using coordinationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package;
using fakecoordinationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1.fake_package;
using corev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using fakecorev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1.fake_package;
using discoveryv1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1_package;
using fakediscoveryv1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1.fake_package;
using discoveryv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package;
using fakediscoveryv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1.fake_package;
using eventsv1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1_package;
using fakeeventsv1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1.fake_package;
using eventsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package;
using fakeeventsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1.fake_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using fakeextensionsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1.fake_package;
using flowcontrolv1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package;
using fakeflowcontrolv1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1.fake_package;
using flowcontrolv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package;
using fakeflowcontrolv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1.fake_package;
using flowcontrolv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package;
using fakeflowcontrolv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2.fake_package;
using flowcontrolv1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;
using fakeflowcontrolv1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3.fake_package;
using lifecyclev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package;
using fakelifecyclev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1.fake_package;
using networkingv1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package;
using fakenetworkingv1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1.fake_package;
using networkingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package;
using fakenetworkingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1.fake_package;
using nodev1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1_package;
using fakenodev1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1.fake_package;
using nodev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package;
using fakenodev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1.fake_package;
using nodev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1beta1_package;
using fakenodev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1beta1.fake_package;
using policyv1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1_package;
using fakepolicyv1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1.fake_package;
using policyv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package;
using fakepolicyv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1.fake_package;
using rbacv1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1_package;
using fakerbacv1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1.fake_package;
using rbacv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;
using fakerbacv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1.fake_package;
using rbacv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package;
using fakerbacv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1.fake_package;
using resourcev1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1_package;
using fakeresourcev1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1.fake_package;
using resourcev1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package;
using fakeresourcev1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3.fake_package;
using resourcev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package;
using fakeresourcev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1.fake_package;
using resourcev1beta2 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package;
using fakeresourcev1beta2 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2.fake_package;
using schedulingv1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1_package;
using fakeschedulingv1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1.fake_package;
using schedulingv1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package;
using fakeschedulingv1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3.fake_package;
using schedulingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package;
using fakeschedulingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1.fake_package;
using storagev1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1_package;
using fakestoragev1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1.fake_package;
using storagev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package;
using fakestoragev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1.fake_package;
using storagev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package;
using fakestoragev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1.fake_package;
using storagemigrationv1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1_package;
using fakestoragemigrationv1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1.fake_package;
using storagemigrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package;
using fakestoragemigrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1.fake_package;
using testing = global::go.k8s.io.client_go.testing_package;
using @internal = global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;
using fake = global::go.k8s.io.client_go.discovery.fake_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1alpha2 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package;
using v1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;
using v2 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package;
using ꓸꓸꓸruntimeꓸObject = variadic<global::go.k8s.io.apimachinery.pkg.runtime_package.Object>;

partial class fake_package {

public static ж<Clientset> NewSimpleClientset(params ꓸꓸꓸruntimeꓸObject objectsʗp) {
    var objects = objectsʗp.sslice();

    var evalᴛ1 = codecs.UniversalDecoder();
    var o = testing.NewObjectTracker(new runtime_SchemeжObjectScheme(scheme), evalᴛ1);
    foreach (var (_, obj) in range(objects)) {
        var err = o.Add(obj); if (err != nil) {
            throw panic(err);
        }
    }

    var cs = Ꮡ(new Clientset(tracker: o));
    cs.discovery = Ꮡ(new fakediscovery.FakeDiscovery(Fake: cs.ᏑFake));
    cs.of(Clientset.ᏑFake).AddReactor("*", "*", testing.ObjectReaction(o));
    var oʗ1 = o;
    cs.of(Clientset.ᏑFake).AddWatchReactor("*", [GoFunc("NewSimpleClientset.func1")] (testing.Action action) => {
        error err = default;
        metav1.ListOptions opts = new(nil);
        var (watchAction, ok) = action._<testing.WatchActionImpl>(ᐧ); if (ok) {
            opts = watchAction.ListOptions;
        }
        var gvr = action.GetResource();
        @string ns = action.GetNamespace();
        (var watchΔ1, err) = oʗ1.Watch(gvr, ns, opts);
        if (err != nil) {
            return (false, default, err);
        }
        return (true, watchΔ1, default);
    });

    return cs;
}

partial struct Clientset {
    /*embed*/ public global::go.k8s.io.client_go.testing_package.Fake Fake;
    internal ж<fakediscovery.FakeDiscovery> discovery;
    internal testing.ObjectTracker tracker;
}

internal static discovery.DiscoveryInterfaces Discovery⁔(/*this*/ ref Clientset c) {
    return new fake_FakeDiscoveryжDiscoveryInterfaces(c.discovery);
}

internal static testing.ObjectTracker Tracker⁔(/*this*/ ref Clientset c) {
    return c.tracker;
}

internal static bool IsWatchListSemanticsUnSupported⁔(/*this*/ ref Clientset c) {
    return true;
}

public static ж<Clientset> NewClientset(params ꓸꓸꓸruntimeꓸObject objectsʗp) {
    var objects = objectsʗp.sslice();

    var evalᴛ1 = codecs.UniversalDecoder();
    var evalᴛ2 = applyconfigurations.NewTypeConverter(scheme);
    var o = testing.NewFieldManagedObjectTracker(
        scheme,
        evalᴛ1,
        evalᴛ2);
    foreach (var (_, obj) in range(objects)) {
        var err = o.Add(obj); if (err != nil) {
            throw panic(err);
        }
    }

    var cs = Ꮡ(new Clientset(tracker: o));
    cs.discovery = Ꮡ(new fakediscovery.FakeDiscovery(Fake: cs.ᏑFake));
    cs.of(Clientset.ᏑFake).AddReactor("*", "*", testing.ObjectReaction(o));
    var oʗ1 = o;
    cs.of(Clientset.ᏑFake).AddWatchReactor("*", [GoFunc("NewClientset.func1")] (testing.Action action) => {
        error err = default;
        metav1.ListOptions opts = new(nil);
        var (watchAction, ok) = action._<testing.WatchActionImpl>(ᐧ); if (ok) {
            opts = watchAction.ListOptions;
        }
        var gvr = action.GetResource();
        @string ns = action.GetNamespace();
        (var watchΔ1, err) = oʗ1.Watch(gvr, ns, opts);
        if (err != nil) {
            return (false, default, err);
        }
        return (true, watchΔ1, default);
    });

    return cs;
}

internal static clientset.Interface _ᴛ1ʗ = new ClientsetжInterface(Ꮡ(new Clientset()));
internal static testing.FakeClient _ᴛ2ʗ = new ClientsetжFakeClient(Ꮡ(new Clientset()));

internal static admissionregistrationv1.AdmissionregistrationV1Interface AdmissionregistrationV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAdmissionregistrationV1жAdmissionregistrationV1Interface(Ꮡ(new fakeadmissionregistrationv1.FakeAdmissionregistrationV1(Fake: Ꮡc.ᏑFake)));
}

internal static admissionregistrationv1alpha1.AdmissionregistrationV1alpha1Interface AdmissionregistrationV1alpha1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAdmissionregistrationV1alpha1жAdmissionregistrationV1alpha1Interface(Ꮡ(new fakeadmissionregistrationv1alpha1.FakeAdmissionregistrationV1alpha1(Fake: Ꮡc.ᏑFake)));
}

internal static admissionregistrationv1beta1.AdmissionregistrationV1beta1Interface AdmissionregistrationV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAdmissionregistrationV1beta1жAdmissionregistrationV1beta1Interface(Ꮡ(new fakeadmissionregistrationv1beta1.FakeAdmissionregistrationV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static internalv1alpha1.InternalV1alpha1Interface InternalV1alpha1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeInternalV1alpha1жInternalV1alpha1Interface(Ꮡ(new fakeinternalv1alpha1.FakeInternalV1alpha1(Fake: Ꮡc.ᏑFake)));
}

internal static appsv1.AppsV1Interface AppsV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAppsV1жAppsV1Interface(Ꮡ(new fakeappsv1.FakeAppsV1(Fake: Ꮡc.ᏑFake)));
}

internal static appsv1beta1.AppsV1beta1Interface AppsV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAppsV1beta1жAppsV1beta1Interface(Ꮡ(new fakeappsv1beta1.FakeAppsV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static appsv1beta2.AppsV1beta2Interface AppsV1beta2⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAppsV1beta2жAppsV1beta2Interface(Ꮡ(new fakeappsv1beta2.FakeAppsV1beta2(Fake: Ꮡc.ᏑFake)));
}

internal static authenticationv1.AuthenticationV1Interface AuthenticationV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAuthenticationV1жAuthenticationV1Interface(Ꮡ(new fakeauthenticationv1.FakeAuthenticationV1(Fake: Ꮡc.ᏑFake)));
}

internal static authenticationv1alpha1.AuthenticationV1alpha1Interface AuthenticationV1alpha1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAuthenticationV1alpha1жAuthenticationV1alpha1Interface(Ꮡ(new fakeauthenticationv1alpha1.FakeAuthenticationV1alpha1(Fake: Ꮡc.ᏑFake)));
}

internal static authenticationv1beta1.AuthenticationV1beta1Interface AuthenticationV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAuthenticationV1beta1жAuthenticationV1beta1Interface(Ꮡ(new fakeauthenticationv1beta1.FakeAuthenticationV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static authorizationv1.AuthorizationV1Interface AuthorizationV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAuthorizationV1жAuthorizationV1Interface(Ꮡ(new fakeauthorizationv1.FakeAuthorizationV1(Fake: Ꮡc.ᏑFake)));
}

internal static authorizationv1beta1.AuthorizationV1beta1Interface AuthorizationV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAuthorizationV1beta1жAuthorizationV1beta1Interface(Ꮡ(new fakeauthorizationv1beta1.FakeAuthorizationV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static autoscalingv1.AutoscalingV1Interface AutoscalingV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAutoscalingV1жAutoscalingV1Interface(Ꮡ(new fakeautoscalingv1.FakeAutoscalingV1(Fake: Ꮡc.ᏑFake)));
}

internal static autoscalingv2.AutoscalingV2Interface AutoscalingV2⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeAutoscalingV2жAutoscalingV2Interface(Ꮡ(new fakeautoscalingv2.FakeAutoscalingV2(Fake: Ꮡc.ᏑFake)));
}

internal static batchv1.BatchV1Interface BatchV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeBatchV1жBatchV1Interface(Ꮡ(new fakebatchv1.FakeBatchV1(Fake: Ꮡc.ᏑFake)));
}

internal static batchv1beta1.BatchV1beta1Interface BatchV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeBatchV1beta1жBatchV1beta1Interface(Ꮡ(new fakebatchv1beta1.FakeBatchV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static certificatesv1.CertificatesV1Interface CertificatesV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeCertificatesV1жCertificatesV1Interface(Ꮡ(new fakecertificatesv1.FakeCertificatesV1(Fake: Ꮡc.ᏑFake)));
}

internal static certificatesv1beta1.CertificatesV1beta1Interface CertificatesV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeCertificatesV1beta1жCertificatesV1beta1Interface(Ꮡ(new fakecertificatesv1beta1.FakeCertificatesV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static certificatesv1alpha1.CertificatesV1alpha1Interface CertificatesV1alpha1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeCertificatesV1alpha1жCertificatesV1alpha1Interface(Ꮡ(new fakecertificatesv1alpha1.FakeCertificatesV1alpha1(Fake: Ꮡc.ᏑFake)));
}

internal static coordinationv1alpha2.CoordinationV1alpha2Interface CoordinationV1alpha2⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeCoordinationV1alpha2жCoordinationV1alpha2Interface(Ꮡ(new fakecoordinationv1alpha2.FakeCoordinationV1alpha2(Fake: Ꮡc.ᏑFake)));
}

internal static coordinationv1beta1.CoordinationV1beta1Interface CoordinationV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeCoordinationV1beta1жCoordinationV1beta1Interface(Ꮡ(new fakecoordinationv1beta1.FakeCoordinationV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static coordinationv1.CoordinationV1Interface CoordinationV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeCoordinationV1жCoordinationV1Interface(Ꮡ(new fakecoordinationv1.FakeCoordinationV1(Fake: Ꮡc.ᏑFake)));
}

internal static corev1.CoreV1Interface CoreV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeCoreV1жCoreV1Interface(Ꮡ(new fakecorev1.FakeCoreV1(Fake: Ꮡc.ᏑFake)));
}

internal static discoveryv1.DiscoveryV1Interface DiscoveryV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeDiscoveryV1жDiscoveryV1Interface(Ꮡ(new fakediscoveryv1.FakeDiscoveryV1(Fake: Ꮡc.ᏑFake)));
}

internal static discoveryv1beta1.DiscoveryV1beta1Interface DiscoveryV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeDiscoveryV1beta1жDiscoveryV1beta1Interface(Ꮡ(new fakediscoveryv1beta1.FakeDiscoveryV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static eventsv1.EventsV1Interface EventsV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeEventsV1жEventsV1Interface(Ꮡ(new fakeeventsv1.FakeEventsV1(Fake: Ꮡc.ᏑFake)));
}

internal static eventsv1beta1.EventsV1beta1Interface EventsV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeEventsV1beta1жEventsV1beta1Interface(Ꮡ(new fakeeventsv1beta1.FakeEventsV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static extensionsv1beta1.ExtensionsV1beta1Interface ExtensionsV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeExtensionsV1beta1жExtensionsV1beta1Interface(Ꮡ(new fakeextensionsv1beta1.FakeExtensionsV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static flowcontrolv1.FlowcontrolV1Interface FlowcontrolV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeFlowcontrolV1жFlowcontrolV1Interface(Ꮡ(new fakeflowcontrolv1.FakeFlowcontrolV1(Fake: Ꮡc.ᏑFake)));
}

internal static flowcontrolv1beta1.FlowcontrolV1beta1Interface FlowcontrolV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeFlowcontrolV1beta1жFlowcontrolV1beta1Interface(Ꮡ(new fakeflowcontrolv1beta1.FakeFlowcontrolV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static flowcontrolv1beta2.FlowcontrolV1beta2Interface FlowcontrolV1beta2⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeFlowcontrolV1beta2жFlowcontrolV1beta2Interface(Ꮡ(new fakeflowcontrolv1beta2.FakeFlowcontrolV1beta2(Fake: Ꮡc.ᏑFake)));
}

internal static flowcontrolv1beta3.FlowcontrolV1beta3Interface FlowcontrolV1beta3⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeFlowcontrolV1beta3жFlowcontrolV1beta3Interface(Ꮡ(new fakeflowcontrolv1beta3.FakeFlowcontrolV1beta3(Fake: Ꮡc.ᏑFake)));
}

internal static lifecyclev1alpha1.LifecycleV1alpha1Interface LifecycleV1alpha1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeLifecycleV1alpha1жLifecycleV1alpha1Interface(Ꮡ(new fakelifecyclev1alpha1.FakeLifecycleV1alpha1(Fake: Ꮡc.ᏑFake)));
}

internal static networkingv1.NetworkingV1Interface NetworkingV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeNetworkingV1жNetworkingV1Interface(Ꮡ(new fakenetworkingv1.FakeNetworkingV1(Fake: Ꮡc.ᏑFake)));
}

internal static networkingv1beta1.NetworkingV1beta1Interface NetworkingV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeNetworkingV1beta1жNetworkingV1beta1Interface(Ꮡ(new fakenetworkingv1beta1.FakeNetworkingV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static nodev1.NodeV1Interface NodeV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeNodeV1жNodeV1Interface(Ꮡ(new fakenodev1.FakeNodeV1(Fake: Ꮡc.ᏑFake)));
}

internal static nodev1alpha1.NodeV1alpha1Interface NodeV1alpha1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeNodeV1alpha1жNodeV1alpha1Interface(Ꮡ(new fakenodev1alpha1.FakeNodeV1alpha1(Fake: Ꮡc.ᏑFake)));
}

internal static nodev1beta1.NodeV1beta1Interface NodeV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeNodeV1beta1жNodeV1beta1Interface(Ꮡ(new fakenodev1beta1.FakeNodeV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static policyv1.PolicyV1Interface PolicyV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakePolicyV1жPolicyV1Interface(Ꮡ(new fakepolicyv1.FakePolicyV1(Fake: Ꮡc.ᏑFake)));
}

internal static policyv1beta1.PolicyV1beta1Interface PolicyV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakePolicyV1beta1жPolicyV1beta1Interface(Ꮡ(new fakepolicyv1beta1.FakePolicyV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static rbacv1.RbacV1Interface RbacV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeRbacV1жRbacV1Interface(Ꮡ(new fakerbacv1.FakeRbacV1(Fake: Ꮡc.ᏑFake)));
}

internal static rbacv1beta1.RbacV1beta1Interface RbacV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeRbacV1beta1жRbacV1beta1Interface(Ꮡ(new fakerbacv1beta1.FakeRbacV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static rbacv1alpha1.RbacV1alpha1Interface RbacV1alpha1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeRbacV1alpha1жRbacV1alpha1Interface(Ꮡ(new fakerbacv1alpha1.FakeRbacV1alpha1(Fake: Ꮡc.ᏑFake)));
}

internal static resourcev1.ResourceV1Interface ResourceV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeResourceV1жResourceV1Interface(Ꮡ(new fakeresourcev1.FakeResourceV1(Fake: Ꮡc.ᏑFake)));
}

internal static resourcev1beta2.ResourceV1beta2Interface ResourceV1beta2⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeResourceV1beta2жResourceV1beta2Interface(Ꮡ(new fakeresourcev1beta2.FakeResourceV1beta2(Fake: Ꮡc.ᏑFake)));
}

internal static resourcev1beta1.ResourceV1beta1Interface ResourceV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeResourceV1beta1жResourceV1beta1Interface(Ꮡ(new fakeresourcev1beta1.FakeResourceV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static resourcev1alpha3.ResourceV1alpha3Interface ResourceV1alpha3⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeResourceV1alpha3жResourceV1alpha3Interface(Ꮡ(new fakeresourcev1alpha3.FakeResourceV1alpha3(Fake: Ꮡc.ᏑFake)));
}

internal static schedulingv1alpha3.SchedulingV1alpha3Interface SchedulingV1alpha3⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeSchedulingV1alpha3жSchedulingV1alpha3Interface(Ꮡ(new fakeschedulingv1alpha3.FakeSchedulingV1alpha3(Fake: Ꮡc.ᏑFake)));
}

internal static schedulingv1beta1.SchedulingV1beta1Interface SchedulingV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeSchedulingV1beta1жSchedulingV1beta1Interface(Ꮡ(new fakeschedulingv1beta1.FakeSchedulingV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static schedulingv1.SchedulingV1Interface SchedulingV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeSchedulingV1жSchedulingV1Interface(Ꮡ(new fakeschedulingv1.FakeSchedulingV1(Fake: Ꮡc.ᏑFake)));
}

internal static storagev1beta1.StorageV1beta1Interface StorageV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeStorageV1beta1жStorageV1beta1Interface(Ꮡ(new fakestoragev1beta1.FakeStorageV1beta1(Fake: Ꮡc.ᏑFake)));
}

internal static storagev1.StorageV1Interface StorageV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeStorageV1жStorageV1Interface(Ꮡ(new fakestoragev1.FakeStorageV1(Fake: Ꮡc.ᏑFake)));
}

internal static storagev1alpha1.StorageV1alpha1Interface StorageV1alpha1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeStorageV1alpha1жStorageV1alpha1Interface(Ꮡ(new fakestoragev1alpha1.FakeStorageV1alpha1(Fake: Ꮡc.ᏑFake)));
}

internal static storagemigrationv1.StoragemigrationV1Interface StoragemigrationV1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeStoragemigrationV1жStoragemigrationV1Interface(Ꮡ(new fakestoragemigrationv1.FakeStoragemigrationV1(Fake: Ꮡc.ᏑFake)));
}

internal static storagemigrationv1beta1.StoragemigrationV1beta1Interface StoragemigrationV1beta1⁔(/*this*/ ж<Clientset> Ꮡc) {
    return new fake_FakeStoragemigrationV1beta1жStoragemigrationV1beta1Interface(Ꮡ(new fakestoragemigrationv1beta1.FakeStoragemigrationV1beta1(Fake: Ꮡc.ᏑFake)));
}

} // end fake_package
