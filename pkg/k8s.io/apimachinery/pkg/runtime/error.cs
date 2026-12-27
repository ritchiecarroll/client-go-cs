/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class runtime_package {

partial struct notRegisteredErr {
    internal @string schemeName;
    internal schema.GroupVersionKind gvk;
    internal GroupVersioner target;
    internal reflect.Type t;
}

public static error NewNotRegisteredErrForKind(@string schemeName, schema.GroupVersionKind gvk) {
    return new notRegisteredErrжerror(Ꮡ(new notRegisteredErr(schemeName: schemeName, gvk: gvk)));
}

public static error NewNotRegisteredErrForType(@string schemeName, reflect.Type t) {
    return new notRegisteredErrжerror(Ꮡ(new notRegisteredErr(schemeName: schemeName, t: t)));
}

public static error NewNotRegisteredErrForTarget(@string schemeName, reflect.Type t, GroupVersioner target) {
    return new notRegisteredErrжerror(Ꮡ(new notRegisteredErr(schemeName: schemeName, t: t, target: target)));
}

public static error NewNotRegisteredGVKErrForTarget(@string schemeName, schema.GroupVersionKind gvk, GroupVersioner target) {
    return new notRegisteredErrжerror(Ꮡ(new notRegisteredErr(schemeName: schemeName, gvk: gvk, target: target)));
}

internal static @string Error⁔(/*this*/ ref notRegisteredErr k) {
    if (k.t != nil && k.target != nil) {
        return fmt.Sprintf("%v is not suitable for converting to %q in scheme %q"u8, k.t, k.target, k.schemeName);
    }
    var nullGVK = new schema.GroupVersionKind();
    if (k.gvk != nullGVK && k.target != nil) {
        return fmt.Sprintf("%q is not suitable for converting to %q in scheme %q"u8, k.gvk.GroupVersion(), k.target, k.schemeName);
    }
    if (k.t != nil) {
        return fmt.Sprintf("no kind is registered for the type %v in scheme %q"u8, k.t, k.schemeName);
    }
    if (len(k.gvk.Kind) == 0) {
        return fmt.Sprintf("no version %q has been registered in scheme %q"u8, k.gvk.GroupVersion(), k.schemeName);
    }
    if (k.gvk.Version == APIVersionInternal) {
        return fmt.Sprintf("no kind %q is registered for the internal version of group %q in scheme %q"u8, k.gvk.Kind, k.gvk.Group, k.schemeName);
    }

    var evalᴛ1 = k.gvk.GroupVersion();
    return fmt.Sprintf("no kind %q is registered for version %q in scheme %q"u8, k.gvk.Kind, evalᴛ1, k.schemeName);
}

public static bool IsNotRegisteredError(error err) {
    if (err == nil) {
        return false;
    }
    var (_, ok) = err._<ж<notRegisteredErr>>(ᐧ);
    return ok;
}

partial struct missingKindErr {
    internal @string data;
}

public static error NewMissingKindErr(@string data) {
    return new missingKindErrжerror(Ꮡ(new missingKindErr(data)));
}

internal static @string Error⁔(/*this*/ ref missingKindErr k) {
    return fmt.Sprintf("Object 'Kind' is missing in '%s'"u8, k.data);
}

public static bool IsMissingKind(error err) {
    if (err == nil) {
        return false;
    }
    var (_, ok) = err._<ж<missingKindErr>>(ᐧ);
    return ok;
}

partial struct missingVersionErr {
    internal @string data;
}

public static error NewMissingVersionErr(@string data) {
    return new missingVersionErrжerror(Ꮡ(new missingVersionErr(data)));
}

internal static @string Error⁔(/*this*/ ref missingVersionErr k) {
    return fmt.Sprintf("Object 'apiVersion' is missing in '%s'"u8, k.data);
}

public static bool IsMissingVersion(error err) {
    if (err == nil) {
        return false;
    }
    var (_, ok) = err._<ж<missingVersionErr>>(ᐧ);
    return ok;
}

public partial struct strictDecodingError {
    internal slice<error> errors;
}

public static error NewStrictDecodingError(slice<error> errors) {
    return new strictDecodingErrorжerror(Ꮡ(new strictDecodingError(
        errors: errors
    )));
}

internal static @string Error⁔(/*this*/ ref strictDecodingError e) {
    ref var s = ref heap(new strings.Builder(), out var Ꮡs);
    Ꮡs.WriteString("strict decoding error: ");
    foreach (var (i, err) in range(e.errors)) {
        if (i != 0) {
            Ꮡs.WriteString(", ");
        }
        Ꮡs.WriteString(err.Error());
    }
    return s.String();
}

internal static slice<error> Errors⁔(/*this*/ ref strictDecodingError e) {
    return e.errors;
}

public static bool IsStrictDecodingError(error err) {
    if (err == nil) {
        return false;
    }
    var (_, ok) = err._<ж<strictDecodingError>>(ᐧ);
    return ok;
}

public static (ж<strictDecodingError>, bool) AsStrictDecodingError(error err) {
    if (err == nil) {
        return (default, false);
    }
    var (strictErr, ok) = err._<ж<strictDecodingError>>(ᐧ);
    return (strictErr, ok);
}

} // end runtime_package
