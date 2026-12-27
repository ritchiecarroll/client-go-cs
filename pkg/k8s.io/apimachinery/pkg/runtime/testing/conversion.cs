/*
Copyright 2020 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime;

using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class testing_package {

internal static error convertEmbeddedTestToEmbeddedTestExternal(ж<EmbeddedTest> Ꮡin, ж<EmbeddedTestExternal> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.TypeMeta = @in.TypeMeta;
    @out.ID = @in.ID;
    {
        var err = runtime.Convert_runtime_Object_To_runtime_RawExtension(Ꮡin.ᏑObject, Ꮡout.ᏑObject, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.Convert_runtime_Object_To_runtime_RawExtension(Ꮡin.ᏑEmptyObject, Ꮡout.ᏑEmptyObject, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error convertEmbeddedTestExternalToEmbeddedTest(ж<EmbeddedTestExternal> Ꮡin, ж<EmbeddedTest> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.TypeMeta = @in.TypeMeta;
    @out.ID = @in.ID;
    {
        var err = runtime.Convert_runtime_RawExtension_To_runtime_Object(Ꮡin.ᏑObject, Ꮡout.ᏑObject, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.Convert_runtime_RawExtension_To_runtime_Object(Ꮡin.ᏑEmptyObject, Ꮡout.ᏑEmptyObject, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error convertObjectTestToObjectTestExternal(ж<ObjectTest> Ꮡin, ж<ObjectTestExternal> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.TypeMeta = @in.TypeMeta;
    @out.ID = @in.ID;
    if (@in.Items != nil) {
        @out.Items = new slice<runtime.RawExtension>(len(@in.Items));
        foreach (var i in range(len(@in.Items))) {
            var err = runtime.Convert_runtime_Object_To_runtime_RawExtension(Ꮡ(@in.Items, i), Ꮡ(@out.Items, i), s); if (err != nil) {
                return err;
            }
        }
    } else {
        @out.Items = default;
    }
    return default;
}

internal static error convertObjectTestExternalToObjectTest(ж<ObjectTestExternal> Ꮡin, ж<ObjectTest> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.TypeMeta = @in.TypeMeta;
    @out.ID = @in.ID;
    if (@in.Items != nil) {
        @out.Items = new slice<runtime.Object>(len(@in.Items));
        foreach (var i in range(len(@in.Items))) {
            var err = runtime.Convert_runtime_RawExtension_To_runtime_Object(Ꮡ(@in.Items, i), Ꮡ(@out.Items, i), s); if (err != nil) {
                return err;
            }
        }
    } else {
        @out.Items = default;
    }
    return default;
}

internal static error convertInternalSimpleToExternalSimple(ref InternalSimple @in, ref ExternalSimple @out, conversion.Scope s) {
    @out.TypeMeta = @in.TypeMeta;
    @out.TestString = @in.TestString;
    return default;
}

internal static error convertExternalSimpleToInternalSimple(ref ExternalSimple @in, ref InternalSimple @out, conversion.Scope s) {
    @out.TypeMeta = @in.TypeMeta;
    @out.TestString = @in.TestString;
    return default;
}

internal static error convertInternalExtensionTypeToExternalExtensionType(ж<InternalExtensionType> Ꮡin, ж<ExternalExtensionType> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.TypeMeta = @in.TypeMeta;
    var err = runtime.Convert_runtime_Object_To_runtime_RawExtension(Ꮡin.ᏑExtension, Ꮡout.ᏑExtension, s); if (err != nil) {
        return err;
    }
    return default;
}

internal static error convertExternalExtensionTypeToInternalExtensionType(ж<ExternalExtensionType> Ꮡin, ж<InternalExtensionType> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.TypeMeta = @in.TypeMeta;
    var err = runtime.Convert_runtime_RawExtension_To_runtime_Object(Ꮡin.ᏑExtension, Ꮡout.ᏑExtension, s); if (err != nil) {
        return err;
    }
    return default;
}

internal static error convertInternalOptionalExtensionTypeToExternalOptionalExtensionType(ж<InternalOptionalExtensionType> Ꮡin, ж<ExternalOptionalExtensionType> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.TypeMeta = @in.TypeMeta;
    var err = runtime.Convert_runtime_Object_To_runtime_RawExtension(Ꮡin.ᏑExtension, Ꮡout.ᏑExtension, s); if (err != nil) {
        return err;
    }
    return default;
}

internal static error convertExternalOptionalExtensionTypeToInternalOptionalExtensionType(ж<ExternalOptionalExtensionType> Ꮡin, ж<InternalOptionalExtensionType> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.TypeMeta = @in.TypeMeta;
    var err = runtime.Convert_runtime_RawExtension_To_runtime_Object(Ꮡin.ᏑExtension, Ꮡout.ᏑExtension, s); if (err != nil) {
        return err;
    }
    return default;
}

internal static error convertTestType1ToExternalTestType1(ref TestType1 @in, ref ExternalTestType1 @out, conversion.Scope s) {
    @out.MyWeirdCustomEmbeddedVersionKindField = @in.MyWeirdCustomEmbeddedVersionKindField;
    @out.A = @in.A;
    @out.B = @in.B;
    @out.C = @in.C;
    @out.D = @in.D;
    @out.E = @in.E;
    @out.F = @in.F;
    @out.G = @in.G;
    @out.H = @in.H;
    @out.I = @in.I;
    @out.J = @in.J;
    @out.K = @in.K;
    @out.L = @in.L;
    @out.M = @in.M;
    if (@in.N != nil) {
        @out.N = new map<@string, ExternalTestType2>();
        foreach (var (key, _) in @in.N) {
            var (inΔ1, tmp) = (@in.N[key], new ExternalTestType2());
            var err = convertTestType2ToExternalTestType2(ref inΔ1, ref tmp, s); if (err != nil) {
                return err;
            }
            @out.N[key] = tmp;
        }
    } else {
        @out.N = default;
    }
    if (@in.O != nil) {
        @out.O = @new<ExternalTestType2>();
        var err = convertTestType2ToExternalTestType2(ref (@in.O).DerefOrNull(), ref (@out.O).DerefOrNull(), s); if (err != nil) {
            return err;
        }
    } else {
        @out.O = default;
    }
    if (@in.P != nil) {
        @out.P = new slice<ExternalTestType2>(len(@in.P));
        foreach (var i in range(len(@in.P))) {
            var err = convertTestType2ToExternalTestType2(ref builtin.nonnil(ref @in).P[i], ref builtin.nonnil(ref @out).P[i], s); if (err != nil) {
                return err;
            }
        }
    }
    return default;
}

internal static error convertExternalTestType1ToTestType1(ref ExternalTestType1 @in, ref TestType1 @out, conversion.Scope s) {
    @out.MyWeirdCustomEmbeddedVersionKindField = @in.MyWeirdCustomEmbeddedVersionKindField;
    @out.A = @in.A;
    @out.B = @in.B;
    @out.C = @in.C;
    @out.D = @in.D;
    @out.E = @in.E;
    @out.F = @in.F;
    @out.G = @in.G;
    @out.H = @in.H;
    @out.I = @in.I;
    @out.J = @in.J;
    @out.K = @in.K;
    @out.L = @in.L;
    @out.M = @in.M;
    if (@in.N != nil) {
        @out.N = new map<@string, TestType2>();
        foreach (var (key, _) in @in.N) {
            var (inΔ1, tmp) = (@in.N[key], new TestType2());
            var err = convertExternalTestType2ToTestType2(ref inΔ1, ref tmp, s); if (err != nil) {
                return err;
            }
            @out.N[key] = tmp;
        }
    } else {
        @out.N = default;
    }
    if (@in.O != nil) {
        @out.O = @new<TestType2>();
        var err = convertExternalTestType2ToTestType2(ref (@in.O).DerefOrNull(), ref (@out.O).DerefOrNull(), s); if (err != nil) {
            return err;
        }
    } else {
        @out.O = default;
    }
    if (@in.P != nil) {
        @out.P = new slice<TestType2>(len(@in.P));
        foreach (var i in range(len(@in.P))) {
            var err = convertExternalTestType2ToTestType2(ref builtin.nonnil(ref @in).P[i], ref builtin.nonnil(ref @out).P[i], s); if (err != nil) {
                return err;
            }
        }
    }
    return default;
}

internal static error convertTestType2ToExternalTestType2(ref TestType2 @in, ref ExternalTestType2 @out, conversion.Scope s) {
    @out.A = @in.A;
    @out.B = @in.B;
    return default;
}

internal static error convertExternalTestType2ToTestType2(ref ExternalTestType2 @in, ref TestType2 @out, conversion.Scope s) {
    @out.A = @in.A;
    @out.B = @in.B;
    return default;
}

public static error RegisterConversions(ж<runtime.Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddConversionFunc((ж<EmbeddedTest>)nil, (ж<EmbeddedTestExternal>)nil, [GoFunc("RegisterConversions.func1")] (any a, any b, conversion.Scope scope) => convertEmbeddedTestToEmbeddedTestExternal(a._<ж<EmbeddedTest>>(), b._<ж<EmbeddedTestExternal>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<EmbeddedTestExternal>)nil, (ж<EmbeddedTest>)nil, [GoFunc("RegisterConversions.func2")] (any a, any b, conversion.Scope scope) => convertEmbeddedTestExternalToEmbeddedTest(a._<ж<EmbeddedTestExternal>>(), b._<ж<EmbeddedTest>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ObjectTest>)nil, (ж<ObjectTestExternal>)nil, [GoFunc("RegisterConversions.func3")] (any a, any b, conversion.Scope scope) => convertObjectTestToObjectTestExternal(a._<ж<ObjectTest>>(), b._<ж<ObjectTestExternal>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ObjectTestExternal>)nil, (ж<ObjectTest>)nil, [GoFunc("RegisterConversions.func4")] (any a, any b, conversion.Scope scope) => convertObjectTestExternalToObjectTest(a._<ж<ObjectTestExternal>>(), b._<ж<ObjectTest>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<InternalSimple>)nil, (ж<ExternalSimple>)nil, [GoFunc("RegisterConversions.func5")] (any a, any b, conversion.Scope scope) => convertInternalSimpleToExternalSimple(ref (a._<ж<InternalSimple>>()).DerefOrNull(), ref (b._<ж<ExternalSimple>>()).DerefOrNull(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ExternalSimple>)nil, (ж<InternalSimple>)nil, [GoFunc("RegisterConversions.func6")] (any a, any b, conversion.Scope scope) => convertExternalSimpleToInternalSimple(ref (a._<ж<ExternalSimple>>()).DerefOrNull(), ref (b._<ж<InternalSimple>>()).DerefOrNull(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<InternalExtensionType>)nil, (ж<ExternalExtensionType>)nil, [GoFunc("RegisterConversions.func7")] (any a, any b, conversion.Scope scope) => convertInternalExtensionTypeToExternalExtensionType(a._<ж<InternalExtensionType>>(), b._<ж<ExternalExtensionType>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ExternalExtensionType>)nil, (ж<InternalExtensionType>)nil, [GoFunc("RegisterConversions.func8")] (any a, any b, conversion.Scope scope) => convertExternalExtensionTypeToInternalExtensionType(a._<ж<ExternalExtensionType>>(), b._<ж<InternalExtensionType>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<InternalOptionalExtensionType>)nil, (ж<ExternalOptionalExtensionType>)nil, [GoFunc("RegisterConversions.func9")] (any a, any b, conversion.Scope scope) => convertInternalOptionalExtensionTypeToExternalOptionalExtensionType(a._<ж<InternalOptionalExtensionType>>(), b._<ж<ExternalOptionalExtensionType>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ExternalOptionalExtensionType>)nil, (ж<InternalOptionalExtensionType>)nil, [GoFunc("RegisterConversions.func10")] (any a, any b, conversion.Scope scope) => convertExternalOptionalExtensionTypeToInternalOptionalExtensionType(a._<ж<ExternalOptionalExtensionType>>(), b._<ж<InternalOptionalExtensionType>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<TestType1>)nil, (ж<ExternalTestType1>)nil, [GoFunc("RegisterConversions.func11")] (any a, any b, conversion.Scope scope) => convertTestType1ToExternalTestType1(ref (a._<ж<TestType1>>()).DerefOrNull(), ref (b._<ж<ExternalTestType1>>()).DerefOrNull(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ExternalTestType1>)nil, (ж<TestType1>)nil, [GoFunc("RegisterConversions.func12")] (any a, any b, conversion.Scope scope) => convertExternalTestType1ToTestType1(ref (a._<ж<ExternalTestType1>>()).DerefOrNull(), ref (b._<ж<TestType1>>()).DerefOrNull(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<TestType2>)nil, (ж<ExternalTestType2>)nil, [GoFunc("RegisterConversions.func13")] (any a, any b, conversion.Scope scope) => convertTestType2ToExternalTestType2(ref (a._<ж<TestType2>>()).DerefOrNull(), ref (b._<ж<ExternalTestType2>>()).DerefOrNull(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ExternalTestType2>)nil, (ж<TestType2>)nil, [GoFunc("RegisterConversions.func14")] (any a, any b, conversion.Scope scope) => convertExternalTestType2ToTestType2(ref (a._<ж<ExternalTestType2>>()).DerefOrNull(), ref (b._<ж<TestType2>>()).DerefOrNull(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

} // end testing_package
