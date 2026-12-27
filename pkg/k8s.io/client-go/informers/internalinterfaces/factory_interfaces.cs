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

namespace go.k8s.io.client_go.informers;

using time = time_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;

partial class internalinterfaces_package {

public delegate cache.SharedIndexInformer NewInformerFunc(kubernetes.Interface _Δp0, time.Duration _Δp1);

partial interface SharedInformerFactory {
    void Start(/*<-*/channel<EmptyStruct> stopCh);
    cache.SharedIndexInformer InformerFor(runtime.Object obj, NewInformerFunc newFunc);
    ж<cache.InformerName> InformerName();
}

public delegate void TweakListOptionsFunc(ж<v1.ListOptions> _);

partial struct InformerOptions {
    public time.Duration ResyncPeriod;
    public cache.Indexers Indexers;
    public ж<cache.InformerName> InformerName;
    public TweakListOptionsFunc TweakListOptions;
}

} // end internalinterfaces_package
