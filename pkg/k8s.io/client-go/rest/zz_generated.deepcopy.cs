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

namespace go.k8s.io.client_go;

partial class rest_package {

internal static void DeepCopyInto⁔(/*this*/ ж<TLSClientConfig> Ꮡin, ж<TLSClientConfig> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CertData != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCertData, Ꮡout.ᏑCertData);
        outΔ1.ValueSlot = new slice<byte>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.KeyData != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑKeyData, Ꮡout.ᏑKeyData);
        outΔ2.ValueSlot = new slice<byte>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.CAData != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCAData, Ꮡout.ᏑCAData);
        outΔ3.ValueSlot = new slice<byte>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.NextProtos != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNextProtos, Ꮡout.ᏑNextProtos);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    return;
}

internal static ж<TLSClientConfig> DeepCopy⁔(/*this*/ ж<TLSClientConfig> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TLSClientConfig>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end rest_package
