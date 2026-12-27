/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.dynamic;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using informers = global::go.k8s.io.client_go.informers_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class dynamicinformer_package {

partial interface DynamicSharedInformerFactory {
    void Start(/*<-*/channel<EmptyStruct> stopCh);
    informers.GenericInformer ForResource(schema.GroupVersionResource gvr);
    map<schema.GroupVersionResource, bool> WaitForCacheSync(/*<-*/channel<EmptyStruct> stopCh);
    void Shutdown();
}

public delegate void TweakListOptionsFunc(ж<metav1.ListOptions> _);

} // end dynamicinformer_package
