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

using json = encoding.json_package;
using fmt = fmt_package;
using strings = strings_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class v1_package {

partial struct GroupResource {
    public @string Group; /*`json:"group" protobuf:"bytes,1,opt,name=group"`*/
    public @string Resource; /*`json:"resource" protobuf:"bytes,2,opt,name=resource"`*/
}

internal static @string String⁔(/*this*/ ж<GroupResource> Ꮡgr) {
    ref var gr = ref Ꮡgr.DerefOrNull();

    if (Ꮡgr == nil) {
        return "<nil>";
    }
    if (len(gr.Group) == 0) {
        return gr.Resource;
    }
    return gr.Resource + "."u8 + gr.Group;
}

partial struct GroupVersionResource {
    public @string Group; /*`json:"group" protobuf:"bytes,1,opt,name=group"`*/
    public @string Version; /*`json:"version" protobuf:"bytes,2,opt,name=version"`*/
    public @string Resource; /*`json:"resource" protobuf:"bytes,3,opt,name=resource"`*/
}

internal static @string String⁔(/*this*/ ж<GroupVersionResource> Ꮡgvr) {
    ref var gvr = ref Ꮡgvr.DerefOrNull();

    if (Ꮡgvr == nil) {
        return "<nil>";
    }
    return strings.Join([gvr.Group, "/", gvr.Version, ", Resource=", gvr.Resource], "");
}

partial struct GroupKind {
    public @string Group; /*`json:"group" protobuf:"bytes,1,opt,name=group"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,2,opt,name=kind"`*/
}

internal static @string String⁔(/*this*/ ж<GroupKind> Ꮡgk) {
    ref var gk = ref Ꮡgk.DerefOrNull();

    if (Ꮡgk == nil) {
        return "<nil>";
    }
    if (len(gk.Group) == 0) {
        return gk.Kind;
    }
    return gk.Kind + "."u8 + gk.Group;
}

partial struct GroupVersionKind {
    public @string Group; /*`json:"group" protobuf:"bytes,1,opt,name=group"`*/
    public @string Version; /*`json:"version" protobuf:"bytes,2,opt,name=version"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,3,opt,name=kind"`*/
}

internal static @string String⁔(/*this*/ GroupVersionKind gvk) {
    return gvk.Group + "/"u8 + gvk.Version + ", Kind="u8 + gvk.Kind;
}

partial struct GroupVersion {
    public @string Group; /*`json:"group" protobuf:"bytes,1,opt,name=group"`*/
    public @string Version; /*`json:"version" protobuf:"bytes,2,opt,name=version"`*/
}

internal static bool Empty⁔(/*this*/ GroupVersion gv) {
    return len(gv.Group) == 0 && len(gv.Version) == 0;
}

internal static @string String⁔(/*this*/ GroupVersion gv) {
    if (gv.Empty()) {
        return "";
    }

    if (len(gv.Group) == 0 && gv.Version == "v1"u8) {
        return gv.Version;
    }
    if (len(gv.Group) > 0) {
        return gv.Group + "/"u8 + gv.Version;
    }
    return gv.Version;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ GroupVersion gv) {
    @string s = gv.String();
    if (strings.Count(s, "/") > 1) {
        return (slice<byte>([]), fmt.Errorf("illegal GroupVersion %v: contains more than one /"u8, s));
    }
    return json.Marshal(s);
}

internal static error unmarshal⁔(/*this*/ ref GroupVersion gv, slice<byte> value) {
    ref var s = ref heap(new @string(), out var Ꮡs);
    var errΔ1 = json.Unmarshal(value, Ꮡs); if (errΔ1 != nil) {
        return errΔ1;
    }
    var (parsed, err) = schema.ParseGroupVersion(s);
    if (err != nil) {
        return err;
    }
    (gv.Group, gv.Version) = (parsed.Group, parsed.Version);
    return default;
}

internal static error UnmarshalJSON⁔(/*this*/ ref GroupVersion gv, slice<byte> value) {
    return gv.unmarshal(value);
}

internal static error UnmarshalText⁔(/*this*/ ref GroupVersion gv, slice<byte> value) {
    return gv.unmarshal(value);
}

} // end v1_package
