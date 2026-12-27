/*
Copyright 2015 The Kubernetes Authors.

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

partial class record_package {

partial struct FakeRecorder {
    public channel<@string> Events;
    public bool IncludeObject;
}

internal static EventRecorderLogger _ᴛ4ʗ = new FakeRecorderжEventRecorderLogger(Ꮡ(new FakeRecorder()));

internal static partial @string objectString(runtime.Object @object, bool includeObject) {
    if (!includeObject) {
        return "";
    }
    return fmt.Sprintf(" involvedObject{kind=%s,apiVersion=%s}"u8,
        @object.GetObjectKind().GroupVersionKind().Kind,
        @object.GetObjectKind().GroupVersionKind().GroupVersion());
}

internal static @string annotationsString(map<@string, @string> annotations) {
    if (len(annotations) == 0) {
        return "";
    } else {
        return " "u8 + fmt.Sprint(annotations);
    }
}

internal static void writeEvent⁔(/*this*/ ref FakeRecorder f, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (f.Events != nil) {
        var evalᴛ1 = fmt.Sprintf(eventtype + " "u8 + reason + " "u8 + messageFmt, args.ꓸꓸꓸ);
        var evalᴛ2 = objectString(@object, f.IncludeObject);
        var evalᴛ3 = annotationsString(annotations);
        f.Events.ᐸꟷ(evalᴛ1 + evalᴛ2 + evalᴛ3);
    }
}

internal static void Event⁔(/*this*/ ref FakeRecorder f, runtime.Object @object, @string eventtype, @string reason, @string message) {
    f.writeEvent(@object, default, eventtype, reason, "%s", message);
}

internal static void Eventf⁔(/*this*/ ref FakeRecorder f, runtime.Object @object, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    f.writeEvent(@object, default, eventtype, reason, messageFmt, args.ꓸꓸꓸ);
}

internal static void AnnotatedEventf⁔(/*this*/ ref FakeRecorder f, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    f.writeEvent(@object, annotations, eventtype, reason, messageFmt, args.ꓸꓸꓸ);
}

internal static EventRecorderLogger WithLogger⁔(/*this*/ ж<FakeRecorder> Ꮡf, logr.Logger logger) {
    return new FakeRecorderжEventRecorderLogger(Ꮡf);
}

public static ж<FakeRecorder> NewFakeRecorder(nint bufferSize) {
    return Ꮡ(new FakeRecorder(
        Events: new channel<@string>(bufferSize)
    ));
}

} // end record_package
