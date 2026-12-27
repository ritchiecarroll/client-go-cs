/*
Copyright 2024 The Kubernetes Authors.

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

using bytes = bytes_package;
using fmt = fmt_package;
using rand = math.rand_package;
using os = os_package;
using strconv = strconv_package;
using testing = testing_package;
using time = time_package;
using fuzzer = global::go.k8s.io.apimachinery.pkg.api.apitesting.fuzzer_package;
using apiequality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using metafuzzer = global::go.k8s.io.apimachinery.pkg.apis.meta.fuzzer_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using cborserializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor_package;
using cbor = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package;
using jsonserializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using cmp = github.com.google.go_cmp.cmp_package;
using github.com.google.go_cmp;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api.apitesting;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.third_party.forked.golang;
using io = io_package;
using json = global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using math;
using randfill = sigs.k8s.io.randfill_package;
using reflect = reflect_package;
using sigs.k8s.io;

partial class roundtrip_package {

public static void RoundtripToUnstructured(ж<testing.T> t, ж<runtime.Scheme> Ꮡscheme, fuzzer.FuzzerFuncs funcs, sets.Set<schema.GroupVersionKind> skipped, sets.Set<schema.GroupVersionKind> nointernal) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    ref var codecs = ref heap<serializer.CodecFactory>(serializer.NewCodecFactory(Ꮡscheme), out var Ꮡcodecs);

    var seed = (int64)time.Now().Nanosecond();
    @string @override = os.Getenv("TEST_RAND_SEED"); if (len(@override) > 0) {
        var (overrideSeed, err) = strconv.ParseInt(@override, 10, 64);
        if (err != nil) {
            t.Fatal(err);
        }
        seed = overrideSeed;
        t.Logf("using overridden seed: %d", seed);
    } else {
        t.Logf("seed (override with TEST_RAND_SEED if desired): %d", seed);
    }

    ref var buf = ref heap(new bytes.Buffer(), out var Ꮡbuf);
    foreach (var (kᴛ1, _) in scheme.AllKnownTypes()) {
        ref var gvk = ref heap(new schema.GroupVersionKind(), out var Ꮡgvk);
        gvk = kᴛ1;

        if (globalNonRoundTrippableTypes.Has(gvk.Kind)) {
            continue;
        }

        if (gvk.Version == runtime.APIVersionInternal) {
            continue;
        }

        @string subtestName = fmt.Sprintf("%s.%s/%s"u8, gvk.Version, gvk.Group, gvk.Kind);
        if (gvk.Group == ""u8) {
            subtestName = fmt.Sprintf("%s/%s"u8, gvk.Version, gvk.Kind);
        }

        var codecsʗ1 = codecs;
        var nointernalʗ1 = nointernal;
        var skippedʗ1 = skipped;
        t.Run(subtestName, [GoFunc("RoundtripToUnstructured.func1")] (ж<testing.T> tΔ1) => {
            if (skippedʗ1.Has(Ꮡgvk.Value)) {
                tΔ1.SkipNow();
            }

            var fuzzerΔ1 = fuzzer.FuzzerFor(fuzzer.MergeFuzzerFuncs(metafuzzer.Funcs, funcs), rand.NewSource(seed), codecsʗ1);

            for (nint i = 0; i < FuzzIters.Value; i++) {
                var (item, err) = Ꮡscheme.Value.New(Ꮡgvk.Value);
                if (err != nil) {
                    tΔ1.Fatalf("couldn't create external object %v: %v", Ꮡgvk.Value.Kind, err);
                }

                if (nointernalʗ1.Has(Ꮡgvk.Value)) {
                    fuzzerΔ1.Fill(item);
                } else {
                    var (internalObj, errΔ1) = Ꮡscheme.Value.New(Ꮡgvk.Value.GroupKind().WithVersion(runtime.APIVersionInternal));
                    if (errΔ1 != nil) {
                        tΔ1.Fatalf("couldn't create internal object %v: %v", Ꮡgvk.Value.Kind, errΔ1);
                    }
                    fuzzerΔ1.Fill(internalObj);

                    var errΔ2 = Ꮡscheme.Value.Convert(internalObj, item, default); if (errΔ2 != nil) {
                        tΔ1.Fatalf("conversion for %v failed: %v", Ꮡgvk.Value.Kind, errΔ2);
                    }
                }

                item.GetObjectKind().SetGroupVersionKind(Ꮡgvk.Value);

                var jsonSerializer = jsonserializer.NewSerializerWithOptions(jsonserializer.DefaultMetaFactory, new runtime.SchemeжObjectCreater(Ꮡscheme), new runtime.SchemeжObjectTyper(Ꮡscheme), new jsonserializer.SerializerOptions());
                var cborSerializer = cborserializer.NewSerializer(new runtime.SchemeжObjectCreater(Ꮡscheme), new runtime.SchemeжObjectTyper(Ꮡscheme));

                Ꮡbuf.Value.Reset();
                var errΔ3 = jsonSerializer.Encode(item, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ3 != nil) {
                    tΔ1.Fatalf("error encoding native to json: %v", errΔ3);
                }
                runtime.Object uJSON = new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured()));
                (uJSON, _, err) = jsonSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, uJSON);
                if (err != nil) {
                    tΔ1.Fatalf("error decoding json to unstructured: %v", err);
                }

                Ꮡbuf.Value.Reset();
                var errΔ4 = cborSerializer.Encode(item, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ4 != nil) {
                    tΔ1.Fatalf("error encoding native to cbor: %v", errΔ4);
                }
                runtime.Object uCBOR = new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured()));
                (uCBOR, _, err) = cborSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, uCBOR);
                if (err != nil) {
                    var (diag, _) = cbor.Diagnose(Ꮡbuf.Value.Bytes());
                    tΔ1.Fatalf("error decoding cbor to unstructured: %v, diag: %s", err, diag);
                }

                if (!apiequality.Semantic.ΔEqualities.DeepEqual(uJSON, uCBOR)) {
                    tΔ1.Fatalf("unstructured via json differed from unstructured via cbor: %v", cmp.Diff(uJSON, uCBOR));
                }

                Ꮡbuf.Value.Reset();
                var errΔ5 = cborSerializer.EncodeNondeterministic(item, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ5 != nil) {
                    tΔ1.Fatalf("error encoding native to cbor: %v", errΔ5);
                }
                runtime.Object uCBORNondeterministic = new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured()));
                (uCBORNondeterministic, _, err) = cborSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, uCBORNondeterministic);
                if (err != nil) {
                    var (diag, _) = cbor.Diagnose(Ꮡbuf.Value.Bytes());
                    tΔ1.Fatalf("error decoding cbor to unstructured: %v, diag: %s", err, diag);
                }

                if (!apiequality.Semantic.ΔEqualities.DeepEqual(uCBOR, uCBORNondeterministic)) {
                    tΔ1.Fatalf("unstructured via nondeterministic cbor differed from unstructured via cbor: %v", cmp.Diff(uCBOR, uCBORNondeterministic));
                }

                Ꮡbuf.Value.Reset();
                var errΔ6 = jsonSerializer.Encode(uJSON, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ6 != nil) {
                    tΔ1.Fatalf("error encoding unstructured to json: %v", errΔ6);
                }
                runtime.Object uJSON2 = new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured()));
                (uJSON2, _, err) = jsonSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, uJSON2);
                if (err != nil) {
                    tΔ1.Fatalf("error decoding json to unstructured: %v", err);
                }
                if (!apiequality.Semantic.ΔEqualities.DeepEqual(uJSON, uJSON2)) {
                    tΔ1.Errorf("object changed during native-json-unstructured-json-unstructured roundtrip, diff: %s", cmp.Diff(uJSON, uJSON2));
                }

                Ꮡbuf.Value.Reset();
                var errΔ7 = cborSerializer.Encode(uCBOR, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ7 != nil) {
                    tΔ1.Fatalf("error encoding unstructured to cbor: %v", errΔ7);
                }
                runtime.Object uCBOR2 = new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured()));
                (uCBOR2, _, err) = cborSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, uCBOR2);
                if (err != nil) {
                    var (diag, _) = cbor.Diagnose(Ꮡbuf.Value.Bytes());
                    tΔ1.Fatalf("error decoding cbor to unstructured: %v, diag: %s", err, diag);
                }
                if (!apiequality.Semantic.ΔEqualities.DeepEqual(uCBOR, uCBOR2)) {
                    tΔ1.Errorf("object changed during native-cbor-unstructured-cbor-unstructured roundtrip, diff: %s", cmp.Diff(uCBOR, uCBOR2));
                }

                Ꮡbuf.Value.Reset();
                var errΔ8 = cborSerializer.EncodeNondeterministic(uCBOR, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ8 != nil) {
                    tΔ1.Fatalf("error encoding unstructured to cbor: %v", errΔ8);
                }
                runtime.Object uCBOR2Nondeterministic = new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured()));
                (uCBOR2Nondeterministic, _, err) = cborSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, uCBOR2Nondeterministic);
                if (err != nil) {
                    var (diag, _) = cbor.Diagnose(Ꮡbuf.Value.Bytes());
                    tΔ1.Fatalf("error decoding cbor to unstructured: %v, diag: %s", err, diag);
                }
                if (!apiequality.Semantic.ΔEqualities.DeepEqual(uCBOR, uCBOR2Nondeterministic)) {
                    tΔ1.Errorf("object changed during native-cbor-unstructured-cbor(nondeterministic)-unstructured roundtrip, diff: %s", cmp.Diff(uCBOR, uCBOR2Nondeterministic));
                }

                Ꮡbuf.Value.Reset();
                var errΔ9 = jsonSerializer.Encode(uJSON, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ9 != nil) {
                    tΔ1.Fatalf("error encoding unstructured to json: %v", errΔ9);
                }
                (var finalJSON, _, err) = jsonSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, default);
                if (err != nil) {
                    tΔ1.Fatalf("error decoding json to native: %v", err);
                }
                if (!apiequality.Semantic.ΔEqualities.DeepEqual(item, finalJSON)) {
                    tΔ1.Errorf("object changed during native-json-unstructured-json-native roundtrip, diff: %s", cmp.Diff(item, finalJSON));
                }

                Ꮡbuf.Value.Reset();
                var errΔ10 = cborSerializer.Encode(uCBOR, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ10 != nil) {
                    tΔ1.Fatalf("error encoding unstructured to cbor: %v", errΔ10);
                }
                (var finalCBOR, _, err) = cborSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, default);
                if (err != nil) {
                    var (diag, _) = cbor.Diagnose(Ꮡbuf.Value.Bytes());
                    tΔ1.Fatalf("error decoding cbor to native: %v, diag: %s", err, diag);
                }
                if (!apiequality.Semantic.ΔEqualities.DeepEqual(item, finalCBOR)) {
                    tΔ1.Errorf("object changed during native-cbor-unstructured-cbor-native roundtrip, diff: %s", cmp.Diff(item, finalCBOR));
                }

                Ꮡbuf.Value.Reset();
                var errΔ11 = cborSerializer.EncodeNondeterministic(uCBOR, new bytes_BufferжWriter(Ꮡbuf)); if (errΔ11 != nil) {
                    tΔ1.Fatalf("error encoding unstructured to cbor: %v", errΔ11);
                }
                (var finalCBORNondeterministic, _, err) = cborSerializer.Decode(Ꮡbuf.Value.Bytes(), Ꮡgvk, default);
                if (err != nil) {
                    var (diag, _) = cbor.Diagnose(Ꮡbuf.Value.Bytes());
                    tΔ1.Fatalf("error decoding cbor to native: %v, diag: %s", err, diag);
                }
                if (!apiequality.Semantic.ΔEqualities.DeepEqual(item, finalCBORNondeterministic)) {
                    tΔ1.Errorf("object changed during native-cbor-unstructured-cbor-native roundtrip, diff: %s", cmp.Diff(item, finalCBORNondeterministic));
                }
            }
        });
    }
}

} // end roundtrip_package
