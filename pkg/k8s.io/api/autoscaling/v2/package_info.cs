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
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.api.autoscaling.v2_package;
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
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<HorizontalPodAutoscaler, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<HorizontalPodAutoscalerList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ContainerResourceMetricSource))]
[assembly: GoFieldAccess(typeof(ContainerResourceMetricStatus))]
[assembly: GoFieldAccess(typeof(ExternalMetricSource))]
[assembly: GoFieldAccess(typeof(ExternalMetricStatus))]
[assembly: GoFieldAccess(typeof(HPAScalingRules))]
[assembly: GoFieldAccess(typeof(HorizontalPodAutoscaler))]
[assembly: GoFieldAccess(typeof(HorizontalPodAutoscalerBehavior))]
[assembly: GoFieldAccess(typeof(HorizontalPodAutoscalerCondition))]
[assembly: GoFieldAccess(typeof(HorizontalPodAutoscalerList))]
[assembly: GoFieldAccess(typeof(HorizontalPodAutoscalerSpec))]
[assembly: GoFieldAccess(typeof(HorizontalPodAutoscalerStatus))]
[assembly: GoFieldAccess(typeof(MetricIdentifier))]
[assembly: GoFieldAccess(typeof(MetricSpec))]
[assembly: GoFieldAccess(typeof(MetricStatus))]
[assembly: GoFieldAccess(typeof(MetricTarget))]
[assembly: GoFieldAccess(typeof(MetricValueStatus))]
[assembly: GoFieldAccess(typeof(ObjectMetricSource))]
[assembly: GoFieldAccess(typeof(ObjectMetricStatus))]
[assembly: GoFieldAccess(typeof(PodsMetricSource))]
[assembly: GoFieldAccess(typeof(PodsMetricStatus))]
[assembly: GoFieldAccess(typeof(ResourceMetricSource))]
[assembly: GoFieldAccess(typeof(ResourceMetricStatus))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/autoscaling/v2/generated.pb.go", "generated.pb.cs", "AB9IlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKUgpSCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKClIKUgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgpSCgoKCgpSClIKmgoKCgoKUprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSmsoKCgoKUpoKCpqKCgoKCgoKClIKCgoKCgoKCgoKCgoKUgpSCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKClIKUgqaCgoKCgoKUgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgoKClIKUgqaCgoKCgoKCgoKClIKUgpSCgoKUpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKUgpSClIKCgoKUgpSClIKCgoKUgpSClIKCgoKUgpSClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKUgpSClIKCgoKUgpSClIKCgoKUgpSClIKCgoKUgpSClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgpSCgoKClIKUgpSCgoKClIKUgpSCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKUgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgpSClIKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKCgqaCgoKCgoKUgpSygpSCgoKCgoKCgqaygpSCgoKCgoKCgqaygpSCgoKCgoKCgqaigpSCgoKCgoKmooKUgoKCgoKCprKClIKCgoKCgqaygpSCgoKClIKygqaClIKClKaigpSCgoKCgoKCgqaygpSCgoKClIKClKaygpSCgoKCgoKCgoKCgoKClKaygpSCgoKCgrKCpqaygpSCgoKCgpSCgrKCpoKClKaygpSCgoKUgoKUgoKCsoKmgrKCpqaygpSCgoKCgoKUprKClIKCgoKCgpSCgpSCgpSCgpSCgpSmsoKUgoKCgoKClIKClIKClIKClIKClKaygpSCgoKCgoKUgoKUgpSmsoKUgoKCgpSCgpSClKaigpSCgoKCgoKCgqaigpSCgoKCgoKCgqaigpSCgoKCgoKmooKUgoKCgoKCprKClIKCgoKCgqaygpSCgoKCgoKmgpSClKKClNyUooKU3JSigpTclIKClMqUgoKUypSigpTclKKClIKylILulKKClNyUooKUypSigpQACBKUooKUgrKUgsqUooKUgrKUggAHEJSigpSCspSCgrKUggAIEpSigpTKlKKClAAIEpSigpQACBKUooKU7pSigpTclIKClNyUgoKU3JSCgpTKlIKClMqUooKUypSigpTKlIKCgpSClIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKC2IKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqa0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCprSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgti0goKClIKUgoKCgqaClLS0gpS0tKSClIKmqIKC", "", "", "2006=Sprintf/1/2/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2,Sprintf/2/2/3;2020=Sprintf/1/2/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2,Sprintf/2/2/3;2034=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;2046=String/1/2/1,Replace/1/4/1,Replace/2/4/1,String/2/2/2,Replace/3/4/2,Replace/4/4/2;2057=String/1/2/1,Replace/1/4/1,Replace/2/4/1,String/2/2/2,Replace/3/4/2,Replace/4/4/2;2070=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;2092=valueToStringGenerated/1/2/1,valueToStringGenerated/2/2/3,Sprintf/1/1/4,Replace/1/1/4;2107=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;2121=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;2134=Sprintf/1/5/1,Sprintf/2/5/2,Sprintf/3/5/3,Replace/1/2/3,Replace/2/2/3,Sprintf/4/5/4,Sprintf/5/5/5,valueToStringGenerated/1/1/6;2159=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2180=String/1/2/1,Replace/1/3/1,Replace/2/3/1,valueToStringGenerated/1/1/2,Sprintf/1/1/3,String/2/2/5,Replace/3/3/5;2212=valueToStringGenerated/1/1/1,Sprintf/1/3/2,Replace/1/1/2,Sprintf/2/3/3,Sprintf/3/3/4;2229=Sprintf/1/2/1,Sprintf/2/2/2,Replace/1/1/2;2242=Sprintf/1/1/1,String/1/5/2,Replace/1/5/2,String/2/5/3,Replace/2/5/3,String/3/5/4,Replace/3/5/4,String/4/5/5,Replace/4/5/5,String/5/5/6,Replace/5/5/6;2259=Sprintf/1/1/1,String/1/5/2,Replace/1/5/2,String/2/5/3,Replace/2/5/3,String/3/5/4,Replace/3/5/4,String/4/5/5,Replace/4/5/5,String/5/5/6,Replace/5/5/6;2276=Sprintf/1/3/1,Sprintf/2/3/2,Replace/1/2/2,Sprintf/3/3/3,Replace/2/2/3,valueToStringGenerated/1/1/4;2291=Sprintf/1/2/1,Replace/1/2/1,Sprintf/2/2/2,Replace/2/2/2,valueToStringGenerated/1/1/3;2303=String/1/3/1,Replace/1/6/1,Replace/2/6/1,String/2/3/2,Replace/3/6/2,Replace/4/6/2,String/3/3/3,Replace/5/6/3,Replace/6/6/3;2315=String/1/3/1,Replace/1/6/1,Replace/2/6/1,String/2/3/2,Replace/3/6/2,Replace/4/6/2,String/3/3/3,Replace/5/6/3,Replace/6/6/3;2327=String/1/2/1,Replace/1/4/1,Replace/2/4/1,String/2/2/2,Replace/3/4/2,Replace/4/4/2;2338=String/1/2/1,Replace/1/4/1,Replace/2/4/1,String/2/2/2,Replace/3/4/2,Replace/4/4/2;2351=Sprintf/1/1/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2;2364=Sprintf/1/1/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/autoscaling/v2/register.go", "register.cs", "ABw6poLIkqKYoqiC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/autoscaling/v2/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ87oKm7oKm7oKm3IKm3IKm7oKmAAcQgqbugqbcgqYACRSCptyCpgAIEoKmAAkUgqbcgqYACRSCpgAJFIKmAAcQgqbugqbugqbugqbcgqbcgqbcgqbcgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/autoscaling/v2/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABo8soKCqIKClIKCqLKCgqiCgpSCgqiigqiigpSCgqiygoKCqIKClIKCqLKCgoKogoKUgoKoooKoooKUgoKosoKCgoKUgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCgqiCgpSCgqiCgpSosoKCgoKUgoKClKiCgpSCgqiygoKCgoKUqIKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKClIKCgoKmgoKClKiCgpSCgqiygoKCgpSCgpSCgoKCpoKCgoKmqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgpSCgoKUgoKClIKCgpSCgoKUqIKClIKCqLKCgoKClIKCgpSCgoKUgoKClIKCgpSogoKUgoKosoKCgoKUgoKClIKCgpSogoKUgoKosoKCgoKUgoKClIKCgpSogoKUgoKosoKCgoKogoKUgoKosoKCgoKogoKUgoKosoKCgqiCgpSCgqiygoKCqIKClIKCqLKCgqiCgpSCgqiygoKogoKUgoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/autoscaling/v2/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqII=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/autoscaling/v2/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABQ0gqqC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.autoscaling;

using static global::go.k8s.io.api.autoscaling.v2_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v2", ImportPath = "k8s.io/api/autoscaling/v2")]
public static partial class v2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct ContainerResourceMetricSource {}
    [GoBoxViews] public partial struct ContainerResourceMetricStatus {}
    public partial struct CrossVersionObjectReference {}
    [GoBoxViews] public partial struct ExternalMetricSource {}
    [GoBoxViews] public partial struct ExternalMetricStatus {}
    public partial struct HPAScalingPolicy {}
    public partial struct HPAScalingPolicyType {}
    [GoBoxViews] public partial struct HPAScalingRules {}
    [GoBoxViews] public partial struct HorizontalPodAutoscaler {}
    [GoBoxViews] public partial struct HorizontalPodAutoscalerBehavior {}
    [GoBoxViews] public partial struct HorizontalPodAutoscalerCondition {}
    public partial struct HorizontalPodAutoscalerConditionType {}
    [GoBoxViews] public partial struct HorizontalPodAutoscalerList {}
    [GoBoxViews] public partial struct HorizontalPodAutoscalerSpec {}
    [GoBoxViews] public partial struct HorizontalPodAutoscalerStatus {}
    [GoBoxViews] public partial struct MetricIdentifier {}
    public partial struct MetricSourceType {}
    [GoBoxViews] public partial struct MetricSpec {}
    [GoBoxViews] public partial struct MetricStatus {}
    [GoBoxViews] public partial struct MetricTarget {}
    public partial struct MetricTargetType {}
    [GoBoxViews] public partial struct MetricValueStatus {}
    [GoBoxViews] public partial struct ObjectMetricSource {}
    [GoBoxViews] public partial struct ObjectMetricStatus {}
    [GoBoxViews] public partial struct PodsMetricSource {}
    [GoBoxViews] public partial struct PodsMetricStatus {}
    [GoBoxViews] public partial struct ResourceMetricSource {}
    [GoBoxViews] public partial struct ResourceMetricStatus {}
    public partial struct ScalingPolicySelect {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v2_package.ContainerResourceMetricSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛContainerResourceMetricSource;
[GoMethodHost(typeof(v2_package.ContainerResourceMetricStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛContainerResourceMetricStatus;
[GoMethodHost(typeof(v2_package.CrossVersionObjectReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛCrossVersionObjectReference;
[GoMethodHost(typeof(v2_package.ExternalMetricSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛExternalMetricSource;
[GoMethodHost(typeof(v2_package.ExternalMetricStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛExternalMetricStatus;
[GoMethodHost(typeof(v2_package.HPAScalingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHPAScalingPolicy;
[GoMethodHost(typeof(v2_package.HPAScalingRules)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHPAScalingRules;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscaler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscaler;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerBehavior)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerBehavior;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerCondition;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerList;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerSpec;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerStatus;
[GoMethodHost(typeof(v2_package.MetricIdentifier)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricIdentifier;
[GoMethodHost(typeof(v2_package.MetricSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricSpec;
[GoMethodHost(typeof(v2_package.MetricStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricStatus;
[GoMethodHost(typeof(v2_package.MetricTarget)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricTarget;
[GoMethodHost(typeof(v2_package.MetricValueStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricValueStatus;
[GoMethodHost(typeof(v2_package.ObjectMetricSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛObjectMetricSource;
[GoMethodHost(typeof(v2_package.ObjectMetricStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛObjectMetricStatus;
[GoMethodHost(typeof(v2_package.PodsMetricSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛPodsMetricSource;
[GoMethodHost(typeof(v2_package.PodsMetricStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛPodsMetricStatus;
[GoMethodHost(typeof(v2_package.ResourceMetricSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛResourceMetricSource;
[GoMethodHost(typeof(v2_package.ResourceMetricStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛResourceMetricStatus;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v2ᴛContainerResourceMetricSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ContainerResourceMetricSource m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ContainerResourceMetricSource> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ContainerResourceMetricSource> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ContainerResourceMetricSource m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ContainerResourceMetricSource> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ContainerResourceMetricSource> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ContainerResourceMetricSource m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ContainerResourceMetricSource _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ContainerResourceMetricSource> Ꮡin, ж<ContainerResourceMetricSource> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResourceMetricSource> DeepCopy(this ж<ContainerResourceMetricSource> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ContainerResourceMetricSource @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛContainerResourceMetricStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ContainerResourceMetricStatus m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ContainerResourceMetricStatus> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ContainerResourceMetricStatus> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ContainerResourceMetricStatus m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ContainerResourceMetricStatus> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ContainerResourceMetricStatus> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ContainerResourceMetricStatus m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ContainerResourceMetricStatus _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ContainerResourceMetricStatus> Ꮡin, ж<ContainerResourceMetricStatus> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResourceMetricStatus> DeepCopy(this ж<ContainerResourceMetricStatus> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ContainerResourceMetricStatus @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛCrossVersionObjectReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CrossVersionObjectReference m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CrossVersionObjectReference> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CrossVersionObjectReference> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CrossVersionObjectReference m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CrossVersionObjectReference> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CrossVersionObjectReference> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CrossVersionObjectReference m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CrossVersionObjectReference _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref CrossVersionObjectReference @in, ж<CrossVersionObjectReference> Ꮡout) => v2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CrossVersionObjectReference> DeepCopy(this ж<CrossVersionObjectReference> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CrossVersionObjectReference @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛExternalMetricSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ExternalMetricSource m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ExternalMetricSource> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ExternalMetricSource> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ExternalMetricSource m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ExternalMetricSource> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExternalMetricSource> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ExternalMetricSource m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ExternalMetricSource _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExternalMetricSource> Ꮡin, ж<ExternalMetricSource> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalMetricSource> DeepCopy(this ж<ExternalMetricSource> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ExternalMetricSource @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛExternalMetricStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ExternalMetricStatus m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ExternalMetricStatus> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ExternalMetricStatus> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ExternalMetricStatus m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ExternalMetricStatus> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExternalMetricStatus> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ExternalMetricStatus m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ExternalMetricStatus _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExternalMetricStatus> Ꮡin, ж<ExternalMetricStatus> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalMetricStatus> DeepCopy(this ж<ExternalMetricStatus> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ExternalMetricStatus @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛHPAScalingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HPAScalingPolicy m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HPAScalingPolicy> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HPAScalingPolicy> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref HPAScalingPolicy m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HPAScalingPolicy> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HPAScalingPolicy> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HPAScalingPolicy m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HPAScalingPolicy _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref HPAScalingPolicy @in, ж<HPAScalingPolicy> Ꮡout) => v2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingPolicy> DeepCopy(this ж<HPAScalingPolicy> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HPAScalingPolicy @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛHPAScalingRules {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HPAScalingRules m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HPAScalingRules> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HPAScalingRules> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref HPAScalingRules m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HPAScalingRules> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HPAScalingRules> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HPAScalingRules m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HPAScalingRules _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HPAScalingRules> Ꮡin, ж<HPAScalingRules> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingRules> DeepCopy(this ж<HPAScalingRules> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HPAScalingRules @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛHorizontalPodAutoscaler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HorizontalPodAutoscaler m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HorizontalPodAutoscaler> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HorizontalPodAutoscaler> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<HorizontalPodAutoscaler> Ꮡm, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HorizontalPodAutoscaler> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HorizontalPodAutoscaler> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HorizontalPodAutoscaler m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HorizontalPodAutoscaler _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HorizontalPodAutoscaler> Ꮡin, ж<HorizontalPodAutoscaler> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscaler> DeepCopy(this ж<HorizontalPodAutoscaler> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<HorizontalPodAutoscaler> Ꮡin) => v2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HorizontalPodAutoscaler @in) => v2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref HorizontalPodAutoscaler @in) => v2_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v2ᴛHorizontalPodAutoscalerBehavior {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HorizontalPodAutoscalerBehavior m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HorizontalPodAutoscalerBehavior> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HorizontalPodAutoscalerBehavior> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref HorizontalPodAutoscalerBehavior m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HorizontalPodAutoscalerBehavior> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HorizontalPodAutoscalerBehavior> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HorizontalPodAutoscalerBehavior m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HorizontalPodAutoscalerBehavior _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HorizontalPodAutoscalerBehavior> Ꮡin, ж<HorizontalPodAutoscalerBehavior> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerBehavior> DeepCopy(this ж<HorizontalPodAutoscalerBehavior> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HorizontalPodAutoscalerBehavior @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛHorizontalPodAutoscalerCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HorizontalPodAutoscalerCondition m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HorizontalPodAutoscalerCondition> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HorizontalPodAutoscalerCondition> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<HorizontalPodAutoscalerCondition> Ꮡm, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HorizontalPodAutoscalerCondition> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HorizontalPodAutoscalerCondition> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HorizontalPodAutoscalerCondition m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HorizontalPodAutoscalerCondition _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HorizontalPodAutoscalerCondition> Ꮡin, ж<HorizontalPodAutoscalerCondition> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerCondition> DeepCopy(this ж<HorizontalPodAutoscalerCondition> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HorizontalPodAutoscalerCondition @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛHorizontalPodAutoscalerList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HorizontalPodAutoscalerList m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HorizontalPodAutoscalerList> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HorizontalPodAutoscalerList> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref HorizontalPodAutoscalerList m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HorizontalPodAutoscalerList> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HorizontalPodAutoscalerList> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HorizontalPodAutoscalerList m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HorizontalPodAutoscalerList _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HorizontalPodAutoscalerList> Ꮡin, ж<HorizontalPodAutoscalerList> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerList> DeepCopy(this ж<HorizontalPodAutoscalerList> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<HorizontalPodAutoscalerList> Ꮡin) => v2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HorizontalPodAutoscalerList @in) => v2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref HorizontalPodAutoscalerList @in) => v2_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v2ᴛHorizontalPodAutoscalerSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HorizontalPodAutoscalerSpec m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HorizontalPodAutoscalerSpec> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HorizontalPodAutoscalerSpec> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref HorizontalPodAutoscalerSpec m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HorizontalPodAutoscalerSpec> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HorizontalPodAutoscalerSpec> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HorizontalPodAutoscalerSpec m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HorizontalPodAutoscalerSpec _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HorizontalPodAutoscalerSpec> Ꮡin, ж<HorizontalPodAutoscalerSpec> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpec> DeepCopy(this ж<HorizontalPodAutoscalerSpec> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HorizontalPodAutoscalerSpec @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛHorizontalPodAutoscalerStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HorizontalPodAutoscalerStatus m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HorizontalPodAutoscalerStatus> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HorizontalPodAutoscalerStatus> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref HorizontalPodAutoscalerStatus m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HorizontalPodAutoscalerStatus> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HorizontalPodAutoscalerStatus> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HorizontalPodAutoscalerStatus m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HorizontalPodAutoscalerStatus _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HorizontalPodAutoscalerStatus> Ꮡin, ж<HorizontalPodAutoscalerStatus> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatus> DeepCopy(this ж<HorizontalPodAutoscalerStatus> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HorizontalPodAutoscalerStatus @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛMetricIdentifier {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MetricIdentifier m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MetricIdentifier> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MetricIdentifier> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MetricIdentifier m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MetricIdentifier> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MetricIdentifier> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MetricIdentifier m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MetricIdentifier _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MetricIdentifier> Ꮡin, ж<MetricIdentifier> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricIdentifier> DeepCopy(this ж<MetricIdentifier> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MetricIdentifier @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛMetricSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MetricSpec m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MetricSpec> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MetricSpec> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MetricSpec m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MetricSpec> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MetricSpec> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MetricSpec m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MetricSpec _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MetricSpec> Ꮡin, ж<MetricSpec> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricSpec> DeepCopy(this ж<MetricSpec> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MetricSpec @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛMetricStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MetricStatus m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MetricStatus> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MetricStatus> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MetricStatus m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MetricStatus> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MetricStatus> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MetricStatus m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MetricStatus _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MetricStatus> Ꮡin, ж<MetricStatus> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricStatus> DeepCopy(this ж<MetricStatus> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MetricStatus @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛMetricTarget {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MetricTarget m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MetricTarget> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MetricTarget> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MetricTarget m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MetricTarget> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MetricTarget> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MetricTarget m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MetricTarget _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MetricTarget> Ꮡin, ж<MetricTarget> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricTarget> DeepCopy(this ж<MetricTarget> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MetricTarget @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛMetricValueStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MetricValueStatus m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MetricValueStatus> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MetricValueStatus> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MetricValueStatus m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MetricValueStatus> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MetricValueStatus> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MetricValueStatus m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MetricValueStatus _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MetricValueStatus> Ꮡin, ж<MetricValueStatus> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricValueStatus> DeepCopy(this ж<MetricValueStatus> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MetricValueStatus @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛObjectMetricSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ObjectMetricSource m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ObjectMetricSource> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ObjectMetricSource> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ObjectMetricSource m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ObjectMetricSource> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ObjectMetricSource> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ObjectMetricSource m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ObjectMetricSource _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ObjectMetricSource> Ꮡin, ж<ObjectMetricSource> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetricSource> DeepCopy(this ж<ObjectMetricSource> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ObjectMetricSource @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛObjectMetricStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ObjectMetricStatus m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ObjectMetricStatus> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ObjectMetricStatus> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ObjectMetricStatus m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ObjectMetricStatus> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ObjectMetricStatus> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ObjectMetricStatus m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ObjectMetricStatus _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ObjectMetricStatus> Ꮡin, ж<ObjectMetricStatus> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetricStatus> DeepCopy(this ж<ObjectMetricStatus> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ObjectMetricStatus @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛPodsMetricSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodsMetricSource m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodsMetricSource> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodsMetricSource> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodsMetricSource m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodsMetricSource> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodsMetricSource> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodsMetricSource m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodsMetricSource _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodsMetricSource> Ꮡin, ж<PodsMetricSource> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodsMetricSource> DeepCopy(this ж<PodsMetricSource> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodsMetricSource @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛPodsMetricStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodsMetricStatus m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodsMetricStatus> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodsMetricStatus> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodsMetricStatus m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodsMetricStatus> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodsMetricStatus> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodsMetricStatus m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodsMetricStatus _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodsMetricStatus> Ꮡin, ж<PodsMetricStatus> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodsMetricStatus> DeepCopy(this ж<PodsMetricStatus> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodsMetricStatus @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛResourceMetricSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceMetricSource m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceMetricSource> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceMetricSource> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceMetricSource m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceMetricSource> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceMetricSource> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceMetricSource m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceMetricSource _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceMetricSource> Ꮡin, ж<ResourceMetricSource> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceMetricSource> DeepCopy(this ж<ResourceMetricSource> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceMetricSource @in) => v2_package.OpenAPIModelName⁔(@in);
}
partial class v2ᴛResourceMetricStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceMetricStatus m) => v2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceMetricStatus> Ꮡm) => v2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceMetricStatus> Ꮡm, slice<byte> dAtA) => v2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceMetricStatus m, slice<byte> dAtA) => v2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceMetricStatus> Ꮡm) => v2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceMetricStatus> Ꮡthis) => v2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceMetricStatus m, slice<byte> dAtA) => v2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceMetricStatus _) => v2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceMetricStatus> Ꮡin, ж<ResourceMetricStatus> Ꮡout) => v2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceMetricStatus> DeepCopy(this ж<ResourceMetricStatus> Ꮡin) => v2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceMetricStatus @in) => v2_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
