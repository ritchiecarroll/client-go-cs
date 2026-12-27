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

namespace go.k8s.io.client_go.tools;

using fmt = fmt_package;
using time = time_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using eventsv1 = global::go.k8s.io.api.events.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using util = global::go.k8s.io.client_go.tools.@record.util_package;
using reference = global::go.k8s.io.client_go.tools.reference_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.client_go.tools.@record;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using logr = github.com.go_logr.logr_package;
using ꓸꓸꓸany = variadic<any>;

partial class events_package {

partial struct recorderImpl {
    internal ж<runtime.Scheme> scheme;
    internal @string reportingController;
    internal @string reportingInstance;
    /*embed*/ public ж<global::go.k8s.io.apimachinery.pkg.watch_package.Broadcaster> Broadcaster;
    internal clock.Clock clock;
}

internal static EventRecorder _ᴛ1ʗ = new recorderImplжEventRecorder(Ꮡ(new recorderImpl()));
internal static AnnotatedEventRecorder _ᴛ2ʗ = new recorderImplжAnnotatedEventRecorder(Ꮡ(new recorderImpl()));

internal static void Eventf⁔(/*this*/ ж<recorderImpl> Ꮡrecorder, runtime.Object regarding, runtime.Object related, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡrecorder.eventf(klog.Background(), regarding, related, default, eventtype, reason, action, note, args.ꓸꓸꓸ);
}

internal static void AnnotatedEventf⁔(/*this*/ ж<recorderImpl> Ꮡrecorder, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡrecorder.eventf(klog.Background(), regarding, related, annotations, eventtype, reason, action, note, args.ꓸꓸꓸ);
}

partial struct recorderImplLogger {
    /*embed*/ internal ж<recorderImpl> recorderImpl;
    internal logr.Logger logger;
}

internal static EventRecorderLogger _ᴛ3ʗ = new recorderImplLoggerжEventRecorderLogger(Ꮡ(new recorderImplLogger()));

internal static void Eventf⁔(/*this*/ ж<recorderImplLogger> Ꮡrecorder, runtime.Object regarding, runtime.Object related, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;
    ref var recorder = ref Ꮡrecorder.DerefOrNull();

    Ꮡrecorder.eventf(recorder.logger, regarding, related, default, eventtype, reason, action, note, args.ꓸꓸꓸ);
}

internal static void AnnotatedEventf⁔(/*this*/ ж<recorderImplLogger> Ꮡrecorder, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;
    ref var recorder = ref Ꮡrecorder.DerefOrNull();

    Ꮡrecorder.eventf(recorder.logger, regarding, related, annotations, eventtype, reason, action, note, args.ꓸꓸꓸ);
}

internal static EventRecorderLogger WithLogger⁔(/*this*/ ref recorderImplLogger recorder, logr.Logger logger) {
    return new recorderImplLoggerжEventRecorderLogger(Ꮡ(new recorderImplLogger(recorderImpl: recorder.recorderImpl, logger: logger)));
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object objectˢ = (@string)"object"u8;

internal static partial void eventf⁔(/*this*/ ж<recorderImpl> Ꮡrecorder, logr.Logger logger, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;
    ref var recorder = ref Ꮡrecorder.DerefOrNull();

    var timestamp = new metav1.MicroTime(Time: time.Now());
    @string message = fmt.Sprintf(note, args.ꓸꓸꓸ);
    var (refRegarding, err) = reference.GetReference(recorder.scheme, regarding);
    if (err != nil) {
        logger.Error(err, "Could not construct reference, will not report event", "object", regarding, "eventType", eventtype, "reason", reason, "message", message);
        return;
    }

    ж<v1.ObjectReference> refRelated = default;
    if (related != nil) {
        (refRelated, err) = reference.GetReference(recorder.scheme, related);
        if (err != nil) {
            logger.V(9).Info("Could not construct reference", objectˢ, related, errˢ, err);
        }
    }
    if (!util.ValidateEventType(eventtype)) {
        logger.Error(default, "Unsupported event type", "eventType", eventtype);
        return;
    }
    var @event = recorder.makeEvent(refRegarding, refRelated, timestamp, annotations, eventtype, reason, message, recorder.reportingController, recorder.reportingInstance, action);
    var eventʗ1 = @event;
    goǃ([GoFunc("(*recorderImpl).eventf.func1")] () => { GoFrame ᒐ = default; try {
        defer(() => utilruntime.HandleCrash(), ref ᒐ);
        Ꮡrecorder.Value.Broadcaster.Action(watch.Added, new eventsv1.EventжObject(eventʗ1));
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
}

internal static partial ж<eventsv1.Event> makeEvent⁔(/*this*/ ref recorderImpl recorder, ж<v1.ObjectReference> ᏑrefRegarding, ж<v1.ObjectReference> refRelated, metav1.MicroTime timestamp, map<@string, @string> annotations, @string eventtype, @string reason, @string message, @string reportingController, @string reportingInstance, @string action) {
    ref var refRegarding = ref ᏑrefRegarding.DerefOrNull();

    var t = new metav1.Time(ΔTime: recorder.clock.Now());
    @string @namespace = refRegarding.Namespace;
    if (@namespace == ""u8) {
        @namespace = metav1.NamespaceDefault;
    }
    var evalᴛ1 = t.ΔTime.UnixNano();
    return Ꮡ(new eventsv1.Event(
        ObjectMeta: new metav1.ObjectMeta(
            Name: util.GenerateEventName(refRegarding.Name, evalᴛ1),
            Namespace: @namespace,
            Annotations: annotations
        ),
        EventTime: timestamp,
        Series: nil,
        ReportingController: reportingController,
        ReportingInstance: reportingInstance,
        Action: action,
        Reason: reason,
        Regarding: refRegarding,
        Related: refRelated,
        Note: message,
        Type: eventtype
    ));
}

} // end events_package
