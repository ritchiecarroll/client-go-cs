/*
Copyright 2021 The Kubernetes Authors.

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

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg;
using Δrest = global::go.k8s.io.client_go.rest_package;

partial class testing_package {

partial interface FakeClient {
    ObjectTracker Tracker();
    void AddReactor(@string verb, @string resource, ReactionFunc reaction);
    void PrependReactor(@string verb, @string resource, ReactionFunc reaction);
    void AddWatchReactor(@string resource, WatchReactionFunc reaction);
    void PrependWatchReactor(@string resource, WatchReactionFunc reaction);
    void AddProxyReactor(@string resource, ProxyReactionFunc reaction);
    void PrependProxyReactor(@string resource, ProxyReactionFunc reaction);
    (runtime.Object, error) Invokes(Action action, runtime.Object defaultReturnObj);
    (watch.Interface, error) InvokesWatch(Action action);
    restclient.ResponseWrapper InvokesProxy(Action action);
    void ClearActions();
    slice<Action> Actions();
}

} // end testing_package
