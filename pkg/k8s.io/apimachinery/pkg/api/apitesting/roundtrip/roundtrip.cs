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

using bytes = bytes_package;
using hex = encoding.hex_package;
using rand = math.rand_package;
using reflect = reflect_package;
using strings = strings_package;
using testing = testing_package;
using cmp = github.com.google.go_cmp.cmp_package;
using flag = github.com.spf13.pflag_package;
using randfill = sigs.k8s.io.randfill_package;
using apitesting = global::go.k8s.io.apimachinery.pkg.api.apitesting_package;
using fuzzer = global::go.k8s.io.apimachinery.pkg.api.apitesting.fuzzer_package;
using apiequality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using apimeta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metafuzzer = global::go.k8s.io.apimachinery.pkg.apis.meta.fuzzer_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using runtimeserializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using json = global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using protobuf = global::go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using dump = global::go.k8s.io.utils.dump_package;
using encoding;
using github.com.google.go_cmp;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api.apitesting;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.third_party.forked.golang;
using global::go.k8s.io.utils;
using math;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using sigs.k8s.io;

partial class roundtrip_package {

public delegate void InstallFunc(ж<runtime.Scheme> scheme);

public static partial void RoundTripTestForAPIGroup(ж<testing.T> t, InstallFunc installFn, fuzzer.FuzzerFuncs fuzzingFuncs) {
    var scheme = runtime.NewScheme();
    installFn(scheme);

    RoundTripTestForScheme(t, scheme, fuzzingFuncs);
}

public static void RoundTripTestForScheme(ж<testing.T> t, ж<runtime.Scheme> scheme, fuzzer.FuzzerFuncs fuzzingFuncs) {
    var codecFactory = runtimeserializer.NewCodecFactory(scheme);
    var f = fuzzer.FuzzerFor(
        fuzzer.MergeFuzzerFuncs(metafuzzer.Funcs, fuzzingFuncs),
        rand.NewSource(rand.Int63()),
        codecFactory);
    RoundTripTypesWithoutProtobuf(t, scheme, codecFactory, f, default);
}

public static partial void RoundTripProtobufTestForAPIGroup(ж<testing.T> t, InstallFunc installFn, fuzzer.FuzzerFuncs fuzzingFuncs) {
    var scheme = runtime.NewScheme();
    installFn(scheme);

    RoundTripProtobufTestForScheme(t, scheme, fuzzingFuncs);
}

public static void RoundTripProtobufTestForScheme(ж<testing.T> t, ж<runtime.Scheme> scheme, fuzzer.FuzzerFuncs fuzzingFuncs) {
    var codecFactory = runtimeserializer.NewCodecFactory(scheme);
    var fuzzerΔ1 = fuzzer.FuzzerFor(
        fuzzer.MergeFuzzerFuncs(metafuzzer.Funcs, fuzzingFuncs),
        rand.NewSource(rand.Int63()),
        codecFactory);
    RoundTripTypes(t, scheme, codecFactory, fuzzerΔ1, default);
}

public static ж<nint> FuzzIters;
internal static void initᴛFuzzIters() { FuzzIters = flag.Int("fuzz-iters", defaultFuzzIters, "How many fuzzing iterations to do."); }

internal static sets.String globalNonRoundTrippableTypes;
internal static void initᴛglobalNonRoundTrippableTypes() { globalNonRoundTrippableTypes = sets.NewString(
    "ExportOptions",
    "GetOptions",
    "WatchEvent",
    "ListOptions",
    "DeleteOptions"); }

public static sets.String GlobalNonRoundTrippableTypes() {
    return sets.NewString(globalNonRoundTrippableTypes.List().ꓸꓸꓸ);
}

public static void RoundTripTypesWithoutProtobuf(ж<testing.T> t, ж<runtime.Scheme> scheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes) {
    roundTripTypes(t, scheme, codecFactory, fuzzer, nonRoundTrippableTypes, true);
}

public static void RoundTripTypes(ж<testing.T> t, ж<runtime.Scheme> scheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes) {
    roundTripTypes(t, scheme, codecFactory, fuzzer, nonRoundTrippableTypes, false);
}

internal static void roundTripTypes(ж<testing.T> t, ж<runtime.Scheme> Ꮡscheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes, bool skipProtobuf) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    foreach (var (_, group) in range(groupsFromScheme(Ꮡscheme))) {
        t.Logf("starting group %q", group);
        var internalVersion = new schema.GroupVersion(Group: group, Version: runtime.APIVersionInternal);
        var internalKindToGoType = scheme.KnownTypes(internalVersion);

        foreach (var (kind, _) in internalKindToGoType) {
            if (globalNonRoundTrippableTypes.Has(kind)) {
                continue;
            }

            var internalGVK = internalVersion.WithKind(kind);
            roundTripSpecificKind(t, internalGVK, Ꮡscheme, codecFactory, fuzzer, nonRoundTrippableTypes, skipProtobuf);
        }

        t.Logf("finished group %q", group);
    }
}

public static void RoundTripExternalTypes(ж<testing.T> t, ж<runtime.Scheme> Ꮡscheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var kinds = scheme.AllKnownTypes();
    foreach (var (kᴛ1, _) in kinds) {
        ref var gvk = ref heap(new schema.GroupVersionKind(), out var Ꮡgvk);
        gvk = kᴛ1;

        if (gvk.Version == runtime.APIVersionInternal || globalNonRoundTrippableTypes.Has(gvk.Kind)) {
            continue;
        }
        var codecFactoryʗ1 = codecFactory;
        var gvkʗ1 = gvk;
        var nonRoundTrippableTypesʗ1 = nonRoundTrippableTypes;
        t.Run(gvk.Group + "."u8 + gvk.Version + "."u8 + gvk.Kind, [GoFunc("RoundTripExternalTypes.func1")] (ж<testing.T> tΔ1) => {
            roundTripSpecificKind(tΔ1, gvkʗ1, Ꮡscheme, codecFactoryʗ1, fuzzer, nonRoundTrippableTypesʗ1, false);
        });
    }
}

public static void RoundTripExternalTypesWithoutProtobuf(ж<testing.T> t, ж<runtime.Scheme> Ꮡscheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var kinds = scheme.AllKnownTypes();
    foreach (var (kᴛ1, _) in kinds) {
        ref var gvk = ref heap(new schema.GroupVersionKind(), out var Ꮡgvk);
        gvk = kᴛ1;

        if (gvk.Version == runtime.APIVersionInternal || globalNonRoundTrippableTypes.Has(gvk.Kind)) {
            continue;
        }
        var codecFactoryʗ1 = codecFactory;
        var gvkʗ1 = gvk;
        var nonRoundTrippableTypesʗ1 = nonRoundTrippableTypes;
        t.Run(gvk.Group + "."u8 + gvk.Version + "."u8 + gvk.Kind, [GoFunc("RoundTripExternalTypesWithoutProtobuf.func1")] (ж<testing.T> tΔ1) => {
            roundTripSpecificKind(tΔ1, gvkʗ1, Ꮡscheme, codecFactoryʗ1, fuzzer, nonRoundTrippableTypesʗ1, true);
        });
    }
}

public static void RoundTripSpecificKindWithoutProtobuf(ж<testing.T> t, schema.GroupVersionKind gvk, ж<runtime.Scheme> scheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes) {
    roundTripSpecificKind(t, gvk, scheme, codecFactory, fuzzer, nonRoundTrippableTypes, true);
}

public static void RoundTripSpecificKind(ж<testing.T> t, schema.GroupVersionKind gvk, ж<runtime.Scheme> scheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes) {
    roundTripSpecificKind(t, gvk, scheme, codecFactory, fuzzer, nonRoundTrippableTypes, false);
}

internal static void roundTripSpecificKind(ж<testing.T> t, schema.GroupVersionKind gvk, ж<runtime.Scheme> scheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes, bool skipProtobuf) {
    if (nonRoundTrippableTypes[gvk]) {
        t.Logf("skipping %v", gvk);
        return;
    }

    for (nint i = 0; i < FuzzIters.Value; i++) {
        if (gvk.Version == runtime.APIVersionInternal) {
            roundTripToAllExternalVersions(t, scheme, codecFactory, fuzzer, gvk, nonRoundTrippableTypes, skipProtobuf);
        } else {
            roundTripOfExternalType(t, scheme, codecFactory, fuzzer, gvk, skipProtobuf);
        }
        if (t.Failed()) {
            break;
        }
    }
}

internal static partial runtime.Object fuzzInternalObject(ж<testing.T> t, ж<randfill.Filler> fuzzer, runtime.Object @object) {
    fuzzer.Fill(@object);

    var (j, err) = apimeta.TypeAccessor(@object);
    if (err != nil) {
        t.Fatalf("Unexpected error %v for %#v", err, @object);
    }
    j.SetKind("");
    j.SetAPIVersion("");

    return @object;
}

internal static slice<@string> groupsFromScheme(ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var ret = new sets.String(new map<@string, sets.Empty>{});
    foreach (var (gvk, _) in scheme.AllKnownTypes()) {
        ret.Insert(gvk.Group);
    }
    return ret.List();
}

internal static void roundTripToAllExternalVersions(ж<testing.T> t, ж<runtime.Scheme> Ꮡscheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, schema.GroupVersionKind internalGVK, map<schema.GroupVersionKind, bool> nonRoundTrippableTypes, bool skipProtobuf) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var (@object, err) = scheme.New(internalGVK);
    if (err != nil) {
        t.Fatalf("Couldn't make a %v? %v", internalGVK, err);
    }
    var (_, errΔ1) = apimeta.TypeAccessor(@object); if (errΔ1 != nil) {
        t.Fatalf("%q is not a TypeMeta and cannot be tested - add it to nonRoundTrippableInternalTypes: %v", internalGVK, errΔ1);
    }

    fuzzInternalObject(t, fuzzer, @object);

    foreach (var (externalGVK, externalGoType) in scheme.AllKnownTypes()) {
        if (externalGVK.Version == runtime.APIVersionInternal) {
            continue;
        }
        if (externalGVK.GroupKind() != internalGVK.GroupKind()) {
            continue;
        }
        if (nonRoundTrippableTypes[externalGVK]) {
            t.Logf("\tskipping  %v %v", externalGVK, externalGoType);
            continue;
        }
        t.Logf("\tround tripping to %v %v", externalGVK, externalGoType);

        roundTrip(t, Ꮡscheme, apitesting.TestCodec(codecFactory, externalGVK.GroupVersion()), @object);

        if (!skipProtobuf && externalGVK.Group != "kubeadm.k8s.io"u8) {
            var s = protobuf.NewSerializer(new runtime.SchemeжObjectCreater(Ꮡscheme), new runtime.SchemeжObjectTyper(Ꮡscheme));
            var protobufCodec = codecFactory.CodecForVersions(new protobuf_SerializerжEncoder(s), new protobuf_SerializerжDecoder(s), new schema_GroupVersionᴠGroupVersioner(externalGVK.GroupVersion()), default);
            roundTrip(t, Ꮡscheme, protobufCodec, @object);
        }
    }
}

internal static partial void roundTripOfExternalType(ж<testing.T> t, ж<runtime.Scheme> Ꮡscheme, runtimeserializer.CodecFactory codecFactory, ж<randfill.Filler> fuzzer, schema.GroupVersionKind externalGVK, bool skipProtobuf) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var (@object, err) = scheme.New(externalGVK);
    if (err != nil) {
        t.Fatalf("Couldn't make a %v? %v", externalGVK, err);
    }
    (var typeAcc, err) = apimeta.TypeAccessor(@object);
    if (err != nil) {
        t.Fatalf("%q is not a TypeMeta and cannot be tested - add it to nonRoundTrippableInternalTypes: %v", externalGVK, err);
    }

    fuzzInternalObject(t, fuzzer, @object);

    typeAcc.SetKind(externalGVK.Kind);
    typeAcc.SetAPIVersion(externalGVK.GroupVersion().String());

    roundTrip(t, Ꮡscheme, new json.SerializerжSerializer(json.NewSerializerWithOptions(json.DefaultMetaFactory, new runtime.SchemeжObjectCreater(Ꮡscheme), new runtime.SchemeжObjectTyper(Ꮡscheme), new json.SerializerOptions())), @object);

    if (!skipProtobuf) {
        roundTrip(t, Ꮡscheme, new protobuf.SerializerжSerializer(protobuf.NewSerializer(new runtime.SchemeжObjectCreater(Ꮡscheme), new runtime.SchemeжObjectTyper(Ꮡscheme))), @object);
    }
}

internal static partial void roundTrip(ж<testing.T> t, ж<runtime.Scheme> scheme, runtimeꓸCodec codec, runtime.Object @object) {
    var original = @object;

    @object = @object.DeepCopyObject();
    @string name = reflect.TypeOf(@object).Elem().Name();
    if (!apiequality.Semantic.ΔEqualities.DeepEqual(original, @object)) {
        t.Errorf("%v: DeepCopy altered the object, diff: %v", name, cmp.Diff(original, @object));
        t.Errorf("%s", dump.Pretty(original));
        t.Errorf("%s", dump.Pretty(@object));
        return;
    }

    var (data, err) = runtime.Encode(codec, @object);
    if (err != nil) {
        if (runtime.IsNotRegisteredError(err)) {
            t.Logf("%v: not registered: %v (%s)", name, err, dump.Pretty(@object));
        } else {
            t.Errorf("%v: %v (%s)", name, err, dump.Pretty(@object));
        }
        return;
    }

    if (!apiequality.Semantic.ΔEqualities.DeepEqual(original, @object)) {
        t.Errorf("%v: encode altered the object, diff: %v", name, cmp.Diff(original, @object));
        return;
    }

    (var secondData, err) = runtime.Encode(codec, @object);
    if (err != nil) {
        if (runtime.IsNotRegisteredError(err)) {
            t.Logf("%v: not registered: %v (%s)", name, err, dump.Pretty(@object));
        } else {
            t.Errorf("%v: %v (%s)", name, err, dump.Pretty(@object));
        }
        return;
    }

    if (!bytes.Equal(data, secondData)) {
        t.Errorf("%v: serialization is not stable: %s", name, dump.Pretty(@object));
    }

    (var obj2, err) = runtime.Decode(codec, data);
    if (err != nil) {
        t.Errorf("%v: %v\nCodec: %#v\nData: %s\nSource: %s", name, err, codec, dataAsString(data), dump.Pretty(@object));
        throw panic("failed");
    }

    if (!apiequality.Semantic.ΔEqualities.DeepEqual(original, obj2)) {
        t.Errorf("%v: diff: %v\nCodec: %#v\nSource:\n\n%s\n\nEncoded:\n\n%s\n\nFinal:\n\n%s", name, cmp.Diff(original, obj2), codec, dump.Pretty(original), dataAsString(data), dump.Pretty(obj2));
        return;
    }

    var obj3 = reflect.New(reflect.TypeOf(@object).Elem()).Interface()._<runtime.Object>();
    var errΔ1 = runtime.DecodeInto(codec, data, obj3); if (errΔ1 != nil) {
        t.Errorf("%v: %v", name, errΔ1);
        return;
    }

    (var intAndExt, err) = internalAndExternalKind(scheme, @object);
    if (err != nil) {
        t.Errorf("%v: %v", name, err);
        return;
    }
    if (intAndExt) {
        var (typeAcc, errΔ2) = apimeta.TypeAccessor(@object);
        if (errΔ2 != nil) {
            t.Fatalf("%v: error accessing TypeMeta: %v", name, errΔ2);
        }
        if (len(typeAcc.GetAPIVersion()) == 0) {
            var (typeAccΔ1, errΔ3) = apimeta.TypeAccessor(obj3);
            if (errΔ3 != nil) {
                t.Fatalf("%v: error accessing TypeMeta: %v", name, errΔ3);
            }
            typeAccΔ1.SetAPIVersion("");
            typeAccΔ1.SetKind("");
        }
    }

    if (!apiequality.Semantic.ΔEqualities.DeepEqual(@object, obj3)) {
        t.Errorf("%v: diff: %v\nCodec: %#v", name, cmp.Diff(@object, obj3), codec);
        return;
    }

    fuzzer.ValueFuzz(@object);
    if (!apiequality.Semantic.ΔEqualities.DeepEqual(original, obj3)) {
        t.Errorf("%v: fuzzing a copy altered the original, diff: %v", name, cmp.Diff(original, obj3));
        return;
    }
}

internal static (bool, error) internalAndExternalKind(ж<runtime.Scheme> Ꮡscheme, runtime.Object @object) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var (kinds, _, err) = scheme.ObjectKinds(@object);
    if (err != nil) {
        return (false, err);
    }
    var (@internal, external) = (false, false);
    foreach (var (_, k) in range(kinds)) {
        if (k.Version == runtime.APIVersionInternal) {
            @internal = true;
        } else {
            external = true;
        }
    }
    return (@internal && external, default);
}

internal static @string dataAsString(slice<byte> data) {
    @string dataString = (@string)data;
    if (!strings.HasPrefix(dataString, "{")) {
        dataString = "\n"u8 + hex.Dump(data);
    }
    return dataString;
}

} // end roundtrip_package
