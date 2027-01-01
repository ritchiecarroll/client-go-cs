// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
using @internal = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.internal_package;
using jsonflags = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonflags_package;
using jsonopts = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package;
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
[assembly: GoDynamicTypeLift("696e746572666163657b417070656e64537461636b506f696e746572285b5d627974652c20696e7429205b5d627974657d", "newSemanticErrorWithPosition_coderState")]
[assembly: GoDynamicTypeLift("7374727563747b656e636f64696e672e54657874417070656e6465727d", "makeInterfaceArshaler_iᴛ2")]
[assembly: GoDynamicTypeLift("7374727563747b656e636f64696e672e546578744d61727368616c65727d", "makeInterfaceArshaler_iᴛ3")]
[assembly: GoDynamicTypeLift("7374727563747b6b38732e696f2f6b7562652d6f70656e6170692f706b672f696e7465726e616c2f74686972645f70617274792f676f2d6a736f6e2d6578706572696d656e742f6a736f6e2e4d61727368616c6572546f7d", "makeInterfaceArshaler_i")]
[assembly: GoDynamicTypeLift("7374727563747b6b38732e696f2f6b7562652d6f70656e6170692f706b672f696e7465726e616c2f74686972645f70617274792f676f2d6a736f6e2d6578706572696d656e742f6a736f6e2e4d61727368616c65727d", "makeInterfaceArshaler_iᴛ1")]
[assembly: GoTypeAlias("Marshalers", "go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package.typedArshalers<go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.Encoder>")]
[assembly: GoTypeAlias("Options", "go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package.Options")]
[assembly: GoTypeAlias("Unmarshalers", "go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package.typedArshalers<go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.Decoder>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<SemanticError, error>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonflags_package.Bools, go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package.Options>]
[assembly: GoImplement<go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.Decoder, coder>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.Encoder, coder>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.decoderState, newSemanticErrorWithPosition_coderState>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.encoderState, newSemanticErrorWithPosition_coderState>(Pointer = true)]
[assembly: GoImplement<makeInterfaceArshaler_i, MarshalerTo>(Promoted = true)]
[assembly: GoImplement<makeInterfaceArshaler_iᴛ1, Marshaler>(Promoted = true)]
[assembly: GoImplement<makeInterfaceArshaler_iᴛ2, encoding_package.TextAppender>(Promoted = true)]
[assembly: GoImplement<makeInterfaceArshaler_iᴛ3, encoding_package.TextMarshaler>(Promoted = true)]
[assembly: GoImplement<marshalersOption, go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package.Options>(Pointer = true)]
[assembly: GoImplement<unmarshalersOption, go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package.Options>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("k8s.io/kube-openapi/pkg")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Marshalers))]
[assembly: GoFieldAccess(typeof(SemanticError))]
[assembly: GoFieldAccess(typeof(Unmarshalers))]
[assembly: GoFieldAccess(typeof(arshaler))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package.Struct))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.SyntacticError))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.decoderState))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.encoderState))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package.stateMachine))]
[assembly: GoFieldAccess(typeof(structField))]
[assembly: GoFieldAccess(typeof(typedArshalers<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/arshal.go", "arshal.cs", "ACFEAAGSAqKCgoKCgoKUrqKCgoKCgoKUAAEWooKCgqCSlIKClJaigoKYgoKCgpSCloKClIKClJQAArwCooKCgoKClAABEqKCgoKCgpQAARyigoKCoJKUgoKUlrKCgpSCmIKCgoKUuoKClIKClIKClJSClAAHJoIACzCCgqaCgpaCprqCgoKUgqaigpSmgg==", "211-211:1;449-449:1;577-577:1", "", "", "40:23,54:23,115:23,127:23", "71:53,72:13,143:55,144:13")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/arshal_any.go", "arshal_any.cs", "ABQ4opSkpKSClKSkpoKCgoKkroKktLSCgoKClJSkpKSCgpSkgpSCgpSkAAgOpIKCgoKUqIKCloKCgoKUuICCqIKUgoKAgqSAgsiCgoKClIKCgIKkgIK2lICCpKqigKSkxIaClIKCgoKUloSCgqaCgoKClKaAgqSqpIKCgoKUqIKCloKCgoKUuICCpIKCpoCCpKqCgKSkxIKCgoKCgoKUpoCCpA==", "", "", "", "121:27,248:27")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/arshal_default.go", "arshal_default.cs", "ACVKkpKSkpKUkgAJHoKCgpSClIKUgoKmgoKUpqKmgpSkpKSkpKSkgoKUpIKClKSkpMiCgoKCgqiCgoKClKaCgpSmlIKCgpSCgpSClIKUpIKCxoKktLSCgpSUpMaUpoKCgoKCqIKCgoKCgoKCgpS8goKClIKClJSUgoKClIKCgpSClIKUpIKCgoKUgoKUpoKUgoKklKiSkpKSgpKSkpKCkpKSkpaugoKCkoKUgoKCpLS0tLS0gqSkgoKClISUuIKSgpSCgoKktLS0tLSCpKSCgoKUgoKClIKUgpQAAhKCgoKUioKCpoKCgoKCpoKUlKSUpoKCgoKCgqiCgoKClKaCqIKCgpSCgoKClIKUgpS0gpSCgoKUlMSClIKCgpSCgoKCgpSUgpSClJS0lKaCgoKCgoKogoKCgpSmgqiCgoKUgoKCgpSClIKUtIKUgoKClJTEgpSCgoKCgpSUgpSCtJSmgoKCgoKCgoKUuIKCgoKUqIKCgoKUpoKogoKCgoKUpoKCgoKUgpSClLSCgqSCpIKkgraClIKClJSClMSClIKCgpS0lAAIBgAAEIKqgoKUhJSCgoKUpoKCpIK0grTKgoKCloKCgoKUuIKAgqSCgoKCgoKSkpSCmoKmlIKCgoKElIKClKaCgtiCgoKkgoKAgqaCgoCCtrSMgoKEgoKCgoKChJSCgpSmgpqGgoCCpICC+oCCpJSSgoKktLaCgpSClIKkgoKmgoKCgoKSkpSCAAEQgq6CgqaChIKCgoKUgpSClIKCgpSClIKogoSClIKUpqiCgoKUgoKUpoKUpJSugpioqMiUioKqgpSSgoKUgoKUgIKkgoKCgoKCgoKCvISogqaCgoKCgqyEAAIahIKCgoKmgqiCgpSUgoKUgrqCgoKCgqaCgpSCgoKCqIKCgpSCvoKUlIKCgpaCgIKkgoLOpoKmgIKklJKCgpSCgpSClIKUpIKClIKCgoSCgoKUgoKCgoKCpoKCgoKUlISmhIKogoKUpqaEqIKClIKCgoKCpoKClIKCgoKCgpSCqoKCgoKClKaClKSUpoKCgoKUlKaCgoKClJSUqISUpKSkpKSkroSClJqkpoKCmIKUlIKCgpSmgoKkgrSCtMqCgoKWgoKCgpS4goCCpIKCpIKCgqaAgqSUgqKCgqS0yIKClIKUgqSCgoKkgoKClIKCgoKCgoKUgoKClIKCgpSmgpSUgpSklKaClIKCmIKUgpKCgpSCgIKkgoKkgoKCpoCCpJSSgoKUgoKUgpSClKSCgoKkgoKCgoKUgpSCgpSCgpSUlIKClIKUgpSklKaCgpiClJSCgoKUqIKUgoKCpIKUlIKClIKUgoKCpIKUgoCCpAAAEIKmlAASBoqCgoKCgqaSgoKUgoKIgoKUtLS0tKaCgoKCpoaUlIKCgpSMgoKCgpSCpqaCgpSClIKMhoaClKaCgpSUtLSClMa0vIK8gpSCgqSCgpSoiqaCgoaGpoKClNyCAAYUgoKUgpK6hIKCgpSCkoKClIKC", "126-150:1;151-192:2;198-234:1;235-274:2;306-342:1;339-341:1.1;344-424:2;431-451:1;448-450:1.1;452-511:2;518-538:1;535-537:1.1;539-589:2;596-630:1;627-629:1.1;631-694:2;712-715:1;718-875:2;858-860:2.1;876-994:3;1032-1034:1;1035-1196:2;1169-1186:2.1;1197-1319:3;1298-1300:3.1;1392-1394:1;1395-1454:2;1456-1520:3;1533-1535:1;1537-1560:2;1561-1618:3;1628-1630:1;1631-1652:2;1653-1687:3;1704-1743:1;1744-1835:2;1850-1852:1;1853-1855:2", "", "781=Key/2/2/1,implementsAny/1/1/1;858=Is/1/1/1,IsNil/1/1/1;911=Is/1/1/1,IsNil/1/1/1;1117=IsZero/1/1/1,Invoke/1/1/1;1133=Invoke/1/1/1;1724=Get/2/2/1;1798=Get/1/1/1;1831=Get/1/1/1", "789:31,1425:31,1685:31")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/arshal_funcs.go", "arshal_funcs.cs", "ABw0lIIAASiiAAIqogAPPKCioKKigoKCgqaClKaigpSCgpSqgoKClIKCuIKCqIKigoKmqIIAAhiCgoK2goKCgrSClIKCtIKUlKYAAh6CgoK2goKCgoKCgpSCgoKUlIK0gpSUuAACGIKCgraCgpSCgoKClIKUpgACHIKCgraCgoKCgoKClIKCgpSUgoKUlIKUlLgAAiKClKiCzILGgpQAAxCCnKioAAQSgpSkpMyCgoKmpoKClA==", "149-156:1;177-197:1;219-245:1;265-280:1;301-330:1")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/arshal_inlined.go", "arshal_inlined.cs", "ABNApJaygoKCgqaCgqaEgoKmgoKClIKCgpSUgpSEgoKClIKCgqaCqIKClIKmgpSClJSCgoKUgoKSgoKUgoKCgqaUgoKkgoKCgIKkgoCCyIKCgqSCgoKAgqaCgIK2lLqigoKUlIKCgpSChoKCgqamgoKCgpSCgpSUgoKUgoKUgoKmgoKkgoKClA==", "113-126:1", "", "", "48:27")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/arshal_methods.go", "arshal_methods.cs", "ABQmqJKSkpKSkpSSkgARfqiCpoCCgoKShJSCgJKClIKCtIKUpMiAgoKCkoSUgoCCgoK0gpSkyICCgoKShJSCgoKCgrSClIKCtIKUlMiAgoKCkoSUgoKCgoKCgpSCgoK0gpSUyICCgoKCgoKClIKClJSClIKCgoKClIKUlMiAgoKCkoSUgoKUgoKCgpSClMiAgoKCkoSUgoKCgoKCgpSCgoKClJSClJTIqqKCgqaugpSkpA==", "107-127:1;113-116:1.1;133-150:2;156-181:3;187-212:4;217-246:5;252-271:6;277-305:7", "", "135=Encoder/1/1/1,NeedObjectName/1/1/1;172=Encoder/1/1/1,NeedObjectName/1/1/1;243=Decoder/1/1/1,NeedObjectName/1/1/1;270=Decoder/1/1/1,NeedObjectName/1/1/1")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/arshal_time.go", "arshal_time.cs", "ABw2kpYAAhKUgoKSgoKCgpSClqiCgoCCgpSklIKSgoKCgpSClqaCgoKCgpSkgpSkgpSCgpSCpIKUgpSCpMaCgoKCgoK6goKAgoK0gpSklJKCgoKClIKmgoKCgoKUpIKUpIKUgoKClJSCpIKUgoKUlIKkxgAHHIKUtLS0tLS0pKaCpoKUpKTIopS0tLQACSKGgpSCgoKUlLS0tLS0tLS0grSCtLS0tLS0tLS0tLS0toKUtKaCpoKmgpSCgoikpIKCxqSkyKKWgp6GlKSkpJSk1qSCpILMgoKCgqqCgoKCgoKCpKSkAAQQgoKUgoKCgoKClIKUgpQABBIAAVqCgpaCgoKmrJKCgqqCgoKCgoKUgoKUgpSClIKCgoKCgqaCgoKCgoKCgoKUgoKCgpSClJSkpKTKgoKClKiCgpS8goKCgpSUgqSCpIKCzIKCgoKCgpSCtIK0goKCgrSClKSkpMqCgoKCgqqCgpSqgpSkpKqChoKCgpSuooKCgoKClIKUlIKUqIKCgoKCpqqCgoKUlKqCgpQ=", "44-68:1;70-118:2;121-143:3;144-195:4;386-388:1;523-530:1;535-568:2")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/errors.go", "errors.cs", "ABZKuIKCpoKCroIAE1qCgpS0pKqiAAQWooKClAAFEoKCgoKmqqKCAAoSgoKClKyCgoKCpgAKIoKCgpSCgoKClIKCgoK0goKCgoKGlKSCgoKUtLSUggACVoKCgoKCpgADEoKClKaCgoKWgqSCtIK0griUtLS0tLS0gsaCgqiCgoyCgoKCgsqCgqiCgoKCgoKClKqkgoLGgoLKgoKClIKmpoKmgoKClA==", "", "", "38=isSyntacticError/1/1/1,IsIOError/1/1/1;75=OutputOffset/1/1/1,Encoder/1/2/1,CountNextDelimWhitespace/1/1/1,Encoder/2/2/2,AppendStackPointer/1/1/2;87=InputOffset/1/1/1,Decoder/1/2/1,CountNextDelimWhitespace/1/1/1,Decoder/2/2/2,AppendStackPointer/1/1/2;107=InputOffset/1/1/1,Decoder/1/1/2,AppendStackPointer/1/1/2,Kind/1/1/3")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/fields.go", "fields.cs", "AB02AAgcgoKCgoKmgpSCvIIADhz0spKogoyYgoKClIKCgoKCgoKCgoKClIKUggAEEIKClKaI+IK0goKUgoLMgoKqgoKClIKUgoKCgqqUtIKClLSCuIKYlAABEIKCgoKYhIK6lLy6tLqUtLiCmJSCggADGoKCAAMWgryCgoKUgpSshoKqnMqCgoKUgoaGpoCCpIKsgoKUAAIggoKCpgATMoKCloIAAhiEgqSugoSGmoKCgoK2gpKUgpLagoKUlIKCloKChIK0goKSuoKCpIKClMTElIKSlIKCgpKUgoKCpJS0tPa0tLS0tIKSlIKCgpKUgoK4gpQABxKUxMSUroSCgqamggACFIKCgoKClIKUtLS0goKCgpSkgpSClKSkyIKogpSkpA==", "42-48:1;77-79:1;225-229:2;231-234:3;236-236:4;238-238:5;245-245:6;247-247:7;287-292:8;307-309:9;316-318:10;336-338:11;436-438:1;456-460:2", "", "203=implementsAny/2/2/1;372=Quote/1/1/2,TrimPrefix/1/1/2", "", "371:61,372:17")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/fold.go", "fold.cs", "AAwehoKUgoSCgoKUlIKWgoKUAAISgoKCgpQ=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/intern.go", "intern.cs", "AA8kopiCqoKUgoK0goK0goK4goKUgoKojM6CgoKCiIKCgoKCgpQ=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/internal/third_party/go-json-experiment/json/options.go", "options.cs", "ABKYAaKCggACHIKuggACHIKClAADFoKClAADFoKClAADFIKClAADGIKClAADHIKClAADEoKClAADEoKClAADEoIAAhCCAAYUgpaCgpSClKSClKTGgpSCtILEpA==", "258-273:1;274-286:2")]
// </GoSourcePositionMaps>

namespace go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment;

using static go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package;
using @internal = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.internal_package;
using jsonflags = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonflags_package;
using jsonopts = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package;
using reflect = go.reflect_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("json", ImportPath = "k8s.io/kube-openapi/pkg/internal/third_party/go-json-experiment/json")]
public static partial class json_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface coder {}
    internal partial interface newSemanticErrorWithPosition_coderState {}
    internal partial struct addressableValue {}
    internal partial struct arshaler {}
    internal partial struct durationArshaler {}
    internal partial struct fieldOptions {}
    internal partial struct makeInterfaceArshaler_i {}
    internal partial struct makeInterfaceArshaler_iᴛ1 {}
    internal partial struct makeInterfaceArshaler_iᴛ2 {}
    internal partial struct makeInterfaceArshaler_iᴛ3 {}
    [GoLocalName("member", Number = 1)] internal partial struct makeMapArshaler_member {}
    [GoLocalName("queueEntry")] internal partial struct makeStructFields_queueEntry {}
    internal partial struct marshalersOption {}
    internal partial struct nonComparable {}
    internal partial struct requireKeyedLiterals {}
    internal partial struct stringSlice {}
    [GoBoxViews] internal partial struct structField {}
    internal partial struct structFields {}
    internal partial struct timeArshaler {}
    internal partial struct typedArshaler<Coder> {}
    internal partial struct typedPointer {}
    internal partial struct uintSet {}
    internal partial struct uintSet64 {}
    internal partial struct unmarshalersOption {}
    public partial interface Marshaler {}
    public partial interface MarshalerTo {}
    public partial interface Unmarshaler {}
    public partial interface UnmarshalerFrom {}
    public partial interface isZeroer {}
    public partial struct SemanticError {}
    [GoBoxViews] public partial struct typedArshalers<Coder> {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase32() => builtin.initPackage(typeof(go.encoding.base32_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(go.encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(go.encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸhex() => builtin.initPackage(typeof(go.encoding.hex_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjsonꓸinternal() => builtin.initPackage(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjsonꓸinternalꓸjsonflags() => builtin.initPackage(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonflags_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjsonꓸinternalꓸjsonopts() => builtin.initPackage(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonopts_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjsonꓸinternalꓸjsonwire() => builtin.initPackage(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonwire_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjsonꓸjsontext() => builtin.initPackage(typeof(go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(go.unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(json_package.SemanticError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛSemanticError;
[GoMethodHost(typeof(json_package.addressableValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛaddressableValue;
[GoMethodHost(typeof(json_package.durationArshaler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛdurationArshaler;
[GoMethodHost(typeof(json_package.marshalersOption)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛmarshalersOption;
[GoMethodHost(typeof(json_package.stringSlice)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛstringSlice;
[GoMethodHost(typeof(json_package.structField)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛstructField;
[GoMethodHost(typeof(json_package.structFields)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛstructFields;
[GoMethodHost(typeof(json_package.timeArshaler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛtimeArshaler;
[GoMethodHost(typeof(json_package.typedArshalers<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛtypedArshalers;
[GoMethodHost(typeof(json_package.uintSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛuintSet;
[GoMethodHost(typeof(json_package.uintSet64)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛuintSet64;
[GoMethodHost(typeof(json_package.unmarshalersOption)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛunmarshalersOption;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonᴛSemanticError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref SemanticError e) => json_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unwrap(this ref SemanticError e) => json_package.Unwrap⁔(ref e);
}
partial class jsonᴛaddressableValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static addressableValue fieldByIndex(this addressableValue va, slice<nint> index, bool mayAlloc) => json_package.fieldByIndex⁔(va, index, mayAlloc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static addressableValue indirect(this addressableValue va, bool mayAlloc) => json_package.indirect⁔(va, mayAlloc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Value castTo(this addressableValue va, reflect.Type to) => json_package.castTo⁔(va, to);
}
partial class jsonᴛdurationArshaler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool /*ok*/ initFormat(this ref durationArshaler a, @string format) => json_package.initFormat⁔(ref a, format);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isNumeric(this ref durationArshaler a) => json_package.isNumeric⁔(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) appendMarshal(this ref durationArshaler a, slice<byte> b) => json_package.appendMarshal⁔(ref a, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ unmarshal(this ref durationArshaler a, slice<byte> b) => json_package.unmarshal⁔(ref a, b);
}
partial class jsonᴛmarshalersOption {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void JSONOptions(this ref marshalersOption _Δp0, @internal.NotForPublicUse _Δp1) => json_package.JSONOptions⁔(ref _Δp0, _Δp1);
}
partial class jsonᴛstringSlice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Sort(this ref stringSlice ss) => json_package.Sort⁔(ref ss);
}
partial class jsonᴛstructField {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool matchFoldedName(this ref structField f, slice<byte> name, ж<jsonflags.Flags> Ꮡflags) => json_package.matchFoldedName⁔(ref f, name, Ꮡflags);
}
partial class jsonᴛstructFields {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reindex(this ref structFields sf) => json_package.reindex⁔(ref sf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<structField>> lookupByFoldedName(this ref structFields fs, slice<byte> name) => json_package.lookupByFoldedName⁔(ref fs, name);
}
partial class jsonᴛtimeArshaler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool initFormat(this ref timeArshaler a, @string format) => json_package.initFormat⁔(ref a, format);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isNumeric(this ref timeArshaler a) => json_package.isNumeric⁔(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasCustomFormat(this ref timeArshaler a) => json_package.hasCustomFormat⁔(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) appendMarshal(this ref timeArshaler a, slice<byte> b) => json_package.appendMarshal⁔(ref a, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ unmarshal(this ref timeArshaler a, slice<byte> b) => json_package.unmarshal⁔(ref a, b);
}
partial class jsonᴛtypedArshalers {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Func<ж<Coder>, addressableValue, ж<jsonopts.Struct>, error>, bool) lookup<Coder>(this ж<typedArshalers<Coder>> Ꮡa, Func<ж<Coder>, addressableValue, ж<jsonopts.Struct>, error> fnc, reflect.Type t) => json_package.lookup⁔<Coder>(Ꮡa, fnc, t);
}
partial class jsonᴛuintSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool has(this ref uintSet s, nuint i) => json_package.has⁔(ref s, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool insert(this ref uintSet s, nuint i) => json_package.insert⁔(ref s, i);
}
partial class jsonᴛuintSet64 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool has(this uintSet64 s, nuint i) => json_package.has⁔(s, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void set(this ref uintSet64 s, nuint i) => json_package.set⁔(ref s, i);
}
partial class jsonᴛunmarshalersOption {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void JSONOptions(this ref unmarshalersOption _Δp0, @internal.NotForPublicUse _Δp1) => json_package.JSONOptions⁔(ref _Δp0, _Δp1);
}
// </MethodForwarders>
