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

namespace go.k8s.io.api.discovery;

using corev1 = global::go.k8s.io.api.core.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Endpoint> Ꮡin, ж<Endpoint> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Addresses != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAddresses, Ꮡout.ᏑAddresses);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    Ꮡin.ᏑConditions.DeepCopyInto(Ꮡout.ᏑConditions);
    if (@in.Hostname != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑHostname, Ꮡout.ᏑHostname);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.TargetRef != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTargetRef, Ꮡout.ᏑTargetRef);
        outΔ3.ValueSlot = @new<corev1.ObjectReference>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.DeprecatedTopology != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑDeprecatedTopology, Ꮡout.ᏑDeprecatedTopology);
        outΔ4.ValueSlot = new map<@string, @string>(len(inΔ4.ValueSlot));
        foreach (var (key, val) in inΔ4.ValueSlot) {
            (outΔ4.ValueSlot)[key] = val;
        }
    }
    if (@in.NodeName != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑNodeName, Ꮡout.ᏑNodeName);
        outΔ5.ValueSlot = @new<@string>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.Zone != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑZone, Ꮡout.ᏑZone);
        outΔ6.ValueSlot = @new<@string>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.Hints != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑHints, Ꮡout.ᏑHints);
        outΔ7.ValueSlot = @new<EndpointHints>();
        (inΔ7.ValueSlot).DeepCopyInto(outΔ7.ValueSlot);
    }
    return;
}

internal static ж<Endpoint> DeepCopy⁔(/*this*/ ж<Endpoint> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Endpoint>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointConditions> Ꮡin, ж<EndpointConditions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ready != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑReady, Ꮡout.ᏑReady);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Serving != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑServing, Ꮡout.ᏑServing);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Terminating != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTerminating, Ꮡout.ᏑTerminating);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<EndpointConditions> DeepCopy⁔(/*this*/ ж<EndpointConditions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointConditions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointHints> Ꮡin, ж<EndpointHints> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ForZones != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑForZones, Ꮡout.ᏑForZones);
        outΔ1.ValueSlot = new slice<ForZone>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.ForNodes != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑForNodes, Ꮡout.ᏑForNodes);
        outΔ2.ValueSlot = new slice<ForNode>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<EndpointHints> DeepCopy⁔(/*this*/ ж<EndpointHints> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointHints>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointPort> Ꮡin, ж<EndpointPort> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Name != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑName, Ꮡout.ᏑName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Protocol != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑProtocol, Ꮡout.ᏑProtocol);
        outΔ2.ValueSlot = @new<corev1.Protocol>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Port != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPort, Ꮡout.ᏑPort);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.AppProtocol != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑAppProtocol, Ꮡout.ᏑAppProtocol);
        outΔ4.ValueSlot = @new<@string>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<EndpointPort> DeepCopy⁔(/*this*/ ж<EndpointPort> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointPort>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointSlice> Ꮡin, ж<EndpointSlice> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Endpoints != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑEndpoints, Ꮡout.ᏑEndpoints);
        outΔ1.ValueSlot = new slice<Endpoint>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Ports != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ2.ValueSlot = new slice<EndpointPort>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<EndpointSlice> DeepCopy⁔(/*this*/ ж<EndpointSlice> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointSlice>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EndpointSlice> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EndpointSliceжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointSliceList> Ꮡin, ж<EndpointSliceList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<EndpointSlice>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<EndpointSliceList> DeepCopy⁔(/*this*/ ж<EndpointSliceList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointSliceList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EndpointSliceList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EndpointSliceListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ForNode @in, ж<ForNode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ForNode> DeepCopy⁔(/*this*/ ж<ForNode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ForNode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ForZone @in, ж<ForZone> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ForZone> DeepCopy⁔(/*this*/ ж<ForZone> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ForZone>();
    @in.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
