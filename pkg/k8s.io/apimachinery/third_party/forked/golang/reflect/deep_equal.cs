// Copyright 2009 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.k8s.io.apimachinery.third_party.forked.golang;

using fmt = fmt_package;
using reflect = go.reflect_package;
using strings = strings_package;
using go;
using ꓸꓸꓸany = variadic<any>;

partial class reflect_package {

partial struct Equalities /*map[reflect.Type, reflect.Value]*/;

public static Equalities EqualitiesOrDie(params ꓸꓸꓸany funcsʗp) {
    var funcs = funcsʗp;

    var e = new Equalities(new map<reflect.Type, reflect.Value>{});
    var err = e.AddFuncs(funcs.ꓸꓸꓸ); if (err != nil) {
        throw panic(err);
    }
    return e;
}

internal static error AddFuncs⁔(/*this*/ Equalities e, params ꓸꓸꓸany funcsʗp) {
    var funcs = funcsʗp.sslice();

    foreach (var (_, f) in range(funcs)) {
        var err = e.AddFunc(f); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static partial error AddFunc⁔(/*this*/ Equalities e, any eqFunc) {
    var fv = reflect.ValueOf(eqFunc);
    var ft = fv.Type();
    if (ft.Kind() != reflect.Func) {
        return fmt.Errorf("expected func, got: %v"u8, ft);
    }
    if (ft.NumIn() != 2) {
        return fmt.Errorf("expected two 'in' params, got: %v"u8, ft);
    }
    if (ft.NumOut() != 1) {
        return fmt.Errorf("expected one 'out' param, got: %v"u8, ft);
    }
    if (!AreEqual(ft.In(0), ft.In(1))) {
        return fmt.Errorf("expected arg 1 and 2 to have same type, but got %v"u8, ft);
    }
    bool forReturnType = default;
    var boolType = reflect.TypeOf(forReturnType);
    if (!AreEqual(ft.Out(0), boolType)) {
        return fmt.Errorf("expected bool return, got: %v"u8, ft);
    }
    e[ft.In(0)] = fv;
    return default;
}

partial struct visit {
    internal uintptr a1;
    internal uintptr a2;
    internal reflect.Type typ;
}

partial struct unexportedTypePanic /*[]global::go.reflect_package.Type*/;

internal static @string Error⁔(/*this*/ unexportedTypePanic u) { return u.String(); }
internal static @string String⁔(/*this*/ unexportedTypePanic u) {
    var strs = new slice<@string>(len(u));
    foreach (var (i, t) in range<reflect.Type>(u)) {
        strs[i] = fmt.Sprintf("%v"u8, t);
    }
    return "an unexported field was encountered, nested like this: "u8 + strings.Join(strs, " -> ");
}

internal static void makeUsefulPanic(reflect.Value v) { GoFrame ᒐ = default; try {
    var calledByDefer = GoFrame.TakeDeferredCall(); // Go: is this call the deferred one?

    var x = recover(calledByDefer); if (x != nil) {
        var (u, ok) = x._<unexportedTypePanic>(ᐧ); if (ok) {
            u = appendꓸꓸꓸ(new unexportedTypePanic(new reflect.Type[]{v.Type()}.slice()), u);
            x = u;
        }
        throw panic(x);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static bool deepValueEqual⁔(/*this*/ Equalities e, reflect.Value v1, reflect.Value v2, map<visit, bool> visited, bool equateNilAndEmpty, nint depth) { GoFrame ᒐ = default; try {
    defer(makeUsefulPanic, v1, ref ᒐ, recovers: true);

    if (!v1.IsValid() || !v2.IsValid()) {
        return v1.IsValid() == v2.IsValid();
    }
    if (!AreEqual(v1.Type(), v2.Type())) {
        return false;
    }
    var (fv, ok) = e[v1.Type(), ꟷ]; if (ok) {
        return fv.Call([v1, v2])[0].Bool();
    }

    [GoFunc("Equalities.deepValueEqual.func1")] bool hard(reflect.Kind k) {
        switch (k) {
        case var ᴛ when ᴛ == reflect.Array || ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.Struct: {
            return true;
        }}

        return false;
    }

    if (v1.CanAddr() && v2.CanAddr() && hard(v1.Kind())) {
        var addr1 = v1.UnsafeAddr();
        var addr2 = v2.UnsafeAddr();
        if (addr1 > addr2) {
            (addr1, addr2) = (addr2, addr1);
        }

        if (addr1 == addr2) {
            return true;
        }

        var typ = v1.Type();
        var v = new visit(addr1, addr2, typ);
        if (visited[v]) {
            return true;
        }

        visited[v] = true;
    }

    switch (v1.Kind()) {
    case var ᴛ when ᴛ == reflect.Array: {
        for (nint i = 0; i < v1.Len(); i++) {
            if (!e.deepValueEqual(v1.Index(i), v2.Index(i), visited, equateNilAndEmpty, depth + 1)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (equateNilAndEmpty) {
            if ((v1.IsNil() || v1.Len() == 0) != (v2.IsNil() || v2.Len() == 0)) {
                return false;
            }

            if (v1.IsNil() || v1.Len() == 0) {
                return true;
            }
        } else {
            if (v1.IsNil() != v2.IsNil()) {
                return false;
            }

            if (v1.IsNil()) {
                return true;
            }

            if (v1.Len() == 0 && v2.Len() == 0) {
                return true;
            }
        }
        if (v1.Len() != v2.Len()) {
            return false;
        }
        if (v1.Pointer() == v2.Pointer()) {
            return true;
        }
        for (nint i = 0; i < v1.Len(); i++) {
            if (!e.deepValueEqual(v1.Index(i), v2.Index(i), visited, equateNilAndEmpty, depth + 1)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        if (v1.IsNil() || v2.IsNil()) {
            return v1.IsNil() == v2.IsNil();
        }
        return e.deepValueEqual(v1.Elem(), v2.Elem(), visited, equateNilAndEmpty, depth + 1);
    }
    case var ᴛ when ᴛ == reflect.Ptr: {
        return e.deepValueEqual(v1.Elem(), v2.Elem(), visited, equateNilAndEmpty, depth + 1);
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        for ((nint i, nint n) = (0, v1.NumField()); i < n; i++) {
            if (!e.deepValueEqual(v1.Field(i), v2.Field(i), visited, equateNilAndEmpty, depth + 1)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        if (equateNilAndEmpty) {
            if ((v1.IsNil() || v1.Len() == 0) != (v2.IsNil() || v2.Len() == 0)) {
                return false;
            }
            if (v1.IsNil() || v1.Len() == 0) {
                return true;
            }
        } else {
            if (v1.IsNil() != v2.IsNil()) {
                return false;
            }

            if (v1.IsNil()) {
                return true;
            }

            if (v1.Len() == 0 && v2.Len() == 0) {
                return true;
            }
        }
        if (v1.Len() != v2.Len()) {
            return false;
        }
        if (v1.Pointer() == v2.Pointer()) {
            return true;
        }
        foreach (var (_, k) in range(v1.MapKeys())) {
            if (!e.deepValueEqual(v1.MapIndex(k), v2.MapIndex(k), visited, equateNilAndEmpty, depth + 1)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.Func: {
        if (v1.IsNil() && v2.IsNil()) {
            return true;
        }
        return false;
    }
    default: {
        if (!v1.CanInterface() || !v2.CanInterface()) {
            throw panic(new unexportedTypePanic(new reflect.Type[]{}.slice()));
        }
        return AreEqual(v1.Interface(), v2.Interface());
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool DeepEqual⁔(/*this*/ Equalities e, any a1, any a2) {
    return e.deepEqual(a1, a2, true);
}

internal static bool DeepEqualWithNilDifferentFromEmpty⁔(/*this*/ Equalities e, any a1, any a2) {
    return e.deepEqual(a1, a2, false);
}

internal static bool deepEqual⁔(/*this*/ Equalities e, any a1, any a2, bool equateNilAndEmpty) {
    if (a1 == nil || a2 == nil) {
        return AreEqual(a1, a2);
    }
    var v1 = reflect.ValueOf(a1);
    var v2 = reflect.ValueOf(a2);
    if (!AreEqual(v1.Type(), v2.Type())) {
        return false;
    }
    return e.deepValueEqual(v1, v2, new map<visit, bool>(), equateNilAndEmpty, 0);
}

internal static bool deepValueDerive⁔(/*this*/ Equalities e, reflect.Value v1, reflect.Value v2, map<visit, bool> visited, nint depth) { GoFrame ᒐ = default; try {
    defer(makeUsefulPanic, v1, ref ᒐ, recovers: true);

    if (!v1.IsValid() || !v2.IsValid()) {
        return v1.IsValid() == v2.IsValid();
    }
    if (!AreEqual(v1.Type(), v2.Type())) {
        return false;
    }
    var (fv, ok) = e[v1.Type(), ꟷ]; if (ok) {
        return fv.Call([v1, v2])[0].Bool();
    }

    [GoFunc("Equalities.deepValueDerive.func1")] bool hard(reflect.Kind k) {
        switch (k) {
        case var ᴛ when ᴛ == reflect.Array || ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.Struct: {
            return true;
        }}

        return false;
    }

    if (v1.CanAddr() && v2.CanAddr() && hard(v1.Kind())) {
        var addr1 = v1.UnsafeAddr();
        var addr2 = v2.UnsafeAddr();
        if (addr1 > addr2) {
            (addr1, addr2) = (addr2, addr1);
        }

        if (addr1 == addr2) {
            return true;
        }

        var typ = v1.Type();
        var v = new visit(addr1, addr2, typ);
        if (visited[v]) {
            return true;
        }

        visited[v] = true;
    }

    switch (v1.Kind()) {
    case var ᴛ when ᴛ == reflect.Array: {
        for (nint i = 0; i < v1.Len(); i++) {
            if (!e.deepValueDerive(v1.Index(i), v2.Index(i), visited, depth + 1)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (v1.IsNil() || v1.Len() == 0) {
            return true;
        }
        if (v1.Len() > v2.Len()) {
            return false;
        }
        if (v1.Pointer() == v2.Pointer()) {
            return true;
        }
        for (nint i = 0; i < v1.Len(); i++) {
            if (!e.deepValueDerive(v1.Index(i), v2.Index(i), visited, depth + 1)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.String: {
        if (v1.Len() == 0) {
            return true;
        }
        if (v1.Len() > v2.Len()) {
            return false;
        }
        return v1.String() == v2.String();
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        if (v1.IsNil()) {
            return true;
        }
        return e.deepValueDerive(v1.Elem(), v2.Elem(), visited, depth + 1);
    }
    case var ᴛ when ᴛ == reflect.Pointer: {
        if (v1.IsNil()) {
            return true;
        }
        return e.deepValueDerive(v1.Elem(), v2.Elem(), visited, depth + 1);
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        for ((nint i, nint n) = (0, v1.NumField()); i < n; i++) {
            if (!e.deepValueDerive(v1.Field(i), v2.Field(i), visited, depth + 1)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        if (v1.IsNil() || v1.Len() == 0) {
            return true;
        }
        if (v1.Len() > v2.Len()) {
            return false;
        }
        if (v1.Pointer() == v2.Pointer()) {
            return true;
        }
        foreach (var (_, k) in range(v1.MapKeys())) {
            if (!e.deepValueDerive(v1.MapIndex(k), v2.MapIndex(k), visited, depth + 1)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.Func: {
        if (v1.IsNil() && v2.IsNil()) {
            return true;
        }
        return false;
    }
    default: {
        if (!v1.CanInterface() || !v2.CanInterface()) {
            throw panic(new unexportedTypePanic(new reflect.Type[]{}.slice()));
        }
        return AreEqual(v1.Interface(), v2.Interface());
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool DeepDerivative⁔(/*this*/ Equalities e, any a1, any a2) {
    if (a1 == nil) {
        return true;
    }
    var v1 = reflect.ValueOf(a1);
    var v2 = reflect.ValueOf(a2);
    if (!AreEqual(v1.Type(), v2.Type())) {
        return false;
    }
    return e.deepValueDerive(v1, v2, new map<visit, bool>(), 0);
}

} // end reflect_package
