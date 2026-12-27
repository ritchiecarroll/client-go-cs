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

namespace go.k8s.io.client_go.tools.@internal.events;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using ꓸꓸꓸany = variadic<any>;

partial class internal_package {

partial interface EventRecorder {
    void Eventf(runtime.Object regarding, runtime.Object related, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp);
}

partial interface AnnotatedEventRecorder {
    void AnnotatedEventf(runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp);
}

partial interface EventRecorderLogger :
    EventRecorder
{
    EventRecorderLogger WithLogger(logr.Logger logger);
}

} // end internal_package
