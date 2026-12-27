/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.klog.v2;

using json = encoding.json_package;
using fmt = fmt_package;
using strings = strings_package;
using logr = github.com.go_logr.logr_package;
using encoding;
using github.com.go_logr;
using io = io_package;

partial class klog_package {

public static any Format(any obj) {
    return new formatAny(Object: obj);
}

partial struct formatAny {
    public any Object;
}

internal static @string String⁔(/*this*/ formatAny fʗp) {
    ref var f = ref heap(fʗp, out var Ꮡf);

    ref var buffer = ref heap(new strings.Builder(), out var Ꮡbuffer);
    var encoder = json.NewEncoder(new strings_BuilderжWriter(Ꮡbuffer));
    encoder.SetIndent("", "  ");
    var err = encoder.Encode(Ꮡf.ᏑObject); if (err != nil) {
        return fmt.Sprintf("error marshaling %T to JSON: %v"u8, f, err);
    }
    return buffer.String();
}

internal static any MarshalLog⁔(/*this*/ formatAny fʗp) {
    ref var f = ref heap(fʗp, out var Ꮡf);

    ref var ptr = ref heap<ж<any>>(Ꮡf.ᏑObject, out var Ꮡptr);
    return Ꮡptr;
}

internal static fmt.Stringer _ᴛ1ʗ = new formatAny();
internal static logr.Marshaler _ᴛ2ʗ = new formatAny();

} // end klog_package
