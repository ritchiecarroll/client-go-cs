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

namespace go.k8s.io.client_go.kubernetes.typed.flowcontrol;

using http = net.http_package;
using flowcontrolv1beta3 = global::go.k8s.io.api.flowcontrol.v1beta3_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;

partial class v1beta3_package {

partial interface FlowcontrolV1beta3Interface :
    FlowSchemasGetter,
    PriorityLevelConfigurationsGetter
{
    rest.Interface RESTClient();
}

partial struct FlowcontrolV1beta3Client {
    internal rest.Interface restClient;
}

internal static FlowSchemaInterface FlowSchemas⁔(/*this*/ ж<FlowcontrolV1beta3Client> Ꮡc) {
    return new flowSchemasжFlowSchemaInterface(newFlowSchemas(Ꮡc));
}

internal static PriorityLevelConfigurationInterface PriorityLevelConfigurations⁔(/*this*/ ж<FlowcontrolV1beta3Client> Ꮡc) {
    return new priorityLevelConfigurationsжPriorityLevelConfigurationInterface(newPriorityLevelConfigurations(Ꮡc));
}

public static (ж<FlowcontrolV1beta3Client>, error) NewForConfig(ж<rest.Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<rest.Config>(c, out var Ꮡconfig);
    setConfigDefaults(ref config);
    var (httpClient, err) = rest.HTTPClientFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }
    return NewForConfigAndClient(Ꮡconfig, httpClient);
}

public static (ж<FlowcontrolV1beta3Client>, error) NewForConfigAndClient(ж<rest.Config> Ꮡc, ж<http.Client> h) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<rest.Config>(c, out var Ꮡconfig);
    setConfigDefaults(ref config);
    var (client, err) = rest.RESTClientForConfigAndClient(Ꮡconfig, h);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new FlowcontrolV1beta3Client(new rest.RESTClientжInterface(client))), default);
}

public static ж<FlowcontrolV1beta3Client> NewForConfigOrDie(ж<rest.Config> c) {
    var (client, err) = NewForConfig(c);
    if (err != nil) {
        throw panic(err);
    }
    return client;
}

public static ж<FlowcontrolV1beta3Client> New(rest.Interface c) {
    return Ꮡ(new FlowcontrolV1beta3Client(c));
}

internal static void setConfigDefaults(ref rest.Config config) {
    ref var gv = ref heap<k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>(flowcontrolv1beta3.SchemeGroupVersion, out var Ꮡgv);
    config.GroupVersion = Ꮡgv;
    config.APIPath = "/apis";
    config.NegotiatedSerializer = rest.CodecFactoryForGeneratedClient(scheme.Scheme, scheme.Codecs).WithoutConversion();

    if (config.UserAgent == ""u8) {
        config.UserAgent = rest.DefaultKubernetesUserAgent();
    }
}

internal static rest.Interface RESTClient⁔(/*this*/ ж<FlowcontrolV1beta3Client> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return default;
    }
    return c.restClient;
}

} // end v1beta3_package
