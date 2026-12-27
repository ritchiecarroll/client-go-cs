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

namespace go.k8s.io.client_go.kubernetes.typed.core;

using http = global::go.net.http_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;

partial class v1_package {

partial interface CoreV1Interface :
    ComponentStatusesGetter,
    ConfigMapsGetter,
    EndpointsGetter,
    EventsGetter,
    LimitRangesGetter,
    NamespacesGetter,
    NodesGetter,
    PersistentVolumesGetter,
    PersistentVolumeClaimsGetter,
    PodsGetter,
    PodTemplatesGetter,
    ReplicationControllersGetter,
    ResourceQuotasGetter,
    SecretsGetter,
    ServicesGetter,
    ServiceAccountsGetter
{
    rest.Interface RESTClient();
}

partial struct CoreV1Client {
    internal rest.Interface restClient;
}

internal static ComponentStatusInterface ComponentStatuses⁔(/*this*/ ж<CoreV1Client> Ꮡc) {
    return new componentStatusesжComponentStatusInterface(newComponentStatuses(Ꮡc));
}

internal static ConfigMapInterface ConfigMaps⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new configMapsжConfigMapInterface(newConfigMaps(Ꮡc, @namespace));
}

internal static EndpointsInterface Endpoints⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new endpointsжEndpointsInterface(newEndpoints(Ꮡc, @namespace));
}

internal static EventInterface Events⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new eventsжEventInterface(newEvents(Ꮡc, @namespace));
}

internal static LimitRangeInterface LimitRanges⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new limitRangesжLimitRangeInterface(newLimitRanges(Ꮡc, @namespace));
}

internal static NamespaceInterface Namespaces⁔(/*this*/ ж<CoreV1Client> Ꮡc) {
    return new namespacesжNamespaceInterface(newNamespaces(Ꮡc));
}

internal static NodeInterface Nodes⁔(/*this*/ ж<CoreV1Client> Ꮡc) {
    return new nodesжNodeInterface(newNodes(Ꮡc));
}

internal static PersistentVolumeInterface PersistentVolumes⁔(/*this*/ ж<CoreV1Client> Ꮡc) {
    return new persistentVolumesжPersistentVolumeInterface(newPersistentVolumes(Ꮡc));
}

internal static PersistentVolumeClaimInterface PersistentVolumeClaims⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new persistentVolumeClaimsжPersistentVolumeClaimInterface(newPersistentVolumeClaims(Ꮡc, @namespace));
}

internal static PodInterface Pods⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new podsжPodInterface(newPods(Ꮡc, @namespace));
}

internal static PodTemplateInterface PodTemplates⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new podTemplatesжPodTemplateInterface(newPodTemplates(Ꮡc, @namespace));
}

internal static ReplicationControllerInterface ReplicationControllers⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new replicationControllersжReplicationControllerInterface(newReplicationControllers(Ꮡc, @namespace));
}

internal static ResourceQuotaInterface ResourceQuotas⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new resourceQuotasжResourceQuotaInterface(newResourceQuotas(Ꮡc, @namespace));
}

internal static SecretInterface Secrets⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new secretsжSecretInterface(newSecrets(Ꮡc, @namespace));
}

internal static ServiceInterface Services⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new servicesжServiceInterface(newServices(Ꮡc, @namespace));
}

internal static ServiceAccountInterface ServiceAccounts⁔(/*this*/ ж<CoreV1Client> Ꮡc, @string @namespace) {
    return new serviceAccountsжServiceAccountInterface(newServiceAccounts(Ꮡc, @namespace));
}

public static (ж<CoreV1Client>, error) NewForConfig(ж<rest.Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<rest.Config>(c, out var Ꮡconfig);
    setConfigDefaults(ref config);
    var (httpClient, err) = rest.HTTPClientFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }
    return NewForConfigAndClient(Ꮡconfig, httpClient);
}

public static (ж<CoreV1Client>, error) NewForConfigAndClient(ж<rest.Config> Ꮡc, ж<http.Client> h) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<rest.Config>(c, out var Ꮡconfig);
    setConfigDefaults(ref config);
    var (client, err) = rest.RESTClientForConfigAndClient(Ꮡconfig, h);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new CoreV1Client(new rest.RESTClientжInterface(client))), default);
}

public static ж<CoreV1Client> NewForConfigOrDie(ж<rest.Config> c) {
    var (client, err) = NewForConfig(c);
    if (err != nil) {
        throw panic(err);
    }
    return client;
}

public static ж<CoreV1Client> New(rest.Interface c) {
    return Ꮡ(new CoreV1Client(c));
}

internal static void setConfigDefaults(ref rest.Config config) {
    ref var gv = ref heap<k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>(corev1.SchemeGroupVersion, out var Ꮡgv);
    config.GroupVersion = Ꮡgv;
    config.APIPath = "/api";
    config.NegotiatedSerializer = rest.CodecFactoryForGeneratedClient(scheme.Scheme, scheme.Codecs).WithoutConversion();

    if (config.UserAgent == ""u8) {
        config.UserAgent = rest.DefaultKubernetesUserAgent();
    }
}

internal static rest.Interface RESTClient⁔(/*this*/ ж<CoreV1Client> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return default;
    }
    return c.restClient;
}

} // end v1_package
