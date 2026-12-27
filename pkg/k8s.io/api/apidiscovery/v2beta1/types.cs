/*
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.api.apidiscovery;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v2beta1_package {

partial struct APIGroupDiscoveryList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<APIGroupDiscovery> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct APIGroupDiscovery {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<APIVersionDiscovery> Versions; /*`json:"versions,omitempty" protobuf:"bytes,2,rep,name=versions"`*/
}

partial struct APIVersionDiscovery {
    public @string Version; /*`json:"version" protobuf:"bytes,1,opt,name=version"`*/
    public slice<APIResourceDiscovery> Resources; /*`json:"resources,omitempty" protobuf:"bytes,2,rep,name=resources"`*/
    public DiscoveryFreshness Freshness; /*`json:"freshness,omitempty" protobuf:"bytes,3,opt,name=freshness"`*/
}

partial struct APIResourceDiscovery {
    public @string Resource; /*`json:"resource" protobuf:"bytes,1,opt,name=resource"`*/
    public ж<v1.GroupVersionKind> ResponseKind; /*`json:"responseKind,omitempty" protobuf:"bytes,2,opt,name=responseKind"`*/
    public ResourceScope Scope; /*`json:"scope" protobuf:"bytes,3,opt,name=scope"`*/
    public @string SingularResource; /*`json:"singularResource" protobuf:"bytes,4,opt,name=singularResource"`*/
    public slice<@string> Verbs; /*`json:"verbs" protobuf:"bytes,5,opt,name=verbs"`*/
    public slice<@string> ShortNames; /*`json:"shortNames,omitempty" protobuf:"bytes,6,rep,name=shortNames"`*/
    public slice<@string> Categories; /*`json:"categories,omitempty" protobuf:"bytes,7,rep,name=categories"`*/
    public slice<APISubresourceDiscovery> Subresources; /*`json:"subresources,omitempty" protobuf:"bytes,8,rep,name=subresources"`*/
}

partial struct ResourceScope /*@string*/;

public static readonly ResourceScope ScopeCluster = "Cluster"u8;
public static readonly ResourceScope ScopeNamespace = "Namespaced"u8;

partial struct DiscoveryFreshness /*@string*/;

public static readonly DiscoveryFreshness DiscoveryFreshnessCurrent = "Current"u8;
public static readonly DiscoveryFreshness DiscoveryFreshnessStale = "Stale"u8;

partial struct APISubresourceDiscovery {
    public @string Subresource; /*`json:"subresource" protobuf:"bytes,1,opt,name=subresource"`*/
    public ж<v1.GroupVersionKind> ResponseKind; /*`json:"responseKind,omitempty" protobuf:"bytes,2,opt,name=responseKind"`*/
    public slice<v1.GroupVersionKind> AcceptedTypes; /*`json:"acceptedTypes,omitempty" protobuf:"bytes,3,rep,name=acceptedTypes"`*/
    public slice<@string> Verbs; /*`json:"verbs" protobuf:"bytes,4,opt,name=verbs"`*/
}

} // end v2beta1_package
