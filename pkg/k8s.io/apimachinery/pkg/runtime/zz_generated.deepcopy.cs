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

namespace go.k8s.io.apimachinery.pkg;

partial class runtime_package {

internal static partial void DeepCopyInto⁔(/*this*/ ж<RawExtension> Ꮡin, ж<RawExtension> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Raw != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRaw, Ꮡout.ᏑRaw);
        outΔ1.ValueSlot = new slice<byte>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Object != nil) {
        @out.Object = @in.Object.DeepCopyObject();
    }
    return;
}

internal static ж<RawExtension> DeepCopy⁔(/*this*/ ж<RawExtension> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RawExtension>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Unknown> Ꮡin, ж<Unknown> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Raw != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRaw, Ꮡout.ᏑRaw);
        outΔ1.ValueSlot = new slice<byte>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<Unknown> DeepCopy⁔(/*this*/ ж<Unknown> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Unknown>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static Object DeepCopyObject⁔(/*this*/ ж<Unknown> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new UnknownжObject(c);
    }
    return default;
}

} // end runtime_package
