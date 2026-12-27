/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.api.discovery;

using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct EndpointSlice {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public AddressType AddressType; /*`json:"addressType" protobuf:"bytes,4,rep,name=addressType"`*/
    public slice<Endpoint> Endpoints; /*`json:"endpoints" protobuf:"bytes,2,rep,name=endpoints"`*/
    public slice<EndpointPort> Ports; /*`json:"ports" protobuf:"bytes,3,rep,name=ports"`*/
}

partial struct AddressType /*@string*/;

public static readonly AddressType AddressTypeIPv4 = "IPv4"u8;
public static readonly AddressType AddressTypeIPv6 = "IPv6"u8;
public static readonly AddressType AddressTypeFQDN = "FQDN"u8;

partial struct Endpoint {
    public slice<@string> Addresses; /*`json:"addresses" protobuf:"bytes,1,rep,name=addresses"`*/
    public EndpointConditions Conditions; /*`json:"conditions,omitempty" protobuf:"bytes,2,opt,name=conditions"`*/
    public ж<@string> Hostname; /*`json:"hostname,omitempty" protobuf:"bytes,3,opt,name=hostname"`*/
    public ж<v1.ObjectReference> TargetRef; /*`json:"targetRef,omitempty" protobuf:"bytes,4,opt,name=targetRef"`*/
    public map<@string, @string> DeprecatedTopology; /*`json:"deprecatedTopology,omitempty" protobuf:"bytes,5,opt,name=deprecatedTopology"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty" protobuf:"bytes,6,opt,name=nodeName"`*/
    public ж<@string> Zone; /*`json:"zone,omitempty" protobuf:"bytes,7,opt,name=zone"`*/
    public ж<EndpointHints> Hints; /*`json:"hints,omitempty" protobuf:"bytes,8,opt,name=hints"`*/
}

partial struct EndpointConditions {
    public ж<bool> Ready; /*`json:"ready,omitempty" protobuf:"bytes,1,name=ready"`*/
    public ж<bool> Serving; /*`json:"serving,omitempty" protobuf:"bytes,2,name=serving"`*/
    public ж<bool> Terminating; /*`json:"terminating,omitempty" protobuf:"bytes,3,name=terminating"`*/
}

partial struct EndpointHints {
    public slice<ForZone> ForZones; /*`json:"forZones,omitempty" protobuf:"bytes,1,name=forZones"`*/
    public slice<ForNode> ForNodes; /*`json:"forNodes,omitempty" protobuf:"bytes,2,name=forNodes"`*/
}

partial struct ForZone {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
}

partial struct ForNode {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
}

partial struct EndpointPort {
    public ж<@string> Name; /*`json:"name,omitempty" protobuf:"bytes,1,name=name"`*/
    public ж<v1.Protocol> Protocol; /*`json:"protocol,omitempty" protobuf:"bytes,2,name=protocol"`*/
    public ж<int32> Port; /*`json:"port,omitempty" protobuf:"bytes,3,opt,name=port"`*/
    public ж<@string> AppProtocol; /*`json:"appProtocol,omitempty" protobuf:"bytes,4,name=appProtocol"`*/
}

partial struct EndpointSliceList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<EndpointSlice> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1_package
