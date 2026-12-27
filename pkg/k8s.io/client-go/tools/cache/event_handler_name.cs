/*
Copyright The Kubernetes Authors.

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
using reflect = reflect_package;
using runtime = runtime_package;
using strings = strings_package;
using ꓸꓸꓸany = variadic<any>;

partial class cache_package {

internal static @string /*name*/ nameForHandler(ResourceEventHandler handler) { @string name = default; GoFrame ᒐ = default; try {
    defer([GoFunc("nameForHandler.func1")] () => {
        if (name == ""u8) {
            name = fmt.Sprintf("%T"u8, handler);
        }
    }, ref ᒐ);

    if (handler == nil) {
        name = ""; goto ᒐdone;
    }
    switch (handler.type()) {
    case ж<ResourceEventHandlerFuncs> handlerΔ1: {
        name = nameForHandlerFuncs(handlerΔ1.Value); goto ᒐdone;
    }
    case ResourceEventHandlerFuncs handlerΔ1: {
        name = nameForHandlerFuncs(handlerΔ1); goto ᒐdone;
    }
    default: {
        var handlerΔ1 = handler;
        var value = reflect.ValueOf(handlerΔ1);
        if (value.Type().Kind() == reflect.Interface) {
            value = value.Elem();
        }
        if (value.Type().Kind() == reflect.Pointer) {
            if (!value.IsNil()) {
                value = value.Elem();
            }
        }
        @string nameΔ1 = value.Type().PkgPath();
        if (nameΔ1 != ""u8) {
            nameΔ1 += "."u8;
        }
        @string typeName = value.Type().Name(); if (typeName != ""u8) {
            nameΔ1 += typeName;
        }
        name = nameΔ1; goto ᒐdone;
    }}
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return name; }

internal static @string nameForHandlerFuncs(ResourceEventHandlerFuncs funcs) {
    return nameForFunctions((funcs.AddFunc).OrTypedNilFunc(), (funcs.UpdateFunc).OrTypedNilFunc(), (funcs.DeleteFunc).OrTypedNilFunc());
}

internal static @string nameForFunctions(params ꓸꓸꓸany fsʗp) {
    var fs = fsʗp.sslice();

    @string qualifier = default;
    var singleQualifier = true;
    slice<@string> names = default;
    foreach (var (_, f) in range(fs)) {
        if (f == nil) {
            continue;
        }
        @string name = nameForFunction(f);
        if (name == ""u8) {
            continue;
        }
        names = append(names, name);

        @string newQualifier = name;
        nint index = strings.LastIndexByte(newQualifier, (byte)'.');
        if (index > 0) {
            newQualifier = newQualifier.slice(0, index);
        }
        switch (ᐧ) {
        case {} when qualifier == ""u8: {
            qualifier = newQualifier;
            break;
        }
        case {} when qualifier == newQualifier: {
            break;
        }
        default: {
            singleQualifier = false;
            break;
        }}

    }

    if (singleQualifier) {
        return qualifier;
    }

    return strings.Join(names, "+");
}

internal static @string nameForFunction(any f) {
    var fn = runtime.FuncForPC(reflect.ValueOf(f).Pointer());
    if (fn == nil) {
        return "";
    }
    return fn.Name();
}

} // end cache_package
