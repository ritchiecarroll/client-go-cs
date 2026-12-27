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

namespace go.k8s.io.api.apidiscovery;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v2beta1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<APIGroupDiscovery> Ꮡin, ж<APIGroupDiscovery> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Versions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVersions, Ꮡout.ᏑVersions);
        outΔ1.ValueSlot = new slice<APIVersionDiscovery>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<APIGroupDiscovery> DeepCopy⁔(/*this*/ ж<APIGroupDiscovery> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIGroupDiscovery>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<APIGroupDiscovery> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new APIGroupDiscoveryжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<APIGroupDiscoveryList> Ꮡin, ж<APIGroupDiscoveryList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<APIGroupDiscovery>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<APIGroupDiscoveryList> DeepCopy⁔(/*this*/ ж<APIGroupDiscoveryList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIGroupDiscoveryList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<APIGroupDiscoveryList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new APIGroupDiscoveryListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<APIResourceDiscovery> Ꮡin, ж<APIResourceDiscovery> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResponseKind != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResponseKind, Ꮡout.ᏑResponseKind);
        outΔ1.ValueSlot = @new<v1.GroupVersionKind>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Verbs != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑVerbs, Ꮡout.ᏑVerbs);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.ShortNames != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑShortNames, Ꮡout.ᏑShortNames);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.Categories != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑCategories, Ꮡout.ᏑCategories);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    if (@in.Subresources != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑSubresources, Ꮡout.ᏑSubresources);
        outΔ5.ValueSlot = new slice<APISubresourceDiscovery>(len(inΔ5.ValueSlot));
        foreach (var i in range(len(inΔ5.ValueSlot))) {
            Ꮡ((inΔ5.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ5.ValueSlot), i));
        }
    }
    return;
}

internal static ж<APIResourceDiscovery> DeepCopy⁔(/*this*/ ж<APIResourceDiscovery> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIResourceDiscovery>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<APISubresourceDiscovery> Ꮡin, ж<APISubresourceDiscovery> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResponseKind != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResponseKind, Ꮡout.ᏑResponseKind);
        outΔ1.ValueSlot = @new<v1.GroupVersionKind>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.AcceptedTypes != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAcceptedTypes, Ꮡout.ᏑAcceptedTypes);
        outΔ2.ValueSlot = new slice<v1.GroupVersionKind>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Verbs != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑVerbs, Ꮡout.ᏑVerbs);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<APISubresourceDiscovery> DeepCopy⁔(/*this*/ ж<APISubresourceDiscovery> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APISubresourceDiscovery>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<APIVersionDiscovery> Ꮡin, ж<APIVersionDiscovery> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Resources != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResources, Ꮡout.ᏑResources);
        outΔ1.ValueSlot = new slice<APIResourceDiscovery>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<APIVersionDiscovery> DeepCopy⁔(/*this*/ ж<APIVersionDiscovery> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIVersionDiscovery>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v2beta1_package
