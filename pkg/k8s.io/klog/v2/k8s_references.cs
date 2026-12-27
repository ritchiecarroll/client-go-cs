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

namespace go.k8s.io.klog.v2;

using bytes = bytes_package;
using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;
using logr = github.com.go_logr.logr_package;
using github.com.go_logr;
using io = io_package;

partial class klog_package {

partial struct ObjectRef {
    public @string Name; /*`json:"name"`*/
    public @string Namespace; /*`json:"namespace,omitempty"`*/
}

internal static @string String⁔(/*this*/ ObjectRef @ref) {
    if (@ref.Namespace != ""u8) {
        ref var builder = ref heap(new strings.Builder(), out var Ꮡbuilder);
        Ꮡbuilder.Grow(len(@ref.Namespace) + len(@ref.Name) + 1);
        Ꮡbuilder.WriteString(@ref.Namespace);
        Ꮡbuilder.WriteRune('/');
        Ꮡbuilder.WriteString(@ref.Name);
        return builder.String();
    }
    return @ref.Name;
}

internal static void WriteText⁔(/*this*/ ObjectRef @ref, ж<bytes.Buffer> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.WriteRune('"');
    @ref.writeUnquoted(Ꮡout);
    @out.WriteRune('"');
}

internal static void writeUnquoted⁔(/*this*/ ObjectRef @ref, ж<bytes.Buffer> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@ref.Namespace != ""u8) {
        @out.WriteString(@ref.Namespace);
        @out.WriteRune('/');
    }
    @out.WriteString(@ref.Name);
}

internal partial struct MarshalLog_or /*ObjectRef*/;

internal static any MarshalLog⁔(/*this*/ ObjectRef @ref) {
    return (MarshalLog_or)@ref;
}

internal static logr.Marshaler _ᴛ3ʗ = new ObjectRef();

partial interface KMetadata {
    @string GetName();
    @string GetNamespace();
}

public static partial ObjectRef KObj(KMetadata obj) {
    if (obj == nil) {
        return new ObjectRef();
    }
    var val = reflect.ValueOf(obj); if (val.Kind() == reflect.Ptr && val.IsNil()) {
        return new ObjectRef();
    }

    return new ObjectRef(
        Name: obj.GetName(),
        Namespace: obj.GetNamespace()
    );
}

public static ObjectRef KRef(@string @namespace, @string name) {
    return new ObjectRef(
        Name: name,
        Namespace: @namespace
    );
}

public static slice<ObjectRef> KObjs(any arg) {
    var s = reflect.ValueOf(arg);
    if (s.Kind() != reflect.Slice) {
        return default;
    }
    var objectRefs = new slice<ObjectRef>(0, s.Len());
    for (nint i = 0; i < s.Len(); i++) {
        var (v, ok) = s.Index(i).Interface()._<KMetadata>(ᐧ); if (ok) {
            objectRefs = append(objectRefs, KObj(v));
        } else {
            return default;
        }
    }
    return objectRefs;
}

public static any KObjSlice(any arg) {
    return new kobjSlice(arg: arg);
}

partial struct kobjSlice {
    internal any arg;
}

internal static fmt.Stringer _ᴛ4ʗ = new kobjSlice();
internal static logr.Marshaler _ᴛ5ʗ = new kobjSlice();

internal static @string String⁔(/*this*/ kobjSlice ks) {
    var (objectRefs, errStr) = ks.process();
    if (errStr != ""u8) {
        return errStr;
    }
    return fmt.Sprintf("%v"u8, (any)(objectRefs));
}

internal static any MarshalLog⁔(/*this*/ kobjSlice ks) {
    var (objectRefs, errStr) = ks.process();
    if (errStr != ""u8) {
        return errStr;
    }
    return objectRefs;
}

internal static (slice<any> objs, @string err) process⁔(/*this*/ kobjSlice ks) {
    var s = reflect.ValueOf(ks.arg);
    switch (s.Kind()) {
    case var ᴛ when ᴛ == reflect.Invalid: {
        return (default, "");
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        break;
    }
    default: {
        return (default, fmt.Sprintf("<KObjSlice needs a slice, got type %T>"u8, ks.arg));
    }}

    var objectRefs = new slice<any>(0, s.Len());
    for (nint i = 0; i < s.Len(); i++) {
        var item = s.Index(i).Interface();
        if (item == nil) {
            objectRefs = append(objectRefs, (any)(default));
        } else if (item._<KMetadata>(out var v)) {
            objectRefs = append(objectRefs, (any)(KObj(v)));
        } else {
            return (default, fmt.Sprintf("<KObjSlice needs a slice of values implementing KMetadata, got type %T>"u8, item));
        }
    }
    return (objectRefs, "");
}

internal static slice<byte> nilToken = slice<byte>("null"u8);

internal static void WriteText⁔(/*this*/ kobjSlice ks, ж<bytes.Buffer> Ꮡout) { GoFrame ᒐ = default; try {
    ref var @out = ref Ꮡout.DerefOrNull();

    var s = reflect.ValueOf(ks.arg);
    switch (s.Kind()) {
    case var ᴛ when ᴛ == reflect.Invalid: {
        @out.Write(nilToken);
        return;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        break;
    }
    default: {
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡout), @"""<KObjSlice needs a slice, got type %T>"""u8, ks.arg);
        return;
    }}

    @out.Write([(byte)'[']);
    defer(Ꮡout.Write, slice<byte>([(byte)']']), ref ᒐ);
    for (nint i = 0; i < s.Len(); i++) {
        if (i > 0) {
            @out.Write([(byte)',']);
        }
        var item = s.Index(i).Interface();
        if (item == nil) {
            @out.Write(nilToken);
        } else if (item._<KMetadata>(out var v)) {
            KObj(v).WriteText(Ꮡout);
        } else {
            fmt.Fprintf(new bytes_BufferжWriter(Ꮡout), @"""<KObjSlice needs a slice of values implementing KMetadata, got type %T>"""u8, item);
            return;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end klog_package
