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
using jsontext = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;
using openapi_v2 = go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.kube_openapi.pkg.validation.spec_package;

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
[assembly: GoDynamicTypeLift("696e746572666163657b476574417574686f72697a6174696f6e55726c282920737472696e677d", "FromGnostic_typeᴛ3")]
[assembly: GoDynamicTypeLift("696e746572666163657b476574466c6f77282920737472696e677d", "FromGnostic_typeᴛ2")]
[assembly: GoDynamicTypeLift("696e746572666163657b476574496e282920737472696e677d", "FromGnostic_typeᴛ1")]
[assembly: GoDynamicTypeLift("696e746572666163657b4765744e616d65282920737472696e677d", "FromGnostic_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b47657453636f7065732829202a6769746875622e636f6d2f676f6f676c652f676e6f737469632d6d6f64656c732f6f70656e61706976322e4f617574683253636f7065737d", "FromGnostic_typeᴛ5")]
[assembly: GoDynamicTypeLift("696e746572666163657b476574546f6b656e55726c282920737472696e677d", "FromGnostic_typeᴛ4")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.ApiKeySecurity, GnosticCommonSecurityDefinition>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.BasicAuthenticationSecurity, GnosticCommonSecurityDefinition>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.BodyParameter, GnosticCommonParamProps>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.FormDataParameterSubSchema, GnosticCommonParamProps>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.FormDataParameterSubSchema, GnosticCommonValidations>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.FormDataParameterSubSchema, GnosticSimpleSchema>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Header, GnosticCommonValidations>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Header, GnosticSimpleSchema>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.HeaderParameterSubSchema, GnosticCommonParamProps>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.HeaderParameterSubSchema, GnosticCommonValidations>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.HeaderParameterSubSchema, GnosticSimpleSchema>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2AccessCodeSecurity, GnosticCommonSecurityDefinition>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2ApplicationSecurity, GnosticCommonSecurityDefinition>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2ImplicitSecurity, GnosticCommonSecurityDefinition>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2PasswordSecurity, GnosticCommonSecurityDefinition>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.PathParameterSubSchema, GnosticCommonParamProps>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.PathParameterSubSchema, GnosticCommonValidations>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.PathParameterSubSchema, GnosticSimpleSchema>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.PrimitivesItems, GnosticCommonValidations>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.PrimitivesItems, GnosticSimpleSchema>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.QueryParameterSubSchema, GnosticCommonParamProps>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.QueryParameterSubSchema, GnosticCommonValidations>(Pointer = true)]
[assembly: GoImplement<go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.QueryParameterSubSchema, GnosticSimpleSchema>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
[assembly: GoImplicitConv<CommonValidations, commonValidationsOmitZero>]
[assembly: GoImplicitConv<OperationProps, operationPropsOmitZero>]
[assembly: GoImplicitConv<ParamProps, paramPropsOmitZero>]
[assembly: GoImplicitConv<ResponseProps, responsePropsOmitZero>]
[assembly: GoImplicitConv<SchemaProps, schemaPropsOmitZero>]
[assembly: GoImplicitConv<SimpleSchema, simpleSchemaOmitZero>]
[assembly: GoImplicitConv<SwaggerSchemaProps, swaggerSchemaPropsOmitZero>]
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ExternalDocumentation))]
[assembly: GoFieldAccess(typeof(Header))]
[assembly: GoFieldAccess(typeof(Info))]
[assembly: GoFieldAccess(typeof(Items))]
[assembly: GoFieldAccess(typeof(Operation))]
[assembly: GoFieldAccess(typeof(Parameter))]
[assembly: GoFieldAccess(typeof(PathItem))]
[assembly: GoFieldAccess(typeof(Ref))]
[assembly: GoFieldAccess(typeof(Refable))]
[assembly: GoFieldAccess(typeof(Response))]
[assembly: GoFieldAccess(typeof(Responses))]
[assembly: GoFieldAccess(typeof(Schema))]
[assembly: GoFieldAccess(typeof(SchemaOrArray))]
[assembly: GoFieldAccess(typeof(SchemaOrBool))]
[assembly: GoFieldAccess(typeof(SchemaOrStringArray))]
[assembly: GoFieldAccess(typeof(SecurityScheme))]
[assembly: GoFieldAccess(typeof(Swagger))]
[assembly: GoFieldAccess(typeof(Tag))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.ApiKeySecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.BasicAuthenticationSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Definitions))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Examples))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.FileSchema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Headers))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.JsonReference))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedAny))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedHeader))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedParameter))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedPathItem))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedResponse))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedResponseValue))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedSchema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedSecurityDefinitionsItem))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedString))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NamedStringArray))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NonBodyParameter))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NonBodyParameter_FormDataParameterSubSchema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NonBodyParameter_HeaderParameterSubSchema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NonBodyParameter_PathParameterSubSchema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.NonBodyParameter_QueryParameterSubSchema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2AccessCodeSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2ApplicationSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2ImplicitSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2PasswordSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Oauth2Scopes))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.ParameterDefinitions))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Parameter_BodyParameter))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Properties))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.ResponseDefinitions))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.Schema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SchemaItem_FileSchema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SchemaItem_Schema))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SecurityDefinitionsItem_ApiKeySecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SecurityDefinitionsItem_BasicAuthenticationSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SecurityDefinitionsItem_Oauth2AccessCodeSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SecurityDefinitionsItem_Oauth2ApplicationSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SecurityDefinitionsItem_Oauth2ImplicitSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SecurityDefinitionsItem_Oauth2PasswordSecurity))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.openapiv2.openapi_v2_package.SecurityRequirement))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/gnostic.go", "gnostic.cs", "ACxWgoKmgoKmlIKCppSCgqaCgqaUgoKmgoKmlIKCppSCgoKCpoKClMoAChaCgqaCgpSCgoKCuIKCgoKUuKaigqaAgraAgraAgramgoKmgoKCpoKCpoKClKamgqaCgqaCgqa4AAImsoKCpoKmgoKCpqaygqaYgoKClIKCgoKCuIKUgoKCgoK4goKCgpSCgoKClLqChoKClIKCgoKmuIKYgoKUgoKCgqa4goKCuIKCgoKmgoKCgpSClNyCgoKCgoKCgsqCgoKCgriqsoKCpoKmgoKCpqaygqaUgoKUgpSCgoK4goKCgoK4gqaygqaUgpiCpqaygqaUgoKYgqaqsoKmlIKCgoKmgoKCgqa4gpSmsoKUlIKCgqaCpoKUprKClIKCgoKCgriCgoKCgriCgoKCgriCgoKCgriCgoKCgriCgoKCgriCgoKCgriCgoKCgoKCgsqmsoKmlIKmgoKCpqaygqaUgoKCgoKUgoKCgoK4gpSCgoKCpoKCgoKmgpTcgoKCgoKCgoLKgoKCgoK4qrKClIKCpoKCgqamsoKCgqaCgoKUgoKCgoKUipSCpoKCgoKUuKaygpSWgqaCgoKmpqKCgpSClIKCgqamsoKUgpSCgoKCgriCgoKCpoKCpriCgoKCgoKCpoKClMqqooKmgqaCpoKmgqamooKqgqqygpSClICCgoK2gqakpICCgoK2gqaCpoKmpICCgoK2gqaCpoKmpICCgoK2gqaCpoKmpICCgoK2gqaCpoKmtNYAEiaigoKCgpSCpoKCgpKCgsqqooKmgoKUgpSCgoKmqsKClJSCqIKCgoKCgoKCuIKCuoKUgoIAASSCgr6CpoKmgpSCpoKmlIKmgpSUgqaCgqaCgpSmgqaCppSCgoKCpoKCgoKUpoKCuIKCpoKCgoK4goKCgpSCgoKCpriCgoKkgpSSgoLKpsKClJSUlIKmgoKCgoKUgoKCgoK4goK4goLalICCgoLmpqqCgoKUgoKUpgAfEIKClIKmgqaCpoKmgqaGgoKCgoKmyqaigqaUgIKkgIKkpICCpICCpKSAgqSAgqSkgIKkgIKkpICCpICCpKSAgqSAgqS0vLKCppSCgoKmgpSmsoKUgoKUgoKCgoK4qrKClIKCloKm")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/header.go", "header.cs", "ACpcgoKUgoKUgoKUgoKUgoKUAAkGgoyCgoKCqIKCpoCCpICCpICCpAAJBoKegqaCgoKU")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/info.go", "info.cs", "ACA+goKogoKClKiCgoKUqIKCgoKUgoKCgpSUlKyGgoKClIKCpqaigoKClIKmAAYSgoKUgpSogoKCgoKmqIKCgpSCgoKClKYAEC6CgpSCgpSCgpT2goiCgqiCgqaClPaCiIKUgoI=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/items.go", "items.cs", "AFjEAaKCpoKAgqSCgIKkgoCCpIKAgqSCgoKCAAgGooqAgqSAgraCgoKogoKUgoKUgoKUgoKUgoKUAAkGgoyCgoKC")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/operation.go", "operation.cs", "AEeIAaKEAAQQAAokgoKmgpQACQaCioKUgoKogoKUgoKUgoKUgvaCiIKC")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/parameter.go", "parameter.cs", "ADe2AYKCpoCCpICCpICCpICCpAAJBqKMgIKkgIKkgoKCgqiCgpSCgpSCgpSCgpSCgpSCgpQACgaCjoKCgoKC")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/path_item.go", "path_item.cs", "AC5mgoKmgIKkgIKk9qKagIKkgIKkgpSogoKUgoKUgoKUgoKUggAIBoKKgoKC")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/paths.go", "paths.cs", "ACRQooKmgoCCpIKCgpSCgpSUgoKUgoKUpqaCgoKUgoKkpIKCgqaCpqSCgqaClLSCgqaClLSCggAICsqCgpSCgqaCgoKmgoKUgqaCgoKCpoKCpg==")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/ref.go", "ref.cs", "AB88gqiCAAYSgoKmgoKqgoKClKqCgoKUqoKogoKCgpSUgqiCgoKUpoI=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/response.go", "response.cs", "ADFqgoKmgIKkgIKkgIK29qKagIK2gIKkgpSogoKUgoKUgoKUgoKUAAgGgoqCgoKogqiCgoI=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/responses.go", "responses.cs", "ACVgooKmgIKkgIKkgpSogoKUgoKUgoKUggAJBoKKgoKCpoKUggAHGIKCgpSClKiigpSCgIKkgIKCgpSCpISCgpSCgpSmpqKCgpSCgqSkgoKClIKUpIKCpoKUtIKCpoK0goKCpoKUAAgK")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/schema.go", "schema.cs", "ACU8gqiWgqiCqIKogqiCqIKogqiCqIKogqiCqILKgqiCqIKClKiigoLOgoKUgqiCgoKUpoKClIKCgoKmpgBo5AGigqiigqiigqiigqiigpSCqLKCqLKCqLKCqKKCgqiigoKUqKKCqLKCgqiigqiygqiygqiygqiygqiigqiygqiygoKosoKCqLKCqLKCqLKCqKKCqKKCqLKCqKKCqKKCqKKCqKKCrqKCgqaClIKCqIKClIKClIKClIKClIKClIKClIKCgoKUlAAMBoIAABCCgoKmgpSCgoKC+KKCpoiAgrbKgoCCtoKUgoKCpoKCgoKUgpSClKaUAAgGooqAgraAgraAgraClIKUgqaCgoKC")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/security_scheme.go", "security_scheme.cs", "AC1igoKUgoKUgoKU9oKIgoKogoKU9oKIgpSCgg==")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/swagger.go", "swagger.cs", "ACNMgoKUgoKUgoKU+IKIgoKoooKUgoCCpICCpIL2iJqClIKCABxKgpaCgpSCpoKUqIKCpoKUqKKCpoKCgoKUgpSUgqaipIKClIKkgoKUpAAJFoKClIKUgpSogoKUgpSoooKmgoKUgoKCgpSUgoKmgqaClKSkggAKLoKCgqaoooKmgoKmgoKClIKmgoCCpIKUlIK0uKKkgqSCpoKkyoKClAAHFoKClKiCgpSogoKUgpSogoKUqKKCpoKCgpSCgoKUlIKCpoKmgpSkpII=")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/validation/spec/tag.go", "tag.cs", "AChYgoKUgoKUgoKU9oKIgoKogoKmgpT2goiClIKC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.kube_openapi.pkg.validation;

using static global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using jsontext = global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package;
using openapi_v2 = global::go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using ꓸꓸꓸSchema = variadic<spec_package.Schema>;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("spec", ImportPath = "k8s.io/kube-openapi/pkg/validation/spec")]
public static partial class spec_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface FromGnostic_type {}
    internal partial interface FromGnostic_typeᴛ1 {}
    internal partial interface FromGnostic_typeᴛ2 {}
    internal partial interface FromGnostic_typeᴛ3 {}
    internal partial interface FromGnostic_typeᴛ4 {}
    internal partial interface FromGnostic_typeᴛ5 {}
    [GoLocalName("ArbitraryKeys")] internal partial struct MarshalJSONTo_ArbitraryKeys {}
    [GoLocalName("ArbitraryKeys")] internal partial struct MarshalJSONTo_ArbitraryKeysᴛ1 {}
    internal partial struct MarshalJSONTo_x {}
    internal partial struct MarshalJSONTo_xᴛ1 {}
    internal partial struct MarshalJSONTo_xᴛ10 {}
    internal partial struct MarshalJSONTo_xᴛ11 {}
    internal partial struct MarshalJSONTo_xᴛ2 {}
    internal partial struct MarshalJSONTo_xᴛ3 {}
    internal partial struct MarshalJSONTo_xᴛ4 {}
    internal partial struct MarshalJSONTo_xᴛ5 {}
    internal partial struct MarshalJSONTo_xᴛ6 {}
    internal partial struct MarshalJSONTo_xᴛ7 {}
    internal partial struct MarshalJSONTo_xᴛ8 {}
    internal partial struct MarshalJSONTo_xᴛ9 {}
    [GoLocalName("Alias")] internal partial struct MarshalJSON_Alias {}
    internal partial struct MarshalJSON_type {}
    internal partial struct MarshalJSON_typeᴛ1 {}
    [GoLocalName("OperationPropsNoMethods")] internal partial struct UnmarshalJSONFrom_OperationPropsNoMethods {}
    internal partial struct UnmarshalJSONFrom_x {}
    internal partial struct UnmarshalJSONFrom_xᴛ1 {}
    internal partial struct UnmarshalJSONFrom_xᴛ10 {}
    internal partial struct UnmarshalJSONFrom_xᴛ2 {}
    internal partial struct UnmarshalJSONFrom_xᴛ3 {}
    internal partial struct UnmarshalJSONFrom_xᴛ4 {}
    internal partial struct UnmarshalJSONFrom_xᴛ5 {}
    internal partial struct UnmarshalJSONFrom_xᴛ6 {}
    [GoBoxViews] internal partial struct UnmarshalJSONFrom_xᴛ7 {}
    internal partial struct UnmarshalJSONFrom_xᴛ8 {}
    internal partial struct UnmarshalJSONFrom_xᴛ9 {}
    internal partial struct UnmarshalJSON_props {}
    internal partial struct commonValidationsOmitZero {}
    internal partial struct operationPropsOmitZero {}
    internal partial struct paramPropsOmitZero {}
    internal partial struct responsePropsOmitZero {}
    internal partial struct schemaPropsOmitZero {}
    internal partial struct simpleSchemaOmitZero {}
    internal partial struct swaggerSchemaPropsOmitZero {}
    public partial interface GnosticCommonParamProps {}
    public partial interface GnosticCommonParamPropsBodyParameter {}
    public partial interface GnosticCommonParamPropsFormData {}
    public partial interface GnosticCommonSecurityDefinition {}
    public partial interface GnosticCommonValidations {}
    public partial interface GnosticSimpleSchema {}
    public partial struct CommonValidations {}
    public partial struct ContactInfo {}
    public partial struct Definitions {}
    public partial struct Dependencies {}
    public partial struct Extensions {}
    public partial struct ExternalDocumentation {}
    [GoBoxViews] public partial struct Header {}
    public partial struct HeaderProps {}
    [GoBoxViews] public partial struct Info {}
    public partial struct InfoProps {}
    [GoBoxViews] public partial struct Items {}
    public partial struct License {}
    [GoBoxViews] public partial struct Operation {}
    public partial struct OperationProps {}
    public partial struct ParamProps {}
    [GoBoxViews] public partial struct Parameter {}
    [GoBoxViews] public partial struct PathItem {}
    public partial struct PathItemProps {}
    public partial struct Paths {}
    [GoBoxViews] public partial struct Ref {}
    [GoBoxViews] public partial struct Refable {}
    [GoBoxViews] public partial struct Response {}
    public partial struct ResponseProps {}
    [GoBoxViews] public partial struct Responses {}
    public partial struct ResponsesProps {}
    [GoBoxViews] public partial struct Schema {}
    [GoBoxViews] public partial struct SchemaOrArray {}
    [GoBoxViews] public partial struct SchemaOrBool {}
    [GoBoxViews] public partial struct SchemaOrStringArray {}
    public partial struct SchemaProps {}
    public partial struct SchemaURL {}
    public partial struct SecurityDefinitions {}
    [GoBoxViews] public partial struct SecurityScheme {}
    public partial struct SecuritySchemeProps {}
    public partial struct SimpleSchema {}
    [GoBoxViews] public partial struct StringOrArray {}
    [GoBoxViews] public partial struct Swagger {}
    public partial struct SwaggerProps {}
    public partial struct SwaggerSchemaProps {}
    [GoBoxViews] public partial struct Tag {}
    public partial struct TagProps {}
    public partial struct VendorExtensible {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸjsonreference() => builtin.initPackage(typeof(github.com.go_openapi.jsonreference_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswag() => builtin.initPackage(typeof(github.com.go_openapi.swag_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸopenapiv2() => builtin.initPackage(typeof(github.com.google.gnostic_models.openapiv2.openapi_v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸinternalꓸthird_partyꓸgo_json_experimentꓸjsonꓸjsontext() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.jsontext_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(spec_package.CommonValidations)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛCommonValidations;
[GoMethodHost(typeof(spec_package.ContactInfo)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛContactInfo;
[GoMethodHost(typeof(spec_package.Extensions)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛExtensions;
[GoMethodHost(typeof(spec_package.ExternalDocumentation)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛExternalDocumentation;
[GoMethodHost(typeof(spec_package.Header)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛHeader;
[GoMethodHost(typeof(spec_package.HeaderProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛHeaderProps;
[GoMethodHost(typeof(spec_package.Info)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛInfo;
[GoMethodHost(typeof(spec_package.InfoProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛInfoProps;
[GoMethodHost(typeof(spec_package.Items)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛItems;
[GoMethodHost(typeof(spec_package.License)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛLicense;
[GoMethodHost(typeof(spec_package.Operation)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛOperation;
[GoMethodHost(typeof(spec_package.OperationProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛOperationProps;
[GoMethodHost(typeof(spec_package.ParamProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛParamProps;
[GoMethodHost(typeof(spec_package.Parameter)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛParameter;
[GoMethodHost(typeof(spec_package.PathItem)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛPathItem;
[GoMethodHost(typeof(spec_package.PathItemProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛPathItemProps;
[GoMethodHost(typeof(spec_package.Paths)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛPaths;
[GoMethodHost(typeof(spec_package.Ref)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛRef;
[GoMethodHost(typeof(spec_package.Refable)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛRefable;
[GoMethodHost(typeof(spec_package.Response)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛResponse;
[GoMethodHost(typeof(spec_package.ResponseProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛResponseProps;
[GoMethodHost(typeof(spec_package.Responses)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛResponses;
[GoMethodHost(typeof(spec_package.ResponsesProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛResponsesProps;
[GoMethodHost(typeof(spec_package.Schema)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSchema;
[GoMethodHost(typeof(spec_package.SchemaOrArray)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSchemaOrArray;
[GoMethodHost(typeof(spec_package.SchemaOrBool)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSchemaOrBool;
[GoMethodHost(typeof(spec_package.SchemaOrStringArray)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSchemaOrStringArray;
[GoMethodHost(typeof(spec_package.SchemaURL)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSchemaURL;
[GoMethodHost(typeof(spec_package.SecurityDefinitions)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSecurityDefinitions;
[GoMethodHost(typeof(spec_package.SecurityScheme)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSecurityScheme;
[GoMethodHost(typeof(spec_package.SecuritySchemeProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSecuritySchemeProps;
[GoMethodHost(typeof(spec_package.SimpleSchema)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSimpleSchema;
[GoMethodHost(typeof(spec_package.StringOrArray)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛStringOrArray;
[GoMethodHost(typeof(spec_package.Swagger)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSwagger;
[GoMethodHost(typeof(spec_package.SwaggerProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛSwaggerProps;
[GoMethodHost(typeof(spec_package.Tag)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛTag;
[GoMethodHost(typeof(spec_package.TagProps)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛTagProps;
[GoMethodHost(typeof(spec_package.VendorExtensible)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class specᴛVendorExtensible;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class specᴛCommonValidations {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this ref CommonValidations k, GnosticCommonValidations g) => spec_package.FromGnostic⁔(ref k, g);
}
partial class specᴛContactInfo {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref ContactInfo k, ж<openapi_v2.Contact> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛExtensions {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void Add(this Extensions e, @string key, any value) => spec_package.Add⁔(e, key, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (@string, bool) GetString(this Extensions e, @string key) => spec_package.GetString⁔(e, key);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool, bool) GetBool(this Extensions e, @string key) => spec_package.GetBool⁔(e, key);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<@string>, bool) GetStringSlice(this Extensions e, @string key) => spec_package.GetStringSlice⁔(e, key);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error GetObject(this Extensions e, @string key, any @out) => spec_package.GetObject⁔(e, key, @out);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static map<@string, any> /*extra*/ sanitizeWithExtra(this Extensions e) => spec_package.sanitizeWithExtra⁔(e);
}
partial class specᴛExternalDocumentation {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref ExternalDocumentation k, ж<openapi_v2.ExternalDocs> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛHeader {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error /*err*/ FromGnostic(this ref Header k, ж<openapi_v2.Header> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Header h) => spec_package.MarshalJSON⁔(h);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Header h, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(h, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Header> Ꮡh, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡh, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Header h, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(ref h, Ꮡdec);
}
partial class specᴛHeaderProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this ref HeaderProps k, ж<openapi_v2.Header> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛInfo {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref Info k, ж<openapi_v2.Info> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Info i) => spec_package.MarshalJSON⁔(i);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Info i, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(i, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Info> Ꮡi, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡi, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Info i, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(ref i, Ꮡdec);
}
partial class specᴛInfoProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref InfoProps k, ж<openapi_v2.Info> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛItems {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this ref Items k, ж<openapi_v2.PrimitivesItems> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Items> Ꮡi, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡi, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Items> Ꮡi, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡi, Ꮡdec);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Items i) => spec_package.MarshalJSON⁔(i);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Items i, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(i, Ꮡenc);
}
partial class specᴛLicense {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref License k, ж<openapi_v2.License> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛOperation {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref Operation k, ж<openapi_v2.Operation> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Operation> Ꮡo, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡo, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Operation o, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(ref o, Ꮡdec);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Operation o) => spec_package.MarshalJSON⁔(o);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Operation o, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(o, Ꮡenc);
}
partial class specᴛOperationProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref OperationProps k, ж<openapi_v2.Operation> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this OperationProps opʗp) => spec_package.MarshalJSON⁔(opʗp);
}
partial class specᴛParamProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (bool ok, error err) FromGnostic(this ref ParamProps k, GnosticCommonParamProps g) => spec_package.FromGnostic⁔(ref k, g);
}
partial class specᴛParameter {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref Parameter k, ж<openapi_v2.Parameter> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnosticParametersItem(this ref Parameter k, ж<openapi_v2.ParametersItem> Ꮡg) => spec_package.FromGnosticParametersItem⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Parameter> Ꮡp, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡp, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Parameter> Ꮡp, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡp, Ꮡdec);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Parameter p) => spec_package.MarshalJSON⁔(p);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Parameter p, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(p, Ꮡenc);
}
partial class specᴛPathItem {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref PathItem k, ж<openapi_v2.PathItem> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<PathItem> Ꮡp, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡp, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<PathItem> Ꮡp, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡp, Ꮡdec);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this PathItem p) => spec_package.MarshalJSON⁔(p);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this PathItem p, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(p, Ꮡenc);
}
partial class specᴛPathItemProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref PathItemProps k, ж<openapi_v2.PathItem> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛPaths {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref Paths k, ж<openapi_v2.Paths> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Paths> Ꮡp, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡp, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Paths p, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(ref p, Ꮡdec);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Paths p) => spec_package.MarshalJSON⁔(p);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Paths p, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(p, Ꮡenc);
}
partial class specᴛRef {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this ref Ref k, @string g) => spec_package.FromGnostic⁔(ref k, g);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string RemoteURI(this ref Ref r) => spec_package.RemoteURI⁔(ref r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (ж<Ref>, error) Inherits(this ref Ref r, Ref child) => spec_package.Inherits⁔(ref r, child);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Ref r) => spec_package.MarshalJSON⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Ref> Ꮡr, slice<byte> d) => spec_package.UnmarshalJSON⁔(Ꮡr, d);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static error fromMap(this ж<Ref> Ꮡr, map<@string, any> v) => spec_package.fromMap⁔(Ꮡr, v);
}
partial class specᴛRefable {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this ref Refable k, @string g) => spec_package.FromGnostic⁔(ref k, g);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Refable r) => spec_package.MarshalJSON⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Refable> Ꮡr, slice<byte> d) => spec_package.UnmarshalJSON⁔(Ꮡr, d);
}
partial class specᴛResponse {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref Response k, ж<openapi_v2.Response> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnosticResponseValue(this ref Response k, ж<openapi_v2.ResponseValue> Ꮡg) => spec_package.FromGnosticResponseValue⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Response> Ꮡr, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡr, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Response> Ꮡr, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡr, Ꮡdec);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Response r) => spec_package.MarshalJSON⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Response r, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(r, Ꮡenc);
}
partial class specᴛResponseProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref ResponseProps k, ж<openapi_v2.Response> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛResponses {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref Responses k, ж<openapi_v2.Responses> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Responses> Ꮡr, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡr, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Responses r) => spec_package.MarshalJSON⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Responses r, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(r, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error /*err*/ UnmarshalJSONFrom(this ref Responses r, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(ref r, Ꮡdec);
}
partial class specᴛResponsesProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref ResponsesProps k, ж<openapi_v2.Responses> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ResponsesProps r) => spec_package.MarshalJSON⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<ResponsesProps> Ꮡr, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡr, data);
}
partial class specᴛSchema {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ж<Schema> Ꮡk, ж<openapi_v2.Schema> Ꮡg) => spec_package.FromGnostic⁔(Ꮡk, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnosticSchemaItem(this ж<Schema> Ꮡk, ж<openapi_v2.SchemaItem> Ꮡg) => spec_package.FromGnosticSchemaItem⁔(Ꮡk, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithID(this ж<Schema> Ꮡs, @string id) => spec_package.WithID⁔(Ꮡs, id);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithTitle(this ж<Schema> Ꮡs, @string title) => spec_package.WithTitle⁔(Ꮡs, title);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithDescription(this ж<Schema> Ꮡs, @string description) => spec_package.WithDescription⁔(Ꮡs, description);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithProperties(this ж<Schema> Ꮡs, map<@string, Schema> schemas) => spec_package.WithProperties⁔(Ꮡs, schemas);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> SetProperty(this ж<Schema> Ꮡs, @string name, Schema schema) => spec_package.SetProperty⁔(Ꮡs, name, schema);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithAllOf(this ж<Schema> Ꮡs, params ꓸꓸꓸSchema schemasʗp) => spec_package.WithAllOf⁔(Ꮡs, schemasʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMaxProperties(this ж<Schema> Ꮡs, int64 maxʗp) => spec_package.WithMaxProperties⁔(Ꮡs, maxʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMinProperties(this ж<Schema> Ꮡs, int64 minʗp) => spec_package.WithMinProperties⁔(Ꮡs, minʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> Typed(this ж<Schema> Ꮡs, @string tpe, @string format) => spec_package.Typed⁔(Ꮡs, tpe, format);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> AddType(this ж<Schema> Ꮡs, @string tpe, @string format) => spec_package.AddType⁔(Ꮡs, tpe, format);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> AsNullable(this ж<Schema> Ꮡs) => spec_package.AsNullable⁔(Ꮡs);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> CollectionOf(this ж<Schema> Ꮡs, Schema itemsʗp) => spec_package.CollectionOf⁔(Ꮡs, itemsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithDefault(this ж<Schema> Ꮡs, any defaultValue) => spec_package.WithDefault⁔(Ꮡs, defaultValue);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithRequired(this ж<Schema> Ꮡs, params ꓸꓸꓸstring itemsʗp) => spec_package.WithRequired⁔(Ꮡs, itemsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> AddRequired(this ж<Schema> Ꮡs, params ꓸꓸꓸstring itemsʗp) => spec_package.AddRequired⁔(Ꮡs, itemsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMaxLength(this ж<Schema> Ꮡs, int64 maxʗp) => spec_package.WithMaxLength⁔(Ꮡs, maxʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMinLength(this ж<Schema> Ꮡs, int64 minʗp) => spec_package.WithMinLength⁔(Ꮡs, minʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithPattern(this ж<Schema> Ꮡs, @string pattern) => spec_package.WithPattern⁔(Ꮡs, pattern);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMultipleOf(this ж<Schema> Ꮡs, float64 numberʗp) => spec_package.WithMultipleOf⁔(Ꮡs, numberʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMaximum(this ж<Schema> Ꮡs, float64 maxʗp, bool exclusive) => spec_package.WithMaximum⁔(Ꮡs, maxʗp, exclusive);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMinimum(this ж<Schema> Ꮡs, float64 minʗp, bool exclusive) => spec_package.WithMinimum⁔(Ꮡs, minʗp, exclusive);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithEnum(this ж<Schema> Ꮡs, params ꓸꓸꓸany valuesʗp) => spec_package.WithEnum⁔(Ꮡs, valuesʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMaxItems(this ж<Schema> Ꮡs, int64 sizeʗp) => spec_package.WithMaxItems⁔(Ꮡs, sizeʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithMinItems(this ж<Schema> Ꮡs, int64 sizeʗp) => spec_package.WithMinItems⁔(Ꮡs, sizeʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> UniqueValues(this ж<Schema> Ꮡs) => spec_package.UniqueValues⁔(Ꮡs);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> AllowDuplicates(this ж<Schema> Ꮡs) => spec_package.AllowDuplicates⁔(Ꮡs);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> AddToAllOf(this ж<Schema> Ꮡs, params ꓸꓸꓸSchema schemasʗp) => spec_package.AddToAllOf⁔(Ꮡs, schemasʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithDiscriminator(this ж<Schema> Ꮡs, @string discriminator) => spec_package.WithDiscriminator⁔(Ꮡs, discriminator);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> AsReadOnly(this ж<Schema> Ꮡs) => spec_package.AsReadOnly⁔(Ꮡs);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> AsWritable(this ж<Schema> Ꮡs) => spec_package.AsWritable⁔(Ꮡs);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithExample(this ж<Schema> Ꮡs, any example) => spec_package.WithExample⁔(Ꮡs, example);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<Schema> WithExternalDocs(this ж<Schema> Ꮡs, @string description, @string url) => spec_package.WithExternalDocs⁔(Ꮡs, description, url);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Schema s) => spec_package.MarshalJSON⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Schema s, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(s, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Schema> Ꮡs, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡs, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<Schema> Ꮡs, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡs, Ꮡdec);
}
partial class specᴛSchemaOrArray {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static nint Len(this SchemaOrArray s) => spec_package.Len⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static bool ContainsType(this ref SchemaOrArray s, @string name) => spec_package.ContainsType⁔(ref s, name);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this SchemaOrArray s) => spec_package.MarshalJSON⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this SchemaOrArray s, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(s, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<SchemaOrArray> Ꮡs, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡs, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<SchemaOrArray> Ꮡs, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡs, Ꮡdec);
}
partial class specᴛSchemaOrBool {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this SchemaOrBool s) => spec_package.MarshalJSON⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this SchemaOrBool s, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(s, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<SchemaOrBool> Ꮡs, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡs, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<SchemaOrBool> Ꮡs, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡs, Ꮡdec);
}
partial class specᴛSchemaOrStringArray {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this SchemaOrStringArray s) => spec_package.MarshalJSON⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this SchemaOrStringArray s, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(s, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<SchemaOrStringArray> Ꮡs, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡs, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<SchemaOrStringArray> Ꮡs, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡs, Ꮡdec);
}
partial class specᴛSchemaURL {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this SchemaURL r) => spec_package.MarshalJSON⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ref SchemaURL r, slice<byte> data) => spec_package.UnmarshalJSON⁔(ref r, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static error fromMap(this ref SchemaURL r, map<@string, any> v) => spec_package.fromMap⁔(ref r, v);
}
partial class specᴛSecurityDefinitions {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this SecurityDefinitions k, ж<openapi_v2.SecurityDefinitions> Ꮡg) => spec_package.FromGnostic⁔(k, Ꮡg);
}
partial class specᴛSecurityScheme {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this ref SecurityScheme k, ж<openapi_v2.SecurityDefinitionsItem> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this SecurityScheme s) => spec_package.MarshalJSON⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this SecurityScheme s, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(s, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<SecurityScheme> Ꮡs, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡs, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref SecurityScheme s, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(ref s, Ꮡdec);
}
partial class specᴛSecuritySchemeProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this ref SecuritySchemeProps k, GnosticCommonSecurityDefinition g) => spec_package.FromGnostic⁔(ref k, g);
}
partial class specᴛSimpleSchema {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error FromGnostic(this ref SimpleSchema k, GnosticSimpleSchema g) => spec_package.FromGnostic⁔(ref k, g);
}
partial class specᴛStringOrArray {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static bool Contains(this StringOrArray s, @string value) => spec_package.Contains⁔(s, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<StringOrArray> Ꮡs, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡs, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<StringOrArray> Ꮡs, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(Ꮡs, Ꮡdec);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this StringOrArray s) => spec_package.MarshalJSON⁔(s);
}
partial class specᴛSwagger {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref Swagger k, ж<openapi_v2.Document> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Swagger s) => spec_package.MarshalJSON⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Swagger s, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(s, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Swagger> Ꮡs, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡs, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Swagger s, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(ref s, Ꮡdec);
}
partial class specᴛSwaggerProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref SwaggerProps k, ж<openapi_v2.Document> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛTag {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref Tag k, ж<openapi_v2.Tag> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Tag t) => spec_package.MarshalJSON⁔(t);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error MarshalJSONTo(this Tag t, ж<jsontext.Encoder> Ꮡenc) => spec_package.MarshalJSONTo⁔(t, Ꮡenc);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ж<Tag> Ꮡt, slice<byte> data) => spec_package.UnmarshalJSON⁔(Ꮡt, data);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSONFrom(this ref Tag t, ж<jsontext.Decoder> Ꮡdec) => spec_package.UnmarshalJSONFrom⁔(ref t, Ꮡdec);
}
partial class specᴛTagProps {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (bool ok, error err) FromGnostic(this ref TagProps k, ж<openapi_v2.Tag> Ꮡg) => spec_package.FromGnostic⁔(ref k, Ꮡg);
}
partial class specᴛVendorExtensible {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error FromGnostic(this ref VendorExtensible k, slice<ж<openapi_v2.NamedAny>> g) => spec_package.FromGnostic⁔(ref k, g);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static void AddExtension(this ref VendorExtensible v, @string key, any value) => spec_package.AddExtension⁔(ref v, key, value);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this VendorExtensible v) => spec_package.MarshalJSON⁔(v);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalJSON(this ref VendorExtensible v, slice<byte> data) => spec_package.UnmarshalJSON⁔(ref v, data);
}
// </MethodForwarders>
