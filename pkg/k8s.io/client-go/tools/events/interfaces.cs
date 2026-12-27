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

global using EventRecorder = go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorder;
global using EventRecorderLogger = go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorderLogger;
global using AnnotatedEventRecorder = go.k8s.io.client_go.tools.@internal.events.internal_package.AnnotatedEventRecorder;

namespace go.k8s.io.client_go.tools;

using context = context_package;
using eventsv1 = global::go.k8s.io.api.events.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using internalevents = global::go.k8s.io.client_go.tools.@internal.events.internal_package;
using Δrecord = global::go.k8s.io.client_go.tools.record_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.api.events.v1_package;

partial class events_package {

partial interface EventBroadcaster {
    void StartRecordingToSink(/*<-*/channel<EmptyStruct> stopCh);
    error StartRecordingToSinkWithContext(context.Context ctx);
    EventRecorderLogger NewRecorder(ж<runtime.Scheme> scheme, @string reportingController);
    (Action, error) StartEventWatcher(Action<runtime.Object> eventHandler);
    Action StartStructuredLogging(klog.Level verbosity);
    (Action, error) StartLogging(logr.Logger logger);
    void Shutdown();
}

partial interface EventSink {
    (ж<eventsv1.Event>, error) Create(context.Context ctx, ж<eventsv1.Event> @event);
    (ж<eventsv1.Event>, error) Update(context.Context ctx, ж<eventsv1.Event> @event);
    (ж<eventsv1.Event>, error) Patch(context.Context ctx, ж<eventsv1.Event> oldEvent, slice<byte> data);
}

partial interface EventBroadcasterAdapter {
    void StartRecordingToSink(/*<-*/channel<EmptyStruct> stopCh);
    EventRecorderLogger NewRecorder(@string name);
    Δrecord.EventRecorderLogger DeprecatedNewLegacyRecorder(@string name);
    void Shutdown();
}

} // end events_package
