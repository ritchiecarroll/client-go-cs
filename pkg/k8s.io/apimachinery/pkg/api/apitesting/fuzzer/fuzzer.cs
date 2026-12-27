/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api.apitesting;

using json = encoding.json_package;
using fmt = fmt_package;
using rand = math.rand_package;
using randfill = sigs.k8s.io.randfill_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using runtimeserializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using kjson = global::go.k8s.io.apimachinery.pkg.util.json_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using math;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using sigs.k8s.io;
using ꓸꓸꓸFuzzerFuncs = variadic<fuzzer_package.FuzzerFuncs>;

partial class fuzzer_package {

public delegate slice<any> FuzzerFuncs(runtimeserializer.CodecFactory codecs);

public static partial ж<randfill.Filler> FuzzerFor(FuzzerFuncs funcs, rand.Source src, runtimeserializer.CodecFactory codecs) {
    var f = randfill.New().NilChance(.5D).NumElements(0, 1);
    if (src != nil) {
        f.RandSource(src);
    }
    f.Funcs(funcs(codecs).ꓸꓸꓸ);
    return f;
}

public static FuzzerFuncs MergeFuzzerFuncs(params ꓸꓸꓸFuzzerFuncs funcsʗp) {
    var funcs = funcsʗp.slice();

    var funcsʗ1 = funcs;
    return new FuzzerFuncs([GoFunc("MergeFuzzerFuncs.func1")] (runtimeserializer.CodecFactory codecs) => {
        var result = slice<any>([]);
        foreach (var (_, f) in range(funcsʗ1)) {
            if (f != nil) {
                result = appendꓸꓸꓸ(result, f(codecs));
            }
        }
        return result;
    });
}

public static void NormalizeJSONRawExtension(ж<runtime.RawExtension> Ꮡext) {
    ref var ext = ref Ꮡext.DerefOrNull();

    if (json.Valid(ext.Raw)) {
        ref var u = ref heap<any>(out var Ꮡu);
        var err = kjson.Unmarshal(ext.Raw, Ꮡu);
        if (err != nil) {
            throw panic(fmt.Sprintf("Failed to encode object: %v"u8, err));
        }
        (ext.Raw, err) = kjson.Marshal(Ꮡu);
        if (err != nil) {
            throw panic(fmt.Sprintf("Failed to encode object: %v"u8, err));
        }
    }
}

} // end fuzzer_package
