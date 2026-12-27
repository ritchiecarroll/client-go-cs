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

partial class conversion_package {

partial struct typePair {
    internal reflect.Type source;
    internal reflect.Type dest;
}

public delegate @string NameFunc(reflect.Type t);

public static readonly ж<Func<reflect.Type, @string>> ᏑDefaultNameFunc = new StaticBox<Func<reflect.Type, @string>>([GoFunc("init.func1")] (reflect.Type t) => t.Name());
public static ref Func<reflect.Type, @string> DefaultNameFunc => ref ((StaticBox<Func<reflect.Type, @string>>)ᏑDefaultNameFunc).ValueSlot;

public delegate error ConversionFunc(any a, any b, Scope scope);

partial struct Converter {
    internal ConversionFuncs conversionFuncs;
    internal ConversionFuncs generatedConversionFuncs;
    internal map<typePair, EmptyStruct> ignoredUntypedConversions;
}

public static ж<Converter> NewConverter(NameFunc _) {
    var c = Ꮡ(new Converter(
        conversionFuncs: NewConversionFuncs(),
        generatedConversionFuncs: NewConversionFuncs(),
        ignoredUntypedConversions: new map<typePair, EmptyStruct>()
    ));
    c.RegisterUntypedConversionFunc(
        (ж<slice<byte>>)nil, (ж<slice<byte>>)nil,
        [GoFunc("NewConverter.func1")] (any a, any b, Scope s) => Convert_Slice_byte_To_Slice_byte(a._<ж<slice<byte>>>(), b._<ж<slice<byte>>>(), s));
    return c;
}

internal static ж<Converter> WithConversions⁔(/*this*/ ref Converter c, ConversionFuncs fns) {
    ref var copied = ref heap<Converter>(c, out var Ꮡcopied);
    copied.conversionFuncs = c.conversionFuncs.Merge(fns);
    return Ꮡcopied;
}

internal static ж<Meta> DefaultMeta⁔(/*this*/ ref Converter c, reflect.Type t) {
    return Ꮡ(new Meta());
}

public static error Convert_Slice_byte_To_Slice_byte(ж<slice<byte>> Ꮡin, ж<slice<byte>> Ꮡout, Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = default;
        return default;
    }
    @out = new slice<byte>(len(@in));
    copy(@out, @in);
    return default;
}

partial interface Scope {
    error Convert(any src, any dest);
    ж<Meta> Meta();
}

public static ConversionFuncs NewConversionFuncs() {
    return new ConversionFuncs(
        untyped: new map<typePair, ConversionFunc>()
    );
}

partial struct ConversionFuncs {
    internal map<typePair, ConversionFunc> untyped;
}

internal static partial error AddUntyped⁔(/*this*/ ConversionFuncs c, any a, any b, ConversionFunc fn) {
    var (tA, tB) = (reflect.TypeOf(a), reflect.TypeOf(b));
    if (tA.Kind() != reflect.Pointer) {
        return fmt.Errorf("the type %T must be a pointer to register as an untyped conversion"u8, a);
    }
    if (tB.Kind() != reflect.Pointer) {
        return fmt.Errorf("the type %T must be a pointer to register as an untyped conversion"u8, b);
    }
    c.untyped[new typePair(tA, tB)] = fn;
    return default;
}

internal static ConversionFuncs Merge⁔(/*this*/ ConversionFuncs c, ConversionFuncs other) {
    var merged = NewConversionFuncs();
    foreach (var (k, v) in c.untyped) {
        merged.untyped[k] = v;
    }
    foreach (var (k, v) in other.untyped) {
        merged.untyped[k] = v;
    }
    return merged;
}

partial struct Meta {
    public any Context;
}

partial struct scope {
    internal ж<Converter> converter;
    internal ж<Meta> meta;
}

internal static partial error Convert⁔(/*this*/ ref scope s, any src, any dest) {
    return s.converter.Convert(src, dest, s.meta);
}

internal static ж<Meta> Meta⁔(/*this*/ ref scope s) {
    return s.meta;
}

internal static partial error RegisterUntypedConversionFunc⁔(/*this*/ ref Converter c, any a, any b, ConversionFunc fn) {
    return c.conversionFuncs.AddUntyped(a, b, fn);
}

internal static partial error RegisterGeneratedUntypedConversionFunc⁔(/*this*/ ref Converter c, any a, any b, ConversionFunc fn) {
    return c.generatedConversionFuncs.AddUntyped(a, b, fn);
}

internal static partial error RegisterIgnoredConversion⁔(/*this*/ ref Converter c, any from, any to) {
    var typeFrom = reflect.TypeOf(from);
    var typeTo = reflect.TypeOf(to);
    if (typeFrom.Kind() != reflect.Pointer) {
        return fmt.Errorf("expected pointer arg for 'from' param 0, got: %v"u8, typeFrom);
    }
    if (typeTo.Kind() != reflect.Pointer) {
        return fmt.Errorf("expected pointer arg for 'to' param 1, got: %v"u8, typeTo);
    }
    c.ignoredUntypedConversions[new typePair(typeFrom, typeTo)] = new EmptyStruct();
    return default;
}

internal static partial error Convert⁔(/*this*/ ж<Converter> Ꮡc, any src, any dest, ж<Meta> meta) {
    ref var c = ref Ꮡc.DerefOrNull();

    var pair = new typePair(reflect.TypeOf(src), reflect.TypeOf(dest));
    var scope = Ꮡ(new scope(
        converter: Ꮡc,
        meta: meta
    ));

    if (c.ignoredUntypedConversions[pair, ꟷ] is (_, true)) {
        return default;
    }
    {
        var (fn, ok) = c.conversionFuncs.untyped[pair, ꟷ]; if (ok) {
            return fn(src, dest, new scopeжScope(scope));
        }
    }
    {
        var (fn, ok) = c.generatedConversionFuncs.untyped[pair, ꟷ]; if (ok) {
            return fn(src, dest, new scopeжScope(scope));
        }
    }

    var (dv, err) = EnforcePtr(dest);
    if (err != nil) {
        return err;
    }
    (var sv, err) = EnforcePtr(src);
    if (err != nil) {
        return err;
    }
    return fmt.Errorf("converting (%s) to (%s): unknown conversion"u8, sv.Type(), dv.Type());
}

} // end conversion_package
