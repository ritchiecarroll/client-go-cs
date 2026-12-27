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
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using ꓸꓸꓸany = variadic<any>;

partial class events_package {

partial struct FakeRecorder {
    public channel<@string> Events;
    public bool Verbose;
}

internal static EventRecorderLogger _ᴛ4ʗ = new FakeRecorderжEventRecorderLogger(Ꮡ(new FakeRecorder()));
internal static AnnotatedEventRecorder _ᴛ5ʗ = new FakeRecorderжAnnotatedEventRecorder(Ꮡ(new FakeRecorder()));

internal static void Eventf⁔(/*this*/ ref FakeRecorder f, runtime.Object regarding, runtime.Object related, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    f.writeEvent(regarding, related, default, eventtype, reason, action, note, args.ꓸꓸꓸ);
}

internal static void AnnotatedEventf⁔(/*this*/ ref FakeRecorder f, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    f.writeEvent(regarding, related, annotations, eventtype, reason, action, note, args.ꓸꓸꓸ);
}

internal static EventRecorderLogger WithLogger⁔(/*this*/ ж<FakeRecorder> Ꮡf, logr.Logger logger) {
    return new FakeRecorderжEventRecorderLogger(Ꮡf);
}

internal static void writeEvent⁔(/*this*/ ref FakeRecorder f, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp.slice();

    if (f.Events != nil) {
        @string msg = fmt.Sprintf(eventtype + " "u8 + reason + " "u8 + note, args.ꓸꓸꓸ);
        if (f.Verbose) {
            msg = eventtype + " "u8 + reason + " "u8 + action + " "u8 + fmt.Sprintf(note, args.ꓸꓸꓸ) + objectString(regarding) + objectString(related) + annotationsString(annotations);
        }
        f.Events.ᐸꟷ(msg);
    }
}

internal static @string annotationsString(map<@string, @string> annotations) {
    @string annotationString = "";
    if (len(annotations) > 0) {
        annotationString = " "u8 + fmt.Sprint(annotations);
    }
    return annotationString;
}

internal static partial @string objectString(runtime.Object @object) {
    @string objectString = "";
    if (@object != nil) {
        var gvk = @object.GetObjectKind().GroupVersionKind();
        if (!gvk.Empty()) {
            objectString = fmt.Sprintf(" {kind=%s,apiVersion=%s}"u8,
                gvk.Kind,
                gvk.GroupVersion());
        }
    }
    return objectString;
}

public static ж<FakeRecorder> NewFakeRecorder(nint bufferSize) {
    return Ꮡ(new FakeRecorder(
        Events: new channel<@string>(bufferSize),
        Verbose: false
    ));
}

} // end events_package
