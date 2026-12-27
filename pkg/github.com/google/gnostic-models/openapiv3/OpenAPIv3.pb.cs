// Copyright 2020 Google LLC. All Rights Reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//    http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.github.com.google.gnostic_models.openapiv3;

using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoimpl = global::go.google.golang.org.protobuf.runtime.protoimpl_package;
using anypb = global::go.google.golang.org.protobuf.types.known.anypb_package;
using reflect = reflect_package;
using sync = sync_package;
using @unsafe = unsafe_package;
using System.Runtime.CompilerServices;
using filetype = global::go.google.golang.org.protobuf.@internal.filetype_package;
using global::go.google.golang.org.protobuf.@internal;
using impl = global::go.google.golang.org.protobuf.@internal.impl_package;

partial class openapi_v3_package {

internal static protoimpl.EnforceVersion _ᴛ1ʗ => /* protoimpl.EnforceVersion(20 - protoimpl.MinVersion) */ 20;
internal static protoimpl.EnforceVersion _ᴛ2ʗ => /* protoimpl.EnforceVersion(protoimpl.MaxVersion - 20) */ 16;

partial struct AdditionalPropertiesItem {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isAdditionalPropertiesItem_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<AdditionalPropertiesItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new AdditionalPropertiesItem();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 0);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<AdditionalPropertiesItem> Ꮡx) {
    return protoimpl.X.MessageStringOf(new AdditionalPropertiesItemжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref AdditionalPropertiesItem _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<AdditionalPropertiesItem> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 0);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref AdditionalPropertiesItem _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([0]));
}

internal static isAdditionalPropertiesItem_Oneof GetOneof⁔(/*this*/ ж<AdditionalPropertiesItem> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<SchemaOrReference> GetSchemaOrReference⁔(/*this*/ ж<AdditionalPropertiesItem> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<AdditionalPropertiesItem_SchemaOrReference>>(ᐧ); if (ok) {
        return xΔ1.SchemaOrReference;
    }
    return default;
}

internal static bool GetBoolean⁔(/*this*/ ж<AdditionalPropertiesItem> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<AdditionalPropertiesItem_Boolean>>(ᐧ); if (ok) {
        return xΔ1.Boolean;
    }
    return false;
}

public partial interface isAdditionalPropertiesItem_Oneof {
    void isAdditionalPropertiesItem_Oneof();
}

partial struct AdditionalPropertiesItem_SchemaOrReference {
    public ж<SchemaOrReference> SchemaOrReference; /*`protobuf:"bytes,1,opt,name=schema_or_reference,json=schemaOrReference,proto3,oneof"`*/
}

partial struct AdditionalPropertiesItem_Boolean {
    public bool Boolean; /*`protobuf:"varint,2,opt,name=boolean,proto3,oneof"`*/
}

internal static void isAdditionalPropertiesItem_Oneof⁔(/*this*/ ref AdditionalPropertiesItem_SchemaOrReference _) { }

internal static void isAdditionalPropertiesItem_Oneof⁔(/*this*/ ref AdditionalPropertiesItem_Boolean _) { }

partial struct Any {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public ж<anypb.Any> Value; /*`protobuf:"bytes,1,opt,name=value,proto3" json:"value,omitempty"`*/
    public @string Yaml; /*`protobuf:"bytes,2,opt,name=yaml,proto3" json:"yaml,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Any> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Any();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 1);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Any> Ꮡx) {
    return protoimpl.X.MessageStringOf(new AnyжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Any _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Any> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 1);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Any _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([1]));
}

internal static ж<anypb.Any> GetValue⁔(/*this*/ ж<Any> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

internal static @string GetYaml⁔(/*this*/ ж<Any> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Yaml;
    }
    return "";
}

partial struct AnyOrExpression {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isAnyOrExpression_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<AnyOrExpression> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new AnyOrExpression();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 2);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<AnyOrExpression> Ꮡx) {
    return protoimpl.X.MessageStringOf(new AnyOrExpressionжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref AnyOrExpression _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<AnyOrExpression> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 2);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref AnyOrExpression _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([2]));
}

internal static isAnyOrExpression_Oneof GetOneof⁔(/*this*/ ж<AnyOrExpression> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<Any> GetAny⁔(/*this*/ ж<AnyOrExpression> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<AnyOrExpression_Any>>(ᐧ); if (ok) {
        return xΔ1.Any;
    }
    return default;
}

internal static ж<Expression> GetExpression⁔(/*this*/ ж<AnyOrExpression> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<AnyOrExpression_Expression>>(ᐧ); if (ok) {
        return xΔ1.Expression;
    }
    return default;
}

public partial interface isAnyOrExpression_Oneof {
    void isAnyOrExpression_Oneof();
}

partial struct AnyOrExpression_Any {
    public ж<Any> Any; /*`protobuf:"bytes,1,opt,name=any,proto3,oneof"`*/
}

partial struct AnyOrExpression_Expression {
    public ж<Expression> Expression; /*`protobuf:"bytes,2,opt,name=expression,proto3,oneof"`*/
}

internal static void isAnyOrExpression_Oneof⁔(/*this*/ ref AnyOrExpression_Any _) { }

internal static void isAnyOrExpression_Oneof⁔(/*this*/ ref AnyOrExpression_Expression _) { }

partial struct Callback {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedPathItem>> Path; /*`protobuf:"bytes,1,rep,name=path,proto3" json:"path,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,2,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Callback> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Callback();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 3);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Callback> Ꮡx) {
    return protoimpl.X.MessageStringOf(new CallbackжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Callback _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Callback> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 3);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Callback _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([3]));
}

internal static slice<ж<NamedPathItem>> GetPath⁔(/*this*/ ж<Callback> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Path;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Callback> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct CallbackOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isCallbackOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<CallbackOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new CallbackOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 4);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<CallbackOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new CallbackOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref CallbackOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<CallbackOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 4);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref CallbackOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([4]));
}

internal static isCallbackOrReference_Oneof GetOneof⁔(/*this*/ ж<CallbackOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<Callback> GetCallback⁔(/*this*/ ж<CallbackOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<CallbackOrReference_Callback>>(ᐧ); if (ok) {
        return xΔ1.Callback;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<CallbackOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<CallbackOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isCallbackOrReference_Oneof {
    void isCallbackOrReference_Oneof();
}

partial struct CallbackOrReference_Callback {
    public ж<Callback> Callback; /*`protobuf:"bytes,1,opt,name=callback,proto3,oneof"`*/
}

partial struct CallbackOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isCallbackOrReference_Oneof⁔(/*this*/ ref CallbackOrReference_Callback _) { }

internal static void isCallbackOrReference_Oneof⁔(/*this*/ ref CallbackOrReference_Reference _) { }

partial struct CallbacksOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedCallbackOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<CallbacksOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new CallbacksOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 5);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<CallbacksOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new CallbacksOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref CallbacksOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<CallbacksOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 5);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref CallbacksOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([5]));
}

internal static slice<ж<NamedCallbackOrReference>> GetAdditionalProperties⁔(/*this*/ ж<CallbacksOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Components {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public ж<SchemasOrReferences> Schemas; /*`protobuf:"bytes,1,opt,name=schemas,proto3" json:"schemas,omitempty"`*/
    public ж<ResponsesOrReferences> Responses; /*`protobuf:"bytes,2,opt,name=responses,proto3" json:"responses,omitempty"`*/
    public ж<ParametersOrReferences> Parameters; /*`protobuf:"bytes,3,opt,name=parameters,proto3" json:"parameters,omitempty"`*/
    public ж<ExamplesOrReferences> Examples; /*`protobuf:"bytes,4,opt,name=examples,proto3" json:"examples,omitempty"`*/
    public ж<RequestBodiesOrReferences> RequestBodies; /*`protobuf:"bytes,5,opt,name=request_bodies,json=requestBodies,proto3" json:"request_bodies,omitempty"`*/
    public ж<HeadersOrReferences> Headers; /*`protobuf:"bytes,6,opt,name=headers,proto3" json:"headers,omitempty"`*/
    public ж<SecuritySchemesOrReferences> SecuritySchemes; /*`protobuf:"bytes,7,opt,name=security_schemes,json=securitySchemes,proto3" json:"security_schemes,omitempty"`*/
    public ж<LinksOrReferences> Links; /*`protobuf:"bytes,8,opt,name=links,proto3" json:"links,omitempty"`*/
    public ж<CallbacksOrReferences> Callbacks; /*`protobuf:"bytes,9,opt,name=callbacks,proto3" json:"callbacks,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,10,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Components();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 6);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Components> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ComponentsжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Components _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Components> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 6);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Components _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([6]));
}

internal static ж<SchemasOrReferences> GetSchemas⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Schemas;
    }
    return default;
}

internal static ж<ResponsesOrReferences> GetResponses⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Responses;
    }
    return default;
}

internal static ж<ParametersOrReferences> GetParameters⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Parameters;
    }
    return default;
}

internal static ж<ExamplesOrReferences> GetExamples⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Examples;
    }
    return default;
}

internal static ж<RequestBodiesOrReferences> GetRequestBodies⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.RequestBodies;
    }
    return default;
}

internal static ж<HeadersOrReferences> GetHeaders⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Headers;
    }
    return default;
}

internal static ж<SecuritySchemesOrReferences> GetSecuritySchemes⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SecuritySchemes;
    }
    return default;
}

internal static ж<LinksOrReferences> GetLinks⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Links;
    }
    return default;
}

internal static ж<CallbacksOrReferences> GetCallbacks⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Callbacks;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Components> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Contact {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public @string Url; /*`protobuf:"bytes,2,opt,name=url,proto3" json:"url,omitempty"`*/
    public @string Email; /*`protobuf:"bytes,3,opt,name=email,proto3" json:"email,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,4,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Contact> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Contact();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 7);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Contact> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ContactжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Contact _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Contact> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 7);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Contact _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([7]));
}

internal static @string GetName⁔(/*this*/ ж<Contact> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static @string GetUrl⁔(/*this*/ ж<Contact> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Url;
    }
    return "";
}

internal static @string GetEmail⁔(/*this*/ ж<Contact> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Email;
    }
    return "";
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Contact> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct DefaultType {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isDefaultType_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<DefaultType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new DefaultType();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 8);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<DefaultType> Ꮡx) {
    return protoimpl.X.MessageStringOf(new DefaultTypeжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref DefaultType _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<DefaultType> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 8);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref DefaultType _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([8]));
}

internal static isDefaultType_Oneof GetOneof⁔(/*this*/ ж<DefaultType> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static float64 GetNumber⁔(/*this*/ ж<DefaultType> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<DefaultType_Number>>(ᐧ); if (ok) {
        return xΔ1.Number;
    }
    return 0D;
}

internal static bool GetBoolean⁔(/*this*/ ж<DefaultType> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<DefaultType_Boolean>>(ᐧ); if (ok) {
        return xΔ1.Boolean;
    }
    return false;
}

internal static @string GetString_⁔(/*this*/ ж<DefaultType> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<DefaultType_String_>>(ᐧ); if (ok) {
        return xΔ1.String_;
    }
    return "";
}

public partial interface isDefaultType_Oneof {
    void isDefaultType_Oneof();
}

partial struct DefaultType_Number {
    public float64 Number; /*`protobuf:"fixed64,1,opt,name=number,proto3,oneof"`*/
}

partial struct DefaultType_Boolean {
    public bool Boolean; /*`protobuf:"varint,2,opt,name=boolean,proto3,oneof"`*/
}

partial struct DefaultType_String_ {
    public @string String_; /*`protobuf:"bytes,3,opt,name=string,proto3,oneof"`*/
}

internal static void isDefaultType_Oneof⁔(/*this*/ ref DefaultType_Number _) { }

internal static void isDefaultType_Oneof⁔(/*this*/ ref DefaultType_Boolean _) { }

internal static void isDefaultType_Oneof⁔(/*this*/ ref DefaultType_String_ _) { }

partial struct Discriminator {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string PropertyName; /*`protobuf:"bytes,1,opt,name=property_name,json=propertyName,proto3" json:"property_name,omitempty"`*/
    public ж<Strings> Mapping; /*`protobuf:"bytes,2,opt,name=mapping,proto3" json:"mapping,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,3,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Discriminator> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Discriminator();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 9);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Discriminator> Ꮡx) {
    return protoimpl.X.MessageStringOf(new DiscriminatorжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Discriminator _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Discriminator> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 9);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Discriminator _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([9]));
}

internal static @string GetPropertyName⁔(/*this*/ ж<Discriminator> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.PropertyName;
    }
    return "";
}

internal static ж<Strings> GetMapping⁔(/*this*/ ж<Discriminator> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Mapping;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Discriminator> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Document {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Openapi; /*`protobuf:"bytes,1,opt,name=openapi,proto3" json:"openapi,omitempty"`*/
    public ж<Info> Info; /*`protobuf:"bytes,2,opt,name=info,proto3" json:"info,omitempty"`*/
    public slice<ж<Server>> Servers; /*`protobuf:"bytes,3,rep,name=servers,proto3" json:"servers,omitempty"`*/
    public ж<Paths> Paths; /*`protobuf:"bytes,4,opt,name=paths,proto3" json:"paths,omitempty"`*/
    public ж<Components> Components; /*`protobuf:"bytes,5,opt,name=components,proto3" json:"components,omitempty"`*/
    public slice<ж<SecurityRequirement>> Security; /*`protobuf:"bytes,6,rep,name=security,proto3" json:"security,omitempty"`*/
    public slice<ж<Tag>> Tags; /*`protobuf:"bytes,7,rep,name=tags,proto3" json:"tags,omitempty"`*/
    public ж<ExternalDocs> ExternalDocs; /*`protobuf:"bytes,8,opt,name=external_docs,json=externalDocs,proto3" json:"external_docs,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,9,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Document();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 10);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Document> Ꮡx) {
    return protoimpl.X.MessageStringOf(new DocumentжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Document _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Document> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 10);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Document _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([10]));
}

internal static @string GetOpenapi⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Openapi;
    }
    return "";
}

internal static ж<Info> GetInfo⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Info;
    }
    return default;
}

internal static slice<ж<Server>> GetServers⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Servers;
    }
    return default;
}

internal static ж<Paths> GetPaths⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Paths;
    }
    return default;
}

internal static ж<Components> GetComponents⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Components;
    }
    return default;
}

internal static slice<ж<SecurityRequirement>> GetSecurity⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Security;
    }
    return default;
}

internal static slice<ж<Tag>> GetTags⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Tags;
    }
    return default;
}

internal static ж<ExternalDocs> GetExternalDocs⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ExternalDocs;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Document> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Encoding {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string ContentType; /*`protobuf:"bytes,1,opt,name=content_type,json=contentType,proto3" json:"content_type,omitempty"`*/
    public ж<HeadersOrReferences> Headers; /*`protobuf:"bytes,2,opt,name=headers,proto3" json:"headers,omitempty"`*/
    public @string Style; /*`protobuf:"bytes,3,opt,name=style,proto3" json:"style,omitempty"`*/
    public bool Explode; /*`protobuf:"varint,4,opt,name=explode,proto3" json:"explode,omitempty"`*/
    public bool AllowReserved; /*`protobuf:"varint,5,opt,name=allow_reserved,json=allowReserved,proto3" json:"allow_reserved,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,6,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Encoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Encoding();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 11);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Encoding> Ꮡx) {
    return protoimpl.X.MessageStringOf(new EncodingжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Encoding _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Encoding> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 11);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Encoding _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([11]));
}

internal static @string GetContentType⁔(/*this*/ ж<Encoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ContentType;
    }
    return "";
}

internal static ж<HeadersOrReferences> GetHeaders⁔(/*this*/ ж<Encoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Headers;
    }
    return default;
}

internal static @string GetStyle⁔(/*this*/ ж<Encoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Style;
    }
    return "";
}

internal static bool GetExplode⁔(/*this*/ ж<Encoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Explode;
    }
    return false;
}

internal static bool GetAllowReserved⁔(/*this*/ ж<Encoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AllowReserved;
    }
    return false;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Encoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Encodings {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedEncoding>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Encodings> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Encodings();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 12);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Encodings> Ꮡx) {
    return protoimpl.X.MessageStringOf(new EncodingsжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Encodings _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Encodings> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 12);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Encodings _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([12]));
}

internal static slice<ж<NamedEncoding>> GetAdditionalProperties⁔(/*this*/ ж<Encodings> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Example {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Summary; /*`protobuf:"bytes,1,opt,name=summary,proto3" json:"summary,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,2,opt,name=description,proto3" json:"description,omitempty"`*/
    public ж<Any> Value; /*`protobuf:"bytes,3,opt,name=value,proto3" json:"value,omitempty"`*/
    public @string ExternalValue; /*`protobuf:"bytes,4,opt,name=external_value,json=externalValue,proto3" json:"external_value,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,5,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Example> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Example();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 13);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Example> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ExampleжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Example _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Example> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 13);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Example _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([13]));
}

internal static @string GetSummary⁔(/*this*/ ж<Example> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Summary;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<Example> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static ж<Any> GetValue⁔(/*this*/ ж<Example> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

internal static @string GetExternalValue⁔(/*this*/ ж<Example> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ExternalValue;
    }
    return "";
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Example> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct ExampleOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isExampleOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<ExampleOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ExampleOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 14);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ExampleOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ExampleOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ExampleOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ExampleOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 14);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ExampleOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([14]));
}

internal static isExampleOrReference_Oneof GetOneof⁔(/*this*/ ж<ExampleOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<Example> GetExample⁔(/*this*/ ж<ExampleOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<ExampleOrReference_Example>>(ᐧ); if (ok) {
        return xΔ1.Example;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<ExampleOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<ExampleOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isExampleOrReference_Oneof {
    void isExampleOrReference_Oneof();
}

partial struct ExampleOrReference_Example {
    public ж<Example> Example; /*`protobuf:"bytes,1,opt,name=example,proto3,oneof"`*/
}

partial struct ExampleOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isExampleOrReference_Oneof⁔(/*this*/ ref ExampleOrReference_Example _) { }

internal static void isExampleOrReference_Oneof⁔(/*this*/ ref ExampleOrReference_Reference _) { }

partial struct ExamplesOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedExampleOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ExamplesOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ExamplesOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 15);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ExamplesOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ExamplesOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ExamplesOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ExamplesOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 15);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ExamplesOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([15]));
}

internal static slice<ж<NamedExampleOrReference>> GetAdditionalProperties⁔(/*this*/ ж<ExamplesOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Expression {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedAny>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Expression> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Expression();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 16);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Expression> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ExpressionжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Expression _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Expression> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 16);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Expression _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([16]));
}

internal static slice<ж<NamedAny>> GetAdditionalProperties⁔(/*this*/ ж<Expression> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct ExternalDocs {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Description; /*`protobuf:"bytes,1,opt,name=description,proto3" json:"description,omitempty"`*/
    public @string Url; /*`protobuf:"bytes,2,opt,name=url,proto3" json:"url,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,3,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ExternalDocs> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ExternalDocs();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 17);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ExternalDocs> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ExternalDocsжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ExternalDocs _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ExternalDocs> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 17);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ExternalDocs _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([17]));
}

internal static @string GetDescription⁔(/*this*/ ж<ExternalDocs> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static @string GetUrl⁔(/*this*/ ж<ExternalDocs> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Url;
    }
    return "";
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<ExternalDocs> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Header {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Description; /*`protobuf:"bytes,1,opt,name=description,proto3" json:"description,omitempty"`*/
    public bool Required; /*`protobuf:"varint,2,opt,name=required,proto3" json:"required,omitempty"`*/
    public bool Deprecated; /*`protobuf:"varint,3,opt,name=deprecated,proto3" json:"deprecated,omitempty"`*/
    public bool AllowEmptyValue; /*`protobuf:"varint,4,opt,name=allow_empty_value,json=allowEmptyValue,proto3" json:"allow_empty_value,omitempty"`*/
    public @string Style; /*`protobuf:"bytes,5,opt,name=style,proto3" json:"style,omitempty"`*/
    public bool Explode; /*`protobuf:"varint,6,opt,name=explode,proto3" json:"explode,omitempty"`*/
    public bool AllowReserved; /*`protobuf:"varint,7,opt,name=allow_reserved,json=allowReserved,proto3" json:"allow_reserved,omitempty"`*/
    public ж<SchemaOrReference> Schema; /*`protobuf:"bytes,8,opt,name=schema,proto3" json:"schema,omitempty"`*/
    public ж<Any> Example; /*`protobuf:"bytes,9,opt,name=example,proto3" json:"example,omitempty"`*/
    public ж<ExamplesOrReferences> Examples; /*`protobuf:"bytes,10,opt,name=examples,proto3" json:"examples,omitempty"`*/
    public ж<MediaTypes> Content; /*`protobuf:"bytes,11,opt,name=content,proto3" json:"content,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,12,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Header();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 18);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Header> Ꮡx) {
    return protoimpl.X.MessageStringOf(new HeaderжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Header _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Header> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 18);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Header _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([18]));
}

internal static @string GetDescription⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static bool GetRequired⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Required;
    }
    return false;
}

internal static bool GetDeprecated⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Deprecated;
    }
    return false;
}

internal static bool GetAllowEmptyValue⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AllowEmptyValue;
    }
    return false;
}

internal static @string GetStyle⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Style;
    }
    return "";
}

internal static bool GetExplode⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Explode;
    }
    return false;
}

internal static bool GetAllowReserved⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AllowReserved;
    }
    return false;
}

internal static ж<SchemaOrReference> GetSchema⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Schema;
    }
    return default;
}

internal static ж<Any> GetExample⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Example;
    }
    return default;
}

internal static ж<ExamplesOrReferences> GetExamples⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Examples;
    }
    return default;
}

internal static ж<MediaTypes> GetContent⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Content;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Header> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct HeaderOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isHeaderOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<HeaderOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new HeaderOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 19);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<HeaderOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new HeaderOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref HeaderOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<HeaderOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 19);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref HeaderOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([19]));
}

internal static isHeaderOrReference_Oneof GetOneof⁔(/*this*/ ж<HeaderOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<Header> GetHeader⁔(/*this*/ ж<HeaderOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<HeaderOrReference_Header>>(ᐧ); if (ok) {
        return xΔ1.Header;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<HeaderOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<HeaderOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isHeaderOrReference_Oneof {
    void isHeaderOrReference_Oneof();
}

partial struct HeaderOrReference_Header {
    public ж<Header> Header; /*`protobuf:"bytes,1,opt,name=header,proto3,oneof"`*/
}

partial struct HeaderOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isHeaderOrReference_Oneof⁔(/*this*/ ref HeaderOrReference_Header _) { }

internal static void isHeaderOrReference_Oneof⁔(/*this*/ ref HeaderOrReference_Reference _) { }

partial struct HeadersOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedHeaderOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<HeadersOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new HeadersOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 20);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<HeadersOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new HeadersOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref HeadersOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<HeadersOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 20);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref HeadersOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([20]));
}

internal static slice<ж<NamedHeaderOrReference>> GetAdditionalProperties⁔(/*this*/ ж<HeadersOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Info {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Title; /*`protobuf:"bytes,1,opt,name=title,proto3" json:"title,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,2,opt,name=description,proto3" json:"description,omitempty"`*/
    public @string TermsOfService; /*`protobuf:"bytes,3,opt,name=terms_of_service,json=termsOfService,proto3" json:"terms_of_service,omitempty"`*/
    public ж<Contact> Contact; /*`protobuf:"bytes,4,opt,name=contact,proto3" json:"contact,omitempty"`*/
    public ж<License> License; /*`protobuf:"bytes,5,opt,name=license,proto3" json:"license,omitempty"`*/
    public @string Version; /*`protobuf:"bytes,6,opt,name=version,proto3" json:"version,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,7,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
    public @string Summary; /*`protobuf:"bytes,8,opt,name=summary,proto3" json:"summary,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Info();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 21);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Info> Ꮡx) {
    return protoimpl.X.MessageStringOf(new InfoжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Info _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Info> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 21);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Info _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([21]));
}

internal static @string GetTitle⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Title;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static @string GetTermsOfService⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.TermsOfService;
    }
    return "";
}

internal static ж<Contact> GetContact⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Contact;
    }
    return default;
}

internal static ж<License> GetLicense⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.License;
    }
    return default;
}

internal static @string GetVersion⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Version;
    }
    return "";
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

internal static @string GetSummary⁔(/*this*/ ж<Info> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Summary;
    }
    return "";
}

partial struct ItemsItem {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<SchemaOrReference>> SchemaOrReference; /*`protobuf:"bytes,1,rep,name=schema_or_reference,json=schemaOrReference,proto3" json:"schema_or_reference,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ItemsItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ItemsItem();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 22);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ItemsItem> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ItemsItemжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ItemsItem _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ItemsItem> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 22);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ItemsItem _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([22]));
}

internal static slice<ж<SchemaOrReference>> GetSchemaOrReference⁔(/*this*/ ж<ItemsItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SchemaOrReference;
    }
    return default;
}

partial struct License {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public @string Url; /*`protobuf:"bytes,2,opt,name=url,proto3" json:"url,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,3,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<License> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new License();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 23);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<License> Ꮡx) {
    return protoimpl.X.MessageStringOf(new LicenseжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref License _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<License> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 23);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref License _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([23]));
}

internal static @string GetName⁔(/*this*/ ж<License> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static @string GetUrl⁔(/*this*/ ж<License> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Url;
    }
    return "";
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<License> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Link {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string OperationRef; /*`protobuf:"bytes,1,opt,name=operation_ref,json=operationRef,proto3" json:"operation_ref,omitempty"`*/
    public @string OperationId; /*`protobuf:"bytes,2,opt,name=operation_id,json=operationId,proto3" json:"operation_id,omitempty"`*/
    public ж<AnyOrExpression> Parameters; /*`protobuf:"bytes,3,opt,name=parameters,proto3" json:"parameters,omitempty"`*/
    public ж<AnyOrExpression> RequestBody; /*`protobuf:"bytes,4,opt,name=request_body,json=requestBody,proto3" json:"request_body,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,5,opt,name=description,proto3" json:"description,omitempty"`*/
    public ж<Server> Server; /*`protobuf:"bytes,6,opt,name=server,proto3" json:"server,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,7,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Link> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Link();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 24);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Link> Ꮡx) {
    return protoimpl.X.MessageStringOf(new LinkжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Link _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Link> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 24);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Link _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([24]));
}

internal static @string GetOperationRef⁔(/*this*/ ж<Link> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.OperationRef;
    }
    return "";
}

internal static @string GetOperationId⁔(/*this*/ ж<Link> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.OperationId;
    }
    return "";
}

internal static ж<AnyOrExpression> GetParameters⁔(/*this*/ ж<Link> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Parameters;
    }
    return default;
}

internal static ж<AnyOrExpression> GetRequestBody⁔(/*this*/ ж<Link> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.RequestBody;
    }
    return default;
}

internal static @string GetDescription⁔(/*this*/ ж<Link> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static ж<Server> GetServer⁔(/*this*/ ж<Link> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Server;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Link> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct LinkOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isLinkOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<LinkOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new LinkOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 25);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<LinkOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new LinkOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref LinkOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<LinkOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 25);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref LinkOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([25]));
}

internal static isLinkOrReference_Oneof GetOneof⁔(/*this*/ ж<LinkOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<Link> GetLink⁔(/*this*/ ж<LinkOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<LinkOrReference_Link>>(ᐧ); if (ok) {
        return xΔ1.Link;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<LinkOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<LinkOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isLinkOrReference_Oneof {
    void isLinkOrReference_Oneof();
}

partial struct LinkOrReference_Link {
    public ж<Link> Link; /*`protobuf:"bytes,1,opt,name=link,proto3,oneof"`*/
}

partial struct LinkOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isLinkOrReference_Oneof⁔(/*this*/ ref LinkOrReference_Link _) { }

internal static void isLinkOrReference_Oneof⁔(/*this*/ ref LinkOrReference_Reference _) { }

partial struct LinksOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedLinkOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<LinksOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new LinksOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 26);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<LinksOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new LinksOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref LinksOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<LinksOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 26);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref LinksOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([26]));
}

internal static slice<ж<NamedLinkOrReference>> GetAdditionalProperties⁔(/*this*/ ж<LinksOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct MediaType {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public ж<SchemaOrReference> Schema; /*`protobuf:"bytes,1,opt,name=schema,proto3" json:"schema,omitempty"`*/
    public ж<Any> Example; /*`protobuf:"bytes,2,opt,name=example,proto3" json:"example,omitempty"`*/
    public ж<ExamplesOrReferences> Examples; /*`protobuf:"bytes,3,opt,name=examples,proto3" json:"examples,omitempty"`*/
    public ж<Encodings> Encoding; /*`protobuf:"bytes,4,opt,name=encoding,proto3" json:"encoding,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,5,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<MediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new MediaType();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 27);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<MediaType> Ꮡx) {
    return protoimpl.X.MessageStringOf(new MediaTypeжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref MediaType _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<MediaType> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 27);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref MediaType _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([27]));
}

internal static ж<SchemaOrReference> GetSchema⁔(/*this*/ ж<MediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Schema;
    }
    return default;
}

internal static ж<Any> GetExample⁔(/*this*/ ж<MediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Example;
    }
    return default;
}

internal static ж<ExamplesOrReferences> GetExamples⁔(/*this*/ ж<MediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Examples;
    }
    return default;
}

internal static ж<Encodings> GetEncoding⁔(/*this*/ ж<MediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Encoding;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<MediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct MediaTypes {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedMediaType>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<MediaTypes> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new MediaTypes();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 28);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<MediaTypes> Ꮡx) {
    return protoimpl.X.MessageStringOf(new MediaTypesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref MediaTypes _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<MediaTypes> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 28);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref MediaTypes _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([28]));
}

internal static slice<ж<NamedMediaType>> GetAdditionalProperties⁔(/*this*/ ж<MediaTypes> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct NamedAny {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<Any> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedAny> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedAny();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 29);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedAny> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedAnyжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedAny _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedAny> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 29);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedAny _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([29]));
}

internal static @string GetName⁔(/*this*/ ж<NamedAny> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<Any> GetValue⁔(/*this*/ ж<NamedAny> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedCallbackOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<CallbackOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedCallbackOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedCallbackOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 30);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedCallbackOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedCallbackOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedCallbackOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedCallbackOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 30);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedCallbackOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([30]));
}

internal static @string GetName⁔(/*this*/ ж<NamedCallbackOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<CallbackOrReference> GetValue⁔(/*this*/ ж<NamedCallbackOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedEncoding {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<Encoding> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedEncoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedEncoding();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 31);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedEncoding> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedEncodingжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedEncoding _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedEncoding> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 31);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedEncoding _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([31]));
}

internal static @string GetName⁔(/*this*/ ж<NamedEncoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<Encoding> GetValue⁔(/*this*/ ж<NamedEncoding> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedExampleOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<ExampleOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedExampleOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedExampleOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 32);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedExampleOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedExampleOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedExampleOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedExampleOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 32);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedExampleOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([32]));
}

internal static @string GetName⁔(/*this*/ ж<NamedExampleOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<ExampleOrReference> GetValue⁔(/*this*/ ж<NamedExampleOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedHeaderOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<HeaderOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedHeaderOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedHeaderOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 33);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedHeaderOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedHeaderOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedHeaderOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedHeaderOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 33);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedHeaderOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([33]));
}

internal static @string GetName⁔(/*this*/ ж<NamedHeaderOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<HeaderOrReference> GetValue⁔(/*this*/ ж<NamedHeaderOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedLinkOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<LinkOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedLinkOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedLinkOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 34);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedLinkOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedLinkOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedLinkOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedLinkOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 34);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedLinkOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([34]));
}

internal static @string GetName⁔(/*this*/ ж<NamedLinkOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<LinkOrReference> GetValue⁔(/*this*/ ж<NamedLinkOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedMediaType {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<MediaType> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedMediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedMediaType();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 35);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedMediaType> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedMediaTypeжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedMediaType _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedMediaType> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 35);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedMediaType _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([35]));
}

internal static @string GetName⁔(/*this*/ ж<NamedMediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<MediaType> GetValue⁔(/*this*/ ж<NamedMediaType> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedParameterOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<ParameterOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedParameterOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedParameterOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 36);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedParameterOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedParameterOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedParameterOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedParameterOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 36);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedParameterOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([36]));
}

internal static @string GetName⁔(/*this*/ ж<NamedParameterOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<ParameterOrReference> GetValue⁔(/*this*/ ж<NamedParameterOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedPathItem {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<PathItem> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedPathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedPathItem();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 37);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedPathItem> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedPathItemжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedPathItem _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedPathItem> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 37);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedPathItem _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([37]));
}

internal static @string GetName⁔(/*this*/ ж<NamedPathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<PathItem> GetValue⁔(/*this*/ ж<NamedPathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedRequestBodyOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<RequestBodyOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedRequestBodyOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedRequestBodyOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 38);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedRequestBodyOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedRequestBodyOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedRequestBodyOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedRequestBodyOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 38);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedRequestBodyOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([38]));
}

internal static @string GetName⁔(/*this*/ ж<NamedRequestBodyOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<RequestBodyOrReference> GetValue⁔(/*this*/ ж<NamedRequestBodyOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedResponseOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<ResponseOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedResponseOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedResponseOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 39);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedResponseOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedResponseOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedResponseOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedResponseOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 39);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedResponseOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([39]));
}

internal static @string GetName⁔(/*this*/ ж<NamedResponseOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<ResponseOrReference> GetValue⁔(/*this*/ ж<NamedResponseOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedSchemaOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<SchemaOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedSchemaOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedSchemaOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 40);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedSchemaOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedSchemaOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedSchemaOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedSchemaOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 40);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedSchemaOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([40]));
}

internal static @string GetName⁔(/*this*/ ж<NamedSchemaOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<SchemaOrReference> GetValue⁔(/*this*/ ж<NamedSchemaOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedSecuritySchemeOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<SecuritySchemeOrReference> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedSecuritySchemeOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedSecuritySchemeOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 41);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedSecuritySchemeOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedSecuritySchemeOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedSecuritySchemeOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedSecuritySchemeOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 41);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedSecuritySchemeOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([41]));
}

internal static @string GetName⁔(/*this*/ ж<NamedSecuritySchemeOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<SecuritySchemeOrReference> GetValue⁔(/*this*/ ж<NamedSecuritySchemeOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedServerVariable {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<ServerVariable> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedServerVariable> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedServerVariable();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 42);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedServerVariable> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedServerVariableжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedServerVariable _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedServerVariable> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 42);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedServerVariable _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([42]));
}

internal static @string GetName⁔(/*this*/ ж<NamedServerVariable> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<ServerVariable> GetValue⁔(/*this*/ ж<NamedServerVariable> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct NamedString {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public @string Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedString> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedString();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 43);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedString> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedStringжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedString _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedString> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 43);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedString _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([43]));
}

internal static @string GetName⁔(/*this*/ ж<NamedString> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static @string GetValue⁔(/*this*/ ж<NamedString> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return "";
}

partial struct NamedStringArray {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public ж<StringArray> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<NamedStringArray> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new NamedStringArray();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 44);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<NamedStringArray> Ꮡx) {
    return protoimpl.X.MessageStringOf(new NamedStringArrayжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref NamedStringArray _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<NamedStringArray> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 44);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref NamedStringArray _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([44]));
}

internal static @string GetName⁔(/*this*/ ж<NamedStringArray> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static ж<StringArray> GetValue⁔(/*this*/ ж<NamedStringArray> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct OauthFlow {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string AuthorizationUrl; /*`protobuf:"bytes,1,opt,name=authorization_url,json=authorizationUrl,proto3" json:"authorization_url,omitempty"`*/
    public @string TokenUrl; /*`protobuf:"bytes,2,opt,name=token_url,json=tokenUrl,proto3" json:"token_url,omitempty"`*/
    public @string RefreshUrl; /*`protobuf:"bytes,3,opt,name=refresh_url,json=refreshUrl,proto3" json:"refresh_url,omitempty"`*/
    public ж<Strings> Scopes; /*`protobuf:"bytes,4,opt,name=scopes,proto3" json:"scopes,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,5,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<OauthFlow> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new OauthFlow();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 45);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<OauthFlow> Ꮡx) {
    return protoimpl.X.MessageStringOf(new OauthFlowжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref OauthFlow _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<OauthFlow> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 45);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref OauthFlow _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([45]));
}

internal static @string GetAuthorizationUrl⁔(/*this*/ ж<OauthFlow> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AuthorizationUrl;
    }
    return "";
}

internal static @string GetTokenUrl⁔(/*this*/ ж<OauthFlow> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.TokenUrl;
    }
    return "";
}

internal static @string GetRefreshUrl⁔(/*this*/ ж<OauthFlow> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.RefreshUrl;
    }
    return "";
}

internal static ж<Strings> GetScopes⁔(/*this*/ ж<OauthFlow> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Scopes;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<OauthFlow> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct OauthFlows {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public ж<OauthFlow> Implicit; /*`protobuf:"bytes,1,opt,name=implicit,proto3" json:"implicit,omitempty"`*/
    public ж<OauthFlow> Password; /*`protobuf:"bytes,2,opt,name=password,proto3" json:"password,omitempty"`*/
    public ж<OauthFlow> ClientCredentials; /*`protobuf:"bytes,3,opt,name=client_credentials,json=clientCredentials,proto3" json:"client_credentials,omitempty"`*/
    public ж<OauthFlow> AuthorizationCode; /*`protobuf:"bytes,4,opt,name=authorization_code,json=authorizationCode,proto3" json:"authorization_code,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,5,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<OauthFlows> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new OauthFlows();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 46);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<OauthFlows> Ꮡx) {
    return protoimpl.X.MessageStringOf(new OauthFlowsжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref OauthFlows _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<OauthFlows> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 46);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref OauthFlows _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([46]));
}

internal static ж<OauthFlow> GetImplicit⁔(/*this*/ ж<OauthFlows> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Implicit;
    }
    return default;
}

internal static ж<OauthFlow> GetPassword⁔(/*this*/ ж<OauthFlows> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Password;
    }
    return default;
}

internal static ж<OauthFlow> GetClientCredentials⁔(/*this*/ ж<OauthFlows> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ClientCredentials;
    }
    return default;
}

internal static ж<OauthFlow> GetAuthorizationCode⁔(/*this*/ ж<OauthFlows> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AuthorizationCode;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<OauthFlows> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Object {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedAny>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Object> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Object();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 47);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Object> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ObjectжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Object _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Object> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 47);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Object _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([47]));
}

internal static slice<ж<NamedAny>> GetAdditionalProperties⁔(/*this*/ ж<Object> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Operation {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<@string> Tags; /*`protobuf:"bytes,1,rep,name=tags,proto3" json:"tags,omitempty"`*/
    public @string Summary; /*`protobuf:"bytes,2,opt,name=summary,proto3" json:"summary,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,3,opt,name=description,proto3" json:"description,omitempty"`*/
    public ж<ExternalDocs> ExternalDocs; /*`protobuf:"bytes,4,opt,name=external_docs,json=externalDocs,proto3" json:"external_docs,omitempty"`*/
    public @string OperationId; /*`protobuf:"bytes,5,opt,name=operation_id,json=operationId,proto3" json:"operation_id,omitempty"`*/
    public slice<ж<ParameterOrReference>> Parameters; /*`protobuf:"bytes,6,rep,name=parameters,proto3" json:"parameters,omitempty"`*/
    public ж<RequestBodyOrReference> RequestBody; /*`protobuf:"bytes,7,opt,name=request_body,json=requestBody,proto3" json:"request_body,omitempty"`*/
    public ж<Responses> Responses; /*`protobuf:"bytes,8,opt,name=responses,proto3" json:"responses,omitempty"`*/
    public ж<CallbacksOrReferences> Callbacks; /*`protobuf:"bytes,9,opt,name=callbacks,proto3" json:"callbacks,omitempty"`*/
    public bool Deprecated; /*`protobuf:"varint,10,opt,name=deprecated,proto3" json:"deprecated,omitempty"`*/
    public slice<ж<SecurityRequirement>> Security; /*`protobuf:"bytes,11,rep,name=security,proto3" json:"security,omitempty"`*/
    public slice<ж<Server>> Servers; /*`protobuf:"bytes,12,rep,name=servers,proto3" json:"servers,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,13,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Operation();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 48);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Operation> Ꮡx) {
    return protoimpl.X.MessageStringOf(new OperationжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Operation _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Operation> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 48);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Operation _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([48]));
}

internal static slice<@string> GetTags⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Tags;
    }
    return default;
}

internal static @string GetSummary⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Summary;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static ж<ExternalDocs> GetExternalDocs⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ExternalDocs;
    }
    return default;
}

internal static @string GetOperationId⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.OperationId;
    }
    return "";
}

internal static slice<ж<ParameterOrReference>> GetParameters⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Parameters;
    }
    return default;
}

internal static ж<RequestBodyOrReference> GetRequestBody⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.RequestBody;
    }
    return default;
}

internal static ж<Responses> GetResponses⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Responses;
    }
    return default;
}

internal static ж<CallbacksOrReferences> GetCallbacks⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Callbacks;
    }
    return default;
}

internal static bool GetDeprecated⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Deprecated;
    }
    return false;
}

internal static slice<ж<SecurityRequirement>> GetSecurity⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Security;
    }
    return default;
}

internal static slice<ж<Server>> GetServers⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Servers;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Operation> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Parameter {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public @string In; /*`protobuf:"bytes,2,opt,name=in,proto3" json:"in,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,3,opt,name=description,proto3" json:"description,omitempty"`*/
    public bool Required; /*`protobuf:"varint,4,opt,name=required,proto3" json:"required,omitempty"`*/
    public bool Deprecated; /*`protobuf:"varint,5,opt,name=deprecated,proto3" json:"deprecated,omitempty"`*/
    public bool AllowEmptyValue; /*`protobuf:"varint,6,opt,name=allow_empty_value,json=allowEmptyValue,proto3" json:"allow_empty_value,omitempty"`*/
    public @string Style; /*`protobuf:"bytes,7,opt,name=style,proto3" json:"style,omitempty"`*/
    public bool Explode; /*`protobuf:"varint,8,opt,name=explode,proto3" json:"explode,omitempty"`*/
    public bool AllowReserved; /*`protobuf:"varint,9,opt,name=allow_reserved,json=allowReserved,proto3" json:"allow_reserved,omitempty"`*/
    public ж<SchemaOrReference> Schema; /*`protobuf:"bytes,10,opt,name=schema,proto3" json:"schema,omitempty"`*/
    public ж<Any> Example; /*`protobuf:"bytes,11,opt,name=example,proto3" json:"example,omitempty"`*/
    public ж<ExamplesOrReferences> Examples; /*`protobuf:"bytes,12,opt,name=examples,proto3" json:"examples,omitempty"`*/
    public ж<MediaTypes> Content; /*`protobuf:"bytes,13,opt,name=content,proto3" json:"content,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,14,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Parameter();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 49);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Parameter> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ParameterжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Parameter _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Parameter> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 49);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Parameter _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([49]));
}

internal static @string GetName⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static @string GetIn⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.In;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static bool GetRequired⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Required;
    }
    return false;
}

internal static bool GetDeprecated⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Deprecated;
    }
    return false;
}

internal static bool GetAllowEmptyValue⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AllowEmptyValue;
    }
    return false;
}

internal static @string GetStyle⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Style;
    }
    return "";
}

internal static bool GetExplode⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Explode;
    }
    return false;
}

internal static bool GetAllowReserved⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AllowReserved;
    }
    return false;
}

internal static ж<SchemaOrReference> GetSchema⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Schema;
    }
    return default;
}

internal static ж<Any> GetExample⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Example;
    }
    return default;
}

internal static ж<ExamplesOrReferences> GetExamples⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Examples;
    }
    return default;
}

internal static ж<MediaTypes> GetContent⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Content;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Parameter> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct ParameterOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isParameterOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<ParameterOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ParameterOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 50);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ParameterOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ParameterOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ParameterOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ParameterOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 50);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ParameterOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([50]));
}

internal static isParameterOrReference_Oneof GetOneof⁔(/*this*/ ж<ParameterOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<Parameter> GetParameter⁔(/*this*/ ж<ParameterOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<ParameterOrReference_Parameter>>(ᐧ); if (ok) {
        return xΔ1.Parameter;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<ParameterOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<ParameterOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isParameterOrReference_Oneof {
    void isParameterOrReference_Oneof();
}

partial struct ParameterOrReference_Parameter {
    public ж<Parameter> Parameter; /*`protobuf:"bytes,1,opt,name=parameter,proto3,oneof"`*/
}

partial struct ParameterOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isParameterOrReference_Oneof⁔(/*this*/ ref ParameterOrReference_Parameter _) { }

internal static void isParameterOrReference_Oneof⁔(/*this*/ ref ParameterOrReference_Reference _) { }

partial struct ParametersOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedParameterOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ParametersOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ParametersOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 51);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ParametersOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ParametersOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ParametersOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ParametersOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 51);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ParametersOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([51]));
}

internal static slice<ж<NamedParameterOrReference>> GetAdditionalProperties⁔(/*this*/ ж<ParametersOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct PathItem {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string XRef; /*`protobuf:"bytes,1,opt,name=_ref,json=Ref,proto3" json:"_ref,omitempty"`*/
    public @string Summary; /*`protobuf:"bytes,2,opt,name=summary,proto3" json:"summary,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,3,opt,name=description,proto3" json:"description,omitempty"`*/
    public ж<Operation> Get; /*`protobuf:"bytes,4,opt,name=get,proto3" json:"get,omitempty"`*/
    public ж<Operation> Put; /*`protobuf:"bytes,5,opt,name=put,proto3" json:"put,omitempty"`*/
    public ж<Operation> Post; /*`protobuf:"bytes,6,opt,name=post,proto3" json:"post,omitempty"`*/
    public ж<Operation> Delete; /*`protobuf:"bytes,7,opt,name=delete,proto3" json:"delete,omitempty"`*/
    public ж<Operation> Options; /*`protobuf:"bytes,8,opt,name=options,proto3" json:"options,omitempty"`*/
    public ж<Operation> Head; /*`protobuf:"bytes,9,opt,name=head,proto3" json:"head,omitempty"`*/
    public ж<Operation> Patch; /*`protobuf:"bytes,10,opt,name=patch,proto3" json:"patch,omitempty"`*/
    public ж<Operation> Trace; /*`protobuf:"bytes,11,opt,name=trace,proto3" json:"trace,omitempty"`*/
    public slice<ж<Server>> Servers; /*`protobuf:"bytes,12,rep,name=servers,proto3" json:"servers,omitempty"`*/
    public slice<ж<ParameterOrReference>> Parameters; /*`protobuf:"bytes,13,rep,name=parameters,proto3" json:"parameters,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,14,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new PathItem();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 52);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<PathItem> Ꮡx) {
    return protoimpl.X.MessageStringOf(new PathItemжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref PathItem _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<PathItem> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 52);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref PathItem _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([52]));
}

internal static @string GetXRef⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.XRef;
    }
    return "";
}

internal static @string GetSummary⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Summary;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static ж<Operation> GetGet⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Get;
    }
    return default;
}

internal static ж<Operation> GetPut⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Put;
    }
    return default;
}

internal static ж<Operation> GetPost⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Post;
    }
    return default;
}

internal static ж<Operation> GetDelete⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Delete;
    }
    return default;
}

internal static ж<Operation> GetOptions⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Options;
    }
    return default;
}

internal static ж<Operation> GetHead⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Head;
    }
    return default;
}

internal static ж<Operation> GetPatch⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Patch;
    }
    return default;
}

internal static ж<Operation> GetTrace⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Trace;
    }
    return default;
}

internal static slice<ж<Server>> GetServers⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Servers;
    }
    return default;
}

internal static slice<ж<ParameterOrReference>> GetParameters⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Parameters;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<PathItem> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Paths {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedPathItem>> Path; /*`protobuf:"bytes,1,rep,name=path,proto3" json:"path,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,2,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Paths> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Paths();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 53);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Paths> Ꮡx) {
    return protoimpl.X.MessageStringOf(new PathsжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Paths _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Paths> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 53);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Paths _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([53]));
}

internal static slice<ж<NamedPathItem>> GetPath⁔(/*this*/ ж<Paths> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Path;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Paths> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Properties {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedSchemaOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Properties> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Properties();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 54);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Properties> Ꮡx) {
    return protoimpl.X.MessageStringOf(new PropertiesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Properties _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Properties> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 54);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Properties _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([54]));
}

internal static slice<ж<NamedSchemaOrReference>> GetAdditionalProperties⁔(/*this*/ ж<Properties> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Reference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string XRef; /*`protobuf:"bytes,1,opt,name=_ref,json=Ref,proto3" json:"_ref,omitempty"`*/
    public @string Summary; /*`protobuf:"bytes,2,opt,name=summary,proto3" json:"summary,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,3,opt,name=description,proto3" json:"description,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Reference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Reference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 55);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Reference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Reference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Reference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 55);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Reference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([55]));
}

internal static @string GetXRef⁔(/*this*/ ж<Reference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.XRef;
    }
    return "";
}

internal static @string GetSummary⁔(/*this*/ ж<Reference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Summary;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<Reference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

partial struct RequestBodiesOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedRequestBodyOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<RequestBodiesOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new RequestBodiesOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 56);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<RequestBodiesOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new RequestBodiesOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref RequestBodiesOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<RequestBodiesOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 56);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref RequestBodiesOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([56]));
}

internal static slice<ж<NamedRequestBodyOrReference>> GetAdditionalProperties⁔(/*this*/ ж<RequestBodiesOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct RequestBody {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Description; /*`protobuf:"bytes,1,opt,name=description,proto3" json:"description,omitempty"`*/
    public ж<MediaTypes> Content; /*`protobuf:"bytes,2,opt,name=content,proto3" json:"content,omitempty"`*/
    public bool Required; /*`protobuf:"varint,3,opt,name=required,proto3" json:"required,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,4,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<RequestBody> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new RequestBody();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 57);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<RequestBody> Ꮡx) {
    return protoimpl.X.MessageStringOf(new RequestBodyжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref RequestBody _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<RequestBody> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 57);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref RequestBody _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([57]));
}

internal static @string GetDescription⁔(/*this*/ ж<RequestBody> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static ж<MediaTypes> GetContent⁔(/*this*/ ж<RequestBody> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Content;
    }
    return default;
}

internal static bool GetRequired⁔(/*this*/ ж<RequestBody> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Required;
    }
    return false;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<RequestBody> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct RequestBodyOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isRequestBodyOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<RequestBodyOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new RequestBodyOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 58);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<RequestBodyOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new RequestBodyOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref RequestBodyOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<RequestBodyOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 58);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref RequestBodyOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([58]));
}

internal static isRequestBodyOrReference_Oneof GetOneof⁔(/*this*/ ж<RequestBodyOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<RequestBody> GetRequestBody⁔(/*this*/ ж<RequestBodyOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<RequestBodyOrReference_RequestBody>>(ᐧ); if (ok) {
        return xΔ1.RequestBody;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<RequestBodyOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<RequestBodyOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isRequestBodyOrReference_Oneof {
    void isRequestBodyOrReference_Oneof();
}

partial struct RequestBodyOrReference_RequestBody {
    public ж<RequestBody> RequestBody; /*`protobuf:"bytes,1,opt,name=request_body,json=requestBody,proto3,oneof"`*/
}

partial struct RequestBodyOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isRequestBodyOrReference_Oneof⁔(/*this*/ ref RequestBodyOrReference_RequestBody _) { }

internal static void isRequestBodyOrReference_Oneof⁔(/*this*/ ref RequestBodyOrReference_Reference _) { }

partial struct Response {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Description; /*`protobuf:"bytes,1,opt,name=description,proto3" json:"description,omitempty"`*/
    public ж<HeadersOrReferences> Headers; /*`protobuf:"bytes,2,opt,name=headers,proto3" json:"headers,omitempty"`*/
    public ж<MediaTypes> Content; /*`protobuf:"bytes,3,opt,name=content,proto3" json:"content,omitempty"`*/
    public ж<LinksOrReferences> Links; /*`protobuf:"bytes,4,opt,name=links,proto3" json:"links,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,5,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Response> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Response();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 59);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Response> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ResponseжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Response _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Response> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 59);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Response _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([59]));
}

internal static @string GetDescription⁔(/*this*/ ж<Response> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static ж<HeadersOrReferences> GetHeaders⁔(/*this*/ ж<Response> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Headers;
    }
    return default;
}

internal static ж<MediaTypes> GetContent⁔(/*this*/ ж<Response> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Content;
    }
    return default;
}

internal static ж<LinksOrReferences> GetLinks⁔(/*this*/ ж<Response> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Links;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Response> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct ResponseOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isResponseOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<ResponseOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ResponseOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 60);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ResponseOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ResponseOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ResponseOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ResponseOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 60);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ResponseOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([60]));
}

internal static isResponseOrReference_Oneof GetOneof⁔(/*this*/ ж<ResponseOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<Response> GetResponse⁔(/*this*/ ж<ResponseOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<ResponseOrReference_Response>>(ᐧ); if (ok) {
        return xΔ1.Response;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<ResponseOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<ResponseOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isResponseOrReference_Oneof {
    void isResponseOrReference_Oneof();
}

partial struct ResponseOrReference_Response {
    public ж<Response> Response; /*`protobuf:"bytes,1,opt,name=response,proto3,oneof"`*/
}

partial struct ResponseOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isResponseOrReference_Oneof⁔(/*this*/ ref ResponseOrReference_Response _) { }

internal static void isResponseOrReference_Oneof⁔(/*this*/ ref ResponseOrReference_Reference _) { }

partial struct Responses {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public ж<ResponseOrReference> Default; /*`protobuf:"bytes,1,opt,name=default,proto3" json:"default,omitempty"`*/
    public slice<ж<NamedResponseOrReference>> ResponseOrReference; /*`protobuf:"bytes,2,rep,name=response_or_reference,json=responseOrReference,proto3" json:"response_or_reference,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,3,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Responses> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Responses();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 61);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Responses> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ResponsesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Responses _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Responses> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 61);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Responses _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([61]));
}

internal static ж<ResponseOrReference> GetDefault⁔(/*this*/ ж<Responses> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Default;
    }
    return default;
}

internal static slice<ж<NamedResponseOrReference>> GetResponseOrReference⁔(/*this*/ ж<Responses> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ResponseOrReference;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Responses> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct ResponsesOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedResponseOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ResponsesOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ResponsesOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 62);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ResponsesOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ResponsesOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ResponsesOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ResponsesOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 62);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ResponsesOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([62]));
}

internal static slice<ж<NamedResponseOrReference>> GetAdditionalProperties⁔(/*this*/ ж<ResponsesOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Schema {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public bool Nullable; /*`protobuf:"varint,1,opt,name=nullable,proto3" json:"nullable,omitempty"`*/
    public ж<Discriminator> Discriminator; /*`protobuf:"bytes,2,opt,name=discriminator,proto3" json:"discriminator,omitempty"`*/
    public bool ReadOnly; /*`protobuf:"varint,3,opt,name=read_only,json=readOnly,proto3" json:"read_only,omitempty"`*/
    public bool WriteOnly; /*`protobuf:"varint,4,opt,name=write_only,json=writeOnly,proto3" json:"write_only,omitempty"`*/
    public ж<Xml> Xml; /*`protobuf:"bytes,5,opt,name=xml,proto3" json:"xml,omitempty"`*/
    public ж<ExternalDocs> ExternalDocs; /*`protobuf:"bytes,6,opt,name=external_docs,json=externalDocs,proto3" json:"external_docs,omitempty"`*/
    public ж<Any> Example; /*`protobuf:"bytes,7,opt,name=example,proto3" json:"example,omitempty"`*/
    public bool Deprecated; /*`protobuf:"varint,8,opt,name=deprecated,proto3" json:"deprecated,omitempty"`*/
    public @string Title; /*`protobuf:"bytes,9,opt,name=title,proto3" json:"title,omitempty"`*/
    public float64 MultipleOf; /*`protobuf:"fixed64,10,opt,name=multiple_of,json=multipleOf,proto3" json:"multiple_of,omitempty"`*/
    public float64 Maximum; /*`protobuf:"fixed64,11,opt,name=maximum,proto3" json:"maximum,omitempty"`*/
    public bool ExclusiveMaximum; /*`protobuf:"varint,12,opt,name=exclusive_maximum,json=exclusiveMaximum,proto3" json:"exclusive_maximum,omitempty"`*/
    public float64 Minimum; /*`protobuf:"fixed64,13,opt,name=minimum,proto3" json:"minimum,omitempty"`*/
    public bool ExclusiveMinimum; /*`protobuf:"varint,14,opt,name=exclusive_minimum,json=exclusiveMinimum,proto3" json:"exclusive_minimum,omitempty"`*/
    public int64 MaxLength; /*`protobuf:"varint,15,opt,name=max_length,json=maxLength,proto3" json:"max_length,omitempty"`*/
    public int64 MinLength; /*`protobuf:"varint,16,opt,name=min_length,json=minLength,proto3" json:"min_length,omitempty"`*/
    public @string Pattern; /*`protobuf:"bytes,17,opt,name=pattern,proto3" json:"pattern,omitempty"`*/
    public int64 MaxItems; /*`protobuf:"varint,18,opt,name=max_items,json=maxItems,proto3" json:"max_items,omitempty"`*/
    public int64 MinItems; /*`protobuf:"varint,19,opt,name=min_items,json=minItems,proto3" json:"min_items,omitempty"`*/
    public bool UniqueItems; /*`protobuf:"varint,20,opt,name=unique_items,json=uniqueItems,proto3" json:"unique_items,omitempty"`*/
    public int64 MaxProperties; /*`protobuf:"varint,21,opt,name=max_properties,json=maxProperties,proto3" json:"max_properties,omitempty"`*/
    public int64 MinProperties; /*`protobuf:"varint,22,opt,name=min_properties,json=minProperties,proto3" json:"min_properties,omitempty"`*/
    public slice<@string> Required; /*`protobuf:"bytes,23,rep,name=required,proto3" json:"required,omitempty"`*/
    public slice<ж<Any>> Enum; /*`protobuf:"bytes,24,rep,name=enum,proto3" json:"enum,omitempty"`*/
    public @string Type; /*`protobuf:"bytes,25,opt,name=type,proto3" json:"type,omitempty"`*/
    public slice<ж<SchemaOrReference>> AllOf; /*`protobuf:"bytes,26,rep,name=all_of,json=allOf,proto3" json:"all_of,omitempty"`*/
    public slice<ж<SchemaOrReference>> OneOf; /*`protobuf:"bytes,27,rep,name=one_of,json=oneOf,proto3" json:"one_of,omitempty"`*/
    public slice<ж<SchemaOrReference>> AnyOf; /*`protobuf:"bytes,28,rep,name=any_of,json=anyOf,proto3" json:"any_of,omitempty"`*/
    public ж<Schema> Not; /*`protobuf:"bytes,29,opt,name=not,proto3" json:"not,omitempty"`*/
    public ж<ItemsItem> Items; /*`protobuf:"bytes,30,opt,name=items,proto3" json:"items,omitempty"`*/
    public ж<Properties> Properties; /*`protobuf:"bytes,31,opt,name=properties,proto3" json:"properties,omitempty"`*/
    public ж<AdditionalPropertiesItem> AdditionalProperties; /*`protobuf:"bytes,32,opt,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
    public ж<DefaultType> Default; /*`protobuf:"bytes,33,opt,name=default,proto3" json:"default,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,34,opt,name=description,proto3" json:"description,omitempty"`*/
    public @string Format; /*`protobuf:"bytes,35,opt,name=format,proto3" json:"format,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,36,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Schema();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 63);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Schema> Ꮡx) {
    return protoimpl.X.MessageStringOf(new SchemaжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Schema _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Schema> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 63);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Schema _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([63]));
}

internal static bool GetNullable⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Nullable;
    }
    return false;
}

internal static ж<Discriminator> GetDiscriminator⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Discriminator;
    }
    return default;
}

internal static bool GetReadOnly⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ReadOnly;
    }
    return false;
}

internal static bool GetWriteOnly⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.WriteOnly;
    }
    return false;
}

internal static ж<Xml> GetXml⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Xml;
    }
    return default;
}

internal static ж<ExternalDocs> GetExternalDocs⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ExternalDocs;
    }
    return default;
}

internal static ж<Any> GetExample⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Example;
    }
    return default;
}

internal static bool GetDeprecated⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Deprecated;
    }
    return false;
}

internal static @string GetTitle⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Title;
    }
    return "";
}

internal static float64 GetMultipleOf⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.MultipleOf;
    }
    return 0D;
}

internal static float64 GetMaximum⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Maximum;
    }
    return 0D;
}

internal static bool GetExclusiveMaximum⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ExclusiveMaximum;
    }
    return false;
}

internal static float64 GetMinimum⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Minimum;
    }
    return 0D;
}

internal static bool GetExclusiveMinimum⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ExclusiveMinimum;
    }
    return false;
}

internal static int64 GetMaxLength⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.MaxLength;
    }
    return 0;
}

internal static int64 GetMinLength⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.MinLength;
    }
    return 0;
}

internal static @string GetPattern⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Pattern;
    }
    return "";
}

internal static int64 GetMaxItems⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.MaxItems;
    }
    return 0;
}

internal static int64 GetMinItems⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.MinItems;
    }
    return 0;
}

internal static bool GetUniqueItems⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.UniqueItems;
    }
    return false;
}

internal static int64 GetMaxProperties⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.MaxProperties;
    }
    return 0;
}

internal static int64 GetMinProperties⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.MinProperties;
    }
    return 0;
}

internal static slice<@string> GetRequired⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Required;
    }
    return default;
}

internal static slice<ж<Any>> GetEnum⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Enum;
    }
    return default;
}

internal static @string ΔGetType⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Type;
    }
    return "";
}

internal static slice<ж<SchemaOrReference>> GetAllOf⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AllOf;
    }
    return default;
}

internal static slice<ж<SchemaOrReference>> GetOneOf⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.OneOf;
    }
    return default;
}

internal static slice<ж<SchemaOrReference>> GetAnyOf⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AnyOf;
    }
    return default;
}

internal static ж<Schema> GetNot⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Not;
    }
    return default;
}

internal static ж<ItemsItem> GetItems⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Items;
    }
    return default;
}

internal static ж<Properties> GetProperties⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Properties;
    }
    return default;
}

internal static ж<AdditionalPropertiesItem> GetAdditionalProperties⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

internal static ж<DefaultType> GetDefault⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Default;
    }
    return default;
}

internal static @string GetDescription⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static @string GetFormat⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Format;
    }
    return "";
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Schema> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct SchemaOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isSchemaOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<SchemaOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new SchemaOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 64);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<SchemaOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new SchemaOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref SchemaOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<SchemaOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 64);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref SchemaOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([64]));
}

internal static isSchemaOrReference_Oneof GetOneof⁔(/*this*/ ж<SchemaOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<Schema> GetSchema⁔(/*this*/ ж<SchemaOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<SchemaOrReference_Schema>>(ᐧ); if (ok) {
        return xΔ1.Schema;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<SchemaOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<SchemaOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isSchemaOrReference_Oneof {
    void isSchemaOrReference_Oneof();
}

partial struct SchemaOrReference_Schema {
    public ж<Schema> Schema; /*`protobuf:"bytes,1,opt,name=schema,proto3,oneof"`*/
}

partial struct SchemaOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isSchemaOrReference_Oneof⁔(/*this*/ ref SchemaOrReference_Schema _) { }

internal static void isSchemaOrReference_Oneof⁔(/*this*/ ref SchemaOrReference_Reference _) { }

partial struct SchemasOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedSchemaOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<SchemasOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new SchemasOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 65);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<SchemasOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new SchemasOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref SchemasOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<SchemasOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 65);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref SchemasOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([65]));
}

internal static slice<ж<NamedSchemaOrReference>> GetAdditionalProperties⁔(/*this*/ ж<SchemasOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct SecurityRequirement {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedStringArray>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<SecurityRequirement> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new SecurityRequirement();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 66);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<SecurityRequirement> Ꮡx) {
    return protoimpl.X.MessageStringOf(new SecurityRequirementжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref SecurityRequirement _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<SecurityRequirement> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 66);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref SecurityRequirement _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([66]));
}

internal static slice<ж<NamedStringArray>> GetAdditionalProperties⁔(/*this*/ ж<SecurityRequirement> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct SecurityScheme {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Type; /*`protobuf:"bytes,1,opt,name=type,proto3" json:"type,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,2,opt,name=description,proto3" json:"description,omitempty"`*/
    public @string Name; /*`protobuf:"bytes,3,opt,name=name,proto3" json:"name,omitempty"`*/
    public @string In; /*`protobuf:"bytes,4,opt,name=in,proto3" json:"in,omitempty"`*/
    public @string Scheme; /*`protobuf:"bytes,5,opt,name=scheme,proto3" json:"scheme,omitempty"`*/
    public @string BearerFormat; /*`protobuf:"bytes,6,opt,name=bearer_format,json=bearerFormat,proto3" json:"bearer_format,omitempty"`*/
    public ж<OauthFlows> Flows; /*`protobuf:"bytes,7,opt,name=flows,proto3" json:"flows,omitempty"`*/
    public @string OpenIdConnectUrl; /*`protobuf:"bytes,8,opt,name=open_id_connect_url,json=openIdConnectUrl,proto3" json:"open_id_connect_url,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,9,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new SecurityScheme();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 67);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    return protoimpl.X.MessageStringOf(new SecuritySchemeжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref SecurityScheme _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 67);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref SecurityScheme _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([67]));
}

internal static @string ΔGetType⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Type;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static @string GetName⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static @string GetIn⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.In;
    }
    return "";
}

internal static @string GetScheme⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Scheme;
    }
    return "";
}

internal static @string GetBearerFormat⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.BearerFormat;
    }
    return "";
}

internal static ж<OauthFlows> GetFlows⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Flows;
    }
    return default;
}

internal static @string GetOpenIdConnectUrl⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.OpenIdConnectUrl;
    }
    return "";
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<SecurityScheme> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct SecuritySchemeOrReference {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isSecuritySchemeOrReference_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<SecuritySchemeOrReference> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new SecuritySchemeOrReference();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 68);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<SecuritySchemeOrReference> Ꮡx) {
    return protoimpl.X.MessageStringOf(new SecuritySchemeOrReferenceжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref SecuritySchemeOrReference _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<SecuritySchemeOrReference> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 68);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref SecuritySchemeOrReference _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([68]));
}

internal static isSecuritySchemeOrReference_Oneof GetOneof⁔(/*this*/ ж<SecuritySchemeOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static ж<SecurityScheme> GetSecurityScheme⁔(/*this*/ ж<SecuritySchemeOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<SecuritySchemeOrReference_SecurityScheme>>(ᐧ); if (ok) {
        return xΔ1.SecurityScheme;
    }
    return default;
}

internal static ж<Reference> GetReference⁔(/*this*/ ж<SecuritySchemeOrReference> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<SecuritySchemeOrReference_Reference>>(ᐧ); if (ok) {
        return xΔ1.Reference;
    }
    return default;
}

public partial interface isSecuritySchemeOrReference_Oneof {
    void isSecuritySchemeOrReference_Oneof();
}

partial struct SecuritySchemeOrReference_SecurityScheme {
    public ж<SecurityScheme> SecurityScheme; /*`protobuf:"bytes,1,opt,name=security_scheme,json=securityScheme,proto3,oneof"`*/
}

partial struct SecuritySchemeOrReference_Reference {
    public ж<Reference> Reference; /*`protobuf:"bytes,2,opt,name=reference,proto3,oneof"`*/
}

internal static void isSecuritySchemeOrReference_Oneof⁔(/*this*/ ref SecuritySchemeOrReference_SecurityScheme _) { }

internal static void isSecuritySchemeOrReference_Oneof⁔(/*this*/ ref SecuritySchemeOrReference_Reference _) { }

partial struct SecuritySchemesOrReferences {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedSecuritySchemeOrReference>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<SecuritySchemesOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new SecuritySchemesOrReferences();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 69);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<SecuritySchemesOrReferences> Ꮡx) {
    return protoimpl.X.MessageStringOf(new SecuritySchemesOrReferencesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref SecuritySchemesOrReferences _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<SecuritySchemesOrReferences> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 69);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref SecuritySchemesOrReferences _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([69]));
}

internal static slice<ж<NamedSecuritySchemeOrReference>> GetAdditionalProperties⁔(/*this*/ ж<SecuritySchemesOrReferences> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Server {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Url; /*`protobuf:"bytes,1,opt,name=url,proto3" json:"url,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,2,opt,name=description,proto3" json:"description,omitempty"`*/
    public ж<ServerVariables> Variables; /*`protobuf:"bytes,3,opt,name=variables,proto3" json:"variables,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,4,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Server> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Server();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 70);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Server> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ServerжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Server _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Server> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 70);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Server _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([70]));
}

internal static @string GetUrl⁔(/*this*/ ж<Server> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Url;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<Server> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static ж<ServerVariables> GetVariables⁔(/*this*/ ж<Server> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Variables;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Server> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct ServerVariable {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<@string> Enum; /*`protobuf:"bytes,1,rep,name=enum,proto3" json:"enum,omitempty"`*/
    public @string Default; /*`protobuf:"bytes,2,opt,name=default,proto3" json:"default,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,3,opt,name=description,proto3" json:"description,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,4,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ServerVariable> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ServerVariable();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 71);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ServerVariable> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ServerVariableжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ServerVariable _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ServerVariable> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 71);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ServerVariable _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([71]));
}

internal static slice<@string> GetEnum⁔(/*this*/ ж<ServerVariable> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Enum;
    }
    return default;
}

internal static @string GetDefault⁔(/*this*/ ж<ServerVariable> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Default;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<ServerVariable> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<ServerVariable> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct ServerVariables {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedServerVariable>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ServerVariables> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ServerVariables();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 72);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ServerVariables> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ServerVariablesжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ServerVariables _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ServerVariables> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 72);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ServerVariables _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([72]));
}

internal static slice<ж<NamedServerVariable>> GetAdditionalProperties⁔(/*this*/ ж<ServerVariables> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct SpecificationExtension {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public isSpecificationExtension_Oneof Oneof; /*`protobuf_oneof:"oneof"`*/
}

internal static void Reset⁔(/*this*/ ж<SpecificationExtension> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new SpecificationExtension();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 73);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<SpecificationExtension> Ꮡx) {
    return protoimpl.X.MessageStringOf(new SpecificationExtensionжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref SpecificationExtension _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<SpecificationExtension> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 73);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref SpecificationExtension _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([73]));
}

internal static isSpecificationExtension_Oneof GetOneof⁔(/*this*/ ж<SpecificationExtension> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        return m.Oneof;
    }
    return default;
}

internal static float64 GetNumber⁔(/*this*/ ж<SpecificationExtension> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<SpecificationExtension_Number>>(ᐧ); if (ok) {
        return xΔ1.Number;
    }
    return 0D;
}

internal static bool GetBoolean⁔(/*this*/ ж<SpecificationExtension> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<SpecificationExtension_Boolean>>(ᐧ); if (ok) {
        return xΔ1.Boolean;
    }
    return false;
}

internal static @string GetString_⁔(/*this*/ ж<SpecificationExtension> Ꮡx) {
    var (xΔ1, ok) = Ꮡx.GetOneof()._<ж<SpecificationExtension_String_>>(ᐧ); if (ok) {
        return xΔ1.String_;
    }
    return "";
}

public partial interface isSpecificationExtension_Oneof {
    void isSpecificationExtension_Oneof();
}

partial struct SpecificationExtension_Number {
    public float64 Number; /*`protobuf:"fixed64,1,opt,name=number,proto3,oneof"`*/
}

partial struct SpecificationExtension_Boolean {
    public bool Boolean; /*`protobuf:"varint,2,opt,name=boolean,proto3,oneof"`*/
}

partial struct SpecificationExtension_String_ {
    public @string String_; /*`protobuf:"bytes,3,opt,name=string,proto3,oneof"`*/
}

internal static void isSpecificationExtension_Oneof⁔(/*this*/ ref SpecificationExtension_Number _) { }

internal static void isSpecificationExtension_Oneof⁔(/*this*/ ref SpecificationExtension_Boolean _) { }

internal static void isSpecificationExtension_Oneof⁔(/*this*/ ref SpecificationExtension_String_ _) { }

partial struct StringArray {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<@string> Value; /*`protobuf:"bytes,1,rep,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<StringArray> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new StringArray();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 74);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<StringArray> Ꮡx) {
    return protoimpl.X.MessageStringOf(new StringArrayжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref StringArray _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<StringArray> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 74);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref StringArray _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([74]));
}

internal static slice<@string> GetValue⁔(/*this*/ ж<StringArray> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct Strings {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public slice<ж<NamedString>> AdditionalProperties; /*`protobuf:"bytes,1,rep,name=additional_properties,json=additionalProperties,proto3" json:"additional_properties,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Strings> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Strings();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 75);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Strings> Ꮡx) {
    return protoimpl.X.MessageStringOf(new StringsжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Strings _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Strings> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 75);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Strings _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([75]));
}

internal static slice<ж<NamedString>> GetAdditionalProperties⁔(/*this*/ ж<Strings> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.AdditionalProperties;
    }
    return default;
}

partial struct Tag {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public @string Description; /*`protobuf:"bytes,2,opt,name=description,proto3" json:"description,omitempty"`*/
    public ж<ExternalDocs> ExternalDocs; /*`protobuf:"bytes,3,opt,name=external_docs,json=externalDocs,proto3" json:"external_docs,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,4,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Tag> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Tag();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 76);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Tag> Ꮡx) {
    return protoimpl.X.MessageStringOf(new TagжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Tag _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Tag> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 76);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Tag _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([76]));
}

internal static @string GetName⁔(/*this*/ ж<Tag> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static @string GetDescription⁔(/*this*/ ж<Tag> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Description;
    }
    return "";
}

internal static ж<ExternalDocs> GetExternalDocs⁔(/*this*/ ж<Tag> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ExternalDocs;
    }
    return default;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Tag> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

partial struct Xml {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Name; /*`protobuf:"bytes,1,opt,name=name,proto3" json:"name,omitempty"`*/
    public @string Namespace; /*`protobuf:"bytes,2,opt,name=namespace,proto3" json:"namespace,omitempty"`*/
    public @string Prefix; /*`protobuf:"bytes,3,opt,name=prefix,proto3" json:"prefix,omitempty"`*/
    public bool Attribute; /*`protobuf:"varint,4,opt,name=attribute,proto3" json:"attribute,omitempty"`*/
    public bool Wrapped; /*`protobuf:"varint,5,opt,name=wrapped,proto3" json:"wrapped,omitempty"`*/
    public slice<ж<NamedAny>> SpecificationExtension; /*`protobuf:"bytes,6,rep,name=specification_extension,json=specificationExtension,proto3" json:"specification_extension,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Xml> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Xml();
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 77);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Xml> Ꮡx) {
    return protoimpl.X.MessageStringOf(new XmlжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Xml _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Xml> Ꮡx) {
    var mi = Ꮡ(file_openapiv3_OpenAPIv3_proto_msgTypes, 77);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Xml _) {
    return (file_openapiv3_OpenAPIv3_proto_rawDescGZIP(), slice<nint>([77]));
}

internal static @string GetName⁔(/*this*/ ж<Xml> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Name;
    }
    return "";
}

internal static @string GetNamespace⁔(/*this*/ ж<Xml> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Namespace;
    }
    return "";
}

internal static @string GetPrefix⁔(/*this*/ ж<Xml> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Prefix;
    }
    return "";
}

internal static bool GetAttribute⁔(/*this*/ ж<Xml> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Attribute;
    }
    return false;
}

internal static bool GetWrapped⁔(/*this*/ ж<Xml> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Wrapped;
    }
    return false;
}

internal static slice<ж<NamedAny>> GetSpecificationExtension⁔(/*this*/ ж<Xml> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.SpecificationExtension;
    }
    return default;
}

public static protoreflect.FileDescriptor File_openapiv3_OpenAPIv3_proto;

[GoLazy] partial class lazyᴛfile_openapiv3_OpenAPIv3_proto_rawDesc { internal static slice<byte> file_openapiv3_OpenAPIv3_proto_rawDesc = [
    0x0a, 0x19, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x76, 0x33, 0x2f, 0x4f, 0x70, 0x65, 0x6e,
    0x41, 0x50, 0x49, 0x76, 0x33, 0x2e, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x12, 0x0a, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x1a, 0x19, 0x67, 0x6f, 0x6f, 0x67, 0x6c, 0x65, 0x2f,
    0x70, 0x72, 0x6f, 0x74, 0x6f, 0x62, 0x75, 0x66, 0x2f, 0x61, 0x6e, 0x79, 0x2e, 0x70, 0x72, 0x6f,
    0x74, 0x6f, 0x22, 0x90, 0x01, 0x0a, 0x18, 0x41, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61,
    0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x49, 0x74, 0x65, 0x6d, 0x12,
    0x4f, 0x0a, 0x13, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x5f, 0x6f, 0x72, 0x5f, 0x72, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61,
    0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x48, 0x00, 0x52, 0x11, 0x73,
    0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65,
    0x12, 0x1a, 0x0a, 0x07, 0x62, 0x6f, 0x6f, 0x6c, 0x65, 0x61, 0x6e, 0x18, 0x02, 0x20, 0x01, 0x28,
    0x08, 0x48, 0x00, 0x52, 0x07, 0x62, 0x6f, 0x6f, 0x6c, 0x65, 0x61, 0x6e, 0x42, 0x07, 0x0a, 0x05,
    0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x45, 0x0a, 0x03, 0x41, 0x6e, 0x79, 0x12, 0x2a, 0x0a, 0x05,
    0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x67, 0x6f,
    0x6f, 0x67, 0x6c, 0x65, 0x2e, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x62, 0x75, 0x66, 0x2e, 0x41, 0x6e,
    0x79, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x79, 0x61, 0x6d, 0x6c,
    0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x79, 0x61, 0x6d, 0x6c, 0x22, 0x79, 0x0a, 0x0f,
    0x41, 0x6e, 0x79, 0x4f, 0x72, 0x45, 0x78, 0x70, 0x72, 0x65, 0x73, 0x73, 0x69, 0x6f, 0x6e, 0x12,
    0x23, 0x0a, 0x03, 0x61, 0x6e, 0x79, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x0f, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e, 0x79, 0x48, 0x00, 0x52,
    0x03, 0x61, 0x6e, 0x79, 0x12, 0x38, 0x0a, 0x0a, 0x65, 0x78, 0x70, 0x72, 0x65, 0x73, 0x73, 0x69,
    0x6f, 0x6e, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x16, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x70, 0x72, 0x65, 0x73, 0x73, 0x69, 0x6f, 0x6e,
    0x48, 0x00, 0x52, 0x0a, 0x65, 0x78, 0x70, 0x72, 0x65, 0x73, 0x73, 0x69, 0x6f, 0x6e, 0x42, 0x07,
    0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x88, 0x01, 0x0a, 0x08, 0x43, 0x61, 0x6c, 0x6c,
    0x62, 0x61, 0x63, 0x6b, 0x12, 0x2d, 0x0a, 0x04, 0x70, 0x61, 0x74, 0x68, 0x18, 0x01, 0x20, 0x03,
    0x28, 0x0b, 0x32, 0x19, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x4e, 0x61, 0x6d, 0x65, 0x64, 0x50, 0x61, 0x74, 0x68, 0x49, 0x74, 0x65, 0x6d, 0x52, 0x04, 0x70,
    0x61, 0x74, 0x68, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61,
    0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x02,
    0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63,
    0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69,
    0x6f, 0x6e, 0x22, 0x89, 0x01, 0x0a, 0x13, 0x43, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b, 0x4f,
    0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x32, 0x0a, 0x08, 0x63, 0x61,
    0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x43, 0x61, 0x6c, 0x6c, 0x62, 0x61,
    0x63, 0x6b, 0x48, 0x00, 0x52, 0x08, 0x63, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b, 0x12, 0x35,
    0x0a, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28,
    0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52,
    0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x48, 0x00, 0x52, 0x09, 0x72, 0x65, 0x66, 0x65,
    0x72, 0x65, 0x6e, 0x63, 0x65, 0x42, 0x07, 0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x72,
    0x0a, 0x15, 0x43, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x12, 0x59, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74,
    0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73,
    0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x24, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x43, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63,
    0x6b, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x14, 0x61, 0x64,
    0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69,
    0x65, 0x73, 0x22, 0xac, 0x05, 0x0a, 0x0a, 0x43, 0x6f, 0x6d, 0x70, 0x6f, 0x6e, 0x65, 0x6e, 0x74,
    0x73, 0x12, 0x39, 0x0a, 0x07, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x73, 0x18, 0x01, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e,
    0x63, 0x65, 0x73, 0x52, 0x07, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x73, 0x12, 0x3f, 0x0a, 0x09,
    0x72, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x73, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x21, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x73,
    0x70, 0x6f, 0x6e, 0x73, 0x65, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x73, 0x52, 0x09, 0x72, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x73, 0x12, 0x42, 0x0a,
    0x0a, 0x70, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x73, 0x18, 0x03, 0x20, 0x01, 0x28,
    0x0b, 0x32, 0x22, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x50,
    0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72,
    0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x0a, 0x70, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72,
    0x73, 0x12, 0x3c, 0x0a, 0x08, 0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x73, 0x18, 0x04, 0x20,
    0x01, 0x28, 0x0b, 0x32, 0x20, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72,
    0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x08, 0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x73, 0x12,
    0x4c, 0x0a, 0x0e, 0x72, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x5f, 0x62, 0x6f, 0x64, 0x69, 0x65,
    0x73, 0x18, 0x05, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x25, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x69,
    0x65, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x0d,
    0x72, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x69, 0x65, 0x73, 0x12, 0x39, 0x0a,
    0x07, 0x68, 0x65, 0x61, 0x64, 0x65, 0x72, 0x73, 0x18, 0x06, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1f,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x48, 0x65, 0x61, 0x64,
    0x65, 0x72, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52,
    0x07, 0x68, 0x65, 0x61, 0x64, 0x65, 0x72, 0x73, 0x12, 0x52, 0x0a, 0x10, 0x73, 0x65, 0x63, 0x75,
    0x72, 0x69, 0x74, 0x79, 0x5f, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x65, 0x73, 0x18, 0x07, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x27, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x65, 0x73, 0x4f,
    0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x0f, 0x73, 0x65, 0x63,
    0x75, 0x72, 0x69, 0x74, 0x79, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x65, 0x73, 0x12, 0x33, 0x0a, 0x05,
    0x6c, 0x69, 0x6e, 0x6b, 0x73, 0x18, 0x08, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4c, 0x69, 0x6e, 0x6b, 0x73, 0x4f, 0x72,
    0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x05, 0x6c, 0x69, 0x6e, 0x6b,
    0x73, 0x12, 0x3f, 0x0a, 0x09, 0x63, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b, 0x73, 0x18, 0x09,
    0x20, 0x01, 0x28, 0x0b, 0x32, 0x21, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x43, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x09, 0x63, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63,
    0x6b, 0x73, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74,
    0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x0a, 0x20,
    0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69,
    0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f,
    0x6e, 0x22, 0x94, 0x01, 0x0a, 0x07, 0x43, 0x6f, 0x6e, 0x74, 0x61, 0x63, 0x74, 0x12, 0x12, 0x0a,
    0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d,
    0x65, 0x12, 0x10, 0x0a, 0x03, 0x75, 0x72, 0x6c, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x03,
    0x75, 0x72, 0x6c, 0x12, 0x14, 0x0a, 0x05, 0x65, 0x6d, 0x61, 0x69, 0x6c, 0x18, 0x03, 0x20, 0x01,
    0x28, 0x09, 0x52, 0x05, 0x65, 0x6d, 0x61, 0x69, 0x6c, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65,
    0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e,
    0x73, 0x69, 0x6f, 0x6e, 0x18, 0x04, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79,
    0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45,
    0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x66, 0x0a, 0x0b, 0x44, 0x65, 0x66, 0x61,
    0x75, 0x6c, 0x74, 0x54, 0x79, 0x70, 0x65, 0x12, 0x18, 0x0a, 0x06, 0x6e, 0x75, 0x6d, 0x62, 0x65,
    0x72, 0x18, 0x01, 0x20, 0x01, 0x28, 0x01, 0x48, 0x00, 0x52, 0x06, 0x6e, 0x75, 0x6d, 0x62, 0x65,
    0x72, 0x12, 0x1a, 0x0a, 0x07, 0x62, 0x6f, 0x6f, 0x6c, 0x65, 0x61, 0x6e, 0x18, 0x02, 0x20, 0x01,
    0x28, 0x08, 0x48, 0x00, 0x52, 0x07, 0x62, 0x6f, 0x6f, 0x6c, 0x65, 0x61, 0x6e, 0x12, 0x18, 0x0a,
    0x06, 0x73, 0x74, 0x72, 0x69, 0x6e, 0x67, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x48, 0x00, 0x52,
    0x06, 0x73, 0x74, 0x72, 0x69, 0x6e, 0x67, 0x42, 0x07, 0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66,
    0x22, 0xb2, 0x01, 0x0a, 0x0d, 0x44, 0x69, 0x73, 0x63, 0x72, 0x69, 0x6d, 0x69, 0x6e, 0x61, 0x74,
    0x6f, 0x72, 0x12, 0x23, 0x0a, 0x0d, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x79, 0x5f, 0x6e,
    0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0c, 0x70, 0x72, 0x6f, 0x70, 0x65,
    0x72, 0x74, 0x79, 0x4e, 0x61, 0x6d, 0x65, 0x12, 0x2d, 0x0a, 0x07, 0x6d, 0x61, 0x70, 0x70, 0x69,
    0x6e, 0x67, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x13, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x74, 0x72, 0x69, 0x6e, 0x67, 0x73, 0x52, 0x07, 0x6d,
    0x61, 0x70, 0x70, 0x69, 0x6e, 0x67, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66,
    0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f,
    0x6e, 0x18, 0x03, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73,
    0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65,
    0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0xc9, 0x03, 0x0a, 0x08, 0x44, 0x6f, 0x63, 0x75, 0x6d, 0x65,
    0x6e, 0x74, 0x12, 0x18, 0x0a, 0x07, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x18, 0x01, 0x20,
    0x01, 0x28, 0x09, 0x52, 0x07, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x12, 0x24, 0x0a, 0x04,
    0x69, 0x6e, 0x66, 0x6f, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x10, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x49, 0x6e, 0x66, 0x6f, 0x52, 0x04, 0x69, 0x6e,
    0x66, 0x6f, 0x12, 0x2c, 0x0a, 0x07, 0x73, 0x65, 0x72, 0x76, 0x65, 0x72, 0x73, 0x18, 0x03, 0x20,
    0x03, 0x28, 0x0b, 0x32, 0x12, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x52, 0x07, 0x73, 0x65, 0x72, 0x76, 0x65, 0x72, 0x73,
    0x12, 0x27, 0x0a, 0x05, 0x70, 0x61, 0x74, 0x68, 0x73, 0x18, 0x04, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x11, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x50, 0x61, 0x74,
    0x68, 0x73, 0x52, 0x05, 0x70, 0x61, 0x74, 0x68, 0x73, 0x12, 0x36, 0x0a, 0x0a, 0x63, 0x6f, 0x6d,
    0x70, 0x6f, 0x6e, 0x65, 0x6e, 0x74, 0x73, 0x18, 0x05, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x16, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x43, 0x6f, 0x6d, 0x70, 0x6f,
    0x6e, 0x65, 0x6e, 0x74, 0x73, 0x52, 0x0a, 0x63, 0x6f, 0x6d, 0x70, 0x6f, 0x6e, 0x65, 0x6e, 0x74,
    0x73, 0x12, 0x3b, 0x0a, 0x08, 0x73, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x18, 0x06, 0x20,
    0x03, 0x28, 0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x52, 0x65, 0x71, 0x75, 0x69, 0x72, 0x65,
    0x6d, 0x65, 0x6e, 0x74, 0x52, 0x08, 0x73, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x12, 0x23,
    0x0a, 0x04, 0x74, 0x61, 0x67, 0x73, 0x18, 0x07, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x0f, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x54, 0x61, 0x67, 0x52, 0x04, 0x74,
    0x61, 0x67, 0x73, 0x12, 0x3d, 0x0a, 0x0d, 0x65, 0x78, 0x74, 0x65, 0x72, 0x6e, 0x61, 0x6c, 0x5f,
    0x64, 0x6f, 0x63, 0x73, 0x18, 0x08, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x18, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x74, 0x65, 0x72, 0x6e, 0x61, 0x6c,
    0x44, 0x6f, 0x63, 0x73, 0x52, 0x0c, 0x65, 0x78, 0x74, 0x65, 0x72, 0x6e, 0x61, 0x6c, 0x44, 0x6f,
    0x63, 0x73, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74,
    0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x09, 0x20,
    0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69,
    0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f,
    0x6e, 0x22, 0x8e, 0x02, 0x0a, 0x08, 0x45, 0x6e, 0x63, 0x6f, 0x64, 0x69, 0x6e, 0x67, 0x12, 0x21,
    0x0a, 0x0c, 0x63, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74, 0x5f, 0x74, 0x79, 0x70, 0x65, 0x18, 0x01,
    0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x63, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74, 0x54, 0x79, 0x70,
    0x65, 0x12, 0x39, 0x0a, 0x07, 0x68, 0x65, 0x61, 0x64, 0x65, 0x72, 0x73, 0x18, 0x02, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x48, 0x65, 0x61, 0x64, 0x65, 0x72, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e,
    0x63, 0x65, 0x73, 0x52, 0x07, 0x68, 0x65, 0x61, 0x64, 0x65, 0x72, 0x73, 0x12, 0x14, 0x0a, 0x05,
    0x73, 0x74, 0x79, 0x6c, 0x65, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x52, 0x05, 0x73, 0x74, 0x79,
    0x6c, 0x65, 0x12, 0x18, 0x0a, 0x07, 0x65, 0x78, 0x70, 0x6c, 0x6f, 0x64, 0x65, 0x18, 0x04, 0x20,
    0x01, 0x28, 0x08, 0x52, 0x07, 0x65, 0x78, 0x70, 0x6c, 0x6f, 0x64, 0x65, 0x12, 0x25, 0x0a, 0x0e,
    0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x5f, 0x72, 0x65, 0x73, 0x65, 0x72, 0x76, 0x65, 0x64, 0x18, 0x05,
    0x20, 0x01, 0x28, 0x08, 0x52, 0x0d, 0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x52, 0x65, 0x73, 0x65, 0x72,
    0x76, 0x65, 0x64, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61,
    0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x06,
    0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63,
    0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69,
    0x6f, 0x6e, 0x22, 0x5b, 0x0a, 0x09, 0x45, 0x6e, 0x63, 0x6f, 0x64, 0x69, 0x6e, 0x67, 0x73, 0x12,
    0x4e, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72,
    0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x19,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65,
    0x64, 0x45, 0x6e, 0x63, 0x6f, 0x64, 0x69, 0x6e, 0x67, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74,
    0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22,
    0xe2, 0x01, 0x0a, 0x07, 0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x12, 0x18, 0x0a, 0x07, 0x73,
    0x75, 0x6d, 0x6d, 0x61, 0x72, 0x79, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07, 0x73, 0x75,
    0x6d, 0x6d, 0x61, 0x72, 0x79, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70,
    0x74, 0x69, 0x6f, 0x6e, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63,
    0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x25, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65,
    0x18, 0x03, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x0f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e, 0x79, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x12, 0x25,
    0x0a, 0x0e, 0x65, 0x78, 0x74, 0x65, 0x72, 0x6e, 0x61, 0x6c, 0x5f, 0x76, 0x61, 0x6c, 0x75, 0x65,
    0x18, 0x04, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0d, 0x65, 0x78, 0x74, 0x65, 0x72, 0x6e, 0x61, 0x6c,
    0x56, 0x61, 0x6c, 0x75, 0x65, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69,
    0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e,
    0x18, 0x05, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70,
    0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e,
    0x73, 0x69, 0x6f, 0x6e, 0x22, 0x85, 0x01, 0x0a, 0x12, 0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65,
    0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x2f, 0x0a, 0x07, 0x65,
    0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x13, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c,
    0x65, 0x48, 0x00, 0x52, 0x07, 0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x12, 0x35, 0x0a, 0x09,
    0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x48, 0x00, 0x52, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65,
    0x6e, 0x63, 0x65, 0x42, 0x07, 0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x70, 0x0a, 0x14,
    0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65,
    0x6e, 0x63, 0x65, 0x73, 0x12, 0x58, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e,
    0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20,
    0x03, 0x28, 0x0b, 0x32, 0x23, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x4f, 0x72, 0x52,
    0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69,
    0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0x57,
    0x0a, 0x0a, 0x45, 0x78, 0x70, 0x72, 0x65, 0x73, 0x73, 0x69, 0x6f, 0x6e, 0x12, 0x49, 0x0a, 0x15,
    0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65,
    0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e,
    0x79, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f,
    0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0x91, 0x01, 0x0a, 0x0c, 0x45, 0x78, 0x74, 0x65,
    0x72, 0x6e, 0x61, 0x6c, 0x44, 0x6f, 0x63, 0x73, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63,
    0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64,
    0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x10, 0x0a, 0x03, 0x75, 0x72,
    0x6c, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x03, 0x75, 0x72, 0x6c, 0x12, 0x4d, 0x0a, 0x17,
    0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78,
    0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x03, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64,
    0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69,
    0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x8a, 0x04, 0x0a, 0x06,
    0x48, 0x65, 0x61, 0x64, 0x65, 0x72, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69,
    0x70, 0x74, 0x69, 0x6f, 0x6e, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73,
    0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x1a, 0x0a, 0x08, 0x72, 0x65, 0x71, 0x75,
    0x69, 0x72, 0x65, 0x64, 0x18, 0x02, 0x20, 0x01, 0x28, 0x08, 0x52, 0x08, 0x72, 0x65, 0x71, 0x75,
    0x69, 0x72, 0x65, 0x64, 0x12, 0x1e, 0x0a, 0x0a, 0x64, 0x65, 0x70, 0x72, 0x65, 0x63, 0x61, 0x74,
    0x65, 0x64, 0x18, 0x03, 0x20, 0x01, 0x28, 0x08, 0x52, 0x0a, 0x64, 0x65, 0x70, 0x72, 0x65, 0x63,
    0x61, 0x74, 0x65, 0x64, 0x12, 0x2a, 0x0a, 0x11, 0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x5f, 0x65, 0x6d,
    0x70, 0x74, 0x79, 0x5f, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x04, 0x20, 0x01, 0x28, 0x08, 0x52,
    0x0f, 0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x45, 0x6d, 0x70, 0x74, 0x79, 0x56, 0x61, 0x6c, 0x75, 0x65,
    0x12, 0x14, 0x0a, 0x05, 0x73, 0x74, 0x79, 0x6c, 0x65, 0x18, 0x05, 0x20, 0x01, 0x28, 0x09, 0x52,
    0x05, 0x73, 0x74, 0x79, 0x6c, 0x65, 0x12, 0x18, 0x0a, 0x07, 0x65, 0x78, 0x70, 0x6c, 0x6f, 0x64,
    0x65, 0x18, 0x06, 0x20, 0x01, 0x28, 0x08, 0x52, 0x07, 0x65, 0x78, 0x70, 0x6c, 0x6f, 0x64, 0x65,
    0x12, 0x25, 0x0a, 0x0e, 0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x5f, 0x72, 0x65, 0x73, 0x65, 0x72, 0x76,
    0x65, 0x64, 0x18, 0x07, 0x20, 0x01, 0x28, 0x08, 0x52, 0x0d, 0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x52,
    0x65, 0x73, 0x65, 0x72, 0x76, 0x65, 0x64, 0x12, 0x35, 0x0a, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d,
    0x61, 0x18, 0x08, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x12, 0x29,
    0x0a, 0x07, 0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x18, 0x09, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x0f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e, 0x79,
    0x52, 0x07, 0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x12, 0x3c, 0x0a, 0x08, 0x65, 0x78, 0x61,
    0x6d, 0x70, 0x6c, 0x65, 0x73, 0x18, 0x0a, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x20, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65,
    0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x08, 0x65,
    0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x73, 0x12, 0x30, 0x0a, 0x07, 0x63, 0x6f, 0x6e, 0x74, 0x65,
    0x6e, 0x74, 0x18, 0x0b, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x16, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4d, 0x65, 0x64, 0x69, 0x61, 0x54, 0x79, 0x70, 0x65, 0x73,
    0x52, 0x07, 0x63, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65,
    0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e,
    0x73, 0x69, 0x6f, 0x6e, 0x18, 0x0c, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79,
    0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45,
    0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x81, 0x01, 0x0a, 0x11, 0x48, 0x65, 0x61,
    0x64, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x2c,
    0x0a, 0x06, 0x68, 0x65, 0x61, 0x64, 0x65, 0x72, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x12,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x48, 0x65, 0x61, 0x64,
    0x65, 0x72, 0x48, 0x00, 0x52, 0x06, 0x68, 0x65, 0x61, 0x64, 0x65, 0x72, 0x12, 0x35, 0x0a, 0x09,
    0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x48, 0x00, 0x52, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65,
    0x6e, 0x63, 0x65, 0x42, 0x07, 0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x6e, 0x0a, 0x13,
    0x48, 0x65, 0x61, 0x64, 0x65, 0x72, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e,
    0x63, 0x65, 0x73, 0x12, 0x57, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61,
    0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03,
    0x28, 0x0b, 0x32, 0x22, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x4e, 0x61, 0x6d, 0x65, 0x64, 0x48, 0x65, 0x61, 0x64, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e,
    0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0xc9, 0x02, 0x0a,
    0x04, 0x49, 0x6e, 0x66, 0x6f, 0x12, 0x14, 0x0a, 0x05, 0x74, 0x69, 0x74, 0x6c, 0x65, 0x18, 0x01,
    0x20, 0x01, 0x28, 0x09, 0x52, 0x05, 0x74, 0x69, 0x74, 0x6c, 0x65, 0x12, 0x20, 0x0a, 0x0b, 0x64,
    0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09,
    0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x28, 0x0a,
    0x10, 0x74, 0x65, 0x72, 0x6d, 0x73, 0x5f, 0x6f, 0x66, 0x5f, 0x73, 0x65, 0x72, 0x76, 0x69, 0x63,
    0x65, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0e, 0x74, 0x65, 0x72, 0x6d, 0x73, 0x4f, 0x66,
    0x53, 0x65, 0x72, 0x76, 0x69, 0x63, 0x65, 0x12, 0x2d, 0x0a, 0x07, 0x63, 0x6f, 0x6e, 0x74, 0x61,
    0x63, 0x74, 0x18, 0x04, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x13, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x43, 0x6f, 0x6e, 0x74, 0x61, 0x63, 0x74, 0x52, 0x07, 0x63,
    0x6f, 0x6e, 0x74, 0x61, 0x63, 0x74, 0x12, 0x2d, 0x0a, 0x07, 0x6c, 0x69, 0x63, 0x65, 0x6e, 0x73,
    0x65, 0x18, 0x05, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x13, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4c, 0x69, 0x63, 0x65, 0x6e, 0x73, 0x65, 0x52, 0x07, 0x6c, 0x69,
    0x63, 0x65, 0x6e, 0x73, 0x65, 0x12, 0x18, 0x0a, 0x07, 0x76, 0x65, 0x72, 0x73, 0x69, 0x6f, 0x6e,
    0x18, 0x06, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07, 0x76, 0x65, 0x72, 0x73, 0x69, 0x6f, 0x6e, 0x12,
    0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e,
    0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x07, 0x20, 0x03, 0x28, 0x0b,
    0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61,
    0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63,
    0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x12, 0x18,
    0x0a, 0x07, 0x73, 0x75, 0x6d, 0x6d, 0x61, 0x72, 0x79, 0x18, 0x08, 0x20, 0x01, 0x28, 0x09, 0x52,
    0x07, 0x73, 0x75, 0x6d, 0x6d, 0x61, 0x72, 0x79, 0x22, 0x5a, 0x0a, 0x09, 0x49, 0x74, 0x65, 0x6d,
    0x73, 0x49, 0x74, 0x65, 0x6d, 0x12, 0x4d, 0x0a, 0x13, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x5f,
    0x6f, 0x72, 0x5f, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x18, 0x01, 0x20, 0x03,
    0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x52, 0x11, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72,
    0x65, 0x6e, 0x63, 0x65, 0x22, 0x7e, 0x0a, 0x07, 0x4c, 0x69, 0x63, 0x65, 0x6e, 0x73, 0x65, 0x12,
    0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e,
    0x61, 0x6d, 0x65, 0x12, 0x10, 0x0a, 0x03, 0x75, 0x72, 0x6c, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09,
    0x52, 0x03, 0x75, 0x72, 0x6c, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69,
    0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e,
    0x18, 0x03, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70,
    0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e,
    0x73, 0x69, 0x6f, 0x6e, 0x22, 0xe8, 0x02, 0x0a, 0x04, 0x4c, 0x69, 0x6e, 0x6b, 0x12, 0x23, 0x0a,
    0x0d, 0x6f, 0x70, 0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x72, 0x65, 0x66, 0x18, 0x01,
    0x20, 0x01, 0x28, 0x09, 0x52, 0x0c, 0x6f, 0x70, 0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x52,
    0x65, 0x66, 0x12, 0x21, 0x0a, 0x0c, 0x6f, 0x70, 0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f,
    0x69, 0x64, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x6f, 0x70, 0x65, 0x72, 0x61, 0x74,
    0x69, 0x6f, 0x6e, 0x49, 0x64, 0x12, 0x3b, 0x0a, 0x0a, 0x70, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74,
    0x65, 0x72, 0x73, 0x18, 0x03, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1b, 0x2e, 0x6f, 0x70, 0x65, 0x6e,
    0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e, 0x79, 0x4f, 0x72, 0x45, 0x78, 0x70, 0x72,
    0x65, 0x73, 0x73, 0x69, 0x6f, 0x6e, 0x52, 0x0a, 0x70, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65,
    0x72, 0x73, 0x12, 0x3e, 0x0a, 0x0c, 0x72, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x5f, 0x62, 0x6f,
    0x64, 0x79, 0x18, 0x04, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1b, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e, 0x79, 0x4f, 0x72, 0x45, 0x78, 0x70, 0x72, 0x65,
    0x73, 0x73, 0x69, 0x6f, 0x6e, 0x52, 0x0b, 0x72, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f,
    0x64, 0x79, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f,
    0x6e, 0x18, 0x05, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70,
    0x74, 0x69, 0x6f, 0x6e, 0x12, 0x2a, 0x0a, 0x06, 0x73, 0x65, 0x72, 0x76, 0x65, 0x72, 0x18, 0x06,
    0x20, 0x01, 0x28, 0x0b, 0x32, 0x12, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x52, 0x06, 0x73, 0x65, 0x72, 0x76, 0x65, 0x72,
    0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f,
    0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x07, 0x20, 0x03, 0x28,
    0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e,
    0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69,
    0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22,
    0x79, 0x0a, 0x0f, 0x4c, 0x69, 0x6e, 0x6b, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e,
    0x63, 0x65, 0x12, 0x26, 0x0a, 0x04, 0x6c, 0x69, 0x6e, 0x6b, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b,
    0x32, 0x10, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4c, 0x69,
    0x6e, 0x6b, 0x48, 0x00, 0x52, 0x04, 0x6c, 0x69, 0x6e, 0x6b, 0x12, 0x35, 0x0a, 0x09, 0x72, 0x65,
    0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x66, 0x65, 0x72,
    0x65, 0x6e, 0x63, 0x65, 0x48, 0x00, 0x52, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x42, 0x07, 0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x6a, 0x0a, 0x11, 0x4c, 0x69,
    0x6e, 0x6b, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x12,
    0x55, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72,
    0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x20,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65,
    0x64, 0x4c, 0x69, 0x6e, 0x6b, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65,
    0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70,
    0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0xad, 0x02, 0x0a, 0x09, 0x4d, 0x65, 0x64, 0x69, 0x61,
    0x54, 0x79, 0x70, 0x65, 0x12, 0x35, 0x0a, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x18, 0x01,
    0x20, 0x01, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65,
    0x6e, 0x63, 0x65, 0x52, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x12, 0x29, 0x0a, 0x07, 0x65,
    0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x0f, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e, 0x79, 0x52, 0x07, 0x65,
    0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x12, 0x3c, 0x0a, 0x08, 0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c,
    0x65, 0x73, 0x18, 0x03, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x20, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x73, 0x4f, 0x72,
    0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x08, 0x65, 0x78, 0x61, 0x6d,
    0x70, 0x6c, 0x65, 0x73, 0x12, 0x31, 0x0a, 0x08, 0x65, 0x6e, 0x63, 0x6f, 0x64, 0x69, 0x6e, 0x67,
    0x18, 0x04, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x45, 0x6e, 0x63, 0x6f, 0x64, 0x69, 0x6e, 0x67, 0x73, 0x52, 0x08, 0x65,
    0x6e, 0x63, 0x6f, 0x64, 0x69, 0x6e, 0x67, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69,
    0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69,
    0x6f, 0x6e, 0x18, 0x05, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16,
    0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74,
    0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x5d, 0x0a, 0x0a, 0x4d, 0x65, 0x64, 0x69, 0x61, 0x54,
    0x79, 0x70, 0x65, 0x73, 0x12, 0x4f, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e,
    0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20,
    0x03, 0x28, 0x0b, 0x32, 0x1a, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x4d, 0x65, 0x64, 0x69, 0x61, 0x54, 0x79, 0x70, 0x65, 0x52,
    0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65,
    0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0x45, 0x0a, 0x08, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e,
    0x79, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52,
    0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x25, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02,
    0x20, 0x01, 0x28, 0x0b, 0x32, 0x0f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x41, 0x6e, 0x79, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x65, 0x0a, 0x18,
    0x4e, 0x61, 0x6d, 0x65, 0x64, 0x43, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b, 0x4f, 0x72, 0x52,
    0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65,
    0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x35, 0x0a, 0x05,
    0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x43, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63,
    0x6b, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x05, 0x76, 0x61,
    0x6c, 0x75, 0x65, 0x22, 0x4f, 0x0a, 0x0d, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x45, 0x6e, 0x63, 0x6f,
    0x64, 0x69, 0x6e, 0x67, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01,
    0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x2a, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75,
    0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x6e, 0x63, 0x6f, 0x64, 0x69, 0x6e, 0x67, 0x52, 0x05, 0x76,
    0x61, 0x6c, 0x75, 0x65, 0x22, 0x63, 0x0a, 0x17, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x45, 0x78, 0x61,
    0x6d, 0x70, 0x6c, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12,
    0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e,
    0x61, 0x6d, 0x65, 0x12, 0x34, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x1e, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e,
    0x63, 0x65, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x61, 0x0a, 0x16, 0x4e, 0x61, 0x6d,
    0x65, 0x64, 0x48, 0x65, 0x61, 0x64, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65,
    0x6e, 0x63, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28,
    0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x33, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65,
    0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x48, 0x65, 0x61, 0x64, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65,
    0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x5d, 0x0a, 0x14,
    0x4e, 0x61, 0x6d, 0x65, 0x64, 0x4c, 0x69, 0x6e, 0x6b, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72,
    0x65, 0x6e, 0x63, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01,
    0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x31, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75,
    0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1b, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4c, 0x69, 0x6e, 0x6b, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72,
    0x65, 0x6e, 0x63, 0x65, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x51, 0x0a, 0x0e, 0x4e,
    0x61, 0x6d, 0x65, 0x64, 0x4d, 0x65, 0x64, 0x69, 0x61, 0x54, 0x79, 0x70, 0x65, 0x12, 0x12, 0x0a,
    0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d,
    0x65, 0x12, 0x2b, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b,
    0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4d, 0x65,
    0x64, 0x69, 0x61, 0x54, 0x79, 0x70, 0x65, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x67,
    0x0a, 0x19, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x50, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72,
    0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e,
    0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12,
    0x36, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x20,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x50, 0x61, 0x72, 0x61,
    0x6d, 0x65, 0x74, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65,
    0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x4f, 0x0a, 0x0d, 0x4e, 0x61, 0x6d, 0x65, 0x64,
    0x50, 0x61, 0x74, 0x68, 0x49, 0x74, 0x65, 0x6d, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65,
    0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x2a, 0x0a, 0x05,
    0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x50, 0x61, 0x74, 0x68, 0x49, 0x74, 0x65,
    0x6d, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x6b, 0x0a, 0x1b, 0x4e, 0x61, 0x6d, 0x65,
    0x64, 0x52, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x79, 0x4f, 0x72, 0x52, 0x65,
    0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18,
    0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x38, 0x0a, 0x05, 0x76,
    0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x22, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42,
    0x6f, 0x64, 0x79, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x05,
    0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x65, 0x0a, 0x18, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x52, 0x65,
    0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52,
    0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x35, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02,
    0x20, 0x01, 0x28, 0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x52, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65,
    0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x61, 0x0a, 0x16,
    0x4e, 0x61, 0x6d, 0x65, 0x64, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01,
    0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x33, 0x0a, 0x05, 0x76, 0x61,
    0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e,
    0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52,
    0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22,
    0x71, 0x0a, 0x1e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79,
    0x53, 0x63, 0x68, 0x65, 0x6d, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52,
    0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x3b, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02,
    0x20, 0x01, 0x28, 0x0b, 0x32, 0x25, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x65,
    0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x05, 0x76, 0x61, 0x6c,
    0x75, 0x65, 0x22, 0x5b, 0x0a, 0x13, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x53, 0x65, 0x72, 0x76, 0x65,
    0x72, 0x56, 0x61, 0x72, 0x69, 0x61, 0x62, 0x6c, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d,
    0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x30, 0x0a,
    0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1a, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72,
    0x56, 0x61, 0x72, 0x69, 0x61, 0x62, 0x6c, 0x65, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22,
    0x37, 0x0a, 0x0b, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x53, 0x74, 0x72, 0x69, 0x6e, 0x67, 0x12, 0x12,
    0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61,
    0x6d, 0x65, 0x12, 0x14, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28,
    0x09, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x55, 0x0a, 0x10, 0x4e, 0x61, 0x6d, 0x65,
    0x64, 0x53, 0x74, 0x72, 0x69, 0x6e, 0x67, 0x41, 0x72, 0x72, 0x61, 0x79, 0x12, 0x12, 0x0a, 0x04,
    0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65,
    0x12, 0x2d, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x17, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x74, 0x72,
    0x69, 0x6e, 0x67, 0x41, 0x72, 0x72, 0x61, 0x79, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22,
    0xf2, 0x01, 0x0a, 0x09, 0x4f, 0x61, 0x75, 0x74, 0x68, 0x46, 0x6c, 0x6f, 0x77, 0x12, 0x2b, 0x0a,
    0x11, 0x61, 0x75, 0x74, 0x68, 0x6f, 0x72, 0x69, 0x7a, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x75,
    0x72, 0x6c, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x10, 0x61, 0x75, 0x74, 0x68, 0x6f, 0x72,
    0x69, 0x7a, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x55, 0x72, 0x6c, 0x12, 0x1b, 0x0a, 0x09, 0x74, 0x6f,
    0x6b, 0x65, 0x6e, 0x5f, 0x75, 0x72, 0x6c, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x08, 0x74,
    0x6f, 0x6b, 0x65, 0x6e, 0x55, 0x72, 0x6c, 0x12, 0x1f, 0x0a, 0x0b, 0x72, 0x65, 0x66, 0x72, 0x65,
    0x73, 0x68, 0x5f, 0x75, 0x72, 0x6c, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0a, 0x72, 0x65,
    0x66, 0x72, 0x65, 0x73, 0x68, 0x55, 0x72, 0x6c, 0x12, 0x2b, 0x0a, 0x06, 0x73, 0x63, 0x6f, 0x70,
    0x65, 0x73, 0x18, 0x04, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x13, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x74, 0x72, 0x69, 0x6e, 0x67, 0x73, 0x52, 0x06, 0x73,
    0x63, 0x6f, 0x70, 0x65, 0x73, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69,
    0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e,
    0x18, 0x05, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70,
    0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e,
    0x73, 0x69, 0x6f, 0x6e, 0x22, 0xcd, 0x02, 0x0a, 0x0a, 0x4f, 0x61, 0x75, 0x74, 0x68, 0x46, 0x6c,
    0x6f, 0x77, 0x73, 0x12, 0x31, 0x0a, 0x08, 0x69, 0x6d, 0x70, 0x6c, 0x69, 0x63, 0x69, 0x74, 0x18,
    0x01, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x4f, 0x61, 0x75, 0x74, 0x68, 0x46, 0x6c, 0x6f, 0x77, 0x52, 0x08, 0x69, 0x6d,
    0x70, 0x6c, 0x69, 0x63, 0x69, 0x74, 0x12, 0x31, 0x0a, 0x08, 0x70, 0x61, 0x73, 0x73, 0x77, 0x6f,
    0x72, 0x64, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4f, 0x61, 0x75, 0x74, 0x68, 0x46, 0x6c, 0x6f, 0x77, 0x52,
    0x08, 0x70, 0x61, 0x73, 0x73, 0x77, 0x6f, 0x72, 0x64, 0x12, 0x44, 0x0a, 0x12, 0x63, 0x6c, 0x69,
    0x65, 0x6e, 0x74, 0x5f, 0x63, 0x72, 0x65, 0x64, 0x65, 0x6e, 0x74, 0x69, 0x61, 0x6c, 0x73, 0x18,
    0x03, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x4f, 0x61, 0x75, 0x74, 0x68, 0x46, 0x6c, 0x6f, 0x77, 0x52, 0x11, 0x63, 0x6c,
    0x69, 0x65, 0x6e, 0x74, 0x43, 0x72, 0x65, 0x64, 0x65, 0x6e, 0x74, 0x69, 0x61, 0x6c, 0x73, 0x12,
    0x44, 0x0a, 0x12, 0x61, 0x75, 0x74, 0x68, 0x6f, 0x72, 0x69, 0x7a, 0x61, 0x74, 0x69, 0x6f, 0x6e,
    0x5f, 0x63, 0x6f, 0x64, 0x65, 0x18, 0x04, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4f, 0x61, 0x75, 0x74, 0x68, 0x46, 0x6c,
    0x6f, 0x77, 0x52, 0x11, 0x61, 0x75, 0x74, 0x68, 0x6f, 0x72, 0x69, 0x7a, 0x61, 0x74, 0x69, 0x6f,
    0x6e, 0x43, 0x6f, 0x64, 0x65, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69,
    0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e,
    0x18, 0x05, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70,
    0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e,
    0x73, 0x69, 0x6f, 0x6e, 0x22, 0x53, 0x0a, 0x06, 0x4f, 0x62, 0x6a, 0x65, 0x63, 0x74, 0x12, 0x49,
    0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f,
    0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64,
    0x41, 0x6e, 0x79, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50,
    0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0x96, 0x05, 0x0a, 0x09, 0x4f, 0x70,
    0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x12, 0x0a, 0x04, 0x74, 0x61, 0x67, 0x73, 0x18,
    0x01, 0x20, 0x03, 0x28, 0x09, 0x52, 0x04, 0x74, 0x61, 0x67, 0x73, 0x12, 0x18, 0x0a, 0x07, 0x73,
    0x75, 0x6d, 0x6d, 0x61, 0x72, 0x79, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07, 0x73, 0x75,
    0x6d, 0x6d, 0x61, 0x72, 0x79, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70,
    0x74, 0x69, 0x6f, 0x6e, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63,
    0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x3d, 0x0a, 0x0d, 0x65, 0x78, 0x74, 0x65, 0x72,
    0x6e, 0x61, 0x6c, 0x5f, 0x64, 0x6f, 0x63, 0x73, 0x18, 0x04, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x18,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x74, 0x65,
    0x72, 0x6e, 0x61, 0x6c, 0x44, 0x6f, 0x63, 0x73, 0x52, 0x0c, 0x65, 0x78, 0x74, 0x65, 0x72, 0x6e,
    0x61, 0x6c, 0x44, 0x6f, 0x63, 0x73, 0x12, 0x21, 0x0a, 0x0c, 0x6f, 0x70, 0x65, 0x72, 0x61, 0x74,
    0x69, 0x6f, 0x6e, 0x5f, 0x69, 0x64, 0x18, 0x05, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x6f, 0x70,
    0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x49, 0x64, 0x12, 0x40, 0x0a, 0x0a, 0x70, 0x61, 0x72,
    0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x73, 0x18, 0x06, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x20, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x50, 0x61, 0x72, 0x61, 0x6d,
    0x65, 0x74, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52,
    0x0a, 0x70, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x73, 0x12, 0x45, 0x0a, 0x0c, 0x72,
    0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x5f, 0x62, 0x6f, 0x64, 0x79, 0x18, 0x07, 0x20, 0x01, 0x28,
    0x0b, 0x32, 0x22, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52,
    0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x79, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65,
    0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x0b, 0x72, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f,
    0x64, 0x79, 0x12, 0x33, 0x0a, 0x09, 0x72, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x73, 0x18,
    0x08, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x52, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x73, 0x52, 0x09, 0x72, 0x65,
    0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x73, 0x12, 0x3f, 0x0a, 0x09, 0x63, 0x61, 0x6c, 0x6c, 0x62,
    0x61, 0x63, 0x6b, 0x73, 0x18, 0x09, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x21, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x43, 0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b,
    0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x09, 0x63,
    0x61, 0x6c, 0x6c, 0x62, 0x61, 0x63, 0x6b, 0x73, 0x12, 0x1e, 0x0a, 0x0a, 0x64, 0x65, 0x70, 0x72,
    0x65, 0x63, 0x61, 0x74, 0x65, 0x64, 0x18, 0x0a, 0x20, 0x01, 0x28, 0x08, 0x52, 0x0a, 0x64, 0x65,
    0x70, 0x72, 0x65, 0x63, 0x61, 0x74, 0x65, 0x64, 0x12, 0x3b, 0x0a, 0x08, 0x73, 0x65, 0x63, 0x75,
    0x72, 0x69, 0x74, 0x79, 0x18, 0x0b, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79,
    0x52, 0x65, 0x71, 0x75, 0x69, 0x72, 0x65, 0x6d, 0x65, 0x6e, 0x74, 0x52, 0x08, 0x73, 0x65, 0x63,
    0x75, 0x72, 0x69, 0x74, 0x79, 0x12, 0x2c, 0x0a, 0x07, 0x73, 0x65, 0x72, 0x76, 0x65, 0x72, 0x73,
    0x18, 0x0c, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x12, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x52, 0x07, 0x73, 0x65, 0x72, 0x76,
    0x65, 0x72, 0x73, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61,
    0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x0d,
    0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76,
    0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63,
    0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69,
    0x6f, 0x6e, 0x22, 0xb1, 0x04, 0x0a, 0x09, 0x50, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72,
    0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04,
    0x6e, 0x61, 0x6d, 0x65, 0x12, 0x0e, 0x0a, 0x02, 0x69, 0x6e, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09,
    0x52, 0x02, 0x69, 0x6e, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74,
    0x69, 0x6f, 0x6e, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72,
    0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x1a, 0x0a, 0x08, 0x72, 0x65, 0x71, 0x75, 0x69, 0x72,
    0x65, 0x64, 0x18, 0x04, 0x20, 0x01, 0x28, 0x08, 0x52, 0x08, 0x72, 0x65, 0x71, 0x75, 0x69, 0x72,
    0x65, 0x64, 0x12, 0x1e, 0x0a, 0x0a, 0x64, 0x65, 0x70, 0x72, 0x65, 0x63, 0x61, 0x74, 0x65, 0x64,
    0x18, 0x05, 0x20, 0x01, 0x28, 0x08, 0x52, 0x0a, 0x64, 0x65, 0x70, 0x72, 0x65, 0x63, 0x61, 0x74,
    0x65, 0x64, 0x12, 0x2a, 0x0a, 0x11, 0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x5f, 0x65, 0x6d, 0x70, 0x74,
    0x79, 0x5f, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x06, 0x20, 0x01, 0x28, 0x08, 0x52, 0x0f, 0x61,
    0x6c, 0x6c, 0x6f, 0x77, 0x45, 0x6d, 0x70, 0x74, 0x79, 0x56, 0x61, 0x6c, 0x75, 0x65, 0x12, 0x14,
    0x0a, 0x05, 0x73, 0x74, 0x79, 0x6c, 0x65, 0x18, 0x07, 0x20, 0x01, 0x28, 0x09, 0x52, 0x05, 0x73,
    0x74, 0x79, 0x6c, 0x65, 0x12, 0x18, 0x0a, 0x07, 0x65, 0x78, 0x70, 0x6c, 0x6f, 0x64, 0x65, 0x18,
    0x08, 0x20, 0x01, 0x28, 0x08, 0x52, 0x07, 0x65, 0x78, 0x70, 0x6c, 0x6f, 0x64, 0x65, 0x12, 0x25,
    0x0a, 0x0e, 0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x5f, 0x72, 0x65, 0x73, 0x65, 0x72, 0x76, 0x65, 0x64,
    0x18, 0x09, 0x20, 0x01, 0x28, 0x08, 0x52, 0x0d, 0x61, 0x6c, 0x6c, 0x6f, 0x77, 0x52, 0x65, 0x73,
    0x65, 0x72, 0x76, 0x65, 0x64, 0x12, 0x35, 0x0a, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x18,
    0x0a, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72,
    0x65, 0x6e, 0x63, 0x65, 0x52, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x12, 0x29, 0x0a, 0x07,
    0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x18, 0x0b, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x0f, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e, 0x79, 0x52, 0x07,
    0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x12, 0x3c, 0x0a, 0x08, 0x65, 0x78, 0x61, 0x6d, 0x70,
    0x6c, 0x65, 0x73, 0x18, 0x0c, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x20, 0x2e, 0x6f, 0x70, 0x65, 0x6e,
    0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x73, 0x4f,
    0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x08, 0x65, 0x78, 0x61,
    0x6d, 0x70, 0x6c, 0x65, 0x73, 0x12, 0x30, 0x0a, 0x07, 0x63, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74,
    0x18, 0x0d, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x16, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x4d, 0x65, 0x64, 0x69, 0x61, 0x54, 0x79, 0x70, 0x65, 0x73, 0x52, 0x07,
    0x63, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69,
    0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69,
    0x6f, 0x6e, 0x18, 0x0e, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16,
    0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74,
    0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x8d, 0x01, 0x0a, 0x14, 0x50, 0x61, 0x72, 0x61, 0x6d,
    0x65, 0x74, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12,
    0x35, 0x0a, 0x09, 0x70, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x18, 0x01, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x50, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x48, 0x00, 0x52, 0x09, 0x70, 0x61, 0x72,
    0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x12, 0x35, 0x0a, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65,
    0x6e, 0x63, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e,
    0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65,
    0x48, 0x00, 0x52, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x42, 0x07, 0x0a,
    0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x74, 0x0a, 0x16, 0x50, 0x61, 0x72, 0x61, 0x6d, 0x65,
    0x74, 0x65, 0x72, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73,
    0x12, 0x5a, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70,
    0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32,
    0x25, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d,
    0x65, 0x64, 0x50, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e,
    0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0xfa, 0x04, 0x0a,
    0x08, 0x50, 0x61, 0x74, 0x68, 0x49, 0x74, 0x65, 0x6d, 0x12, 0x11, 0x0a, 0x04, 0x5f, 0x72, 0x65,
    0x66, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x03, 0x52, 0x65, 0x66, 0x12, 0x18, 0x0a, 0x07,
    0x73, 0x75, 0x6d, 0x6d, 0x61, 0x72, 0x79, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07, 0x73,
    0x75, 0x6d, 0x6d, 0x61, 0x72, 0x79, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69,
    0x70, 0x74, 0x69, 0x6f, 0x6e, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73,
    0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x27, 0x0a, 0x03, 0x67, 0x65, 0x74, 0x18,
    0x04, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x4f, 0x70, 0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x52, 0x03, 0x67, 0x65,
    0x74, 0x12, 0x27, 0x0a, 0x03, 0x70, 0x75, 0x74, 0x18, 0x05, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4f, 0x70, 0x65, 0x72,
    0x61, 0x74, 0x69, 0x6f, 0x6e, 0x52, 0x03, 0x70, 0x75, 0x74, 0x12, 0x29, 0x0a, 0x04, 0x70, 0x6f,
    0x73, 0x74, 0x18, 0x06, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61,
    0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4f, 0x70, 0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x52,
    0x04, 0x70, 0x6f, 0x73, 0x74, 0x12, 0x2d, 0x0a, 0x06, 0x64, 0x65, 0x6c, 0x65, 0x74, 0x65, 0x18,
    0x07, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x4f, 0x70, 0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x52, 0x06, 0x64, 0x65,
    0x6c, 0x65, 0x74, 0x65, 0x12, 0x2f, 0x0a, 0x07, 0x6f, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x73, 0x18,
    0x08, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x4f, 0x70, 0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x52, 0x07, 0x6f, 0x70,
    0x74, 0x69, 0x6f, 0x6e, 0x73, 0x12, 0x29, 0x0a, 0x04, 0x68, 0x65, 0x61, 0x64, 0x18, 0x09, 0x20,
    0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x4f, 0x70, 0x65, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x52, 0x04, 0x68, 0x65, 0x61, 0x64,
    0x12, 0x2b, 0x0a, 0x05, 0x70, 0x61, 0x74, 0x63, 0x68, 0x18, 0x0a, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4f, 0x70, 0x65,
    0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x52, 0x05, 0x70, 0x61, 0x74, 0x63, 0x68, 0x12, 0x2b, 0x0a,
    0x05, 0x74, 0x72, 0x61, 0x63, 0x65, 0x18, 0x0b, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4f, 0x70, 0x65, 0x72, 0x61, 0x74,
    0x69, 0x6f, 0x6e, 0x52, 0x05, 0x74, 0x72, 0x61, 0x63, 0x65, 0x12, 0x2c, 0x0a, 0x07, 0x73, 0x65,
    0x72, 0x76, 0x65, 0x72, 0x73, 0x18, 0x0c, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x12, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x52,
    0x07, 0x73, 0x65, 0x72, 0x76, 0x65, 0x72, 0x73, 0x12, 0x40, 0x0a, 0x0a, 0x70, 0x61, 0x72, 0x61,
    0x6d, 0x65, 0x74, 0x65, 0x72, 0x73, 0x18, 0x0d, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x20, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x50, 0x61, 0x72, 0x61, 0x6d, 0x65,
    0x74, 0x65, 0x72, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x0a,
    0x70, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x73, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70,
    0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65,
    0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x0e, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e,
    0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e,
    0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x85, 0x01, 0x0a, 0x05, 0x50, 0x61,
    0x74, 0x68, 0x73, 0x12, 0x2d, 0x0a, 0x04, 0x70, 0x61, 0x74, 0x68, 0x18, 0x01, 0x20, 0x03, 0x28,
    0x0b, 0x32, 0x19, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e,
    0x61, 0x6d, 0x65, 0x64, 0x50, 0x61, 0x74, 0x68, 0x49, 0x74, 0x65, 0x6d, 0x52, 0x04, 0x70, 0x61,
    0x74, 0x68, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74,
    0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x02, 0x20,
    0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69,
    0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f,
    0x6e, 0x22, 0x65, 0x0a, 0x0a, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x12,
    0x57, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72,
    0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x22,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65,
    0x64, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e,
    0x63, 0x65, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72,
    0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0x5a, 0x0a, 0x09, 0x52, 0x65, 0x66, 0x65,
    0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x11, 0x0a, 0x04, 0x5f, 0x72, 0x65, 0x66, 0x18, 0x01, 0x20,
    0x01, 0x28, 0x09, 0x52, 0x03, 0x52, 0x65, 0x66, 0x12, 0x18, 0x0a, 0x07, 0x73, 0x75, 0x6d, 0x6d,
    0x61, 0x72, 0x79, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07, 0x73, 0x75, 0x6d, 0x6d, 0x61,
    0x72, 0x79, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f,
    0x6e, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70,
    0x74, 0x69, 0x6f, 0x6e, 0x22, 0x79, 0x0a, 0x19, 0x52, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42,
    0x6f, 0x64, 0x69, 0x65, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65,
    0x73, 0x12, 0x5c, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f,
    0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b,
    0x32, 0x27, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61,
    0x6d, 0x65, 0x64, 0x52, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x79, 0x4f, 0x72,
    0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74,
    0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22,
    0xcc, 0x01, 0x0a, 0x0b, 0x52, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x79, 0x12,
    0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x18, 0x01,
    0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f,
    0x6e, 0x12, 0x30, 0x0a, 0x07, 0x63, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74, 0x18, 0x02, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x16, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x4d, 0x65, 0x64, 0x69, 0x61, 0x54, 0x79, 0x70, 0x65, 0x73, 0x52, 0x07, 0x63, 0x6f, 0x6e, 0x74,
    0x65, 0x6e, 0x74, 0x12, 0x1a, 0x0a, 0x08, 0x72, 0x65, 0x71, 0x75, 0x69, 0x72, 0x65, 0x64, 0x18,
    0x03, 0x20, 0x01, 0x28, 0x08, 0x52, 0x08, 0x72, 0x65, 0x71, 0x75, 0x69, 0x72, 0x65, 0x64, 0x12,
    0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e,
    0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x04, 0x20, 0x03, 0x28, 0x0b,
    0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61,
    0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63,
    0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x96,
    0x01, 0x0a, 0x16, 0x52, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x79, 0x4f, 0x72,
    0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x3c, 0x0a, 0x0c, 0x72, 0x65, 0x71,
    0x75, 0x65, 0x73, 0x74, 0x5f, 0x62, 0x6f, 0x64, 0x79, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x17, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x71,
    0x75, 0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x79, 0x48, 0x00, 0x52, 0x0b, 0x72, 0x65, 0x71, 0x75,
    0x65, 0x73, 0x74, 0x42, 0x6f, 0x64, 0x79, 0x12, 0x35, 0x0a, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72,
    0x65, 0x6e, 0x63, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x48, 0x00, 0x52, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x42, 0x07,
    0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x9d, 0x02, 0x0a, 0x08, 0x52, 0x65, 0x73, 0x70,
    0x6f, 0x6e, 0x73, 0x65, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74,
    0x69, 0x6f, 0x6e, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72,
    0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x39, 0x0a, 0x07, 0x68, 0x65, 0x61, 0x64, 0x65, 0x72,
    0x73, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x48, 0x65, 0x61, 0x64, 0x65, 0x72, 0x73, 0x4f, 0x72, 0x52, 0x65,
    0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x52, 0x07, 0x68, 0x65, 0x61, 0x64, 0x65, 0x72,
    0x73, 0x12, 0x30, 0x0a, 0x07, 0x63, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74, 0x18, 0x03, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x16, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x4d, 0x65, 0x64, 0x69, 0x61, 0x54, 0x79, 0x70, 0x65, 0x73, 0x52, 0x07, 0x63, 0x6f, 0x6e, 0x74,
    0x65, 0x6e, 0x74, 0x12, 0x33, 0x0a, 0x05, 0x6c, 0x69, 0x6e, 0x6b, 0x73, 0x18, 0x04, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x4c, 0x69, 0x6e, 0x6b, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65,
    0x73, 0x52, 0x05, 0x6c, 0x69, 0x6e, 0x6b, 0x73, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63,
    0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73,
    0x69, 0x6f, 0x6e, 0x18, 0x05, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e,
    0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52,
    0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78,
    0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x89, 0x01, 0x0a, 0x13, 0x52, 0x65, 0x73, 0x70,
    0x6f, 0x6e, 0x73, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12,
    0x32, 0x0a, 0x08, 0x72, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28,
    0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52,
    0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x48, 0x00, 0x52, 0x08, 0x72, 0x65, 0x73, 0x70, 0x6f,
    0x6e, 0x73, 0x65, 0x12, 0x35, 0x0a, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65,
    0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x48, 0x00, 0x52,
    0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x42, 0x07, 0x0a, 0x05, 0x6f, 0x6e,
    0x65, 0x6f, 0x66, 0x22, 0xef, 0x01, 0x0a, 0x09, 0x52, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65,
    0x73, 0x12, 0x39, 0x0a, 0x07, 0x64, 0x65, 0x66, 0x61, 0x75, 0x6c, 0x74, 0x18, 0x01, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x52, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65,
    0x6e, 0x63, 0x65, 0x52, 0x07, 0x64, 0x65, 0x66, 0x61, 0x75, 0x6c, 0x74, 0x12, 0x58, 0x0a, 0x15,
    0x72, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x5f, 0x6f, 0x72, 0x5f, 0x72, 0x65, 0x66, 0x65,
    0x72, 0x65, 0x6e, 0x63, 0x65, 0x18, 0x02, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x24, 0x2e, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x52, 0x65,
    0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x52, 0x13, 0x72, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66,
    0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f,
    0x6e, 0x18, 0x03, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73,
    0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65,
    0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x72, 0x0a, 0x15, 0x52, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73,
    0x65, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x12, 0x59,
    0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f,
    0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x24, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64,
    0x52, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65,
    0x6e, 0x63, 0x65, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50,
    0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0xaf, 0x0b, 0x0a, 0x06, 0x53, 0x63,
    0x68, 0x65, 0x6d, 0x61, 0x12, 0x1a, 0x0a, 0x08, 0x6e, 0x75, 0x6c, 0x6c, 0x61, 0x62, 0x6c, 0x65,
    0x18, 0x01, 0x20, 0x01, 0x28, 0x08, 0x52, 0x08, 0x6e, 0x75, 0x6c, 0x6c, 0x61, 0x62, 0x6c, 0x65,
    0x12, 0x3f, 0x0a, 0x0d, 0x64, 0x69, 0x73, 0x63, 0x72, 0x69, 0x6d, 0x69, 0x6e, 0x61, 0x74, 0x6f,
    0x72, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x19, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x44, 0x69, 0x73, 0x63, 0x72, 0x69, 0x6d, 0x69, 0x6e, 0x61, 0x74,
    0x6f, 0x72, 0x52, 0x0d, 0x64, 0x69, 0x73, 0x63, 0x72, 0x69, 0x6d, 0x69, 0x6e, 0x61, 0x74, 0x6f,
    0x72, 0x12, 0x1b, 0x0a, 0x09, 0x72, 0x65, 0x61, 0x64, 0x5f, 0x6f, 0x6e, 0x6c, 0x79, 0x18, 0x03,
    0x20, 0x01, 0x28, 0x08, 0x52, 0x08, 0x72, 0x65, 0x61, 0x64, 0x4f, 0x6e, 0x6c, 0x79, 0x12, 0x1d,
    0x0a, 0x0a, 0x77, 0x72, 0x69, 0x74, 0x65, 0x5f, 0x6f, 0x6e, 0x6c, 0x79, 0x18, 0x04, 0x20, 0x01,
    0x28, 0x08, 0x52, 0x09, 0x77, 0x72, 0x69, 0x74, 0x65, 0x4f, 0x6e, 0x6c, 0x79, 0x12, 0x21, 0x0a,
    0x03, 0x78, 0x6d, 0x6c, 0x18, 0x05, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x0f, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x58, 0x6d, 0x6c, 0x52, 0x03, 0x78, 0x6d, 0x6c,
    0x12, 0x3d, 0x0a, 0x0d, 0x65, 0x78, 0x74, 0x65, 0x72, 0x6e, 0x61, 0x6c, 0x5f, 0x64, 0x6f, 0x63,
    0x73, 0x18, 0x06, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x18, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x74, 0x65, 0x72, 0x6e, 0x61, 0x6c, 0x44, 0x6f, 0x63,
    0x73, 0x52, 0x0c, 0x65, 0x78, 0x74, 0x65, 0x72, 0x6e, 0x61, 0x6c, 0x44, 0x6f, 0x63, 0x73, 0x12,
    0x29, 0x0a, 0x07, 0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x18, 0x07, 0x20, 0x01, 0x28, 0x0b,
    0x32, 0x0f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e,
    0x79, 0x52, 0x07, 0x65, 0x78, 0x61, 0x6d, 0x70, 0x6c, 0x65, 0x12, 0x1e, 0x0a, 0x0a, 0x64, 0x65,
    0x70, 0x72, 0x65, 0x63, 0x61, 0x74, 0x65, 0x64, 0x18, 0x08, 0x20, 0x01, 0x28, 0x08, 0x52, 0x0a,
    0x64, 0x65, 0x70, 0x72, 0x65, 0x63, 0x61, 0x74, 0x65, 0x64, 0x12, 0x14, 0x0a, 0x05, 0x74, 0x69,
    0x74, 0x6c, 0x65, 0x18, 0x09, 0x20, 0x01, 0x28, 0x09, 0x52, 0x05, 0x74, 0x69, 0x74, 0x6c, 0x65,
    0x12, 0x1f, 0x0a, 0x0b, 0x6d, 0x75, 0x6c, 0x74, 0x69, 0x70, 0x6c, 0x65, 0x5f, 0x6f, 0x66, 0x18,
    0x0a, 0x20, 0x01, 0x28, 0x01, 0x52, 0x0a, 0x6d, 0x75, 0x6c, 0x74, 0x69, 0x70, 0x6c, 0x65, 0x4f,
    0x66, 0x12, 0x18, 0x0a, 0x07, 0x6d, 0x61, 0x78, 0x69, 0x6d, 0x75, 0x6d, 0x18, 0x0b, 0x20, 0x01,
    0x28, 0x01, 0x52, 0x07, 0x6d, 0x61, 0x78, 0x69, 0x6d, 0x75, 0x6d, 0x12, 0x2b, 0x0a, 0x11, 0x65,
    0x78, 0x63, 0x6c, 0x75, 0x73, 0x69, 0x76, 0x65, 0x5f, 0x6d, 0x61, 0x78, 0x69, 0x6d, 0x75, 0x6d,
    0x18, 0x0c, 0x20, 0x01, 0x28, 0x08, 0x52, 0x10, 0x65, 0x78, 0x63, 0x6c, 0x75, 0x73, 0x69, 0x76,
    0x65, 0x4d, 0x61, 0x78, 0x69, 0x6d, 0x75, 0x6d, 0x12, 0x18, 0x0a, 0x07, 0x6d, 0x69, 0x6e, 0x69,
    0x6d, 0x75, 0x6d, 0x18, 0x0d, 0x20, 0x01, 0x28, 0x01, 0x52, 0x07, 0x6d, 0x69, 0x6e, 0x69, 0x6d,
    0x75, 0x6d, 0x12, 0x2b, 0x0a, 0x11, 0x65, 0x78, 0x63, 0x6c, 0x75, 0x73, 0x69, 0x76, 0x65, 0x5f,
    0x6d, 0x69, 0x6e, 0x69, 0x6d, 0x75, 0x6d, 0x18, 0x0e, 0x20, 0x01, 0x28, 0x08, 0x52, 0x10, 0x65,
    0x78, 0x63, 0x6c, 0x75, 0x73, 0x69, 0x76, 0x65, 0x4d, 0x69, 0x6e, 0x69, 0x6d, 0x75, 0x6d, 0x12,
    0x1d, 0x0a, 0x0a, 0x6d, 0x61, 0x78, 0x5f, 0x6c, 0x65, 0x6e, 0x67, 0x74, 0x68, 0x18, 0x0f, 0x20,
    0x01, 0x28, 0x03, 0x52, 0x09, 0x6d, 0x61, 0x78, 0x4c, 0x65, 0x6e, 0x67, 0x74, 0x68, 0x12, 0x1d,
    0x0a, 0x0a, 0x6d, 0x69, 0x6e, 0x5f, 0x6c, 0x65, 0x6e, 0x67, 0x74, 0x68, 0x18, 0x10, 0x20, 0x01,
    0x28, 0x03, 0x52, 0x09, 0x6d, 0x69, 0x6e, 0x4c, 0x65, 0x6e, 0x67, 0x74, 0x68, 0x12, 0x18, 0x0a,
    0x07, 0x70, 0x61, 0x74, 0x74, 0x65, 0x72, 0x6e, 0x18, 0x11, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07,
    0x70, 0x61, 0x74, 0x74, 0x65, 0x72, 0x6e, 0x12, 0x1b, 0x0a, 0x09, 0x6d, 0x61, 0x78, 0x5f, 0x69,
    0x74, 0x65, 0x6d, 0x73, 0x18, 0x12, 0x20, 0x01, 0x28, 0x03, 0x52, 0x08, 0x6d, 0x61, 0x78, 0x49,
    0x74, 0x65, 0x6d, 0x73, 0x12, 0x1b, 0x0a, 0x09, 0x6d, 0x69, 0x6e, 0x5f, 0x69, 0x74, 0x65, 0x6d,
    0x73, 0x18, 0x13, 0x20, 0x01, 0x28, 0x03, 0x52, 0x08, 0x6d, 0x69, 0x6e, 0x49, 0x74, 0x65, 0x6d,
    0x73, 0x12, 0x21, 0x0a, 0x0c, 0x75, 0x6e, 0x69, 0x71, 0x75, 0x65, 0x5f, 0x69, 0x74, 0x65, 0x6d,
    0x73, 0x18, 0x14, 0x20, 0x01, 0x28, 0x08, 0x52, 0x0b, 0x75, 0x6e, 0x69, 0x71, 0x75, 0x65, 0x49,
    0x74, 0x65, 0x6d, 0x73, 0x12, 0x25, 0x0a, 0x0e, 0x6d, 0x61, 0x78, 0x5f, 0x70, 0x72, 0x6f, 0x70,
    0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x15, 0x20, 0x01, 0x28, 0x03, 0x52, 0x0d, 0x6d, 0x61,
    0x78, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x12, 0x25, 0x0a, 0x0e, 0x6d,
    0x69, 0x6e, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x16, 0x20,
    0x01, 0x28, 0x03, 0x52, 0x0d, 0x6d, 0x69, 0x6e, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69,
    0x65, 0x73, 0x12, 0x1a, 0x0a, 0x08, 0x72, 0x65, 0x71, 0x75, 0x69, 0x72, 0x65, 0x64, 0x18, 0x17,
    0x20, 0x03, 0x28, 0x09, 0x52, 0x08, 0x72, 0x65, 0x71, 0x75, 0x69, 0x72, 0x65, 0x64, 0x12, 0x23,
    0x0a, 0x04, 0x65, 0x6e, 0x75, 0x6d, 0x18, 0x18, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x0f, 0x2e, 0x6f,
    0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x41, 0x6e, 0x79, 0x52, 0x04, 0x65,
    0x6e, 0x75, 0x6d, 0x12, 0x12, 0x0a, 0x04, 0x74, 0x79, 0x70, 0x65, 0x18, 0x19, 0x20, 0x01, 0x28,
    0x09, 0x52, 0x04, 0x74, 0x79, 0x70, 0x65, 0x12, 0x34, 0x0a, 0x06, 0x61, 0x6c, 0x6c, 0x5f, 0x6f,
    0x66, 0x18, 0x1a, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x05, 0x61, 0x6c, 0x6c, 0x4f, 0x66, 0x12, 0x34, 0x0a,
    0x06, 0x6f, 0x6e, 0x65, 0x5f, 0x6f, 0x66, 0x18, 0x1b, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x1d, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d,
    0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x05, 0x6f, 0x6e,
    0x65, 0x4f, 0x66, 0x12, 0x34, 0x0a, 0x06, 0x61, 0x6e, 0x79, 0x5f, 0x6f, 0x66, 0x18, 0x1c, 0x20,
    0x03, 0x28, 0x0b, 0x32, 0x1d, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e,
    0x63, 0x65, 0x52, 0x05, 0x61, 0x6e, 0x79, 0x4f, 0x66, 0x12, 0x24, 0x0a, 0x03, 0x6e, 0x6f, 0x74,
    0x18, 0x1d, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x12, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x52, 0x03, 0x6e, 0x6f, 0x74, 0x12,
    0x2b, 0x0a, 0x05, 0x69, 0x74, 0x65, 0x6d, 0x73, 0x18, 0x1e, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x49, 0x74, 0x65, 0x6d,
    0x73, 0x49, 0x74, 0x65, 0x6d, 0x52, 0x05, 0x69, 0x74, 0x65, 0x6d, 0x73, 0x12, 0x36, 0x0a, 0x0a,
    0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x1f, 0x20, 0x01, 0x28, 0x0b,
    0x32, 0x16, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x50, 0x72,
    0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x52, 0x0a, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72,
    0x74, 0x69, 0x65, 0x73, 0x12, 0x59, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e,
    0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x20, 0x20,
    0x01, 0x28, 0x0b, 0x32, 0x24, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33,
    0x2e, 0x41, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65,
    0x72, 0x74, 0x69, 0x65, 0x73, 0x49, 0x74, 0x65, 0x6d, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74,
    0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x12,
    0x31, 0x0a, 0x07, 0x64, 0x65, 0x66, 0x61, 0x75, 0x6c, 0x74, 0x18, 0x21, 0x20, 0x01, 0x28, 0x0b,
    0x32, 0x17, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x44, 0x65,
    0x66, 0x61, 0x75, 0x6c, 0x74, 0x54, 0x79, 0x70, 0x65, 0x52, 0x07, 0x64, 0x65, 0x66, 0x61, 0x75,
    0x6c, 0x74, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f,
    0x6e, 0x18, 0x22, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70,
    0x74, 0x69, 0x6f, 0x6e, 0x12, 0x16, 0x0a, 0x06, 0x66, 0x6f, 0x72, 0x6d, 0x61, 0x74, 0x18, 0x23,
    0x20, 0x01, 0x28, 0x09, 0x52, 0x06, 0x66, 0x6f, 0x72, 0x6d, 0x61, 0x74, 0x12, 0x4d, 0x0a, 0x17,
    0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78,
    0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x24, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e,
    0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64,
    0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69,
    0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0x81, 0x01, 0x0a, 0x11,
    0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x12, 0x2c, 0x0a, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x18, 0x01, 0x20, 0x01, 0x28,
    0x0b, 0x32, 0x12, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x53,
    0x63, 0x68, 0x65, 0x6d, 0x61, 0x48, 0x00, 0x52, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x12,
    0x35, 0x0a, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x18, 0x02, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x48, 0x00, 0x52, 0x09, 0x72, 0x65, 0x66,
    0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x42, 0x07, 0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22,
    0x6e, 0x0a, 0x13, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65,
    0x72, 0x65, 0x6e, 0x63, 0x65, 0x73, 0x12, 0x57, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69,
    0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18,
    0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x22, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x61, 0x4f, 0x72,
    0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74,
    0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22,
    0x68, 0x0a, 0x13, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x52, 0x65, 0x71, 0x75, 0x69,
    0x72, 0x65, 0x6d, 0x65, 0x6e, 0x74, 0x12, 0x51, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69,
    0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18,
    0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x1c, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e,
    0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x53, 0x74, 0x72, 0x69, 0x6e, 0x67, 0x41, 0x72,
    0x72, 0x61, 0x79, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50,
    0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0xd3, 0x02, 0x0a, 0x0e, 0x53, 0x65,
    0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x53, 0x63, 0x68, 0x65, 0x6d, 0x65, 0x12, 0x12, 0x0a, 0x04,
    0x74, 0x79, 0x70, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x74, 0x79, 0x70, 0x65,
    0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x18,
    0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69,
    0x6f, 0x6e, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09,
    0x52, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x0e, 0x0a, 0x02, 0x69, 0x6e, 0x18, 0x04, 0x20, 0x01,
    0x28, 0x09, 0x52, 0x02, 0x69, 0x6e, 0x12, 0x16, 0x0a, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x65,
    0x18, 0x05, 0x20, 0x01, 0x28, 0x09, 0x52, 0x06, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x65, 0x12, 0x23,
    0x0a, 0x0d, 0x62, 0x65, 0x61, 0x72, 0x65, 0x72, 0x5f, 0x66, 0x6f, 0x72, 0x6d, 0x61, 0x74, 0x18,
    0x06, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0c, 0x62, 0x65, 0x61, 0x72, 0x65, 0x72, 0x46, 0x6f, 0x72,
    0x6d, 0x61, 0x74, 0x12, 0x2c, 0x0a, 0x05, 0x66, 0x6c, 0x6f, 0x77, 0x73, 0x18, 0x07, 0x20, 0x01,
    0x28, 0x0b, 0x32, 0x16, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x4f, 0x61, 0x75, 0x74, 0x68, 0x46, 0x6c, 0x6f, 0x77, 0x73, 0x52, 0x05, 0x66, 0x6c, 0x6f, 0x77,
    0x73, 0x12, 0x2d, 0x0a, 0x13, 0x6f, 0x70, 0x65, 0x6e, 0x5f, 0x69, 0x64, 0x5f, 0x63, 0x6f, 0x6e,
    0x6e, 0x65, 0x63, 0x74, 0x5f, 0x75, 0x72, 0x6c, 0x18, 0x08, 0x20, 0x01, 0x28, 0x09, 0x52, 0x10,
    0x6f, 0x70, 0x65, 0x6e, 0x49, 0x64, 0x43, 0x6f, 0x6e, 0x6e, 0x65, 0x63, 0x74, 0x55, 0x72, 0x6c,
    0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f,
    0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x09, 0x20, 0x03, 0x28,
    0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e,
    0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69,
    0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22,
    0xa2, 0x01, 0x0a, 0x19, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x53, 0x63, 0x68, 0x65,
    0x6d, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x12, 0x45, 0x0a,
    0x0f, 0x73, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x5f, 0x73, 0x63, 0x68, 0x65, 0x6d, 0x65,
    0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1a, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x53, 0x63, 0x68, 0x65,
    0x6d, 0x65, 0x48, 0x00, 0x52, 0x0e, 0x73, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x53, 0x63,
    0x68, 0x65, 0x6d, 0x65, 0x12, 0x35, 0x0a, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63,
    0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x15, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x48, 0x00,
    0x52, 0x09, 0x72, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x42, 0x07, 0x0a, 0x05, 0x6f,
    0x6e, 0x65, 0x6f, 0x66, 0x22, 0x7e, 0x0a, 0x1b, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79,
    0x53, 0x63, 0x68, 0x65, 0x6d, 0x65, 0x73, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e,
    0x63, 0x65, 0x73, 0x12, 0x5f, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61,
    0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03,
    0x28, 0x0b, 0x32, 0x2a, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e,
    0x4e, 0x61, 0x6d, 0x65, 0x64, 0x53, 0x65, 0x63, 0x75, 0x72, 0x69, 0x74, 0x79, 0x53, 0x63, 0x68,
    0x65, 0x6d, 0x65, 0x4f, 0x72, 0x52, 0x65, 0x66, 0x65, 0x72, 0x65, 0x6e, 0x63, 0x65, 0x52, 0x14,
    0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72, 0x6f, 0x70, 0x65, 0x72,
    0x74, 0x69, 0x65, 0x73, 0x22, 0xc6, 0x01, 0x0a, 0x06, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x12,
    0x10, 0x0a, 0x03, 0x75, 0x72, 0x6c, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x03, 0x75, 0x72,
    0x6c, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e,
    0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74,
    0x69, 0x6f, 0x6e, 0x12, 0x39, 0x0a, 0x09, 0x76, 0x61, 0x72, 0x69, 0x61, 0x62, 0x6c, 0x65, 0x73,
    0x18, 0x03, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x1b, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69,
    0x2e, 0x76, 0x33, 0x2e, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x56, 0x61, 0x72, 0x69, 0x61, 0x62,
    0x6c, 0x65, 0x73, 0x52, 0x09, 0x76, 0x61, 0x72, 0x69, 0x61, 0x62, 0x6c, 0x65, 0x73, 0x12, 0x4d,
    0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f,
    0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x04, 0x20, 0x03, 0x28, 0x0b, 0x32,
    0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d,
    0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61,
    0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0xaf, 0x01,
    0x0a, 0x0e, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x56, 0x61, 0x72, 0x69, 0x61, 0x62, 0x6c, 0x65,
    0x12, 0x12, 0x0a, 0x04, 0x65, 0x6e, 0x75, 0x6d, 0x18, 0x01, 0x20, 0x03, 0x28, 0x09, 0x52, 0x04,
    0x65, 0x6e, 0x75, 0x6d, 0x12, 0x18, 0x0a, 0x07, 0x64, 0x65, 0x66, 0x61, 0x75, 0x6c, 0x74, 0x18,
    0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07, 0x64, 0x65, 0x66, 0x61, 0x75, 0x6c, 0x74, 0x12, 0x20,
    0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x18, 0x03, 0x20,
    0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e,
    0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f,
    0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x04, 0x20, 0x03, 0x28,
    0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e,
    0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69,
    0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22,
    0x67, 0x0a, 0x0f, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x56, 0x61, 0x72, 0x69, 0x61, 0x62, 0x6c,
    0x65, 0x73, 0x12, 0x54, 0x0a, 0x15, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c,
    0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28,
    0x0b, 0x32, 0x1f, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e,
    0x61, 0x6d, 0x65, 0x64, 0x53, 0x65, 0x72, 0x76, 0x65, 0x72, 0x56, 0x61, 0x72, 0x69, 0x61, 0x62,
    0x6c, 0x65, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50, 0x72,
    0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0x71, 0x0a, 0x16, 0x53, 0x70, 0x65, 0x63,
    0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69,
    0x6f, 0x6e, 0x12, 0x18, 0x0a, 0x06, 0x6e, 0x75, 0x6d, 0x62, 0x65, 0x72, 0x18, 0x01, 0x20, 0x01,
    0x28, 0x01, 0x48, 0x00, 0x52, 0x06, 0x6e, 0x75, 0x6d, 0x62, 0x65, 0x72, 0x12, 0x1a, 0x0a, 0x07,
    0x62, 0x6f, 0x6f, 0x6c, 0x65, 0x61, 0x6e, 0x18, 0x02, 0x20, 0x01, 0x28, 0x08, 0x48, 0x00, 0x52,
    0x07, 0x62, 0x6f, 0x6f, 0x6c, 0x65, 0x61, 0x6e, 0x12, 0x18, 0x0a, 0x06, 0x73, 0x74, 0x72, 0x69,
    0x6e, 0x67, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x48, 0x00, 0x52, 0x06, 0x73, 0x74, 0x72, 0x69,
    0x6e, 0x67, 0x42, 0x07, 0x0a, 0x05, 0x6f, 0x6e, 0x65, 0x6f, 0x66, 0x22, 0x23, 0x0a, 0x0b, 0x53,
    0x74, 0x72, 0x69, 0x6e, 0x67, 0x41, 0x72, 0x72, 0x61, 0x79, 0x12, 0x14, 0x0a, 0x05, 0x76, 0x61,
    0x6c, 0x75, 0x65, 0x18, 0x01, 0x20, 0x03, 0x28, 0x09, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65,
    0x22, 0x57, 0x0a, 0x07, 0x53, 0x74, 0x72, 0x69, 0x6e, 0x67, 0x73, 0x12, 0x4c, 0x0a, 0x15, 0x61,
    0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x5f, 0x70, 0x72, 0x6f, 0x70, 0x65, 0x72,
    0x74, 0x69, 0x65, 0x73, 0x18, 0x01, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x17, 0x2e, 0x6f, 0x70, 0x65,
    0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x53, 0x74, 0x72,
    0x69, 0x6e, 0x67, 0x52, 0x14, 0x61, 0x64, 0x64, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x50,
    0x72, 0x6f, 0x70, 0x65, 0x72, 0x74, 0x69, 0x65, 0x73, 0x22, 0xc9, 0x01, 0x0a, 0x03, 0x54, 0x61,
    0x67, 0x12, 0x12, 0x0a, 0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52,
    0x04, 0x6e, 0x61, 0x6d, 0x65, 0x12, 0x20, 0x0a, 0x0b, 0x64, 0x65, 0x73, 0x63, 0x72, 0x69, 0x70,
    0x74, 0x69, 0x6f, 0x6e, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0b, 0x64, 0x65, 0x73, 0x63,
    0x72, 0x69, 0x70, 0x74, 0x69, 0x6f, 0x6e, 0x12, 0x3d, 0x0a, 0x0d, 0x65, 0x78, 0x74, 0x65, 0x72,
    0x6e, 0x61, 0x6c, 0x5f, 0x64, 0x6f, 0x63, 0x73, 0x18, 0x03, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x18,
    0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x45, 0x78, 0x74, 0x65,
    0x72, 0x6e, 0x61, 0x6c, 0x44, 0x6f, 0x63, 0x73, 0x52, 0x0c, 0x65, 0x78, 0x74, 0x65, 0x72, 0x6e,
    0x61, 0x6c, 0x44, 0x6f, 0x63, 0x73, 0x12, 0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66,
    0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f,
    0x6e, 0x18, 0x04, 0x20, 0x03, 0x28, 0x0b, 0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70,
    0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61, 0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73,
    0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65,
    0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x22, 0xd6, 0x01, 0x0a, 0x03, 0x58, 0x6d, 0x6c, 0x12, 0x12, 0x0a,
    0x04, 0x6e, 0x61, 0x6d, 0x65, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x6e, 0x61, 0x6d,
    0x65, 0x12, 0x1c, 0x0a, 0x09, 0x6e, 0x61, 0x6d, 0x65, 0x73, 0x70, 0x61, 0x63, 0x65, 0x18, 0x02,
    0x20, 0x01, 0x28, 0x09, 0x52, 0x09, 0x6e, 0x61, 0x6d, 0x65, 0x73, 0x70, 0x61, 0x63, 0x65, 0x12,
    0x16, 0x0a, 0x06, 0x70, 0x72, 0x65, 0x66, 0x69, 0x78, 0x18, 0x03, 0x20, 0x01, 0x28, 0x09, 0x52,
    0x06, 0x70, 0x72, 0x65, 0x66, 0x69, 0x78, 0x12, 0x1c, 0x0a, 0x09, 0x61, 0x74, 0x74, 0x72, 0x69,
    0x62, 0x75, 0x74, 0x65, 0x18, 0x04, 0x20, 0x01, 0x28, 0x08, 0x52, 0x09, 0x61, 0x74, 0x74, 0x72,
    0x69, 0x62, 0x75, 0x74, 0x65, 0x12, 0x18, 0x0a, 0x07, 0x77, 0x72, 0x61, 0x70, 0x70, 0x65, 0x64,
    0x18, 0x05, 0x20, 0x01, 0x28, 0x08, 0x52, 0x07, 0x77, 0x72, 0x61, 0x70, 0x70, 0x65, 0x64, 0x12,
    0x4d, 0x0a, 0x17, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63, 0x61, 0x74, 0x69, 0x6f, 0x6e,
    0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x06, 0x20, 0x03, 0x28, 0x0b,
    0x32, 0x14, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x2e, 0x76, 0x33, 0x2e, 0x4e, 0x61,
    0x6d, 0x65, 0x64, 0x41, 0x6e, 0x79, 0x52, 0x16, 0x73, 0x70, 0x65, 0x63, 0x69, 0x66, 0x69, 0x63,
    0x61, 0x74, 0x69, 0x6f, 0x6e, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x42, 0x3e,
    0x0a, 0x0e, 0x6f, 0x72, 0x67, 0x2e, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x5f, 0x76, 0x33,
    0x42, 0x0c, 0x4f, 0x70, 0x65, 0x6e, 0x41, 0x50, 0x49, 0x50, 0x72, 0x6f, 0x74, 0x6f, 0x50, 0x01,
    0x5a, 0x16, 0x2e, 0x2f, 0x6f, 0x70, 0x65, 0x6e, 0x61, 0x70, 0x69, 0x76, 0x33, 0x3b, 0x6f, 0x70,
    0x65, 0x6e, 0x61, 0x70, 0x69, 0x5f, 0x76, 0x33, 0xa2, 0x02, 0x03, 0x4f, 0x41, 0x53, 0x62, 0x06,
    0x70, 0x72, 0x6f, 0x74, 0x6f, 0x33
]; }

internal static readonly ж<sync.Once> Ꮡfile_openapiv3_OpenAPIv3_proto_rawDescOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once file_openapiv3_OpenAPIv3_proto_rawDescOnce => ref ((StaticBox<sync.Once>)Ꮡfile_openapiv3_OpenAPIv3_proto_rawDescOnce).ValueSlot;
internal static slice<byte> file_openapiv3_OpenAPIv3_proto_rawDescData = file_openapiv3_OpenAPIv3_proto_rawDesc;

internal static slice<byte> file_openapiv3_OpenAPIv3_proto_rawDescGZIP() {
    Ꮡfile_openapiv3_OpenAPIv3_proto_rawDescOnce.Do([GoFunc("file_openapiv3_OpenAPIv3_proto_rawDescGZIP.func1")] () => {
        file_openapiv3_OpenAPIv3_proto_rawDescData = protoimpl.X.CompressGZIP(file_openapiv3_OpenAPIv3_proto_rawDescData);
    });
    return file_openapiv3_OpenAPIv3_proto_rawDescData;
}

internal static readonly ж<slice<impl.MessageInfo>> Ꮡfile_openapiv3_OpenAPIv3_proto_msgTypes = new StaticBox<slice<impl.MessageInfo>>(new slice<impl.MessageInfo>(78, () => new(nil)));
internal static ref slice<impl.MessageInfo> file_openapiv3_OpenAPIv3_proto_msgTypes => ref ((StaticBox<slice<impl.MessageInfo>>)Ꮡfile_openapiv3_OpenAPIv3_proto_msgTypes).ValueSlot;
[GoLazy] partial class lazyᴛfile_openapiv3_OpenAPIv3_proto_goTypes { internal static slice<any> file_openapiv3_OpenAPIv3_proto_goTypes = [
    (ж<AdditionalPropertiesItem>)nil,
    (ж<Any>)nil,
    (ж<AnyOrExpression>)nil,
    (ж<Callback>)nil,
    (ж<CallbackOrReference>)nil,
    (ж<CallbacksOrReferences>)nil,
    (ж<Components>)nil,
    (ж<Contact>)nil,
    (ж<DefaultType>)nil,
    (ж<Discriminator>)nil,
    (ж<Document>)nil,
    (ж<Encoding>)nil,
    (ж<Encodings>)nil,
    (ж<Example>)nil,
    (ж<ExampleOrReference>)nil,
    (ж<ExamplesOrReferences>)nil,
    (ж<Expression>)nil,
    (ж<ExternalDocs>)nil,
    (ж<Header>)nil,
    (ж<HeaderOrReference>)nil,
    (ж<HeadersOrReferences>)nil,
    (ж<Info>)nil,
    (ж<ItemsItem>)nil,
    (ж<License>)nil,
    (ж<Link>)nil,
    (ж<LinkOrReference>)nil,
    (ж<LinksOrReferences>)nil,
    (ж<MediaType>)nil,
    (ж<MediaTypes>)nil,
    (ж<NamedAny>)nil,
    (ж<NamedCallbackOrReference>)nil,
    (ж<NamedEncoding>)nil,
    (ж<NamedExampleOrReference>)nil,
    (ж<NamedHeaderOrReference>)nil,
    (ж<NamedLinkOrReference>)nil,
    (ж<NamedMediaType>)nil,
    (ж<NamedParameterOrReference>)nil,
    (ж<NamedPathItem>)nil,
    (ж<NamedRequestBodyOrReference>)nil,
    (ж<NamedResponseOrReference>)nil,
    (ж<NamedSchemaOrReference>)nil,
    (ж<NamedSecuritySchemeOrReference>)nil,
    (ж<NamedServerVariable>)nil,
    (ж<NamedString>)nil,
    (ж<NamedStringArray>)nil,
    (ж<OauthFlow>)nil,
    (ж<OauthFlows>)nil,
    (ж<Object>)nil,
    (ж<Operation>)nil,
    (ж<Parameter>)nil,
    (ж<ParameterOrReference>)nil,
    (ж<ParametersOrReferences>)nil,
    (ж<PathItem>)nil,
    (ж<Paths>)nil,
    (ж<Properties>)nil,
    (ж<Reference>)nil,
    (ж<RequestBodiesOrReferences>)nil,
    (ж<RequestBody>)nil,
    (ж<RequestBodyOrReference>)nil,
    (ж<Response>)nil,
    (ж<ResponseOrReference>)nil,
    (ж<Responses>)nil,
    (ж<ResponsesOrReferences>)nil,
    (ж<Schema>)nil,
    (ж<SchemaOrReference>)nil,
    (ж<SchemasOrReferences>)nil,
    (ж<SecurityRequirement>)nil,
    (ж<SecurityScheme>)nil,
    (ж<SecuritySchemeOrReference>)nil,
    (ж<SecuritySchemesOrReferences>)nil,
    (ж<Server>)nil,
    (ж<ServerVariable>)nil,
    (ж<ServerVariables>)nil,
    (ж<SpecificationExtension>)nil,
    (ж<StringArray>)nil,
    (ж<Strings>)nil,
    (ж<Tag>)nil,
    (ж<Xml>)nil,
    (ж<anypb.Any>)nil
]; }
[GoLazy] partial class lazyᴛfile_openapiv3_OpenAPIv3_proto_depIdxs { internal static slice<int32> file_openapiv3_OpenAPIv3_proto_depIdxs = [
    64,
    78,
    1,
    16,
    37,
    29,
    3,
    55,
    30,
    65,
    62,
    51,
    15,
    56,
    20,
    69,
    26,
    5,
    29,
    29,
    75,
    29,
    21,
    70,
    53,
    6,
    66,
    76,
    17,
    29,
    20,
    29,
    31,
    1,
    29,
    13,
    55,
    32,
    29,
    29,
    64,
    1,
    15,
    28,
    29,
    18,
    55,
    33,
    7,
    23,
    29,
    64,
    29,
    2,
    2,
    70,
    29,
    24,
    55,
    34,
    64,
    1,
    15,
    12,
    29,
    35,
    1,
    4,
    11,
    14,
    19,
    25,
    27,
    50,
    52,
    58,
    60,
    64,
    68,
    71,
    74,
    75,
    29,
    45,
    45,
    45,
    45,
    29,
    29,
    17,
    50,
    58,
    61,
    5,
    66,
    70,
    29,
    64,
    1,
    15,
    28,
    29,
    49,
    55,
    36,
    48,
    48,
    48,
    48,
    48,
    48,
    48,
    48,
    70,
    50,
    29,
    37,
    29,
    40,
    38,
    28,
    29,
    57,
    55,
    20,
    28,
    26,
    29,
    59,
    55,
    60,
    39,
    29,
    39,
    9,
    77,
    17,
    1,
    1,
    64,
    64,
    64,
    63,
    22,
    54,
    0,
    8,
    29,
    63,
    55,
    40,
    44,
    46,
    29,
    67,
    55,
    41,
    72,
    29,
    29,
    42,
    43,
    17,
    29,
    29,
    165,
    165,
    165,
    165,
    0
]; }

[MethodImpl(MethodImplOptions.NoInlining)] internal static void init() { file_openapiv3_OpenAPIv3_proto_init(); }
internal partial struct file_openapiv3_OpenAPIv3_proto_init_x /*dyn*/ {
}

internal static partial void file_openapiv3_OpenAPIv3_proto_init() {
    if (File_openapiv3_OpenAPIv3_proto != nil) {
        return;
    }
    file_openapiv3_OpenAPIv3_proto_msgTypes[0].OneofWrappers = [
        (ж<AdditionalPropertiesItem_SchemaOrReference>)nil,
        (ж<AdditionalPropertiesItem_Boolean>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[2].OneofWrappers = [
        (ж<AnyOrExpression_Any>)nil,
        (ж<AnyOrExpression_Expression>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[4].OneofWrappers = [
        (ж<CallbackOrReference_Callback>)nil,
        (ж<CallbackOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[8].OneofWrappers = [
        (ж<DefaultType_Number>)nil,
        (ж<DefaultType_Boolean>)nil,
        (ж<DefaultType_String_>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[14].OneofWrappers = [
        (ж<ExampleOrReference_Example>)nil,
        (ж<ExampleOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[19].OneofWrappers = [
        (ж<HeaderOrReference_Header>)nil,
        (ж<HeaderOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[25].OneofWrappers = [
        (ж<LinkOrReference_Link>)nil,
        (ж<LinkOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[50].OneofWrappers = [
        (ж<ParameterOrReference_Parameter>)nil,
        (ж<ParameterOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[58].OneofWrappers = [
        (ж<RequestBodyOrReference_RequestBody>)nil,
        (ж<RequestBodyOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[60].OneofWrappers = [
        (ж<ResponseOrReference_Response>)nil,
        (ж<ResponseOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[64].OneofWrappers = [
        (ж<SchemaOrReference_Schema>)nil,
        (ж<SchemaOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[68].OneofWrappers = [
        (ж<SecuritySchemeOrReference_SecurityScheme>)nil,
        (ж<SecuritySchemeOrReference_Reference>)nil
    ];
    file_openapiv3_OpenAPIv3_proto_msgTypes[73].OneofWrappers = [
        (ж<SpecificationExtension_Number>)nil,
        (ж<SpecificationExtension_Boolean>)nil,
        (ж<SpecificationExtension_String_>)nil
    ];
    var @out = new protoimplꓸTypeBuilder(
        File: new protoimplꓸDescBuilder(
            GoPackagePath: reflect.TypeOf(new file_openapiv3_OpenAPIv3_proto_init_x()).PkgPath(),
            RawDescriptor: file_openapiv3_OpenAPIv3_proto_rawDesc,
            NumEnums: 0,
            NumMessages: 78,
            NumExtensions: 0,
            NumServices: 0
        ),
        GoTypes: file_openapiv3_OpenAPIv3_proto_goTypes,
        DependencyIndexes: file_openapiv3_OpenAPIv3_proto_depIdxs,
        MessageInfos: file_openapiv3_OpenAPIv3_proto_msgTypes
    ).Build();
    File_openapiv3_OpenAPIv3_proto = @out.File;
    file_openapiv3_OpenAPIv3_proto_rawDesc = default;
    file_openapiv3_OpenAPIv3_proto_goTypes = default;
    file_openapiv3_OpenAPIv3_proto_depIdxs = default;
}

} // end openapi_v3_package
