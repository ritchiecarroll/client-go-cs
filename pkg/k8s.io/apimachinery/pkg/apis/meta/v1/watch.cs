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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class v1_package {

partial struct WatchEvent {
    public @string Type; /*`json:"type" protobuf:"bytes,1,opt,name=type"`*/
    public runtime.RawExtension Object; /*`json:"object" protobuf:"bytes,2,opt,name=object"`*/
}

public static error Convert_watch_Event_To_v1_WatchEvent(ж<watch.Event> Ꮡin, ж<WatchEvent> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Type = (@string)@in.Type;
    switch (@in.Object.type()) {
    case ж<runtime.Unknown> t: {
        @out.Object.Raw = t.Raw;
        break;
    }
    case null: {
        break;
    }
    default: {
        var t = @in.Object;
        @out.Object.Object = @in.Object;
        break;
    }}
    return default;
}

public static error Convert_v1_InternalEvent_To_v1_WatchEvent(ж<InternalEvent> @in, ж<WatchEvent> @out, conversion.Scope s) {
    return Convert_watch_Event_To_v1_WatchEvent(@in.Reinterpret<InternalEvent, watch.Event>(), @out, s);
}

public static error Convert_v1_WatchEvent_To_watch_Event(ж<WatchEvent> Ꮡin, ж<watch.Event> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Type = (watch.EventType)@in.Type;
    if (@in.Object.Object != nil) {
        @out.Object = @in.Object.Object;
    } else if (@in.Object.Raw != nil) {
        @out.Object = new runtime.UnknownжObject(Ꮡ(new runtime.Unknown(
            Raw: @in.Object.Raw,
            ContentType: runtime.ContentTypeJSON
        )));
    }
    return default;
}

public static error Convert_v1_WatchEvent_To_v1_InternalEvent(ж<WatchEvent> @in, ж<InternalEvent> @out, conversion.Scope s) {
    return Convert_v1_WatchEvent_To_watch_Event(@in, @out.Reinterpret<InternalEvent, watch.Event>(), s);
}

partial struct InternalEvent /*global::go.k8s.io.apimachinery.pkg.watch_package.Event*/;

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ref InternalEvent e) { return schema.EmptyObjectKind; }
internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ref WatchEvent e) { return schema.EmptyObjectKind; }
internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<InternalEvent> Ꮡe) {
    var c = Ꮡe.DeepCopy(); if (c != nil) {
        return new InternalEventжObject(c);
    } else {
        return default;
    }
}

} // end v1_package
