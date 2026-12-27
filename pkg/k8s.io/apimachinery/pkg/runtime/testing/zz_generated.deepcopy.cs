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

namespace go.k8s.io.apimachinery.pkg.runtime;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class testing_package {

internal static partial void DeepCopyInto⁔(/*this*/ ref EmbeddedTest @in, ж<EmbeddedTest> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Object != nil) {
        @out.Object = @in.Object.DeepCopyObject();
    }
    if (@in.EmptyObject != nil) {
        @out.EmptyObject = @in.EmptyObject.DeepCopyObject();
    }
    return;
}

internal static ж<EmbeddedTest> DeepCopy⁔(/*this*/ ж<EmbeddedTest> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EmbeddedTest>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EmbeddedTest> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EmbeddedTestжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EmbeddedTestExternal> Ꮡin, ж<EmbeddedTestExternal> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObject.DeepCopyInto(Ꮡout.ᏑObject);
    Ꮡin.ᏑEmptyObject.DeepCopyInto(Ꮡout.ᏑEmptyObject);
    return;
}

internal static ж<EmbeddedTestExternal> DeepCopy⁔(/*this*/ ж<EmbeddedTestExternal> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EmbeddedTestExternal>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EmbeddedTestExternal> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EmbeddedTestExternalжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ExtensionA @in, ж<ExtensionA> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<ExtensionA> DeepCopy⁔(/*this*/ ж<ExtensionA> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExtensionA>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExtensionA> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExtensionAжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ExtensionB @in, ж<ExtensionB> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<ExtensionB> DeepCopy⁔(/*this*/ ж<ExtensionB> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExtensionB>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExtensionB> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExtensionBжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ExternalComplex @in, ж<ExternalComplex> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<ExternalComplex> DeepCopy⁔(/*this*/ ж<ExternalComplex> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalComplex>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExternalComplex> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExternalComplexжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExternalExtensionType> Ꮡin, ж<ExternalExtensionType> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑExtension.DeepCopyInto(Ꮡout.ᏑExtension);
    return;
}

internal static ж<ExternalExtensionType> DeepCopy⁔(/*this*/ ж<ExternalExtensionType> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalExtensionType>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExternalExtensionType> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExternalExtensionTypeжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ExternalInternalSame @in, ж<ExternalInternalSame> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.MyWeirdCustomEmbeddedVersionKindField = @in.MyWeirdCustomEmbeddedVersionKindField;
    @out.A = @in.A;
    return;
}

internal static ж<ExternalInternalSame> DeepCopy⁔(/*this*/ ж<ExternalInternalSame> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalInternalSame>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExternalInternalSame> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExternalInternalSameжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExternalOptionalExtensionType> Ꮡin, ж<ExternalOptionalExtensionType> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑExtension.DeepCopyInto(Ꮡout.ᏑExtension);
    return;
}

internal static ж<ExternalOptionalExtensionType> DeepCopy⁔(/*this*/ ж<ExternalOptionalExtensionType> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalOptionalExtensionType>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExternalOptionalExtensionType> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExternalOptionalExtensionTypeжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ExternalSimple @in, ж<ExternalSimple> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<ExternalSimple> DeepCopy⁔(/*this*/ ж<ExternalSimple> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalSimple>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExternalSimple> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExternalSimpleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExternalTestType1> Ꮡin, ж<ExternalTestType1> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.MyWeirdCustomEmbeddedVersionKindField = @in.MyWeirdCustomEmbeddedVersionKindField;
    if (@in.M != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑM, Ꮡout.ᏑM);
        outΔ1.ValueSlot = new map<@string, nint>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    if (@in.N != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑN, Ꮡout.ᏑN);
        outΔ2.ValueSlot = new map<@string, ExternalTestType2>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    if (@in.O != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑO, Ꮡout.ᏑO);
        outΔ3.ValueSlot = @new<ExternalTestType2>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.P != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑP, Ꮡout.ᏑP);
        outΔ4.ValueSlot = new slice<ExternalTestType2>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    return;
}

internal static ж<ExternalTestType1> DeepCopy⁔(/*this*/ ж<ExternalTestType1> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalTestType1>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExternalTestType1> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExternalTestType1жObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ExternalTestType2 @in, ж<ExternalTestType2> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ExternalTestType2> DeepCopy⁔(/*this*/ ж<ExternalTestType2> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalTestType2>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExternalTestType2> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExternalTestType2жObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref InternalComplex @in, ж<InternalComplex> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<InternalComplex> DeepCopy⁔(/*this*/ ж<InternalComplex> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<InternalComplex>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<InternalComplex> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new InternalComplexжObject(c);
    }
    return default;
}

internal static partial void DeepCopyInto⁔(/*this*/ ref InternalExtensionType @in, ж<InternalExtensionType> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Extension != nil) {
        @out.Extension = @in.Extension.DeepCopyObject();
    }
    return;
}

internal static ж<InternalExtensionType> DeepCopy⁔(/*this*/ ж<InternalExtensionType> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<InternalExtensionType>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<InternalExtensionType> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new InternalExtensionTypeжObject(c);
    }
    return default;
}

internal static partial void DeepCopyInto⁔(/*this*/ ref InternalOptionalExtensionType @in, ж<InternalOptionalExtensionType> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Extension != nil) {
        @out.Extension = @in.Extension.DeepCopyObject();
    }
    return;
}

internal static ж<InternalOptionalExtensionType> DeepCopy⁔(/*this*/ ж<InternalOptionalExtensionType> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<InternalOptionalExtensionType>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<InternalOptionalExtensionType> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new InternalOptionalExtensionTypeжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref InternalSimple @in, ж<InternalSimple> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<InternalSimple> DeepCopy⁔(/*this*/ ж<InternalSimple> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<InternalSimple>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<InternalSimple> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new InternalSimpleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ObjectTest> Ꮡin, ж<ObjectTest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<runtime.Object>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            if ((inΔ1.ValueSlot)[i] != nil) {
                var evalᴛ1 = (inΔ1.ValueSlot)[i].DeepCopyObject();
                (outΔ1.ValueSlot)[i] = evalᴛ1;
            }
        }
    }
    return;
}

internal static ж<ObjectTest> DeepCopy⁔(/*this*/ ж<ObjectTest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ObjectTest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ObjectTest> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ObjectTestжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ObjectTestExternal> Ꮡin, ж<ObjectTestExternal> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<runtime.RawExtension>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ObjectTestExternal> DeepCopy⁔(/*this*/ ж<ObjectTestExternal> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ObjectTestExternal>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ObjectTestExternal> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ObjectTestExternalжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TestType1> Ꮡin, ж<TestType1> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.MyWeirdCustomEmbeddedVersionKindField = @in.MyWeirdCustomEmbeddedVersionKindField;
    if (@in.M != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑM, Ꮡout.ᏑM);
        outΔ1.ValueSlot = new map<@string, nint>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    if (@in.N != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑN, Ꮡout.ᏑN);
        outΔ2.ValueSlot = new map<@string, TestType2>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    if (@in.O != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑO, Ꮡout.ᏑO);
        outΔ3.ValueSlot = @new<TestType2>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.P != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑP, Ꮡout.ᏑP);
        outΔ4.ValueSlot = new slice<TestType2>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    return;
}

internal static ж<TestType1> DeepCopy⁔(/*this*/ ж<TestType1> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TestType1>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<TestType1> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new TestType1жObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref TestType2 @in, ж<TestType2> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<TestType2> DeepCopy⁔(/*this*/ ж<TestType2> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TestType2>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<TestType2> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new TestType2жObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref UnknownType @in, ж<UnknownType> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.MyWeirdCustomEmbeddedVersionKindField = @in.MyWeirdCustomEmbeddedVersionKindField;
    return;
}

internal static ж<UnknownType> DeepCopy⁔(/*this*/ ж<UnknownType> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<UnknownType>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<UnknownType> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new UnknownTypeжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref UnversionedType @in, ж<UnversionedType> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.MyWeirdCustomEmbeddedVersionKindField = @in.MyWeirdCustomEmbeddedVersionKindField;
    return;
}

internal static ж<UnversionedType> DeepCopy⁔(/*this*/ ж<UnversionedType> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<UnversionedType>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<UnversionedType> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new UnversionedTypeжObject(c);
    }
    return default;
}

} // end testing_package
