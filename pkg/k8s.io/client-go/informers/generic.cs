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
using v1 = global::go.k8s.io.api.admissionregistration.v1_package;
using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using v1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using apiserverinternalv1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;
using appsv1 = global::go.k8s.io.api.apps.v1_package;
using appsv1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using v1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using v2 = global::go.k8s.io.api.autoscaling.v2_package;
using batchv1 = global::go.k8s.io.api.batch.v1_package;
using batchv1beta1 = global::go.k8s.io.api.batch.v1beta1_package;
using certificatesv1 = global::go.k8s.io.api.certificates.v1_package;
using certificatesv1alpha1 = global::go.k8s.io.api.certificates.v1alpha1_package;
using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using coordinationv1 = global::go.k8s.io.api.coordination.v1_package;
using v1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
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
using v1beta3 = global::go.k8s.io.api.flowcontrol.v1beta3_package;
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
using v1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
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
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using admissionregistration = global::go.k8s.io.client_go.informers.admissionregistration_package;
using apiserverinternal = global::go.k8s.io.client_go.informers.apiserverinternal_package;
using apps = global::go.k8s.io.client_go.informers.apps_package;
using autoscaling = global::go.k8s.io.client_go.informers.autoscaling_package;
using batch = global::go.k8s.io.client_go.informers.batch_package;
using certificates = global::go.k8s.io.client_go.informers.certificates_package;
using coordination = global::go.k8s.io.client_go.informers.coordination_package;
using core = global::go.k8s.io.client_go.informers.core_package;
using discovery = global::go.k8s.io.client_go.informers.discovery_package;
using events = global::go.k8s.io.client_go.informers.events_package;
using extensions = global::go.k8s.io.client_go.informers.extensions_package;
using flowcontrol = global::go.k8s.io.client_go.informers.flowcontrol_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.informers.admissionregistration;
using global::go.k8s.io.client_go.informers.apiserverinternal;
using global::go.k8s.io.client_go.informers.apps;
using global::go.k8s.io.client_go.informers.autoscaling;
using global::go.k8s.io.client_go.informers.batch;
using global::go.k8s.io.client_go.informers.certificates;
using global::go.k8s.io.client_go.informers.coordination;
using global::go.k8s.io.client_go.informers.core;
using global::go.k8s.io.client_go.informers.discovery;
using global::go.k8s.io.client_go.informers.events;
using global::go.k8s.io.client_go.informers.extensions;
using global::go.k8s.io.client_go.informers.flowcontrol;
using global::go.k8s.io.client_go.informers.lifecycle;
using global::go.k8s.io.client_go.informers.networking;
using global::go.k8s.io.client_go.informers.node;
using global::go.k8s.io.client_go.informers.policy;
using global::go.k8s.io.client_go.informers.rbac;
using global::go.k8s.io.client_go.informers.resource;
using global::go.k8s.io.client_go.informers.scheduling;
using global::go.k8s.io.client_go.informers.storage;
using global::go.k8s.io.client_go.informers.storagemigration;
using global::go.k8s.io.client_go.tools;
using lifecycle = global::go.k8s.io.client_go.informers.lifecycle_package;
using networking = global::go.k8s.io.client_go.informers.networking_package;
using node = global::go.k8s.io.client_go.informers.node_package;
using policy = global::go.k8s.io.client_go.informers.policy_package;
using rbac = global::go.k8s.io.client_go.informers.rbac_package;
using resource = global::go.k8s.io.client_go.informers.resource_package;
using scheduling = global::go.k8s.io.client_go.informers.scheduling_package;
using storage = global::go.k8s.io.client_go.informers.storage_package;
using storagemigration = global::go.k8s.io.client_go.informers.storagemigration_package;

partial class informers_package {

partial interface GenericInformer {
    cache.SharedIndexInformer Informer();
    cache.GenericLister Lister();
}

partial struct genericInformer {
    internal cache.SharedIndexInformer informer;
    internal schema.GroupResource resource;
}

internal static cache.SharedIndexInformer Informer⁔(/*this*/ ref genericInformer f) {
    return f.informer;
}

internal static partial cache.GenericLister Lister⁔(/*this*/ ref genericInformer f) {
    return cache.NewGenericLister(f.Informer().GetIndexer(), f.resource);
}

internal static (GenericInformer, error) ForResource⁔(/*this*/ ж<sharedInformerFactory> Ꮡf, schema.GroupVersionResource resource) {
    switch (resource) {
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithResource("mutatingadmissionpolicies"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1().MutatingAdmissionPolicies().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithResource("mutatingadmissionpolicybindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1().MutatingAdmissionPolicyBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithResource("mutatingwebhookconfigurations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1().MutatingWebhookConfigurations().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithResource("validatingadmissionpolicies"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1().ValidatingAdmissionPolicies().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithResource("validatingadmissionpolicybindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1().ValidatingAdmissionPolicyBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithResource("validatingwebhookconfigurations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1().ValidatingWebhookConfigurations().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithResource("mutatingadmissionpolicies"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1alpha1().MutatingAdmissionPolicies().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithResource("mutatingadmissionpolicybindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1alpha1().MutatingAdmissionPolicyBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithResource("validatingadmissionpolicies"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1alpha1().ValidatingAdmissionPolicies().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithResource("validatingadmissionpolicybindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1alpha1().ValidatingAdmissionPolicyBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithResource("mutatingadmissionpolicies"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1beta1().MutatingAdmissionPolicies().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithResource("mutatingadmissionpolicybindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1beta1().MutatingAdmissionPolicyBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithResource("mutatingwebhookconfigurations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1beta1().MutatingWebhookConfigurations().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithResource("validatingadmissionpolicies"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1beta1().ValidatingAdmissionPolicies().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithResource("validatingadmissionpolicybindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1beta1().ValidatingAdmissionPolicyBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithResource("validatingwebhookconfigurations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Admissionregistration().V1beta1().ValidatingWebhookConfigurations().Informer()))), default);
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithResource("controllerrevisions"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1().ControllerRevisions().Informer()))), default);
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithResource("daemonsets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1().DaemonSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithResource("deployments"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1().Deployments().Informer()))), default);
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithResource("replicasets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1().ReplicaSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithResource("statefulsets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1().StatefulSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithResource("controllerrevisions"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1beta1().ControllerRevisions().Informer()))), default);
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithResource("deployments"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1beta1().Deployments().Informer()))), default);
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithResource("statefulsets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1beta1().StatefulSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithResource("controllerrevisions"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1beta2().ControllerRevisions().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithResource("daemonsets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1beta2().DaemonSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithResource("deployments"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1beta2().Deployments().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithResource("replicasets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1beta2().ReplicaSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithResource("statefulsets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Apps().V1beta2().StatefulSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == autoscalingv1.SchemeGroupVersion.WithResource("horizontalpodautoscalers"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Autoscaling().V1().HorizontalPodAutoscalers().Informer()))), default);
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithResource("horizontalpodautoscalers"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Autoscaling().V2().HorizontalPodAutoscalers().Informer()))), default);
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithResource("cronjobs"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Batch().V1().CronJobs().Informer()))), default);
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithResource("jobs"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Batch().V1().Jobs().Informer()))), default);
    }
    case var ᴛ when ᴛ == batchv1beta1.SchemeGroupVersion.WithResource("cronjobs"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Batch().V1beta1().CronJobs().Informer()))), default);
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithResource("certificatesigningrequests"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Certificates().V1().CertificateSigningRequests().Informer()))), default);
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithResource("clustertrustbundles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Certificates().V1().ClusterTrustBundles().Informer()))), default);
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithResource("podcertificaterequests"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Certificates().V1().PodCertificateRequests().Informer()))), default);
    }
    case var ᴛ when ᴛ == certificatesv1alpha1.SchemeGroupVersion.WithResource("clustertrustbundles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Certificates().V1alpha1().ClusterTrustBundles().Informer()))), default);
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithResource("certificatesigningrequests"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Certificates().V1beta1().CertificateSigningRequests().Informer()))), default);
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithResource("clustertrustbundles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Certificates().V1beta1().ClusterTrustBundles().Informer()))), default);
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithResource("podcertificaterequests"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Certificates().V1beta1().PodCertificateRequests().Informer()))), default);
    }
    case var ᴛ when ᴛ == coordinationv1.SchemeGroupVersion.WithResource("leases"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Coordination().V1().Leases().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1alpha2.SchemeGroupVersion.WithResource("leasecandidates"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Coordination().V1alpha2().LeaseCandidates().Informer()))), default);
    }
    case var ᴛ when ᴛ == coordinationv1beta1.SchemeGroupVersion.WithResource("leases"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Coordination().V1beta1().Leases().Informer()))), default);
    }
    case var ᴛ when ᴛ == coordinationv1beta1.SchemeGroupVersion.WithResource("leasecandidates"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Coordination().V1beta1().LeaseCandidates().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("componentstatuses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().ComponentStatuses().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("configmaps"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().ConfigMaps().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("endpoints"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().Endpoints().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("events"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().Events().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("limitranges"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().LimitRanges().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("namespaces"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().Namespaces().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("nodes"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().Nodes().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("persistentvolumes"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().PersistentVolumes().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("persistentvolumeclaims"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().PersistentVolumeClaims().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("pods"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().Pods().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("podtemplates"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().PodTemplates().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("replicationcontrollers"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().ReplicationControllers().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("resourcequotas"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().ResourceQuotas().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("secrets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().Secrets().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("services"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().Services().Informer()))), default);
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithResource("serviceaccounts"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Core().V1().ServiceAccounts().Informer()))), default);
    }
    case var ᴛ when ᴛ == discoveryv1.SchemeGroupVersion.WithResource("endpointslices"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Discovery().V1().EndpointSlices().Informer()))), default);
    }
    case var ᴛ when ᴛ == discoveryv1beta1.SchemeGroupVersion.WithResource("endpointslices"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Discovery().V1beta1().EndpointSlices().Informer()))), default);
    }
    case var ᴛ when ᴛ == eventsv1.SchemeGroupVersion.WithResource("events"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Events().V1().Events().Informer()))), default);
    }
    case var ᴛ when ᴛ == eventsv1beta1.SchemeGroupVersion.WithResource("events"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Events().V1beta1().Events().Informer()))), default);
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithResource("daemonsets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Extensions().V1beta1().DaemonSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithResource("deployments"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Extensions().V1beta1().Deployments().Informer()))), default);
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithResource("ingresses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Extensions().V1beta1().Ingresses().Informer()))), default);
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithResource("networkpolicies"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Extensions().V1beta1().NetworkPolicies().Informer()))), default);
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithResource("replicasets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Extensions().V1beta1().ReplicaSets().Informer()))), default);
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithResource("flowschemas"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Flowcontrol().V1().FlowSchemas().Informer()))), default);
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithResource("prioritylevelconfigurations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Flowcontrol().V1().PriorityLevelConfigurations().Informer()))), default);
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithResource("flowschemas"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Flowcontrol().V1beta1().FlowSchemas().Informer()))), default);
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithResource("prioritylevelconfigurations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Flowcontrol().V1beta1().PriorityLevelConfigurations().Informer()))), default);
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithResource("flowschemas"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Flowcontrol().V1beta2().FlowSchemas().Informer()))), default);
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithResource("prioritylevelconfigurations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Flowcontrol().V1beta2().PriorityLevelConfigurations().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithResource("flowschemas"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Flowcontrol().V1beta3().FlowSchemas().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithResource("prioritylevelconfigurations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Flowcontrol().V1beta3().PriorityLevelConfigurations().Informer()))), default);
    }
    case var ᴛ when ᴛ == apiserverinternalv1alpha1.SchemeGroupVersion.WithResource("storageversions"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Internal().V1alpha1().StorageVersions().Informer()))), default);
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithResource("evictions"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Lifecycle().V1alpha1().Evictions().Informer()))), default);
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithResource("evictionrequests"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Lifecycle().V1alpha1().EvictionRequests().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithResource("ipaddresses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1().IPAddresses().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithResource("ingresses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1().Ingresses().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithResource("ingressclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1().IngressClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithResource("networkpolicies"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1().NetworkPolicies().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithResource("servicecidrs"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1().ServiceCIDRs().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithResource("ipaddresses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1beta1().IPAddresses().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithResource("ingresses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1beta1().Ingresses().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithResource("ingressclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1beta1().IngressClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithResource("servicecidrs"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Networking().V1beta1().ServiceCIDRs().Informer()))), default);
    }
    case var ᴛ when ᴛ == nodev1.SchemeGroupVersion.WithResource("runtimeclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Node().V1().RuntimeClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == nodev1alpha1.SchemeGroupVersion.WithResource("runtimeclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Node().V1alpha1().RuntimeClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == nodev1beta1.SchemeGroupVersion.WithResource("runtimeclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Node().V1beta1().RuntimeClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == policyv1.SchemeGroupVersion.WithResource("poddisruptionbudgets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Policy().V1().PodDisruptionBudgets().Informer()))), default);
    }
    case var ᴛ when ᴛ == policyv1beta1.SchemeGroupVersion.WithResource("poddisruptionbudgets"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Policy().V1beta1().PodDisruptionBudgets().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithResource("clusterroles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1().ClusterRoles().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithResource("clusterrolebindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1().ClusterRoleBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithResource("roles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1().Roles().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithResource("rolebindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1().RoleBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithResource("clusterroles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1alpha1().ClusterRoles().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithResource("clusterrolebindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1alpha1().ClusterRoleBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithResource("roles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1alpha1().Roles().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithResource("rolebindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1alpha1().RoleBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithResource("clusterroles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1beta1().ClusterRoles().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithResource("clusterrolebindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1beta1().ClusterRoleBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithResource("roles"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1beta1().Roles().Informer()))), default);
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithResource("rolebindings"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Rbac().V1beta1().RoleBindings().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithResource("deviceclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1().DeviceClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithResource("devicetaintrules"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1().DeviceTaintRules().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithResource("resourceclaims"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1().ResourceClaims().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithResource("resourceclaimtemplates"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1().ResourceClaimTemplates().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithResource("resourceslices"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1().ResourceSlices().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithResource("devicetaintrules"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1alpha3().DeviceTaintRules().Informer()))), default);
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithResource("resourcepoolstatusrequests"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1alpha3().ResourcePoolStatusRequests().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithResource("deviceclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta1().DeviceClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithResource("resourceclaims"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta1().ResourceClaims().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithResource("resourceclaimtemplates"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta1().ResourceClaimTemplates().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithResource("resourceslices"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta1().ResourceSlices().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithResource("deviceclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta2().DeviceClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithResource("devicetaintrules"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta2().DeviceTaintRules().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithResource("resourceclaims"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta2().ResourceClaims().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithResource("resourceclaimtemplates"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta2().ResourceClaimTemplates().Informer()))), default);
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithResource("resourceslices"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Resource().V1beta2().ResourceSlices().Informer()))), default);
    }
    case var ᴛ when ᴛ == schedulingv1.SchemeGroupVersion.WithResource("priorityclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Scheduling().V1().PriorityClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithResource("compositepodgroups"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Scheduling().V1alpha3().CompositePodGroups().Informer()))), default);
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithResource("podgroups"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Scheduling().V1alpha3().PodGroups().Informer()))), default);
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithResource("workloads"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Scheduling().V1alpha3().Workloads().Informer()))), default);
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithResource("podgroups"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Scheduling().V1beta1().PodGroups().Informer()))), default);
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithResource("priorityclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Scheduling().V1beta1().PriorityClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithResource("workloads"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Scheduling().V1beta1().Workloads().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithResource("csidrivers"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1().CSIDrivers().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithResource("csinodes"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1().CSINodes().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithResource("csistoragecapacities"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1().CSIStorageCapacities().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithResource("storageclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1().StorageClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithResource("volumeattachments"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1().VolumeAttachments().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithResource("volumeattributesclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1().VolumeAttributesClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithResource("csistoragecapacities"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1alpha1().CSIStorageCapacities().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithResource("volumeattachments"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1alpha1().VolumeAttachments().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithResource("volumeattributesclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1alpha1().VolumeAttributesClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithResource("csidrivers"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1beta1().CSIDrivers().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithResource("csinodes"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1beta1().CSINodes().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithResource("csistoragecapacities"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1beta1().CSIStorageCapacities().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithResource("storageclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1beta1().StorageClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithResource("volumeattachments"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1beta1().VolumeAttachments().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithResource("volumeattributesclasses"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storage().V1beta1().VolumeAttributesClasses().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagemigrationv1.SchemeGroupVersion.WithResource("storageversionmigrations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storagemigration().V1().StorageVersionMigrations().Informer()))), default);
    }
    case var ᴛ when ᴛ == storagemigrationv1beta1.SchemeGroupVersion.WithResource("storageversionmigrations"): {
        return (new genericInformerжGenericInformer(Ꮡ(new genericInformer(resource: resource.GroupResource(), informer: Ꮡf.Storagemigration().V1beta1().StorageVersionMigrations().Informer()))), default);
    }}

    return (default, fmt.Errorf("no informer found for %v"u8, resource));
}

} // end informers_package
