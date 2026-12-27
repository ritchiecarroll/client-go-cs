/*
Copyright 2014 The Kubernetes Authors.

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

global using Codec = go.k8s.io.apimachinery.pkg.runtime_package.Serializer;

namespace go.k8s.io.apimachinery.pkg;

using io = io_package;
using url = net.url_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using net;

partial class runtime_package {

public static readonly @string APIVersionInternal = "__internal"u8;

partial interface GroupVersioner {
    (schema.GroupVersionKind target, bool ok) KindForGroupVersionKinds(slice<schema.GroupVersionKind> kinds);
    @string Identifier();
}

partial struct Identifier /*@string*/;

partial interface Encoder {
    error Encode(Object obj, io.Writer w);
    Identifier Identifier();
}

partial interface NondeterministicEncoder :
    Encoder
{
    error EncodeNondeterministic(Object _Δp0, io.Writer _Δp1);
}

partial interface MemoryAllocator {
    slice<byte> Allocate(uint64 n);
}

partial interface EncoderWithAllocator :
    Encoder
{
    error EncodeWithAllocator(Object obj, io.Writer w, MemoryAllocator memAlloc);
}

partial interface Decoder {
    (Object, ж<schema.GroupVersionKind>, error) Decode(slice<byte> data, ж<schema.GroupVersionKind> defaults, Object into);
}

partial interface Serializer :
    Encoder,
    Decoder
{
}

partial interface ParameterCodec {
    error DecodeParameters(url.Values parameters, schema.GroupVersion from, Object into);
    (url.Values, error) EncodeParameters(Object obj, schema.GroupVersion to);
}

partial interface Framer {
    io.ReadCloser NewFrameReader(io.ReadCloser r);
    io.Writer NewFrameWriter(io.Writer w);
}

partial struct SerializerInfo {
    public @string MediaType;
    public @string MediaTypeType;
    public @string MediaTypeSubType;
    public bool EncodesAsText;
    public Serializer Serializer;
    public Serializer PrettySerializer;
    public Serializer StrictSerializer;
    public ж<StreamSerializerInfo> StreamSerializer;
}

partial struct StreamSerializerInfo {
    public bool EncodesAsText;
    /*embed*/ public Serializer Serializer;
    /*embed*/ public Framer Framer;
}

partial interface NegotiatedSerializer {
    slice<SerializerInfo> SupportedMediaTypes();
    Encoder EncoderForVersion(Encoder serializer, GroupVersioner gv);
    Decoder DecoderToVersion(Decoder serializer, GroupVersioner gv);
}

partial interface ClientNegotiator {
    (Encoder, error) Encoder(@string contentType, map<@string, @string> @params);
    (Decoder, error) Decoder(@string contentType, map<@string, @string> @params);
    (Decoder, Serializer, Framer, error) StreamDecoder(@string contentType, map<@string, @string> @params);
}

partial interface StorageSerializer {
    slice<SerializerInfo> SupportedMediaTypes();
    Decoder UniversalDeserializer();
    Encoder EncoderForVersion(Encoder serializer, GroupVersioner gv);
    Decoder DecoderToVersion(Decoder serializer, GroupVersioner gv);
}

partial interface NestedObjectEncoder {
    error EncodeNestedObjects(Encoder e);
}

partial interface NestedObjectDecoder {
    error DecodeNestedObjects(Decoder d);
}

partial interface ObjectDefaulter {
    void Default(Object @in);
}

partial interface ObjectVersioner {
    (Object @out, error err) ConvertToVersion(Object @in, GroupVersioner gv);
    slice<schema.GroupVersion> PrioritizedVersionsForGroup(@string group);
}

partial interface ObjectConvertor {
    error Convert(any @in, any @out, any context);
    (Object @out, error err) ConvertToVersion(Object @in, GroupVersioner gv);
    (@string, @string, error) ConvertFieldLabel(schema.GroupVersionKind gvk, @string label, @string value);
}

partial interface ObjectTyper {
    (slice<schema.GroupVersionKind>, bool, error) ObjectKinds(Object _);
    bool Recognizes(schema.GroupVersionKind gvk);
}

partial interface ObjectCreater {
    (Object @out, error err) New(schema.GroupVersionKind kind);
}

partial interface EquivalentResourceMapper {
    slice<schema.GroupVersionResource> EquivalentResourcesFor(schema.GroupVersionResource resource, @string subresource);
    schema.GroupVersionKind KindFor(schema.GroupVersionResource resource, @string subresource);
}

partial interface EquivalentResourceRegistry :
    EquivalentResourceMapper
{
    void RegisterKindFor(schema.GroupVersionResource resource, @string subresource, schema.GroupVersionKind kind);
}

partial interface ResourceVersioner {
    error SetResourceVersion(Object obj, @string version);
    (@string, error) ResourceVersion(Object obj);
}

partial interface Namer {
    (@string, error) Name(Object obj);
    (@string, error) Namespace(Object obj);
}

partial interface Object {
    schema.ObjectKind GetObjectKind();
    Object DeepCopyObject();
}

partial interface CacheableObject {
    error CacheEncode(Identifier id, Func<Object, io.Writer, error> encode, io.Writer w);
    Object GetObject();
}

partial interface Unstructured :
    Object
{
    Unstructured NewEmptyInstance();
    map<@string, any> UnstructuredContent();
    void SetUnstructuredContent(map<@string, any> _);
    bool IsList();
    error EachListItem(Func<Object, error> _);
    error EachListItemWithAlloc(Func<Object, error> _);
}

partial interface ApplyConfiguration {
    void IsApplyConfiguration();
}

} // end runtime_package
