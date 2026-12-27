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

namespace go.k8s.io.apimachinery.pkg.util;

using randfill = sigs.k8s.io.randfill_package;
using sigs.k8s.io;

partial class intstr_package {

internal static void RandFill⁔(/*this*/ ж<IntOrString> Ꮡintstr, randfill.Continue c) {
    ref var intstr = ref Ꮡintstr.DerefOrNull();

    if (Ꮡintstr == nil) {
        return;
    }
    if (c.Bool()) {
        intstr.Type = Int;
        c.Fill(Ꮡintstr.ᏑIntVal);
        intstr.StrVal = "";
    } else {
        intstr.Type = String;
        intstr.IntVal = 0;
        c.Fill(Ꮡintstr.ᏑStrVal);
    }
}

internal static randfill.NativeSelfFiller _ᴛ1ʗ = new IntOrStringжNativeSelfFiller(Ꮡ(new IntOrString()));

} // end intstr_package
