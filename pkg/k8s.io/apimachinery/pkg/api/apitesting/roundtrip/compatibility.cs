/*
Copyright 2019 The Kubernetes Authors.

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
using gojson = encoding.json_package;
using ioutil = global::go.io.ioutil_package;
using http = net.http_package;
using os = os_package;
using exec = global::go.os.exec_package;
using filepath = path.filepath_package;
using reflect = reflect_package;
using sort = sort_package;
using strings = strings_package;
using testing = testing_package;
using cmp = github.com.google.go_cmp.cmp_package;
using apiequality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using json = global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using protobuf = global::go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using System.Runtime.CompilerServices;
using fs = global::go.io.fs_package;
using github.com.google.go_cmp;
using global::go.io;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.third_party.forked.golang;
using global::go.os;
using io = io_package;
using net;
using path;

partial class roundtrip_package {

partial struct CompatibilityTestOptions {
    public ж<runtime.Scheme> Scheme;
    public @string TestDataDir;
    public @string TestDataDirCurrentVersion;
    public slice<@string> TestDataDirsPreviousVersions;
    public slice<schema.GroupVersionKind> Kinds;
    public map<schema.GroupVersionKind, runtime.Object> FilledObjects;
    public map<reflect.Type, FillFunc> FillFuncs;
    public runtime.Serializer JSON;
    public runtime.Serializer YAML;
    public runtime.Serializer Proto;
}

public delegate void FillFunc(@string s, nint i, any obj);

public static ж<CompatibilityTestOptions> NewCompatibilityTestOptions(ж<runtime.Scheme> scheme) {
    return Ꮡ(new CompatibilityTestOptions(Scheme: scheme));
}

internal static sets.String coreKinds = sets.NewString(
    "CreateOptions", "UpdateOptions", "PatchOptions", "DeleteOptions",
    "GetOptions", "ListOptions", "ExportOptions",
    "WatchEvent");

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
private static readonly object schemeIsRequiredˢ = (@string)"scheme is required"u8;

internal static ж<CompatibilityTestOptions> Complete⁔(/*this*/ ж<CompatibilityTestOptions> Ꮡc, ж<testing.T> t) {
    ref var c = ref Ꮡc.DerefOrNull();

    t.Helper();

    if (c.Scheme == nil) {
        t.Fatal(schemeIsRequiredˢ);
    }

    if (c.TestDataDir == ""u8) {
        c.TestDataDir = "testdata";
    }
    if (c.TestDataDirCurrentVersion == ""u8) {
        c.TestDataDirCurrentVersion = filepath.Join(c.TestDataDir, http.MethodHead);
    }
    if (c.TestDataDirsPreviousVersions == nil) {
        var (dirs, err) = filepath.Glob(filepath.Join(c.TestDataDir, "v*"));
        if (err != nil) {
            t.Fatal(err);
        }
        sort.Strings(dirs);
        c.TestDataDirsPreviousVersions = dirs;
    }

    if (len(c.Kinds) == 0) {
        var gvks = slice<schema.GroupVersionKind>([]);
        foreach (var (gvk, _) in c.Scheme.AllKnownTypes()) {
            if (gvk.Version == ""u8 || gvk.Version == runtime.APIVersionInternal) {
                continue;
            }
            if (strings.HasSuffix(gvk.Kind, "List")) {
                continue;
            }
            if (gvk.Group != ""u8 && coreKinds.Has(gvk.Kind)) {
                continue;
            }
            gvks = append(gvks, gvk);
        }
        c.Kinds = gvks;
    }

    sort.Slice(c.Kinds, [GoFunc("(*CompatibilityTestOptions).Complete.func1")] (nint i, nint j) => {
        if (Ꮡc.Value.Kinds[i].Group != Ꮡc.Value.Kinds[j].Group) {
            return Ꮡc.Value.Kinds[i].Group < Ꮡc.Value.Kinds[j].Group;
        }
        if (Ꮡc.Value.Kinds[i].Version != Ꮡc.Value.Kinds[j].Version) {
            return Ꮡc.Value.Kinds[i].Version < Ꮡc.Value.Kinds[j].Version;
        }
        if (Ꮡc.Value.Kinds[i].Kind != Ꮡc.Value.Kinds[j].Kind) {
            return Ꮡc.Value.Kinds[i].Kind < Ꮡc.Value.Kinds[j].Kind;
        }
        return false;
    });

    if (c.FilledObjects == nil) {
        c.FilledObjects = new map<schema.GroupVersionKind, runtime.Object>{};
    }
    var fillFuncs = defaultFillFuncs();
    foreach (var (k, v) in c.FillFuncs) {
        fillFuncs[k] = v;
    }
    foreach (var (_, gvk) in range(c.Kinds)) {
        var (_, ok) = c.FilledObjects[gvk, ꟷ]; if (ok) {
            continue;
        }
        var (obj, err) = CompatibilityTestObject(c.Scheme, gvk, fillFuncs);
        if (err != nil) {
            t.Fatal(err);
        }
        c.FilledObjects[gvk] = obj;
    }

    if (c.JSON == nil) {
        c.JSON = new json.SerializerжSerializer(json.NewSerializerWithOptions(json.DefaultMetaFactory, new runtime.SchemeжObjectCreater(c.Scheme), new runtime.SchemeжObjectTyper(c.Scheme), new json.SerializerOptions(Pretty: true)));
    }
    if (c.YAML == nil) {
        c.YAML = new json.SerializerжSerializer(json.NewSerializerWithOptions(json.DefaultMetaFactory, new runtime.SchemeжObjectCreater(c.Scheme), new runtime.SchemeжObjectTyper(c.Scheme), new json.SerializerOptions(Yaml: true)));
    }
    if (c.Proto == nil) {
        c.Proto = new protobuf.SerializerжSerializer(protobuf.NewSerializer(new runtime.SchemeжObjectCreater(c.Scheme), new runtime.SchemeжObjectTyper(c.Scheme)));
    }

    return Ꮡc;
}

internal static void Run⁔(/*this*/ ж<CompatibilityTestOptions> Ꮡc, ж<testing.T> t) {
    ref var c = ref Ꮡc.DerefOrNull();

    var usedHEADFixtures = sets.NewString();

    foreach (var (_, vᴛ1) in range(c.Kinds)) {
        ref var gvk = ref heap(new schema.GroupVersionKind(), out var Ꮡgvk);
        gvk = vᴛ1;

        var gvkʗ1 = gvk;
        var usedHEADFixturesʗ1 = usedHEADFixtures;
        t.Run(makeName(gvk), [GoFunc("(*CompatibilityTestOptions).Run.func1")] (ж<testing.T> tΔ1) => {
            var gvkʗ2 = gvkʗ1;
            var usedHEADFixturesʗ2 = usedHEADFixturesʗ1;
            tΔ1.Run(http.MethodHead, [MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*CompatibilityTestOptions).Run.func1.1")] (ж<testing.T> tΔ2) => {
                Ꮡc.Value.runCurrentVersionTest(tΔ2, gvkʗ2, usedHEADFixturesʗ2);
            });

            foreach (var (_, previousVersionDir) in range(Ꮡc.Value.TestDataDirsPreviousVersions)) {
                var gvkʗ3 = gvkʗ1;
                tΔ1.Run(filepath.Base(previousVersionDir), [MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*CompatibilityTestOptions).Run.func1.2")] (ж<testing.T> tΔ3) => {
                    Ꮡc.Value.runPreviousVersionTest(tΔ3, gvkʗ3, previousVersionDir, default);
                });
            }
        });
    }

    var usedHEADFixturesʗ3 = usedHEADFixtures;
    t.Run("unused_fixtures", [GoFunc("(*CompatibilityTestOptions).Run.func2")] (ж<testing.T> tΔ4) => {
        var (files, err) = os.ReadDir(Ꮡc.Value.TestDataDirCurrentVersion);
        if (err != nil) {
            tΔ4.Fatal(err);
        }
        var allFixtures = sets.NewString();
        foreach (var (_, @file) in range(files)) {
            allFixtures.Insert(@file.Name());
        }

        var unused = allFixtures.Difference(usedHEADFixturesʗ3); if (len(unused) > 0) {
            var evalᴛ1 = unused.List();
            var evalᴛ2 = strings.Join(evalᴛ1, "\n");
            tΔ4.Fatalf("remove unused fixtures from %s:\n%s", Ꮡc.Value.TestDataDirCurrentVersion, evalᴛ2);
        }
    });
}

internal static partial void runCurrentVersionTest⁔(/*this*/ ref CompatibilityTestOptions c, ж<testing.T> t, schema.GroupVersionKind gvkʗp, sets.String usedFiles) {
    ref var gvk = ref heap(gvkʗp, out var Ꮡgvk);

    var expectedObject = c.FilledObjects[gvk];
    var (expectedJSON, expectedYAML, expectedProto) = c.encode(t, expectedObject);

    var (actualJSON, actualYAML, actualProto, err) = read(c.TestDataDirCurrentVersion, gvk, "", usedFiles);
    if (err != nil && !os.IsNotExist(err)) {
        t.Fatal(err);
    }

    var needsUpdate = false;
    if (os.IsNotExist(err)) {
        t.Errorf("current version compatibility files did not exist: %v", err);
        needsUpdate = true;
    } else {
        if (!bytes.Equal(expectedJSON, actualJSON)) {
            t.Errorf("json differs");
            t.Log(cmp.Diff((@string)actualJSON, (@string)expectedJSON));
            needsUpdate = true;
        }

        if (!bytes.Equal(expectedYAML, actualYAML)) {
            t.Errorf("yaml differs");
            t.Log(cmp.Diff((@string)actualYAML, (@string)expectedYAML));
            needsUpdate = true;
        }

        if (!bytes.Equal(expectedProto, actualProto)) {
            t.Errorf("proto differs");
            needsUpdate = true;
            t.Log(cmp.Diff(dumpProto(t, actualProto[4..]), dumpProto(t, expectedProto[4..])));
        }
    }

    if (needsUpdate) {
        @string updateEnvVar = "UPDATE_COMPATIBILITY_FIXTURE_DATA";
        if (os.Getenv(updateEnvVar) == "true"u8) {
            writeFile(t, c.TestDataDirCurrentVersion, gvk, "", "json", expectedJSON);
            writeFile(t, c.TestDataDirCurrentVersion, gvk, "", "yaml", expectedYAML);
            writeFile(t, c.TestDataDirCurrentVersion, gvk, "", "pb", expectedProto);
            t.Logf("wrote expected compatibility data... verify, commit, and rerun tests");
        } else {
            t.Logf("if the diff is expected because of a new type or a new field, re-run with %s=true to update the compatibility data", updateEnvVar);
        }
        return;
    }

    (var emptyObj, err) = c.Scheme.New(gvk);
    if (err != nil) {
        t.Fatal(err);
    }
    {
        var compacted = Ꮡ(new bytes.Buffer());
        var errΔ1 = gojson.Compact(compacted, actualJSON); if (errΔ1 != nil) {
            t.Error(errΔ1);
        }

        var jsonDecoded = emptyObj.DeepCopyObject();
        var evalᴛ1 = compacted.Bytes();
        (jsonDecoded, _, err) = c.JSON.Decode(evalᴛ1, Ꮡgvk, jsonDecoded);
        if (err != nil) {
            t.Error(err);
        } else if (!apiequality.Semantic.ΔEqualities.DeepEqual(expectedObject, jsonDecoded)) {
            t.Errorf("expected and decoded json objects differed:\n%s", cmp.Diff(expectedObject, jsonDecoded));
        }
    }
    {
        var yamlDecoded = emptyObj.DeepCopyObject();
        (yamlDecoded, _, err) = c.YAML.Decode(actualYAML, Ꮡgvk, yamlDecoded);
        if (err != nil) {
            t.Error(err);
        } else if (!apiequality.Semantic.ΔEqualities.DeepEqual(expectedObject, yamlDecoded)) {
            t.Errorf("expected and decoded yaml objects differed:\n%s", cmp.Diff(expectedObject, yamlDecoded));
        }
    }
    {
        var protoDecoded = emptyObj.DeepCopyObject();
        (protoDecoded, _, err) = c.Proto.Decode(actualProto, Ꮡgvk, protoDecoded);
        if (err != nil) {
            t.Error(err);
        } else if (!apiequality.Semantic.ΔEqualities.DeepEqual(expectedObject, protoDecoded)) {
            t.Errorf("expected and decoded proto objects differed:\n%s", cmp.Diff(expectedObject, protoDecoded));
        }
    }
}

internal static partial (slice<byte> json, slice<byte> yaml, slice<byte> proto) encode⁔(/*this*/ ref CompatibilityTestOptions c, ж<testing.T> t, runtime.Object obj) {
    var jsonBytes = bytes.NewBuffer(default);
    {
        var err = c.JSON.Encode(obj, new bytes_BufferжWriter(jsonBytes)); if (err != nil) {
            t.Fatalf("error encoding json: %v", err);
        }
    }
    var yamlBytes = bytes.NewBuffer(default);
    {
        var err = c.YAML.Encode(obj, new bytes_BufferжWriter(yamlBytes)); if (err != nil) {
            t.Fatalf("error encoding yaml: %v", err);
        }
    }
    var protoBytes = bytes.NewBuffer(default);
    {
        var err = c.Proto.Encode(obj, new bytes_BufferжWriter(protoBytes)); if (err != nil) {
            t.Fatalf("error encoding proto: %v", err);
        }
    }
    return (jsonBytes.Bytes(), yamlBytes.Bytes(), protoBytes.Bytes());
}

internal static (slice<byte> json, slice<byte> yaml, slice<byte> proto, error err) read(@string dir, schema.GroupVersionKind gvk, @string suffix, sets.String usedFiles) {
    @string jsonFilename = makeName(gvk) + suffix + ".json"u8;
    var (actualJSON, jsonErr) = ioutil.ReadFile(filepath.Join(dir, jsonFilename));
    @string yamlFilename = makeName(gvk) + suffix + ".yaml"u8;
    var (actualYAML, yamlErr) = ioutil.ReadFile(filepath.Join(dir, yamlFilename));
    @string protoFilename = makeName(gvk) + suffix + ".pb"u8;
    var (actualProto, protoErr) = ioutil.ReadFile(filepath.Join(dir, protoFilename));
    if (usedFiles != nil) {
        usedFiles.Insert(jsonFilename);
        usedFiles.Insert(yamlFilename);
        usedFiles.Insert(protoFilename);
    }
    if (jsonErr != nil) {
        return (actualJSON, actualYAML, actualProto, jsonErr);
    }
    if (yamlErr != nil) {
        return (actualJSON, actualYAML, actualProto, yamlErr);
    }
    if (protoErr != nil) {
        return (actualJSON, actualYAML, actualProto, protoErr);
    }
    return (actualJSON, actualYAML, actualProto, default);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
private static readonly object errorMakingDirectoryˢ = (@string)"error making directory"u8;

internal static void writeFile(ж<testing.T> t, @string dir, schema.GroupVersionKind gvk, @string suffix, @string extension, slice<byte> data) {
    {
        var err = os.MkdirAll(dir, (fs.FileMode)493); if (err != nil) {
            t.Fatal(errorMakingDirectoryˢ, err);
        }
    }
    {
        var err = ioutil.WriteFile(filepath.Join(dir, makeName(gvk) + suffix + "." + extension), data, (fs.FileMode)420); if (err != nil) {
            t.Fatalf("error writing %s: %v", extension, err);
        }
    }
}

internal static partial void deleteFile(ж<testing.T> t, @string dir, schema.GroupVersionKind gvk, @string suffix, @string extension) {
    var err = os.Remove(filepath.Join(dir, makeName(gvk) + suffix + "." + extension)); if (err != nil) {
        t.Fatalf("error removing %s: %v", extension, err);
    }
}

internal static partial void runPreviousVersionTest⁔(/*this*/ ref CompatibilityTestOptions c, ж<testing.T> t, schema.GroupVersionKind gvkʗp, @string previousVersionDir, sets.String usedFiles) {
    ref var gvk = ref heap(gvkʗp, out var Ꮡgvk);

    var (jsonBeforeRoundTrip, yamlBeforeRoundTrip, protoBeforeRoundTrip, err) = read(previousVersionDir, gvk, "", usedFiles);
    if (os.IsNotExist(err) || (len(jsonBeforeRoundTrip) == 0 && len(yamlBeforeRoundTrip) == 0 && len(protoBeforeRoundTrip) == 0)) {
        t.SkipNow();
        return;
    }
    if (err != nil) {
        t.Fatal(err);
    }

    (var emptyObj, err) = c.Scheme.New(gvk);
    if (err != nil) {
        t.Fatal(err);
    }

    var compacted = Ꮡ(new bytes.Buffer());
    var errΔ1 = gojson.Compact(compacted, jsonBeforeRoundTrip); if (errΔ1 != nil) {
        t.Fatal(errΔ1);
    }

    var jsonDecoded = emptyObj.DeepCopyObject();
    var evalᴛ1 = compacted.Bytes();
    (jsonDecoded, _, err) = c.JSON.Decode(evalᴛ1, Ꮡgvk, jsonDecoded);
    if (err != nil) {
        t.Fatal(err);
    }
    var jsonBytes = bytes.NewBuffer(default);
    var errΔ2 = c.JSON.Encode(jsonDecoded, new bytes_BufferжWriter(jsonBytes)); if (errΔ2 != nil) {
        t.Fatalf("error encoding json: %v", errΔ2);
    }
    var jsonAfterRoundTrip = jsonBytes.Bytes();

    var yamlDecoded = emptyObj.DeepCopyObject();
    (yamlDecoded, _, err) = c.YAML.Decode(yamlBeforeRoundTrip, Ꮡgvk, yamlDecoded);
    if (err != nil) {
        t.Fatal(err);
    } else if (!apiequality.Semantic.ΔEqualities.DeepEqual(jsonDecoded, yamlDecoded)) {
        t.Errorf("decoded json and yaml objects differ:\n%s", cmp.Diff(jsonDecoded, yamlDecoded));
    }
    var yamlBytes = bytes.NewBuffer(default);
    var errΔ3 = c.YAML.Encode(yamlDecoded, new bytes_BufferжWriter(yamlBytes)); if (errΔ3 != nil) {
        t.Fatalf("error encoding yaml: %v", errΔ3);
    }
    var yamlAfterRoundTrip = yamlBytes.Bytes();

    var protoDecoded = emptyObj.DeepCopyObject();
    (protoDecoded, _, err) = c.Proto.Decode(protoBeforeRoundTrip, Ꮡgvk, protoDecoded);
    if (err != nil) {
        t.Fatal(err);
    } else if (!apiequality.Semantic.ΔEqualities.DeepEqual(jsonDecoded, protoDecoded)) {
        t.Errorf("decoded json and proto objects differ:\n%s", cmp.Diff(jsonDecoded, protoDecoded));
    }
    var protoBytes = bytes.NewBuffer(default);
    var errΔ4 = c.Proto.Encode(protoDecoded, new bytes_BufferжWriter(protoBytes)); if (errΔ4 != nil) {
        t.Fatalf("error encoding proto: %v", errΔ4);
    }
    var protoAfterRoundTrip = protoBytes.Bytes();

    var jsonNeedsRemove = false;
    var yamlNeedsRemove = false;
    var protoNeedsRemove = false;

    var (expectedJSONAfterRoundTrip, expectedYAMLAfterRoundTrip, expectedProtoAfterRoundTrip, _) = read(previousVersionDir, gvk, ".after_roundtrip", usedFiles);
    if (len(expectedJSONAfterRoundTrip) == 0) {
        expectedJSONAfterRoundTrip = jsonBeforeRoundTrip;
    } else if (bytes.Equal(jsonBeforeRoundTrip, expectedJSONAfterRoundTrip)) {
        t.Errorf("JSON after_roundtrip file is identical and should be removed");
        jsonNeedsRemove = true;
    }
    if (len(expectedYAMLAfterRoundTrip) == 0) {
        expectedYAMLAfterRoundTrip = yamlBeforeRoundTrip;
    } else if (bytes.Equal(yamlBeforeRoundTrip, expectedYAMLAfterRoundTrip)) {
        t.Errorf("YAML after_roundtrip file is identical and should be removed");
        yamlNeedsRemove = true;
    }
    if (len(expectedProtoAfterRoundTrip) == 0) {
        expectedProtoAfterRoundTrip = protoBeforeRoundTrip;
    } else if (bytes.Equal(protoBeforeRoundTrip, expectedProtoAfterRoundTrip)) {
        t.Errorf("Proto after_roundtrip file is identical and should be removed");
        protoNeedsRemove = true;
    }

    var jsonNeedsUpdate = false;
    var yamlNeedsUpdate = false;
    var protoNeedsUpdate = false;

    if (!bytes.Equal(expectedJSONAfterRoundTrip, jsonAfterRoundTrip)) {
        t.Errorf("json differs");
        t.Log(cmp.Diff((@string)expectedJSONAfterRoundTrip, (@string)jsonAfterRoundTrip));
        jsonNeedsUpdate = true;
    }

    if (!bytes.Equal(expectedYAMLAfterRoundTrip, yamlAfterRoundTrip)) {
        t.Errorf("yaml differs");
        t.Log(cmp.Diff((@string)expectedYAMLAfterRoundTrip, (@string)yamlAfterRoundTrip));
        yamlNeedsUpdate = true;
    }

    if (!bytes.Equal(expectedProtoAfterRoundTrip, protoAfterRoundTrip)) {
        t.Errorf("proto differs");
        protoNeedsUpdate = true;
        t.Log(cmp.Diff(dumpProto(t, expectedProtoAfterRoundTrip[4..]), dumpProto(t, protoAfterRoundTrip[4..])));
    }

    if (jsonNeedsUpdate || yamlNeedsUpdate || protoNeedsUpdate || jsonNeedsRemove || yamlNeedsRemove || protoNeedsRemove) {
        @string updateEnvVar = "UPDATE_COMPATIBILITY_FIXTURE_DATA";
        if (os.Getenv(updateEnvVar) == "true"u8) {
            if (jsonNeedsUpdate) {
                writeFile(t, previousVersionDir, gvk, ".after_roundtrip", "json", jsonAfterRoundTrip);
            } else if (jsonNeedsRemove) {
                deleteFile(t, previousVersionDir, gvk, ".after_roundtrip", "json");
            }

            if (yamlNeedsUpdate) {
                writeFile(t, previousVersionDir, gvk, ".after_roundtrip", "yaml", yamlAfterRoundTrip);
            } else if (yamlNeedsRemove) {
                deleteFile(t, previousVersionDir, gvk, ".after_roundtrip", "yaml");
            }

            if (protoNeedsUpdate) {
                writeFile(t, previousVersionDir, gvk, ".after_roundtrip", "pb", protoAfterRoundTrip);
            } else if (protoNeedsRemove) {
                deleteFile(t, previousVersionDir, gvk, ".after_roundtrip", "pb");
            }
            t.Logf("wrote expected compatibility data... verify, commit, and rerun tests");
        } else {
            t.Logf("if the diff is expected because of a new type or a new field, re-run with %s=true to update the compatibility data", updateEnvVar);
        }
        return;
    }
}

internal static @string makeName(schema.GroupVersionKind gvk) {
    @string g = gvk.Group;
    if (g == ""u8) {
        g = "core";
    }
    return g + "."u8 + gvk.Version + "."u8 + gvk.Kind;
}

internal static @string dumpProto(ж<testing.T> t, slice<byte> data) {
    t.Helper();
    var (protoc, err) = exec.LookPath("protoc");
    if (err != nil) {
        t.Log(err);
        return "";
    }
    var cmd = exec.Command(protoc, "--decode_raw");
    cmd.Stdin = new bytes_BufferжReader(bytes.NewBuffer(data));
    (var d, err) = cmd.CombinedOutput();
    if (err != nil) {
        t.Log(err);
        return "";
    }
    return (@string)d;
}

} // end roundtrip_package
